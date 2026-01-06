using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.Utils
{
    /// <summary>
    /// Calls IPingService.PingAsync() every <c>IntervalSeconds</c>.
    /// </summary>
    public class PeriodicPingWorker : BackgroundService
    {
        private readonly ILogger<PeriodicPingWorker> _log;
        private readonly IPingService _pingService;
        private readonly IEnumerable<CommunicationUnit> _units;
        private readonly int _intervalSeconds;
        private readonly int _pingTimeoutMs;

        public PeriodicPingWorker(
            ILogger<PeriodicPingWorker> log,
            IPingService pingService,
            IEnumerable<CommunicationUnit> units,
            int intervalSeconds = 30,   // default: run every 30 s
            int pingTimeoutMs = 1000)   // default ping timeout
        {
            _log = log;
            _pingService = pingService;
            _units = units;
            _intervalSeconds = intervalSeconds;
            _pingTimeoutMs = pingTimeoutMs;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _log.LogInformation("PeriodicPingWorker started – interval: {Sec}s", _intervalSeconds);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = await _pingService.PingAsync(_units, _pingTimeoutMs);
                    foreach (var kvp in result)
                    {
                        _log.LogInformation("Ping {Address} → {Status}", kvp.Key,
                                            kvp.Value ? "Success" : "Failed");
                    }
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "Unexpected error while pinging addresses");
                }

                // Wait for the next tick
                await Task.Delay(TimeSpan.FromSeconds(_intervalSeconds), stoppingToken);
            }

            _log.LogInformation("PeriodicPingWorker stopping");
        }
    }
}
