using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Models
{
    public class BaseTelemetry
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NodePropertyName { get; set; }
        public string CommType { get; set; }
        public bool Visibility { get; set; }
    }
    public class MeshTelemetry: BaseTelemetry
    {
    }

    public class StarliteTelemetry:BaseTelemetry
    {
    }
}
