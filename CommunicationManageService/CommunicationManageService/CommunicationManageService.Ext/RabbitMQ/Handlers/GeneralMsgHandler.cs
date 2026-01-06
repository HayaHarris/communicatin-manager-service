using System;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.ICD;
using Microsoft.Extensions.Logging;
using RabbitMQGateway.EventArguments;
using RabbitMQGateway.Interface;
using RoboticsRabbitMQGateway;

namespace Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.RabbitMQ.Handlers
{
    public class GeneralMsgHandler : IRabbitMQMessageHandler
    {
        public IRabbitMQController RabbitMQController { get; set; }
        private readonly ILogger<GeneralMsgHandler> _logger;
        private IMilpMsgPublisher _msgPublisher;

        public GeneralMsgHandler(IMilpMsgPublisher msgPublisher)
        {
            _msgPublisher = msgPublisher;
        }

        public void HandleMessage(MessageReceivedEventArgs messageReceivedEventArgs, Func<MessageReceivedEventArgs, bool, bool> ackMessageFunc = null)
        {
            ackMessageFunc?.Invoke(messageReceivedEventArgs, false);

            try
            {
                var receivedMessage = new Message1();
                receivedMessage.FromByteArray(messageReceivedEventArgs.MessageBody, 0, false);
                Console.WriteLine($"Message {receivedMessage.GetType().Name} received.");

                //**Handel Msg**

                var msgToSend = new Message1();
                var msgBody = msgToSend.ToByteArray(false);

                _msgPublisher.DistributeMessage(msgToSend, "MsgCategory");
            }
            catch (Exception ex)
            {
                var resMsg = $"Error while handling message in {GetType().FullName} handler. Details:\n {ex}";
                _logger.LogError($"{resMsg}\n");
                Console.WriteLine($"{resMsg}\n");
            }


        }

    }
}
