using Elta.Software.Rob.Backend.CommunicationManageService.Component.Enums;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Models
{
    public class ExecuteScriptRequest
    {
        public int VehicleId { get; set; }
        public string VehicleType { get; set; }
        public CommunicationType CommunicationType { get; set; }
    }
}
