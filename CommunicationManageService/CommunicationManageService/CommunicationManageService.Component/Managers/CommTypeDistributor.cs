using CommonDB;
using CommunicationDB;
using CommunicationLib;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RoboticsRabbitMQGateway;
using Rti.Types.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.Managers
{
	public class CommTypeDistributor : IInitializer, IDisposable
	{
		// -----------------------------------------------------------------
		// Dependencies / configuration
		// -----------------------------------------------------------------
		private static IMilpMsgPublisher _rmqSender;
		private readonly IPingService _pingService;
		private readonly ILogger<CommTypeDistributor> _log;
		private readonly Dictionary<string, CommunicationUnit> _communicationUnits;
		private readonly int _intervalSeconds;
		private readonly int _pingTimeoutMs;
		private Timer? _timer;
		private readonly CancellationTokenSource _cts = new();

		// async‑friendly guard – only one ping cycle may run at a time
		private readonly SemaphoreSlim _runGuard = new SemaphoreSlim(1, 1);

		private IServiceConfitourDataUtil _confitourData;

		// -----------------------------------------------------------------
		// 1️⃣  Constructor – DI supplies the dependencies
		// -----------------------------------------------------------------
		public CommTypeDistributor(
			IPingService pingService,
			ILogger<CommTypeDistributor> log,
			IConfiguration config,
			IServiceConfitourDataUtil confitourData,
			IMilpMsgPublisher rmqSender)               // for interval / address list
		{
			_pingService = pingService;
			_log = log;
			_rmqSender = rmqSender;

			// ---- read settings (you can also bind a POCO) ----------------
			_intervalSeconds = config.GetValue<int>("CommunicationTypeDistribution:Ping:IntervalSeconds", 30);
			_pingTimeoutMs = config.GetValue<int>("CommunicationTypeDistribution:Ping:TimeoutMs", 1000);

			_confitourData = confitourData;

			_communicationUnits = GetCommunicationUnits()
				.ToDictionary(u => u.UnitIp, u => u);

			if (_communicationUnits.Count == 0)
				_log.LogWarning("Communication units list count is equal to 0.");
		}

		private IEnumerable<CommunicationUnit> GetCommunicationUnits()
		{
			var communicationUnits = _confitourData?.ConfitourUnits;
			return communicationUnits ?? new List<CommunicationUnit>();
		}

		// -----------------------------------------------------------------
		// 2️⃣  IInitializer implementation – called once at startup
		// -----------------------------------------------------------------
		public void Init()
		{
			_log.LogInformation(
				"CommTypeDistributor.Init – starting periodic ping (every {Sec}s)",
				_intervalSeconds);

			// The timer callback must be async‑friendly; we wrap it in Task.Run
			_timer = new Timer(
				async _ => await RunPingAsync(),
				null,
				TimeSpan.Zero,                     // first run immediately
				TimeSpan.FromSeconds(_intervalSeconds));
		}

		// -----------------------------------------------------------------
		// 3️⃣  Core ping logic (runs on the timer thread)
		// -----------------------------------------------------------------
		private async Task RunPingAsync()
		{
			// Try to acquire the guard without waiting.
			// If another cycle is still running we simply skip this tick.
			if (!await _runGuard.WaitAsync(0))
			{
				_log.LogWarning("Previous ping cycle still running – skipping this tick");
				return;
			}

			try
			{
				var result = await _pingService.PingAsync(
					_communicationUnits.Values,
					_pingTimeoutMs);

				DistributeCommTypesMsg(result);

				foreach (var kvp in result)
				{
					_log.LogDebug(
						"Ping {Address} → {Status}",
						kvp.Key,
						kvp.Value ? "Success" : "Failed");
				}
			}
			catch (Exception ex)
			{
				_log.LogError(ex, "Unexpected error while executing periodic ping");
			}
			finally
			{
				// Always release the guard, even when an exception occurs.
				_runGuard.Release();
			}
		}

		// -----------------------------------------------------------------
		// 4️⃣  Message distribution
		// -----------------------------------------------------------------
		private void DistributeCommTypesMsg(Dictionary<string, bool> pingsRes)
		{
			// Build the vehicle list once
			var vehicleList = GetVehiclesData(pingsRes);

			var msg = new MsgCommunicationTypes
			{
				Header = new Header { Src = new Identifier() },
				Data = new CommTypeInfo
				{
					len = vehicleList.Length,
					Vehicles = vehicleList
				}
			};

			//msg.Data.Vehicles[0].VehicleCommUnit[0].Status = true;

			_log.LogInformation($"Sending {msg.GetType().Name} with {msg.Data.Vehicles?.Select(v => v.VehicleCommUnit.Length != 0 && !string.IsNullOrEmpty(v.VehicleCommUnit.FirstOrDefault().Name)).ToList().Count} vehicles.");
			_rmqSender.DistributeMessage(msg, MsgCategory.communication.ToString());
		}

		// -----------------------------------------------------------------
		// 5️⃣  Build the VehicleComm[] array (VehicleCommUnit is an array)
		// -----------------------------------------------------------------
		private VehicleComm[] GetVehiclesData(Dictionary<string, bool> pingsRes)
		{
			// Group communication units by the vehicle they belong to.
			// The grouping key is the vehicle identifier (EntityID + EntityType).
			var groups = new Dictionary<(ushort Id, string Type), List<CommunicationUnit>>();

			foreach (var kvp in pingsRes)
			{
				if (_communicationUnits.TryGetValue(kvp.Key, out var unit))
				{
					var key = ((ushort)Convert.ToUInt16(unit.EntityID), unit.EntityType);
					if (!groups.TryGetValue(key, out var list))
					{
						list = new List<CommunicationUnit>();
						groups[key] = list;
					}
					list.Add(unit);
				}
			}

			var vehicles = new List<VehicleComm>(groups.Count);

			foreach (var grp in groups)
			{
				var vehicleId = grp.Key.Id;
				var vehicleType = grp.Key.Type;
				var units = grp.Value;

				// Build the array of CommUnit objects for this vehicle.
				var commUnits = units
					.Select(u => BuildCommUnit(u, pingsRes[u.UnitIp]))
					.ToArray();

				var vc = new VehicleComm
				{
					Identifier = new Identifier
					{
						ID = vehicleId,
						Type = vehicleType
					},
					VehicleCommUnit = commUnits,
					len = commUnits.Length
				};

				vehicles.Add(vc);
			}

			return vehicles.ToArray();
		}

		// Helper that creates a single CommUnit from a CommunicationUnit.
		private static CommUnit BuildCommUnit(CommunicationUnit unit, bool pingOk)
		{
			//Enum.TryParse<CommunicationDB.UnitType>(unit.UnitType, out var unitType);

			return new CommUnit
			{
				Type = unit.UnitType,
				CommType = (CommType)unit.CommunicationType,
				Id = unit.UnitId,
				Name = unit.UnitName,
				Status = pingOk
			};
		}

		// -----------------------------------------------------------------
		// 6️⃣  Clean‑up – called when the host shuts down
		// -----------------------------------------------------------------
		public void Dispose()
		{
			_cts.Cancel();
			_timer?.Dispose();
			_cts.Dispose();
			_runGuard.Dispose();
		}
	}
}