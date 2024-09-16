using AutoMapper;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Consts;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Enums;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MilpNG.Reports.Net.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers
{
    public class StarliteHandler :  IStarLiteHandler
    {
        private readonly ILogger<StarliteHandler> _logger;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        IConfitourDataUtil _confitourData;

        private IList<NodeInfo> starliteUnits;
        private IList<GDTTelemetry> gdtTelemetries;

        public StarliteHandler(ILogger<StarliteHandler> logger,
            IMapper mapper,
            IConfiguration configuration,
            IConfitourDataUtil confitourData
            )
        {
            _logger = logger;
            _mapper = mapper;
            _confitourData = confitourData;
            _configuration = configuration;

            starliteUnits = new List<NodeInfo>();
            gdtTelemetries = _confitourData.GDTTelemetries.Where(c => c.CommType != "GDT" || c.CommType != "All")?.ToList();
        }
        public IList<NodeInfo> GetUnitsData()
        {
            return starliteUnits;
        }

        public void ReceiveUnitData(IMilpMessage msg)
        {
            starliteUnits = new List<NodeInfo>();
            var commMsg = msg as CommunicationLib.MsgStarLiteCommunication;

            if (commMsg is not null)
            {
                commMsg?.Data.GDTUnits?.ToList().ForEach(unit =>
                {
                    var configUnit = _confitourData.ConfitourUnits.First(c => c.UnitId == unit.PlatformId && c.UnitType == _configuration[GeneralConsts.GDTCommunicationType]);

                    NodeInfo nodeInfo = new NodeInfo();
                    nodeInfo.CommType = CommunicationType.GDT;

                    nodeInfo.IpAddress = unit.IPAddress;
                    nodeInfo.UnitName = unit.Name;
                    nodeInfo.EntityId = configUnit.EntityID;
                    nodeInfo.EntityType = configUnit.EntityType;

                    nodeInfo.Id = unit.PlatformId;
                    nodeInfo.RemotePlatformID = configUnit.RemotePlatformID;
                    nodeInfo.IsValid = unit.TotalPFL != 0;

                    nodeInfo.Telemetries = SetNodeTelemetries(unit);
                    nodeInfo.OptimalPath = new List<int>() { unit.PlatformId, unit.PlatformId };

                    starliteUnits.Add(nodeInfo);

                    SetAdtNodesInfo(unit);

                });
            }
        }

        private void SetAdtNodesInfo(CommunicationDB.GDTPlatformData unit)
        {
            unit.LinkParametersStructure?.ToList().ForEach(adtUnit =>
            {
                var configUnit = _confitourData.ConfitourUnits.First(c => c.UnitId == adtUnit.PlatformId && c.UnitType == _configuration[GeneralConsts.ADTCommunicationType]);

                NodeInfo nodeInfo = new NodeInfo();
                nodeInfo.CommType = CommunicationType.GDT;

                nodeInfo.IpAddress = adtUnit.IPAddress;
                nodeInfo.UnitName = adtUnit.Name;
                nodeInfo.EntityId = configUnit.EntityID;
                nodeInfo.EntityType = configUnit.EntityType;

                nodeInfo.Id = adtUnit.PlatformId;
                nodeInfo.RemotePlatformID = configUnit.RemotePlatformID;
                nodeInfo.IsValid = adtUnit.TotalPFL != 0;

                nodeInfo.Telemetries = SetNodeTelemetries(unit, adtUnit);
                nodeInfo.OptimalPath = new List<int>() { adtUnit.PlatformId, unit.PlatformId };
                nodeInfo.PathQuality = adtUnit.LinkQualityAnt;

                starliteUnits.Add(nodeInfo);
            });
        }

        private List<UnitTelemetry> SetNodeTelemetries(CommunicationDB.GDTPlatformData unit, CommunicationDB.ADTPlatformData adtUnit = null)
        {
            List<UnitTelemetry> teles = new List<UnitTelemetry>();
            gdtTelemetries?.ToList().ForEach(t =>
            {
                if (adtUnit is null)
                {
                    var propertyValue = unit?.GetPropertyByName(t.NodePropertyName);
                    if (propertyValue is not null) teles.Add(new UnitTelemetry() { TelemetryKey = t.Id.ToString(), TelemetryValue = Convert.ToDouble(propertyValue) });
                }
                else
                {
                    var propertyValue = default(object);
                    if (t.NodePropertyName == "UplChannelFrequency")
                    {
                        propertyValue = unit?.GetPropertyByName(t.NodePropertyName);
                    }
                    else
                    {
                        propertyValue = adtUnit?.GetPropertyByName(t.NodePropertyName);
                    }
                    if (propertyValue is not null) teles.Add(new UnitTelemetry() { TelemetryKey = t.Id.ToString(), TelemetryValue = Convert.ToDouble(propertyValue) });
                }
            });
            return teles;
        }

        //private NodeInfo SetNodeBaseData(CommunicationDB.GDTPlatformData unit, CommunicationDB.ADTPlatformData adtUnit)
        //{
        //    var info = null;
        //    NodeInfo nodeInfo = new NodeInfo();
        //    if(unit is null)
        //    {
        //        info = unit;
        //    }
        //    else if(adtUnit is null)
        //    {
        //        info = adtUnit;
        //    }
        //    if(info is not default(object))
        //    {
        //        nodeInfo.CommType = CommunicationType.GDT;

        //        nodeInfo.IpAddress = info.IPAddress;
        //        nodeInfo.UnitName = info.Name;
        //        nodeInfo.EntityId = configUnit.EntityID;
        //        nodeInfo.EntityType = configUnit.EntityType;

        //        nodeInfo.Id = adtUnit.PlatformId;
        //        nodeInfo.RemotePlatformID = configUnit.RemotePlatformID;
        //        nodeInfo.IsValid = adtUnit.TotalPFL != 0;
        //    }
        //}
    }
}
