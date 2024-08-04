using CommunicationLib;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;
using Microsoft.Extensions.Logging;
using RabbitMQGateway.EventArguments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.RabbitMQ.Handlers
{
    public class MeshCommunicationMsgHandler: BaseRabbitMqMessageHandler
    {
        private ILogger<MeshCommunicationMsgHandler> _logger;
        private IMeshHandler _MeshHandler;
        public MeshCommunicationMsgHandler(ILogger<MeshCommunicationMsgHandler> logger, IMeshHandler MeshHandler)
        {
            _logger = logger;
            _MeshHandler = MeshHandler;
        }
        public override void HandleMessage(MessageReceivedEventArgs messageReceivedEventArgs, Func<MessageReceivedEventArgs, bool, bool> ackMessageFunc = null)
        {
            var msg = new MsgMeshCommunication();
            msg.ToDeMarshal(messageReceivedEventArgs.MessageBody);
            _MeshHandler.ReceiveUnitData(msg);
            //  _logger.LogInformation($"Message {msg.GetType().Name} received.");
            // EventsManager.InvokeCommunicationStatusMsgReceived(this, new MilpMsgEventArgs(msg));
        }
    }
}
