using CommunicationDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers
{
    public static class MGDTNodeInfoExtend
    {
        public static object GetPropertyByName(this GDTPlatformData obj, string propertyName)
        {
            return propertyName switch
            {
                nameof(obj.UplChannelFrequency) => obj.UplChannelFrequency,
                nameof(obj.Base.TempVal) => obj.Base.TempVal,
            };
        }

        public static object GetPropertyByName(this ADTPlatformData obj, string propertyName)
        {
            return propertyName switch
            {
                nameof(obj.Base.TempVal) => obj.Base.TempVal,
            };
        }
    }
}
