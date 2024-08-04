using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver.Core.Operations;
using RoboticsRabbitMQGateway;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.API.AspControllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommunicationManageServiceController : ControllerBase
    {
        private readonly ICommunicationManager _communicationManager;
        public CommunicationManageServiceController(IMilpMsgPublisher sender , ICommunicationManager communicationManager) {
        _communicationManager = communicationManager;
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

    }
}
