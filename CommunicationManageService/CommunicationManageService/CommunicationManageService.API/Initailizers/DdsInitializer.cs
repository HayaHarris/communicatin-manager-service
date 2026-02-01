using DDS.NetCoreCommGateway;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.DDS.DdsConverters.Readers;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.DDS.DdsConverters.ReaderWriters;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.DDS.DdsConverters.Writers;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;

namespace Elta.Software.Rob.Backend.CommunicationManageService.API.Initailizers
{
    public class DdsInitializer : IInitializer
    {
        private static List<IDataConverter> _converters = new();
        private static ICommunicator _communicator;

        public DdsInitializer(IEnumerable<IDataConverter> converters)
        {
            _converters.AddRange(converters);
        }

        public void Init()
        {
            Start();
        }

        public static void PreInit(IServiceCollection services)
        {
            InitDdsCommunicator(services);
            RegisterConverters(services);
        }

        public static void InitDdsCommunicator(IServiceCollection services)
        {
            var dds_params = GetDdsConfig();

            ICommunicator communicator = new DDSBaseDomain();
            var res = communicator.Init(dds_params);

            _communicator = communicator;

            services.AddSingleton(communicator);
        }

        public static void RegisterConverters(IServiceCollection services)
        {
            services.AddSingleton<IDataConverter, IncomingDdsMsg_ReaderWappe>();

            services.AddSingleton<IDataConverter, InOutDdsMsg_ReaderWriterWrapper>();

            services.AddSingleton<IDataConverter, OutDdsMsg_ReaderWriterWrapper>();
        }

        public static void Start()
        {
            if (_communicator == null) { return; }

            foreach (var converter in _converters)
            {
                _communicator.RegisterConverter(converter);
            }

            _communicator.Start();
        }

        private static IDataCommInitParams GetDdsConfig()
        {
            var serializer = new XmlSerializer(typeof(DDSDataInitParams));

            using var stream = new FileStream("Configuration-CommunicationManageService/DdsConfig.xml", FileMode.Open, FileAccess.Read);

            var ddsParams = (IDataCommInitParams)serializer.Deserialize(stream);

            return ddsParams;
        }
    }
}
