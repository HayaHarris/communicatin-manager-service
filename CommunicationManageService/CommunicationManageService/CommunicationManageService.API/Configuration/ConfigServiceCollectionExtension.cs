using ConfigurationUtil;
using Elta.Software.Rob.Backend.CommunicationManageService.API.Initailizers;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Consts;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Utils;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.ScriptExecution;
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
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "CommunicationManagerService", Version = "v1" });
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

            //DdsInitializer.PreInit(services);


            var isRabbitSupport = _config.GetValue<bool>(GeneralConsts.IsRabbitSupport, true);
            RabbitMqInitializer.RegisterHandlersAndPublishers(services);
            services.AddSingleton<MainInitializer, MainInitializer>();

            if (isRabbitSupport)
            {

                services.AddSingleton<IInitializer, RabbitMqInitializer>();
            }

            services.AddSingleton<ICommunicationManager, CommunicationManager>();

            services.AddSingleton<MeshHandler>();
            services.AddSingleton<StarliteHandler>();

            services.AddSingleton<IMeshHandler>(sp=>sp.GetRequiredService< MeshHandler>());
            services.AddSingleton<ICommunicationHandler>(sp => sp.GetRequiredService<MeshHandler>());

            services.AddSingleton<IStarLiteHandler>(sp => sp.GetRequiredService<StarliteHandler>());
            services.AddSingleton<ICommunicationHandler>(sp => sp.GetRequiredService<StarliteHandler>());

            services.AddSingleton<IServiceConfitourDataUtil, ServiceConfitourDataUtil>();
            services.AddSingleton<IConfitourParameters, ConfitourParameters>();

            // Register script execution services
            services.AddSingleton<IScriptSelector, ScriptSelector>();
            services.AddSingleton<ExecutionService>();
            services.AddSingleton<IExecutionService>(sp => sp.GetRequiredService<ExecutionService>());

            return services;
        }
    }
}
