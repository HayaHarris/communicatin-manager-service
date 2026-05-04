using System.Threading.Tasks;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Enums;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces
{
    public interface IExecutionService
    {
        Task<ScriptExecutionResult> ExecuteScriptAsync(int vehicleId, string vehicleType, CommunicationType communicationType);
    }
}
