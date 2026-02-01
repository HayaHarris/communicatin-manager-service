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
            CreateMap<CommunicationDB.UnitTelemetry, UnitTelemetry>().ReverseMap();
            CreateMap<UnitTelemetry, CommunicationDB.UnitTelemetry>().ReverseMap();
            CreateMap<CommunicationDB.UnitTelemetry,UnitTelemetry>().ReverseMap();

            CreateMap<UpperLower, CommunicationDB.UpperLower>().ReverseMap();
            CreateMap<Signal, CommunicationDB.SignalData>()
                 .ForMember(dest => dest.LenSignal, opt => opt.MapFrom(src => src.Signals.Count));

            CreateMap<NodeInfo, CommunicationDB.NodeInfo>()
             .ForMember(dest => dest.LenTelemetries, opt => opt.MapFrom(src => src.Telemetries.Count))
             .ForMember(dest => dest.LenSignalData, opt => opt.MapFrom(src => src.SignalData.Count))
             .ForMember(dest => dest.LenOptimalPath, opt => opt.MapFrom(src => src.OptimalPath.Count));


            CreateMap<PositionGPS, CommunicationDB.PositionGPS>().ReverseMap();


            #region confitour
            CreateMap<ConfCommunicationUnit, CommunicationUnit>().ReverseMap();
            CreateMap<Mainvalue, MeshTelemetry>().ReverseMap();
            CreateMap<Telemetry, StarliteTelemetry>().ReverseMap();
            #endregion

        }
    }
}
