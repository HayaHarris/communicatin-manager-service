using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Models
{
    public class ConsulModel
    {
        public string URL { get; set; }
        public int Port { get; set; }
        public string Address { get; set; }
        public string[] Tags { get; set; }
        public string Version { get; set; }
    }
}
