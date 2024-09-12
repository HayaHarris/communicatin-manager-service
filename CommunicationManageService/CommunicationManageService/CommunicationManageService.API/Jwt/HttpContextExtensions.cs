using CommonDB;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Elta.Software.Rob.Backend.CommunicationManageService.API.Jwt
{
    public static class HttpContextExtensions
    {
        //public static ServiceIdentifier GetUserId(this HttpContext context)
        //{
        //    var currentUser = context.User.Identity as ClaimsIdentity;

        //    var userName = currentUser.FindFirst("preferred_username").Value;
        //    var sessionId = currentUser.FindFirst("sid").Value;

        //    ServiceIdentifier sericeId = new()
        //    {
        //        SessionId = sessionId,
        //        Name = userName,
        //    };

        //    return sericeId;
        //}
    }
}
