using DDS.NetCoreCommGateway;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.DDS.Enums;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.DDS.InternalMsgsData;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.DDS.tmp;
using Microsoft.Extensions.Logging;

namespace Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.DDS.DdsConverters.Writers
{
    public class OutDdsMsg_ReaderWriterWrapper : DDSTopicWrapper<OutDdsTopicClass_>, IDataConverter
    {
        private static readonly string _topicName = DdsTopicsNames.OutMsgTopic_3.ToString();
        static ILogger<OutDdsMsg_ReaderWriterWrapper> _logger;

        public OutDdsMsg_ReaderWriterWrapper(ICommunicator domain, ILogger<OutDdsMsg_ReaderWriterWrapper> logger)
            : base(_topicName, null, WriterHandler, domain as IDDSBaseDomain, "") { _logger = logger; }

        private static OutDdsTopicClass_ WriterHandler(IData data)
        {
            var appData = data as InternalOutMsgDdsMsg;

            if (appData == null) return null;

            return new OutDdsTopicClass_()
            {
                E = appData.E,
                F = appData.F
            };

        }
    }
}
