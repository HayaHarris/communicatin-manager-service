using MilpNG.Reports.Net.Utils;
using RabbitMQGateway.EventArguments;
using RabbitMQGateway.Interface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.RabbitMQ.Handlers
{
    public abstract class BaseRabbitMqMessageHandler : IRabbitMQMessageHandler
    {
        public IRabbitMQController RabbitMQController { get; set; }

        public abstract void HandleMessage(MessageReceivedEventArgs messageReceivedEventArgs,
            Func<MessageReceivedEventArgs, bool, bool> ackMessageFunc = null);
    }

    public static class IMILPNGMarshaledEx
    {
        public static void ToDeMarshal(this IMILPNGMarshaled msg, byte[] msgBody)
        {
            using (var stream = new MemoryStream(msgBody))
            {
                using (var reader = new BinaryReader(stream))
                {
                    //var bbb = reader.ReadBytes(48); //.ReadBytes(messageReceivedEventArgs.MessageBody);
                    var aa = reader.BaseStream.Length;
                    msg.DeMarshal(reader, false);
                }
            }
        }
    }
}
