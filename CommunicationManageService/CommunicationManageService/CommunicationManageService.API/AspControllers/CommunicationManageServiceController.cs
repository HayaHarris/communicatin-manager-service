using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver.Core.Operations;
using RoboticsRabbitMQGateway;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Enums;
using Elta.Software.Rob.Backend.CommunationManageService.Component.Managers.ScriptExecution;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;

namespace Elta.Software.Rob.Backend.CommunicationManageService.API.AspControllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommunicationManageServiceController : ControllerBase
    {
        private readonly ICommunicationManager _communicationManager;
        private readonly IExecutionService _executionService;
        public CommunicationManageServiceController(IMilpMsgPublisher sender , ICommunicationManager communicationManager, IExecutionService executionService) {
        _communicationManager = communicationManager;
            _executionService = executionService;
        }

        [HttpPost]
        [Route("ARequest")]
        public ActionResult ARequest(int num)
        {
            return Ok(_communicationManager.GetAllCommunicationUnits());
        }

        [HttpPost]
        [Route("BRequest")]
        public ActionResult BRequest(int num)
        {
            try
            {


                return Ok();
            }
            catch (Exception e)
            {
                var message = $"Failed to process 'BRequest'. Details: {e}";
                Console.WriteLine(message);
                return BadRequest(message);
            }
        }

        [HttpPost]
        [Route("ExecuteScript")]
        public async Task<IActionResult> ExecuteScript([FromBody] ExecuteScriptRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request cannot be null");
            }

            if (request.VehicleId <= 0 || string.IsNullOrWhiteSpace(request.VehicleType))
            {
                return BadRequest("Invalid vehicleId or vehicleType");
            }

            var commType = request.CommunicationType;

            var result = await _executionService.ExecuteScriptAsync(request.VehicleId, request.VehicleType, commType);

            if (result == null)
                return BadRequest("Execution failed");

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

    }
}
