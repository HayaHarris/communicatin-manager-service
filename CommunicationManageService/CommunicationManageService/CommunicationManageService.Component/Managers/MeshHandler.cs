using AutoMapper;
using DnsClient.Internal;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Enums;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MilpNG.Reports.Net.Utils;
using RoboticsRabbitMQGateway;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers
{

    public class MeshHandler : IMeshHandler
    {
       // private static IMilp _rmqReqResSender;
        private readonly ILogger<MeshHandler> _logger;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        IConfitourDataUtil _ConfitourData;

       private IList<NodeInfo> meshUnits;
        public MeshHandler( ILogger<MeshHandler> logger, IConfiguration config, IMapper mapper, IConfitourDataUtil confitourData)
        {
            //_rmqReqResSender = rmqReqResSender;
            _logger = logger;
            _configuration = config;
            _mapper = mapper;

            meshUnits = new List<NodeInfo>();
            _ConfitourData = confitourData;
        }

        public IList<NodeInfo> GetUnitsData()
        {
            return meshUnits;
        }

        public void ReceiveUnitData(IMilpMessage msg)
        {
            var commMsg = msg as CommunicationLib.MsgMeshCommunication;

            if (commMsg is not null) {
                meshUnits = _mapper.Map<NodeInfo[]>(commMsg?.Data.Nodes);
            }
            //TODO: set unit info by confiture 
            //meshUnits.UnitInfo
          //  meshUnits?.ToList().ForEach(n => n.CommType = CommunicationType.Mesh);
        }
    }
}
