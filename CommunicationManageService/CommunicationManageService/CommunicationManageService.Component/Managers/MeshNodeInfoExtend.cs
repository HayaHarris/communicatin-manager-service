using CommunicationDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers
{
    public static class MeshNodeInfoExtend 
    {
        public static object GetPropertyByName(this MeshNodeInfo obj,string propertyName)
        {
            return propertyName switch
            {
               nameof(obj.FpgaTemp) => obj.FpgaTemp,
                nameof(obj.BatteryVoltage) => obj. BatteryVoltage,
                nameof(obj.Frequency) => obj.Frequency
            };
        }
    }
}
