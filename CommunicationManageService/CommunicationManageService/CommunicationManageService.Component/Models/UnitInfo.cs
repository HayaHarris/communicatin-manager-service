using Elta.Software.Rob.Backend.CommunicationManageService.Component.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Models
{
    public class UpperLower
    {
        public double Upper { get; set; }
        public double Lower { get; set; }
    }
    public class Signal
    {
       public string TypeName { get; set; }
       public List<UpperLower> Signals { get; set; }
    }
    public class UnitTelemetry
    {
        public string TelemetryKey { get; set; }
        public double TelemetryValue { get; set; }
        public string TelemetryValid { get; set; }
    }

    public class NodeInfo
    { 
        public CommunicationType CommType { get; set; }
        public int Id { get; set; }
        public string UnitName { get; set; }
        public int ChanBandwidth { get; set; }
        public string IpAddress { get; set; }
        public int EntityId { get; set; }
        public string EntityType { get; set; }
        public int? RemotePlatformID { get; set; }
        public bool IsValid { get; set; }
        public PositionGPS Position { get; set; }
        public List<UnitTelemetry> Telemetries { get; set; }
        public List<Signal> SignalData { get; set; }
        public int PathQuality { get; set; }
        public List<int> OptimalPath {  get; set; }
    }
}
