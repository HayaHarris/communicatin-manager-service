using Elta.Software.Rob.Backend.CommunicationManageService.API.Initailizers;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace Elta.Software.Rob.Backend.CommunicationManageService.API.Configuration
{
    public static class ConfigServiceCollectionExtension
    {

        public static IServiceCollection AddConfig(this IServiceCollection services, IConfiguration _config)
        {


            services.AddControllers();
            services.AddHealthChecks();
            services.AddLogging();

            services.AddHttpClient();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "CommunicationService", Version = "v1" });
            });

            services.AddCors(options =>
            {
                options.AddPolicy("ClientPermission", policy =>
                {
                    policy.AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowAnyOrigin();
                });
            });

            DdsInitializer.PreInit(services);
            RabbitMqInitializer.RegisterHandlersAndPublishers(services);
            //TODO: set rabit connection
            services.AddSingleton<MainInitializer, MainInitializer>();
          //  services.AddSingleton<IInitializer, RabbitMqInitializer>();
        //    services.AddSingleton<IInitializer, DdsInitializer>();


            return services;
        }
    }
}
