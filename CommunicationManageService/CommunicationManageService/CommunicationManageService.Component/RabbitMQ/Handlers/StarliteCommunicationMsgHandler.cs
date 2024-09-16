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
    public class StarliteCommunicationMsgHandler : BaseRabbitMqMessageHandler
    {
        private ILogger<StarliteCommunicationMsgHandler> _logger;
        private IStarLiteHandler _starliteHandler;
        public StarliteCommunicationMsgHandler(ILogger<StarliteCommunicationMsgHandler> logger, IStarLiteHandler starliteHandler)
        {
            _logger = logger;
            _starliteHandler= starliteHandler;
        }
        public override void HandleMessage(MessageReceivedEventArgs messageReceivedEventArgs, Func<MessageReceivedEventArgs, bool, bool> ackMessageFunc = null)
        {
            var msg = new MsgStarLiteCommunication();
            msg.ToDeMarshal(messageReceivedEventArgs.MessageBody);
            _starliteHandler.ReceiveUnitData(msg);
            //  _logger.LogInformation($"Message {msg.GetType().Name} received.");
            // EventsManager.InvokeCommunicationStatusMsgReceived(this, new MilpMsgEventArgs(msg));
        }
    }
}
