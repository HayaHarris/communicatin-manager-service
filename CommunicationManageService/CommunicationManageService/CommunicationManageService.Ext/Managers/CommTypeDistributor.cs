using CommonDB;
using CommunicationDB;
using CommunicationLib;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RoboticsRabbitMQGateway;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.Managers
{
    public class CommTypeDistributor : IInitializer, IDisposable
    {
        private static IMilpMsgPublisher _rmqSender;
        private readonly IPingService _pingService;
        private readonly ILogger<CommTypeDistributor> _log;
        private readonly Dictionary<string,CommunicationUnit> _communicationUnits;
        private readonly int _intervalSeconds;
        private readonly int _pingTimeoutMs;
        private Timer? _timer;                     // fires every X seconds
        private readonly CancellationTokenSource _cts = new();

        IServiceConfitourDataUtil _ConfitourData;

        // --------------------------------------------------------------
        // 1️⃣  DI ctor – the host will supply the dependencies
        // --------------------------------------------------------------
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
            _pingTimeoutMs   = config.GetValue<int>("CommunicationTypeDistribution:Ping:TimeoutMs", 1000);

            // Example: a simple comma‑separated list in appsettings.json

            _communicationUnits = GetCommunicationUnits().ToDictionary(u=> u.UnitIp, u=> u);
            _ConfitourData = confitourData;
        }

        private IEnumerable<CommunicationUnit> GetCommunicationUnits()
        {
            var communicationUnits = _ConfitourData?.ConfitourUnits;

            return communicationUnits ?? new List<CommunicationUnit>();
        }

        // --------------------------------------------------------------
        // 2️⃣  IInitializer implementation – called once at startup
        // --------------------------------------------------------------
        public void Init()
        {
            _log.LogInformation("CommTypeDistributor.Init – starting periodic ping (every {Sec}s)",
                                _intervalSeconds);

            // The timer callback must be async‑friendly; we wrap it in Task.Run
            _timer = new Timer(
                async _ => await RunPingAsync(),
                null,
                TimeSpan.Zero,                     // first run immediately
                TimeSpan.FromSeconds(_intervalSeconds));
        }

        // --------------------------------------------------------------
        // 3️⃣  Core ping logic (runs on the timer thread)
        // --------------------------------------------------------------
        private async Task RunPingAsync()
        {
            // Guard against overlapping executions (timer may fire again while a run is still in progress)
            if (Monitor.TryEnter(this))
            {
                try
                {
                    var result = await _pingService.PingAsync(_communicationUnits.Values, _pingTimeoutMs);

                    DistributeCommTypesMsg(result);

                    foreach (var kvp in result)
                    {
                        _log.LogDebug("Ping {Address} → {Status}",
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
                    Monitor.Exit(this);
                }
            }
            else
            {
                _log.LogWarning("Previous ping cycle still running – skipping this tick");
            }
        }

        private void DistributeCommTypesMsg(Dictionary<string, bool> pingsRes)
        {
            var msg = new MsgCommunicationTypes()
            {
                Header = new Header()
                {
                    Src = new Identifier() {}
                },
                Data = new CommTypeInfo()
                {
                    len = pingsRes.Count,
                    Vehicles = GetVehiclesData(pingsRes)
                }
            };

            _rmqSender.DistributeMessage(msg);
        }

        private VehicleComm[] GetVehiclesData(Dictionary<string, bool> pingsRes)
        {
            // Use a list while we build the result – it lets us skip missing units
            var result = new List<VehicleComm>(pingsRes.Count);

            foreach (var kvp in pingsRes)
            {
                string unitKey = kvp.Key;          // the key that identifies the unit
                bool pingOk = kvp.Value;        // you can use this flag if you need it later

                // Try to obtain the full communication‑unit object.
                // Adjust the type of _communicationUnits as needed (e.g., Dictionary<string, CommUnit>).
                if (_communicationUnits.TryGetValue(unitKey, out var unit))
                {
                    // Assuming GetVehicleData now accepts the unit and returns a VehicleComm.
                    VehicleComm vc = GetVehicleData(unit, pingOk);
                    result.Add(vc);
                }
            }

            return result.ToArray();
        }

        private VehicleComm GetVehicleData(CommunicationUnit unit, bool pingOk)
        {
            return new VehicleComm()
            {
                Identifier = new Identifier()
                {
                    ID = Convert.ToUInt16(unit.EntityID),
                    Type = unit.EntityType
                },
                VehicleCommUnit = new CommUnit()
                {
                    Type = (CommunicationDB.UnitType)unit.UnitType,
                    CommType = (CommType)unit.CommunicationType,
                    Id = unit.UnitId,
                    Name = unit.UnitName,
                    Status = pingOk
                }
            };
        }

        // --------------------------------------------------------------
        // 4️⃣  Clean‑up – called when the host shuts down
        // --------------------------------------------------------------
        public void Dispose()
        {
            _cts.Cancel();
            _timer?.Dispose();
            _cts.Dispose();
        }
    }
}
