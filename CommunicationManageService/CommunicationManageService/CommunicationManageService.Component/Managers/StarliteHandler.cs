using AutoMapper;
using Elasticsearch.Net;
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
        IServiceConfitourDataUtil _confitourData;

        private IList<NodeInfo> starliteUnits;

        public StarliteHandler(ILogger<StarliteHandler> logger,
            IMapper mapper,
            IConfiguration configuration,
            IServiceConfitourDataUtil confitourData
            )
        {
            _logger = logger;
            _mapper = mapper;
            _confitourData = confitourData;
            _configuration = configuration;

            starliteUnits = new List<NodeInfo>();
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
                    var configUnit = _confitourData.ConfitourUnits.First(c => c.UnitId == unit.Base.PlatformID && c.UnitType.ToString() == _configuration[GeneralConsts.GDTCommunicationType]);

                    NodeInfo nodeInfo = SetPlatformBaseProperties(unit.Base, configUnit);
                    nodeInfo.CommType = CommunicationType.Starlite_GDT;
                    nodeInfo.OptimalPath = new List<int>() { unit.Base.PlatformID, unit.Base.PlatformID };

                    nodeInfo.SignalData = new List<Signal>();

                    

                    var gdtSignals=SetAdtNodesInfo(unit);
                    nodeInfo.SignalData = gdtSignals;

                    starliteUnits.Add(nodeInfo);

                });
            }
        }

        private List<Signal> SetAdtNodesInfo(CommunicationDB.GDTPlatformData unit)
        {
            List<Signal> gdtSignals = new();

            var SNR1 = new Signal() { TypeName = GeneralConsts.SNR1,Signals=new() };
            var SNR2 = new Signal() { TypeName = GeneralConsts.SNR2, Signals = new() };
            var RSSI1 = new Signal() { TypeName = GeneralConsts.RSSI1, Signals = new() };
            var RSSI2 = new Signal() { TypeName = GeneralConsts.RSSI2, Signals = new() };

            string namesByOrder = "";

            unit.LinkParametersStructure?.ToList().ForEach(adtUnit =>
            {
                var configUnit = _confitourData.ConfitourUnits.First(c => c.UnitId == adtUnit.Base.PlatformID && c.UnitType.ToString() == _configuration[GeneralConsts.ADTCommunicationType]);

                NodeInfo nodeInfo = SetPlatformBaseProperties(adtUnit.Base, configUnit);
                nodeInfo.CommType = CommunicationType.Starlite_ADT;
                nodeInfo.OptimalPath = new List<int>() { adtUnit.Base.PlatformID, unit.Base.PlatformID };
                nodeInfo.PathQuality = adtUnit.LinkQualityAnt;

                var adtSignals = SetSignalsData(adtUnit);
                namesByOrder = $"{namesByOrder};{nodeInfo.UnitName}";
                nodeInfo.SignalData = adtSignals;


                starliteUnits.Add(nodeInfo);

                var _snr1 = adtSignals.Find(s => s.TypeName == GeneralConsts.SNR1).Signals;
                var _snr2 = adtSignals.Find(s => s.TypeName == GeneralConsts.SNR2).Signals;
                var _RSSI1 = adtSignals.Find(s => s.TypeName == GeneralConsts.RSSI1).Signals;
                var _RSSI2 = adtSignals.Find(s => s.TypeName == GeneralConsts.RSSI2).Signals;

                SNR1.Signals.AddRange(_snr1);
                SNR2.Signals.AddRange(_snr2);
                RSSI1.Signals.AddRange(_RSSI1);
                RSSI2.Signals.AddRange(_RSSI2);
            });

            gdtSignals.Add(SNR1);
            gdtSignals.Add(SNR2);
            gdtSignals.Add(RSSI1);
            gdtSignals.Add(RSSI2);

            gdtSignals.Add(new Signal() { TypeName = namesByOrder, Signals = new List<UpperLower>() });

            return gdtSignals;
        }

        private NodeInfo SetPlatformBaseProperties(CommunicationDB.BasePlatformData baseProp,CommunicationUnit configUnit)
        {

            NodeInfo nodeInfo = new NodeInfo();
            nodeInfo.IpAddress = baseProp.IPAddress;
            nodeInfo.UnitName = baseProp.Name;
           
            nodeInfo.Id = baseProp.PlatformID;
            nodeInfo.IsValid = baseProp.TotalPFL != 0;

            nodeInfo.EntityId = configUnit.EntityID;
            nodeInfo.EntityType = configUnit.EntityType;

            nodeInfo.RemotePlatformID = configUnit.RemotePlatformID;
            nodeInfo.Telemetries = _mapper.Map<List<UnitTelemetry>>(baseProp.Telemetries);
            

            return nodeInfo;
        }
        private List<Signal> SetSignalsData(CommunicationDB.ADTPlatformData adtUnit)
        {
            List<Signal> signals= new List<Signal>();

            UpperLower upperLower = new UpperLower();
            upperLower.Upper = Convert.ToDouble(adtUnit.ANT1?.TerminalSNR);
            upperLower.Lower = Convert.ToDouble(adtUnit.RemoteANT1?.TerminalSNR);
            signals.Add(new Signal() { TypeName = GeneralConsts.SNR1, Signals = new List<UpperLower> { new UpperLower() {Lower= upperLower.Lower,Upper=upperLower.Upper } } });

            upperLower.Upper = Convert.ToDouble(adtUnit.ANT2?.TerminalSNR);
            upperLower.Lower = Convert.ToDouble(adtUnit.RemoteANT2?.TerminalSNR);
            signals.Add(new Signal() { TypeName = GeneralConsts.SNR2, Signals = new List<UpperLower> { new UpperLower() { Lower = upperLower.Lower, Upper = upperLower.Upper } } });

            upperLower.Upper = Convert.ToDouble(adtUnit.ANT1?.TerminalRSSI);
            upperLower.Lower = Convert.ToDouble(adtUnit.RemoteANT1?.TerminalRSSI);
            signals.Add(new Signal() { TypeName = GeneralConsts.RSSI1, Signals = new List<UpperLower> { new UpperLower() { Lower = upperLower.Lower, Upper = upperLower.Upper } } });

            upperLower.Upper = Convert.ToDouble(adtUnit.ANT2?.TerminalRSSI);
            upperLower.Lower = Convert.ToDouble(adtUnit.RemoteANT2?.TerminalRSSI);
            signals.Add(new Signal() { TypeName = GeneralConsts.RSSI2, Signals = new List<UpperLower> { new UpperLower() { Lower = upperLower.Lower, Upper = upperLower.Upper } } });

            return signals;
        }

    }
}
