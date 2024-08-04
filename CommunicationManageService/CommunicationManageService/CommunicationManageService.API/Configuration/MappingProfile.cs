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

            CreateMap<NodeInfo, CommunicationDB.NodeInfo>().ReverseMap();
            //CreateMap<NodeInfo,CommunicationDB.NodeInfo>().
            //    ForMember(dest=>dest.CommType,opt=>opt.MapFrom(src=>src.CommType));

            CreateMap<UnitInfo, CommunicationDB.UnitInfo>().ReverseMap();
            CreateMap<PositionGPS, CommunicationDB.PositionGPS>().ReverseMap();

        }
    }
}
