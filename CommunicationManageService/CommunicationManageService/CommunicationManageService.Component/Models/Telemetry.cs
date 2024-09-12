using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Models
{
    public class MeshTelemetry
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NodePropertyName { get; set; }
        public string CommType { get; set; }
    }
}
