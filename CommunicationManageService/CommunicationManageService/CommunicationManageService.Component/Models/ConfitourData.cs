using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Models
{
    public class Rootobject
    {
        public Communicationunit[] CommunicationUnits { get; set; }
        public C_Mesh Mesh { get; set; }
        public Starlite Starlite { get; set; }
    }

    public class C_Mesh
    {
        public Telemetries Telemetries { get; set; }
    }

    public class Telemetries
    {
        public Mainvalue[] mainValue { get; set; }
        public LayerScale[] AntennasScale { get; set; }
        public LayerScale[] BatteryScale { get; set; }
        public LayerScale[] TemperatureScale { get; set; }
    }

    public class Mainvalue
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NodePropertyName { get; set; }
        public string CommType { get; set; }
        public string UnitType { get; set; }
        public bool IsCritical { get; set; }
        public bool Visibility { get; set; }
        public string Parameter { get; set; }
        public string childPath { get; set; }
    }

    public class LayerScale
    {
        public int Mix { get; set; }
        public int Max { get; set; }
        public string LevelType { get; set; }
    }

    public class Starlite
    {
        public Starlitebitfault[] StarliteBitFaults { get; set; }
        public Telemetry[] Telemetries { get; set; }
    }

    public class Starlitebitfault
    {
        public int ADT_FaultId { get; set; }
        public int GDT_FaultId { get; set; }
        public string FaultDescription { get; set; }
        public int StructureIndex { get; set; }
    }

    public class Telemetry
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NodePropertyName { get; set; }
        public string CommType { get; set; }
        public string UnitType { get; set; }
        public bool Visibility { get; set; }
    }

    public class Communicationunit
    {
        public int UnitId { get; set; }
        public string UnitType { get; set; }
        public string UnitIp { get; set; }
        public string UnitName { get; set; }
        public string EntityID { get; set; }
        public string EntityType { get; set; }
        public int GroupId { get; set; }
        public string GroupID { get; set; }
        public int RemotePlatformID { get; set; }
    }

}
