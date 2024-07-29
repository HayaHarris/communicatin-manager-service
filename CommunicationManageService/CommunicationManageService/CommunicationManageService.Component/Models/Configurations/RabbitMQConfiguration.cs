using RabbitMQGateway.Configuration;
using RabbitMQGateway.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Models.Configurations
{
    public class RabbitMQConfiguration : IRabbitMQConfiguration
    {
        public string HostName { get; set; }
        public int Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public RabbitMQComponentsDefinition RabbitMQComponentsDefinition { get; set; }
        public string VirtualHost { get; set; }
        public AdditionalConfiguration AdditionalConfiguration { get; set; }
        string IRabbitMQConfiguration.Port { get; set; }
    }
}
