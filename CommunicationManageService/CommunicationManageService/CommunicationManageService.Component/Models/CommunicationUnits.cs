using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunicationDB;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Models
{
    public class CommunicationUnit
    {
        public int UnitId { get; set; }
        public int CommunicationType { get; set; }
        public string UnitType { get; set; }
        public string UnitIp { get; set; }
        public string UnitName { get; set; }
        public int EntityID { get; set; }
        public int? RemotePlatformID { get; set; }
        public string? EntityType { get; set; }
        public int GroupID { get; set; }

    }
}
