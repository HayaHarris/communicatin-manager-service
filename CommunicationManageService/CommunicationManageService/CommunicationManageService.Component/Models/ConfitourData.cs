
public class ConfitourData
{
    public Mesh Mesh { get; set; }
    public Starlite Starlite { get; set; }
    public UnitsParameters parameters { get; set; }
}
public class UnitsParameters
{
    public Communicationunits CommunicationUnits { get; set; }
}
public class Mesh
{
    public MeshParameters parameters { get; set; }
}

public class MeshParameters
{
    public MeshbitfaultsTemperaturescale MeshBitFaultsTemperatureScale { get; set; }
    public Meshbitfaults MeshBitFaults { get; set; }
    public Telemetries Telemetries { get; set; }
    public MeshbitfaultsBatteryscale MeshBitFaultsBatteryScale { get; set; }
}

public class MeshbitfaultsTemperaturescale
{
    public Package package { get; set; }
    public LayerScaleParameter parameter { get; set; }
}

public class Package
{
    public string name { get; set; }
}

public class LayerScale
{
    public int Mix { get; set; }
    public int Max { get; set; }
    public string LevelType { get; set; }
}

public class Meshbitfaults
{
    public Package package { get; set; }
    public MeshFaultParameter parameter { get; set; }
}

public class MeshFaultParameter
{
    public string path { get; set; }
    public MeshFault[] value { get; set; }
    public string schema { get; set; }
}

public class MeshFault
{
    public int FaultId { get; set; }
    public string FaultDescription { get; set; }
    public string NodePropertyName { get; set; }
    public string Parameter { get; set; }
    public string childPath { get; set; }
}

public class Telemetries
{
    public Package package { get; set; }
    public TelemetryParameter parameter { get; set; }
}
public class TelemetryParameter
{
    public string path { get; set; }
    public TelemetryValue[] value { get; set; }
    public string schema { get; set; }
}

public class TelemetryValue
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string NodePropertyName { get; set; }
    public string CommType { get; set; }
    public bool Visibility { get; set; }
}

public class MeshbitfaultsBatteryscale
{
    public Package package { get; set; }
    public LayerScaleParameter parameter { get; set; }
}
public class LayerScaleParameter
{
    public string path { get; set; }
    public LayerScale[] value { get; set; }
    public string schema { get; set; }
}

public class Starlite
{
    public StarliteParameters parameters { get; set; }
}

public class StarliteParameters
{
    public Starlitebitfaults StarliteBitFaults { get; set; }
    public Telemetries Telemetries { get; set; }
}

public class Starlitebitfaults
{
    public Package package { get; set; }
    public StarliteFaultsParameter parameter { get; set; }
}

public class StarliteFaultsParameter
{
    public string path { get; set; }
    public StarLiteFault[] value { get; set; }
    public string schema { get; set; }
}

public class StarLiteFault
{
    public int ADT_FaultId { get; set; }
    public int GDT_FaultId { get; set; }
    public string FaultDescription { get; set; }
    public int StructureIndex { get; set; }
}

public class UnitParameters
{
    public Communicationunits CommunicationUnits { get; set; }
}

public class Communicationunits
{
    public Package package { get; set; }
    public UnitParameter parameter { get; set; }
}

public class UnitParameter
{
    public string path { get; set; }
    public Unit[] value { get; set; }
    public string schema { get; set; }
}

public class Unit
{
    public int UnitId { get; set; }
    public string UnitType { get; set; }
    public string UnitIp { get; set; }
    public string UnitName { get; set; }
    public string EntityID { get; set; }
    public int RemotePlatformID { get; set; }
    public string EntityType { get; set; }
}
