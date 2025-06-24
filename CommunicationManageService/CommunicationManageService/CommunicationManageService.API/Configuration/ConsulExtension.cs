using Elta.Software.Rob.Backend.CommunicationManageService.Component.Consts;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System;
using Serilog;
using Consul;

namespace Elta.Software.Rob.Backend.CommunicationManageService.API.Configuration
{
    public static class ConsulExtension
    {
        public static void AddConsulMonitor(this WebApplication app, IConfiguration _config, ILogger _logger, string env)
        {
            if (_config.GetValue<bool>(GeneralConsts.IsConsulSupport, false))
            {

                ConsulModel consulModel = _config.GetSection(ConsulConsts.ConsulSection).Get<ConsulModel>();
                if (consulModel is null) return;

                var consulClient = new ConsulClient(config =>
                {
                    config.Address = new System.Uri(consulModel.URL);
                });


                var registration = new AgentServiceRegistration
                {
                    ID = ConsulConsts.ServiceName,//$"{ConsulConsts.ServiceName}-{Guid.NewGuid()}",
                    Name = ConsulConsts.ServiceName,

                    Address = consulModel.Address,
                    Port = consulModel.Port,

                    Tags = consulModel.Tags,
                    Meta = new Dictionary<string, string>{
                    { "Version", consulModel.Version },
                    { "Environment", env }
                 },

                    Check = new AgentServiceCheck
                    {
                        HTTP = $"http://{consulModel.Address}:{consulModel.Port}/health/isAlive",
                        Interval = TimeSpan.FromSeconds(10),
                        Timeout = TimeSpan.FromSeconds(5)
                    }

                };

                consulClient.Agent.ServiceRegister(registration).Wait();

                app.Lifetime.ApplicationStopping.Register(() =>
                {
                    consulClient.Agent.ServiceDeregister(registration.ID).Wait();
                });
            }
        }
    }
}
