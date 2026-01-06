using DDS.NetCoreCommGateway;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.DDS.Enums;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.DDS.InternalMsgsData;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.DDS.tmp;
using Microsoft.Extensions.Logging;

namespace Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.DDS.DdsConverters.ReaderWriters
{
    public class InOutDdsMsg_ReaderWriterWrapper : DDSTopicWrapper<InOutDdsTopicClass_>, IDataConverter
    {
        private static readonly string _topicName = DdsTopicsNames.InOutMsgTopic_2.ToString();
        static ILogger<InOutDdsMsg_ReaderWriterWrapper> _logger;
        //private static IncomingMsgManager _incomingMsgManager;

        public InOutDdsMsg_ReaderWriterWrapper(ICommunicator domain, ILogger<InOutDdsMsg_ReaderWriterWrapper> logger)
            : base(_topicName, ReaderHandler, WriterHandler, domain as IDDSBaseDomain, "")
        {
            _logger = logger;
            //_incomingMsgManager = incomingMsgManager;
        }

        private static void ReaderHandler(object arg, InOutDdsTopicClass_ ddsData)
        {
            _logger.LogInformation($"DDS Msg {ddsData.GetType().Name} received for topic {_topicName}");

            var msg = new InternalInOutMsgDdsMsg()
            {
                C = ddsData.C,
                D = ddsData.D
            };

            //_incomingMsgManager.MsgReceived(msg);
        }

        private static InOutDdsTopicClass_ WriterHandler(IData data)
        {
            var appData = data as InternalInOutMsgDdsMsg;

            _logger.LogInformation($"DDS Msg {appData.GetType().Name} sent to AM");

            return new InOutDdsTopicClass_()
            {
                C = appData.C,
                D = appData.D
            };
        }
    }
}
