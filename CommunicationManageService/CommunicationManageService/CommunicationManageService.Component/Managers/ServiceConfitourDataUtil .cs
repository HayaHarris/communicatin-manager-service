using AutoMapper;
using ConfigurationUtil;
using DDS.NetCoreCommGateway;
using DnsClient.Internal;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Consts;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Utils;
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
    public class ServiceConfitourDataUtil : ConfitourDataUtil,IServiceConfitourDataUtil
    {
        private IConfiguration _configuration;
        private ILogger<ServiceConfitourDataUtil> _logger;
        private IMapper _mapper;

        private ConfitourParameters _resorcesConfitourParameters;
        private WebClient _webClient;

        public IList<CommunicationUnits> ConfitourUnits { get; private set; }
        private Rootobject _configData { get; set; }

        public ServiceConfitourDataUtil
            (
            IConfitourParameters confitourParameters,
            IConfiguration configuration,
            ILogger<ServiceConfitourDataUtil> logger,
            IMapper mapper
            ) : base(logger, confitourParameters)
        {
            _configuration = configuration;
            _logger = logger;
            _mapper = mapper;

            LoadConfigFromConfitour();
        }

        protected override void InitAdditionalConfigData(WebClient wc)
        {
            _resorcesConfitourParameters = (ConfitourParameters)_confitourParameters;
            _webClient = wc;

            _configData = ReadDataFromConfitour<Rootobject>(_webClient, _resorcesConfitourParameters.ConfitourCommunicationPath);

        }

        #region Private Methods

        private void LoadConfigFromConfitour()
        {
            List<CommunicationUnits> nodes = _mapper.Map<List<CommunicationUnits>>(_configData.CommunicationUnits);

            ConfitourUnits = nodes;
        }

        #endregion

    }
}
