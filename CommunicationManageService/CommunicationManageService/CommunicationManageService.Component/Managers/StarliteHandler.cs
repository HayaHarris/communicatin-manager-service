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
        private IList<StarliteTelemetry> gdtTelemetries;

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
                    var configUnit = _confitourData.ConfitourUnits.First(c => c.UnitId == unit.Base.PlatformID && c.UnitType == _configuration[GeneralConsts.GDTCommunicationType]);

                    NodeInfo nodeInfo = SetPlatfomBaseProperties(unit.Base, configUnit);
                    nodeInfo.CommType = CommunicationType.Starlite_GDT;

                    nodeInfo.Telemetries = SetNodeTelemetries(unit);
                    nodeInfo.OptimalPath = new List<int>() { unit.Base.PlatformID, unit.Base.PlatformID };

                    nodeInfo.SignalData = new List<Signal>();

                    starliteUnits.Add(nodeInfo);

                    SetAdtNodesInfo(unit);

                });
            }
        }

        private void SetAdtNodesInfo(CommunicationDB.GDTPlatformData unit)
        {
            unit.LinkParametersStructure?.ToList().ForEach(adtUnit =>
            {
                var configUnit = _confitourData.ConfitourUnits.First(c => c.UnitId == adtUnit.Base.PlatformID && c.UnitType == _configuration[GeneralConsts.ADTCommunicationType]);

                NodeInfo nodeInfo = SetPlatfomBaseProperties(adtUnit.Base, configUnit);
                nodeInfo.CommType = CommunicationType.Starlite_ADT;

                nodeInfo.Telemetries = SetNodeTelemetries(unit, adtUnit);
                nodeInfo.OptimalPath = new List<int>() { adtUnit.Base.PlatformID, unit.Base.PlatformID };
                nodeInfo.PathQuality = adtUnit.LinkQualityAnt;

                nodeInfo.SignalData = SetSignalsData(adtUnit);

                starliteUnits.Add(nodeInfo);
            });
        }

        private NodeInfo SetPlatfomBaseProperties(CommunicationDB.BasePlatformData baseProp,CommunicationUnits configUnit)
        {

            NodeInfo nodeInfo = new NodeInfo();
            nodeInfo.IpAddress = baseProp.IPAddress;
            nodeInfo.UnitName = baseProp.Name;
           
            nodeInfo.Id = baseProp.PlatformID;
            nodeInfo.IsValid = baseProp.TotalPFL != 0;

            nodeInfo.EntityId = configUnit.EntityID;
            nodeInfo.EntityType = configUnit.EntityType;

            nodeInfo.RemotePlatformID = configUnit.RemotePlatformID;

            return nodeInfo;
        }
        private List<Signal> SetSignalsData(CommunicationDB.ADTPlatformData adtUnit)
        {
            List<Signal> signals= new List<Signal>();

            UpperLower upperLower = new UpperLower();
            upperLower.Upper = Convert.ToDouble(adtUnit.ANT1?.TerminalSNR);
            upperLower.Lower = Convert.ToDouble(adtUnit.RemoteANT1?.TerminalSNR);
            signals.Add(new Signal() { TypeName = GeneralConsts.SNR1, Signals = new List<UpperLower> { upperLower } });

            upperLower.Upper = Convert.ToDouble(adtUnit.ANT2?.TerminalSNR);
            upperLower.Lower = Convert.ToDouble(adtUnit.RemoteANT2?.TerminalSNR);
            signals.Add(new Signal() { TypeName = GeneralConsts.SNR2, Signals = new List<UpperLower> { upperLower } });

            upperLower.Upper = Convert.ToDouble(adtUnit.ANT1?.TerminalRSSI);
            upperLower.Lower = Convert.ToDouble(adtUnit.RemoteANT1?.TerminalRSSI);
            signals.Add(new Signal() { TypeName = GeneralConsts.RSSI1, Signals = new List<UpperLower> { upperLower } });

            upperLower.Upper = Convert.ToDouble(adtUnit.ANT2?.TerminalRSSI);
            upperLower.Lower = Convert.ToDouble(adtUnit.RemoteANT2?.TerminalRSSI);
            signals.Add(new Signal() { TypeName = GeneralConsts.RSSI2, Signals = new List<UpperLower> { upperLower } });

            return signals;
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
                    if (t.NodePropertyName == GeneralConsts.GDTFrequency)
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

    }
}
