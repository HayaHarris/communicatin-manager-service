using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace Elta.Software.Rob.Backend.CommunicationManageService.API.Jwt
{
    public static class AuthorizationExtensions
    {
        public static IServiceCollection AddJwtAuth(this IServiceCollection services)
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {

                    RequireExpirationTime = false,
                    RequireSignedTokens = false,
                    RequireAudience = false,
                    SaveSigninToken = false,
                    TryAllIssuerSigningKeys = false,
                    ValidateActor = false,
                    ValidateAudience = false,
                    ValidateIssuer = false,
                    ValidateIssuerSigningKey = false,
                    ValidateLifetime = false,
                    ValidateTokenReplay = false,
                    SignatureValidator = (token, validationParameters) =>
                    {
                        return new JwtSecurityToken(token);
                    }
                };
            });

            services.AddAuthorization();

            return services;
        }
    }
}
