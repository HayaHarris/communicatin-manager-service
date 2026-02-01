using C4iIcd.MsgCategory;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Consts;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models.Configurations;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.RabbitMQ.Handlers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using RabbitMQGateway;
using RabbitMQGateway.Interface;
using RoboticsRabbitMQGateway;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;

namespace Elta.Software.Rob.Backend.CommunicationManageService.API.Initailizers
{
    public class RabbitMqInitializer : IInitializer
    {
        private static string PROCESS_NAME = "CommunicationManageService";
        private static string CONFIGURATION_DIRECTORY = $"Configuration-{PROCESS_NAME}";
        private static string RABBITMQ_CONFIGURATION_PATH = $"{CONFIGURATION_DIRECTORY}{Path.DirectorySeparatorChar}RabbitMQConfiguration.json";

        private IConfiguration _configuration;
        private List<IRabbitMQMessageClient> _rabbitMqMessageClients = new();

        public RabbitMqInitializer(IConfiguration configuration, IEnumerable<IMilpMsgPublisher> msgPublishers, IEnumerable<IRabbitMQMessageHandler> rabbitMqMessageHandlers)
        {
            _configuration = configuration;
            _rabbitMqMessageClients.AddRange(msgPublishers);
            _rabbitMqMessageClients.AddRange(rabbitMqMessageHandlers);
        }

        public void Init()
        {
            var rabbitMqConfiguration = GetRabbitMQConfiguration();

            var rabbitMqGatewayDefaultInitializer =
                new RabbitMQGatewayDefaultInitializer(rabbitMqConfiguration, _rabbitMqMessageClients.ToList(), PROCESS_NAME);

            rabbitMqGatewayDefaultInitializer.Init();
            rabbitMqGatewayDefaultInitializer.StartListening();
        }

        private RabbitMQConfiguration GetRabbitMQConfiguration()
        {
            var rabbitMqConfigurationContent = File.ReadAllText(RABBITMQ_CONFIGURATION_PATH);
            var jsonObj = JsonConvert.DeserializeObject<RabbitMQConfiguration>(rabbitMqConfigurationContent);

            jsonObj.HostName = _configuration[GeneralConsts.RABBIT_HOST];
            jsonObj.Port = _configuration[GeneralConsts.RABBIT_PORT];
            jsonObj.Username = _configuration[GeneralConsts.RABBIT_USER];
            jsonObj.Password = _configuration[GeneralConsts.RABBIT_PASS];

            return jsonObj;
        }

        public static void RegisterHandlersAndPublishers(IServiceCollection services)
        {
            var milpMsgPublisher = new MilpMsgPublisher(MsgCategoryMap.MsgToCategoryDic);

            services.AddSingleton<IMilpMsgPublisher>(milpMsgPublisher);

            services.AddSingleton<IRabbitMQMessageHandler, GeneralMsgHandler>();
            services.AddSingleton<IRabbitMQMessageHandler, MeshCommunicationMsgHandler>();
            services.AddSingleton<IRabbitMQMessageHandler, StarliteCommunicationMsgHandler>();
        }
    }
}
