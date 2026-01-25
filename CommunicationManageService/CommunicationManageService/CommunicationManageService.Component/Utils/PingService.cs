using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.Interfaces;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.Managers
{
    public class PingService : IPingService
    {
        public async Task<Dictionary<string, bool>> PingAsync(IEnumerable<CommunicationUnit> units, int timeoutMs = 1000)
        {
            var tasks = new List<Task<(string address, bool success)>>();

            foreach (var unit in units)
            {
                tasks.Add(Task.Run(async () =>
                {
                    using var ping = new Ping();
                    try
                    {
                        var reply = await ping.SendPingAsync(unit.UnitIp, timeoutMs);
                        return (unit.UnitIp, reply.Status == IPStatus.Success);
                    }
                    catch
                    {
                        // Any exception (invalid address, network error, etc.) counts as failure
                        return (unit.UnitIp, false);
                    }
                }));
            }

            var results = await Task.WhenAll(tasks);
            var dict = new Dictionary<string, bool>();

            foreach (var (address, success) in results)
                dict[address] = success;

            return dict;
        }
    }
}
