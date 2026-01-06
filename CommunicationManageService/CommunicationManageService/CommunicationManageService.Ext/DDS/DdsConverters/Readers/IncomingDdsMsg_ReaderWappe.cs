using DDS.NetCoreCommGateway;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.DDS.Enums;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.DDS.InternalMsgsData;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.DDS.tmp;
using Microsoft.Extensions.Logging;

namespace Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.DDS.DdsConverters.Readers
{
    public class IncomingDdsMsg_ReaderWappe : DDSTopicWrapper<IncomingDdsMsgTopicClass_>, IDataConverter
    {
        private static readonly string _topicName = DdsTopicsNames.InMsgTopic_1.ToString();

        static ILogger<IncomingDdsMsg_ReaderWappe> _logger;
        //private static IncomingMsgManager _incomingMsgManager;

        public IncomingDdsMsg_ReaderWappe(ICommunicator domain, ILogger<IncomingDdsMsg_ReaderWappe> logger)
            : base(_topicName, ReaderHandler, null, domain as IDDSBaseDomain, "")
        {
            _logger = logger;
            //_incomingMsgManager = incomingMsgManager;
        }

        private static void ReaderHandler(object arg, IncomingDdsMsgTopicClass_ ddsData)
        {
            _logger.LogTrace($"DDS Msg {ddsData.GetType().Name} from type {ddsData.A} received");

            var msg = new InternalInMsgDdsMsg()
            {
                A = ddsData.A,
                B = ddsData.B,
            };

            //***** Handle internal msg *****
            //_incomingMsgManager.MsgReceived(msg);
        }
    }
}
