using MongoDBGateway.Interfaces;
using MongoDBGateway.Models.Datastructures;
using System.Collections.Generic;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Models.Configurations
{
    public class MongoDBConfiguration : IMongoDBConfiguration
    {
        public string MongoDBHostName { get; set; }
        public string MongoDBPort { get; set; }
        public string MongoDBUser { get; set; }
        public string MongoDBPassword { get; set; }
        public List<MongoDatabaseWrapper> Databases { get; set; }
        public AdditionalMongoDBConfiguration AdditionalConfiguration { get; set; }
    }
}