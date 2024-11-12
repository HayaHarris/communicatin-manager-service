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
using System.Reflection.Emit;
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

                node.SignalData = SetNodeSignalData(meshNode, commMsg?.Data.Nodes?.ToList());
                List<UnitTelemetry> tele = SetNodeTelemetries(meshNode);
                node.Telemetries = tele;

            });
        }

        private List<Signal> SetNodeSignalData(CommunicationDB.MeshNodeInfo meshNodeInfo, List<CommunicationDB.MeshNodeInfo> allNodes)
        {
            List<Signal> signals = new List<Signal>();

            List<UpperLower> srnList = new List<UpperLower>();
            List<UpperLower> rssiAList = new List<UpperLower>();
            List<UpperLower> rssiBList = new List<UpperLower>();
            string namesByOrder = "";

            allNodes.FindAll(n => n.Id != meshNodeInfo.Id).OrderBy(n => n.Id).ToList().ForEach(node =>
            {
                double lower = node.Snr[meshNodeInfo.Id];
                double upper = meshNodeInfo.Snr[node.Id];
                srnList.Add(new UpperLower() { Lower = lower, Upper = upper });

                lower = node.Rssia[meshNodeInfo.Id];
                upper = meshNodeInfo.Rssia[node.Id];
                rssiAList.Add(new UpperLower() { Lower = lower, Upper = upper });

                lower = node.Rssib[meshNodeInfo.Id];
                upper = meshNodeInfo.Rssib[node.Id];
                rssiBList.Add(new UpperLower() { Lower = lower, Upper = upper });

                namesByOrder = $"{namesByOrder};{node.UnitName}";
            });

            signals.Add(new Signal() { TypeName = GeneralConsts.SNR1, Signals = srnList });
            signals.Add(new Signal() { TypeName = GeneralConsts.RSSI1, Signals = rssiAList });
            signals.Add(new Signal() { TypeName = GeneralConsts.RSSI2, Signals = rssiBList });
            signals.Add(new Signal() { TypeName = namesByOrder, Signals = new List<UpperLower>() });

            return signals;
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
