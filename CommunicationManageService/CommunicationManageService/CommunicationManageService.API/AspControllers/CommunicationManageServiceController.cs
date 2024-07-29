using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
        public CommunicationManageServiceController(IMilpMsgPublisher sender) { }

        [HttpPost]
        [Route("ARequest")]
        public ActionResult ARequest(int num)
        {
            try
            {


                return Ok();
            }
            catch (Exception e)
            {
                var message = $"Failed to process 'ARequest'. Details: {e}";
                Console.WriteLine(message);
                return BadRequest(message);
            }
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
