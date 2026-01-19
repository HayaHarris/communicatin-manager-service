using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using CommonDB;
using CommunicationDB;
using CommunicationLib;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RoboticsRabbitMQGateway;
using Constants = CommunicationDB.Constants;
using UnitType = CommunicationDB.UnitType;

namespace Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.Utils
{
	/// <summary>
	/// Periodically pings all communication units, groups the results by EntityID,
	/// creates a MsgCommunicationTypes message that follows the fixed‑size array contract,
	/// and publishes it via the injected IMilpMsgPublisher.
	/// </summary>
	public class PeriodicPingWorker : BackgroundService
	{
		private readonly ILogger<PeriodicPingWorker> _log;
		private readonly IPingService _pingService;
		private readonly IMilpMsgPublisher _publisher;
		private readonly IEnumerable<CommunicationUnit> _units;
		private readonly int _intervalSeconds;
		private readonly int _pingTimeoutMs;

		// -----------------------------------------------------------------
		//  ctor – everything is supplied by DI
		// -----------------------------------------------------------------
		public PeriodicPingWorker(
			ILogger<PeriodicPingWorker> log,
			IPingService pingService,
			IMilpMsgPublisher publisher,
			IEnumerable<CommunicationUnit> units,
			int intervalSeconds = 30,
			int pingTimeoutMs = 1000)
		{
			_log = log;
			_pingService = pingService;
			_publisher = publisher;
			_units = units;
			_intervalSeconds = intervalSeconds;
			_pingTimeoutMs = pingTimeoutMs;
		}

		// -----------------------------------------------------------------
		//  Main loop
		// -----------------------------------------------------------------
		protected override async Task ExecuteAsync(CancellationToken stoppingToken)
		{
			_log.LogInformation(
				"PeriodicPingWorker started – interval: {Sec}s, timeout: {Ms}ms",
				_intervalSeconds, _pingTimeoutMs);

			// Build lookup tables once (they are immutable for the life of the service)
			var unitsByIp = _units.ToDictionary(u => u.UnitIp);
			var unitsByEntity = _units
				.GroupBy(u => u.EntityID)
				.ToDictionary(g => g.Key, g => g.ToList());

			while (!stoppingToken.IsCancellationRequested)
			{
				try
				{
					// ---------------------------------------------------------
					// 1️⃣ Ping all addresses
					// ---------------------------------------------------------
					var pingResult = await _pingService.PingAsync(_units, _pingTimeoutMs);

					// ---------------------------------------------------------
					// 2️⃣ Build the grouped VehicleComm structures
					// ---------------------------------------------------------
					var groupedVehicles = BuildGroupedVehicleComm(pingResult, unitsByIp);

					// ---------------------------------------------------------
					// 3️⃣ Assemble the final MsgCommunicationTypes instance
					// ---------------------------------------------------------
					var msg = AssembleMsgCommunicationTypes(groupedVehicles);

					// ---------------------------------------------------------
					// 4️⃣ Publish
					// ---------------------------------------------------------
					_publisher.DistributeMessage(msg);

					_log.LogDebug(
						"Published MsgCommunicationTypes – {EntityCount} entities, total units {UnitCount}",
						groupedVehicles.Count,
						pingResult.Count);
				}
				catch (Exception ex)
				{
					_log.LogError(ex, "Unexpected error while executing periodic ping");
				}

				// ---------------------------------------------------------
				// Wait for next tick (cancellation token honoured)
				// ---------------------------------------------------------
				try
				{
					await Task.Delay(TimeSpan.FromSeconds(_intervalSeconds), stoppingToken);
				}
				catch (TaskCanceledException) { /* service is stopping */ }
			}

			_log.LogInformation("PeriodicPingWorker stopping");
		}

		// -----------------------------------------------------------------
		// Build a dictionary: EntityID → List<VehicleComm> (filled with unit data)
		// -----------------------------------------------------------------
		private static Dictionary<int, List<VehicleComm>> BuildGroupedVehicleComm(
			IReadOnlyDictionary<string, bool> pingResult,
			IReadOnlyDictionary<string, CommunicationUnit> unitsByIp)
		{
			var groups = new Dictionary<int, List<VehicleComm>>();

			foreach (var kvp in pingResult)               // kvp.Key = IP, kvp.Value = success
			{
				if (!unitsByIp.TryGetValue(kvp.Key, out var unit))
				{
					// Defensive – should never happen
					continue;
				}

				// Build a VehicleComm that represents **one** unit (the contract
				// expects an array of CommUnit inside a VehicleComm, so we create a
				// VehicleComm with a single populated CommUnit entry).
				var vehicleComm = CreateVehicleCommFromUnit(unit, kvp.Value);

				if (!groups.TryGetValue(unit.EntityID, out var list))
				{
					list = new List<VehicleComm>();
					groups[unit.EntityID] = list;
				}

				list.Add(vehicleComm);
			}

			return groups;
		}

		// -----------------------------------------------------------------
		// Create a VehicleComm whose internal CommUnit array contains the
		// information of a **single** CommunicationUnit.
		// -----------------------------------------------------------------
		private static VehicleComm CreateVehicleCommFromUnit(CommunicationUnit unit, bool pingOk)
		{
			// The contract allocates a fixed array of CommUnit. We will fill the
			// first element and leave the rest as default (zero‑filled) values.
			var commUnit = new CommUnit();

			// Because the fields are private we use reflection to set them.
			// If you have public property wrappers you can replace these calls
			// with normal assignments.
			SetPrivateField(commUnit, "_Id", unit.UnitId);
			SetPrivateField(commUnit, "_Type", ParseUnitType(unit.UnitType));
			SetPrivateField(commUnit, "_Name", unit.UnitName ?? string.Empty);
			SetPrivateField(commUnit, "_CommType", (CommType)unit.CommunicationType);
			SetPrivateField(commUnit, "_Status", pingOk);

			// Build the VehicleComm container
			var vehicle = new VehicleComm();

			// Identifier – maps the entity that the unit belongs to
			var identifier = new Identifier
			{
				// Assuming Identifier has public setters; otherwise use reflection too.
				ID = Convert.ToUInt16(unit.EntityID),
				Type = unit.EntityType ?? "Unknown"
			};
			SetPrivateField(vehicle, "_Identifier", identifier);

			// Populate the fixed CommUnit array (only first slot used)
			var commArray = new CommUnit[Constants.MAX_NUM_OF_UNITS_PER_VEHICLE];
			commArray[0] = commUnit;
			SetPrivateField(vehicle, "_VehicleCommUnit", commArray);

			return vehicle;
		}

		// -----------------------------------------------------------------
		// Assemble the full MsgCommunicationTypes message from the grouped data.
		// -----------------------------------------------------------------
		private static MsgCommunicationTypes AssembleMsgCommunicationTypes(
			IReadOnlyDictionary<int, List<VehicleComm>> groupedData)
		{
			// Create the root message
			var msg = new MsgCommunicationTypes();

			// -------------------------------------------------------------
			// Access the private fields of the nested objects via reflection
			// -------------------------------------------------------------
			// 1. Get the CommTypeInfo instance inside the base class
			var dataField = typeof(CommunicationTypeMsgData)
				.GetField("_Data", BindingFlags.NonPublic | BindingFlags.Instance);
			var commInfo = (CommTypeInfo)dataField!.GetValue(msg)!;

			// 2. Set the length field (_len) = number of *valid* VehicleComm entries
			SetPrivateField(commInfo, "_len", groupedData.Count);

			// 3. Prepare the VehicleComm array (fixed size)
			var vehiclesArray = new VehicleComm[Constants.MAX_NUM_OF_VEHICLE];

			int vehicleIdx = 0;
			foreach (var entityKvp in groupedData)
			{
				// The contract expects ONE VehicleComm per *entity*.  Inside that
				// VehicleComm we will merge all unit‑level VehicleComm objects
				// (which each already contain one CommUnit) into the
				// _VehicleCommUnit array.

				// Create a fresh VehicleComm that will become the *entity* container
				var entityVehicle = new VehicleComm();

				// Identifier of the entity
				var identifier = new Identifier
				{
					ID = Convert.ToUInt16(entityKvp.Key),
					Type = "Entity"
				};
				SetPrivateField(entityVehicle, "_Identifier", identifier);

				// Build the CommUnit array: we flatten all unit‑level CommUnits
				var unitArray = new CommUnit[Constants.MAX_NUM_OF_UNITS_PER_VEHICLE];
				int unitIdx = 0;

				foreach (var unitVehicle in entityKvp.Value)
				{
					// unitVehicle already holds a CommUnit array with its first slot filled.
					// Extract that slot and copy it into the entity array.
					var innerUnits = (CommUnit[])typeof(VehicleComm)
						.GetField("_VehicleCommUnit", BindingFlags.NonPublic | BindingFlags.Instance)!
						.GetValue(unitVehicle)!;

					if (unitIdx < Constants.MAX_NUM_OF_UNITS_PER_VEHICLE)
					{
						unitArray[unitIdx++] = innerUnits[0];
					}
					else
					{
						// Too many units for this entity – we stop at the max.
						break;
					}
				}

				SetPrivateField(entityVehicle, "_VehicleCommUnit", unitArray);

				// Store the entityVehicle into the fixed‑size outer array
				vehiclesArray[vehicleIdx++] = entityVehicle;
			}

			// Finally, assign the populated array back to the _Vehicles field
			SetPrivateField(commInfo, "_Vehicles", vehiclesArray);

			// Header can stay default (or you can fill it here if needed)
			// Example:
			// var headerField = typeof(CommunicationTypeMsgData).GetField("_Header", BindingFlags.NonPublic | BindingFlags.Instance);
			// headerField?.SetValue(msg, new Header { /* fill fields */ });

			return msg;
		}

		// -----------------------------------------------------------------
		// Helper: safely set a private field via reflection.
		// -----------------------------------------------------------------
		private static void SetPrivateField<T>(object target, string fieldName, T value)
		{
			var field = target.GetType()
				.GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
			if (field == null)
				throw new InvalidOperationException($"Field '{fieldName}' not found on type {target.GetType().Name}");
			field.SetValue(target, value);
		}

		// -----------------------------------------------------------------
		// Helper: parse string unit type into the generated enum.
		// -----------------------------------------------------------------
		private static UnitType ParseUnitType(string str)
		{
			return Enum.TryParse<UnitType>(str, out var ut) ? ut : default;
		}
	}
}