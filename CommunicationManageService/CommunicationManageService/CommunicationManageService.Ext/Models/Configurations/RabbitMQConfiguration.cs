using System;
using System.Collections.Generic;
using System.Text;
using RabbitMQGateway.Configuration;
using RabbitMQGateway.Interface;

namespace Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.Models.Configurations
{
    public class RabbitMQConfiguration : IRabbitMQConfiguration
    {
        public string HostName { get; set; }
        public string Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public RabbitMQComponentsDefinition RabbitMQComponentsDefinition { get; set; }
        public string VirtualHost { get; set; }
        public AdditionalConfiguration AdditionalConfiguration { get; set; }
    }
}
