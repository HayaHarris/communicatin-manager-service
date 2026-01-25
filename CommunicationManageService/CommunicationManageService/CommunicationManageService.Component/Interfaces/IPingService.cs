using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.Interfaces
{
    public interface IPingService
    {
        /// <summary>
        /// Pings a set of addresses in parallel and returns success flags.
        /// </summary>
        /// <param name="addresses">IP addresses or host names.</param>
        /// <param name="timeoutMs">Timeout per ping (default 1000 ms).</param>
        /// <returns>Dictionary where key = address, value = true if ping succeeded.</returns>
        Task<Dictionary<string, bool>> PingAsync(IEnumerable<CommunicationUnit> addresses, int timeoutMs = 1000);
    }
}
