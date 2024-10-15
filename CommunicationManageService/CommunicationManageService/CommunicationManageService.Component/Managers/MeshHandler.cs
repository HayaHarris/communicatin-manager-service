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

        private readonly ILogger<MeshHandler> _logger;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        IConfitourDataUtil _ConfitourData;

        private IList<NodeInfo> meshUnits;
        private IList<MeshTelemetry> meshTelemetry;
        public MeshHandler(ILogger<MeshHandler> logger, IConfiguration config, IMapper mapper, IConfitourDataUtil confitourData)
        {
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
                var configUnit = _ConfitourData.ConfitourUnits.First(c => c.UnitIp == node.IpAddress && c.UnitType == _configuration[GeneralConsts.MeshCommunicationType]);
                var meshNode = commMsg?.Data.Nodes?.Where(n => n.IpAddress == node.IpAddress).FirstOrDefault();

                node.EntityId = configUnit.EntityID;
                node.EntityType = configUnit.EntityType;

                var optimalPath = commMsg?.Data?.Paths?.Where(p => p.NodesList?.ToList().First() == node.Id && p.IsOptimal == true).FirstOrDefault();
                node.OptimalPath = optimalPath?.NodesList.ToList() ?? new List<int>() { node.Id, node.Id };
                node.PathQuality = optimalPath is not null ? optimalPath.PathQuality : 0;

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
                if (propertyValue is not null) teles.Add(new UnitTelemetry() { TelemetryKey = t.Id.ToString(), TelemetryValue = Convert.ToDouble(propertyValue) });
            });
            return teles;
        }
    }
}
