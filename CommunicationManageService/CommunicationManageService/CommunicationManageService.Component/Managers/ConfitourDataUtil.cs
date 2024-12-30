using AutoMapper;
using DnsClient.Internal;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Consts;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers
{
    public class ConfitourDataUtil:IConfitourDataUtil
    {
        private IConfiguration _configuration;
        private ILogger<ConfitourDataUtil> _logger;
        private IMapper _mapper;

        public IList<CommunicationUnits> ConfitourUnits { get; private set; }

        public IList<MeshTelemetry> MeshTelemetries { get; private set; }

        public IList<StarliteTelemetry> GDTTelemetries { get; private set; }

        public ConfitourDataUtil
            (
            IConfiguration configuration,
            ILogger<ConfitourDataUtil> logger,
            IMapper mapper
            )
        {
            _configuration = configuration;
            _logger = logger;
            _mapper = mapper;

            LoadConfigFromConfitour();
        }

        

        #region Private Methods

        private void LoadConfigFromConfitour()
        {
            var communicationNodesUrl = $"{_configuration[GeneralConsts.CONFITOUR_URL]}{_configuration[GeneralConsts.CONFITOUR_COMMUNICATION_PATH]}";

            try
            {
                using (var wc = new WebClient())
                {
                    var json = wc.DownloadString(communicationNodesUrl);
                    var jTokenJson = JToken.Parse(json)["data"];
                    ConfitourData data = jTokenJson.ToObject<ConfitourData>();

                    List<CommunicationUnits> nodes = _mapper.Map<List<CommunicationUnits>>(data.parameters.CommunicationUnits.parameter.value);

                    ConfitourUnits = nodes;
                   
                    List<MeshTelemetry> telemetrys = _mapper.Map<List<MeshTelemetry>>(data.Mesh.parameters.Telemetries.parameter.value);

                    MeshTelemetries = telemetrys;

                    List<StarliteTelemetry> GDTTelemetrys = _mapper.Map<List<StarliteTelemetry>>(data.Starlite.parameters.Telemetries.parameter.value);

                    GDTTelemetries = GDTTelemetrys;

                }

            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to get data from confitour : " + ex.Message);
            }
        }

        #endregion

    }
}
