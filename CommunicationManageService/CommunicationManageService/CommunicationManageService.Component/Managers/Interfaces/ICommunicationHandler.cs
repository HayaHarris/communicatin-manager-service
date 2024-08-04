using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;
using MilpNG.Reports.Net.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces
{
    public interface ICommunicationHandler
    {
        IList<NodeInfo> GetUnitsData();
        void ReceiveUnitData(IMilpMessage msg);
    }
}
