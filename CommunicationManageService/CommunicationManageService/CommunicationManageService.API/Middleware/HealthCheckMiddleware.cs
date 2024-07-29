using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.API.Middleware
{
    public class HealthCheckMiddleware
    {
        private readonly ILogger<HealthCheckMiddleware> _logger;
        private readonly RequestDelegate _next;

        public HealthCheckMiddleware(ILogger<HealthCheckMiddleware> logger, RequestDelegate next)
        {
            _logger = logger;
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (false)
            {
                var errorMsg = "Failed to connect db";
                //var result = new ResponseResult
                //{
                //    Code = ResultCode.Failed,
                //    Message = errorMsg,
                //};

                //var response = new OkObjectResult(result);
                //await response.ExecuteResultAsync(new ActionContext { HttpContext = context });

                _logger.LogError(errorMsg);

                return;
            }

            await _next.Invoke(context);
        }
    }
}
