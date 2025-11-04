using ConfigurationUtil;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Consts;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Utils
{
    public class ConfitourParameters : IConfitourParameters
    {
        private readonly IConfiguration _configuration;

        public ConfitourParameters(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string ConfitourUrl => _configuration[GeneralConsts.CONFITOUR_URL];

        public string ServicePath => _configuration[GeneralConsts.ServicePath];
        public string ConfitourCommunicationPath => ConfitourUrl + _configuration[GeneralConsts.CONFITOUR_COMMUNICATION_PATH];
    }
}
