using AutoMapper;
using DnsClient.Internal;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Consts;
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
        private IList<MeshTelemetry> meshTelemetry;
        public MeshHandler(ILogger<MeshHandler> logger, IConfiguration config, IMapper mapper, IConfitourDataUtil confitourData)
        {
            //_rmqReqResSender = rmqReqResSender;
            _logger = logger;
            _configuration = config;
            _mapper = mapper;

            meshUnits = new List<NodeInfo>();
            _ConfitourData = confitourData;

            meshTelemetry = _ConfitourData.MeshTelemetries.Where(c => c.CommType != "Mesh" || c.CommType != "All")?.ToList();
        }

        public IList<NodeInfo> GetUnitsData()
        {
            return meshUnits;
        }

        public void ReceiveUnitData(IMilpMessage msg)
        {
            var commMsg = msg as CommunicationLib.MsgMeshCommunication;

            if (commMsg is not null)
            {
                meshUnits = _mapper.Map<NodeInfo[]>(commMsg?.Data.Nodes);
            }

            meshUnits?.ToList().ForEach(node =>
            {
                node.CommType = CommunicationType.Mesh;
                var configUnit = _ConfitourData.ConfitourUnits.First(c => c.UnitId == node.Id && c.UnitType == _configuration[GeneralConsts.MeshCommunicationType]);
                var meshNode = commMsg?.Data.Nodes?.Where(n => n.Id == node.Id).FirstOrDefault();
                node.EntityId = configUnit.EntityID;
                node.EntityType = configUnit.EntityType;

                //List<UnitTelemetry> tele = new List<UnitTelemetry>();
                //tele.Add(new UnitTelemetry() { TelemetryKey = "Temp", TelemetryValue = meshNode.FpgaTemp });
                //tele.Add(new UnitTelemetry() { TelemetryKey="Volatge",TelemetryValue=meshNode.BatteryVoltage });
                ////tele.Add(new UnitTelemetry() { TelemetryKey="",TelemetryValue= meshNode. });

                List<UnitTelemetry> tele = SetNodeTelemetries(meshNode);
                node.Telemetries = tele;

            });
        }

        private List<UnitTelemetry> SetNodeTelemetries(CommunicationDB.MeshNodeInfo meshNode)
        {
            List<UnitTelemetry> teles = new List<UnitTelemetry>();
            meshTelemetry?.ToList().ForEach(t =>
            {
                var propertyValue = meshNode?.GetPropertyByName(t.NodePropertyName);
                if(propertyValue is not null) teles.Add(new UnitTelemetry() { TelemetryKey = t.Id.ToString(), TelemetryValue = Convert.ToDouble(propertyValue) });
            });
            return teles;
        }
    }
}
