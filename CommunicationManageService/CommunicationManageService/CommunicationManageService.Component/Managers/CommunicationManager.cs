using AutoMapper;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Consts;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RoboticsRabbitMQGateway;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers
{
    public class CommunicationManager : ICommunicationManager
    {
        private static IMilpMsgPublisher _rmqSender;

        private ILogger<CommunicationManager> _logger;
        private IConfiguration _configuration;
        IEnumerable<ICommunicationHandler> _commHandlers;
        IMeshHandler _meshHandler;
        private IMapper _mapper;
        private IConfitourDataUtil _ConfitourData;

        private Timer nodes_timer;
        private uint _NodesIntervalMs { get; }


        public CommunicationManager(IMilpMsgPublisher rmqSender,
            ILogger<CommunicationManager> logger,
            IConfiguration config,
            IEnumerable<ICommunicationHandler> commHandlers,
            IMeshHandler meshHandler,
            IMapper mapper,
            IConfitourDataUtil ConfitourData
            )
        {
            _rmqSender = rmqSender;
            _logger = logger;
            _configuration = config;
            _commHandlers = commHandlers;
            _meshHandler = meshHandler;
            _mapper = mapper;
            _ConfitourData = ConfitourData;

            _NodesIntervalMs = uint.Parse(config.GetValue<string>(GeneralConsts.ProviderQueryIntervalMs, "2000"));
            nodes_timer = new Timer { Interval = _NodesIntervalMs, AutoReset = true };
            nodes_timer.Elapsed += NodesTimerOnElapsed;

            StartNodeInfoAsync();
        }

        public IList<NodeInfo> GetAllCommunicationUnits()
        {
            //List<NodeInfo> units=new List<NodeInfo>();
            //foreach (var communication in _commHandlers)
            //{
            //    var a = communication.GetUnitsData();
            //    units.AddRange(a);
            //}

            //return units;
            var a = _meshHandler.GetUnitsData();
            return a;

        }

        private Task StartNodeInfoAsync()
        {
            return Task.Run(() =>
            {
                nodes_timer.Start();
            });
        }

        private async void NodesTimerOnElapsed(object sender, ElapsedEventArgs elapsedEventArgs)
        {
            await Task.Run(() =>
            {
                IList<NodeInfo> nodes = GetAllCommunicationUnits();
                if (nodes.Count > 0)
                {
                    var msg = new CommunicationLib.MsgCommunicationNodes();
                    //TODO: SRC & DES
                    msg.Header = new CommonDB.Header() { Des = { ID = 111 }, Src = { ID = 111 } };
                    CommunicationDB.CommunicationInfo data = new CommunicationDB.CommunicationInfo();
                    data.LenNodes = nodes.Count;
                    data.Nodes = _mapper.Map<CommunicationDB.NodeInfo[]>(nodes);
                    msg.Data = data;

                    _rmqSender.DistributeMessage(msg, CommonDB.MsgCategory.communication.ToString());
                }

            });
        }
    }
}
