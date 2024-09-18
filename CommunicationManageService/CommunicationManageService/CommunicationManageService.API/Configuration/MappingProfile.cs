using AutoMapper;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;

namespace Elta.Software.Rob.Backend.CommunicationManageService.API.Configuration
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<CommunicationDB.MeshNodeInfo, NodeInfo>().ReverseMap();
            CreateMap<CommunicationDB.PositionGPS, PositionGPS>().ReverseMap();
            CreateMap<UnitTelemetry, CommunicationDB.UnitTelemetry>().ReverseMap();

            CreateMap<NodeInfo, CommunicationDB.NodeInfo>()
             .ForMember(dest => dest.LenTelemetries, opt => opt.MapFrom(src => src.Telemetries.Count))
             .ForMember(dest => dest.LenOptimalPath, opt => opt.MapFrom(src => src.OptimalPath.Count));


            CreateMap<PositionGPS, CommunicationDB.PositionGPS>().ReverseMap();


            #region confitour
            CreateMap<Unit, CommunicationUnits>().ReverseMap();
            CreateMap<TelemetryValue, MeshTelemetry>().ReverseMap();
            CreateMap<TelemetryValue, GDTTelemetry>().ReverseMap();
            #endregion

        }
    }
}
