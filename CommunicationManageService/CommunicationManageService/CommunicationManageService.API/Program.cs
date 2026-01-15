using Elta.Software.Rob.Backend.CommunicationManageService.API.Configuration;
using Elta.Software.Rob.Backend.CommunicationManageService.API.Initailizers;
using Elta.Software.Rob.Backend.CommunicationManageService.API.Middleware;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Consts;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.Interfaces;
using HealthChecks.UI.Client;
using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.Elasticsearch;
using Serilog.Sinks.SystemConsole.Themes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Elta.Software.Rob.Backend.RoboticsInfrastructureProject1.Component.Managers;

try
{
    var builder = WebApplication.CreateBuilder(args);

    var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
    Log.Logger = new LoggerConfiguration().
        ReadFrom.Configuration(builder.Configuration).
        CreateLogger();
    var configuration = new ConfigurationBuilder()
       .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
       //.AddJsonFile($"appsettings.{environment}.json", optional: true)
       .Build();

    Log.Information("App Started");

    var logger = SerilogConfig.GetLogger(environment, configuration);
    builder.Host.UseSerilog(logger);

    // Add services to the container.

    builder.Services.AddSingleton<IPingService, PingService>();
    builder.Services.AddSingleton<IInitializer, CommTypeDistributor>();

    builder.Services.AddControllers();
    builder.Services.AddConfig(builder.Configuration);
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    builder.Services.AddAutoMapper(typeof(MappingProfile));

    var app = builder.Build();
    app.AddConsulMonitor(builder.Configuration, logger, environment);

    app.UseSwagger();
    app.UseDeveloperExceptionPage();

    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "CommunicationManagerService v1"));


    app.UseCors("ClientPermission");

    app.ConfigureExceptionHandler(logger);
    app.UseRouting();

    app.UseAuthorization();

    app.UseEndpoints(endpoints =>
    {
        endpoints.MapControllers();

        endpoints.MapHealthChecks("/health/isAlive", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
        {
            Predicate = check => check.Name == ConsulConsts.AliveName,
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });
    });
    app.Services.GetService(typeof(MainInitializer));
    app.Services.GetService(typeof(ICommunicationManager));
    app.Run();


}
catch (Exception ex)
{
    Log.Fatal(ex, $"Host terminated unexpectedly on startup. Details: {ex.Message}");
    throw new Exception("Host terminated unexpectedly on startup");
}
finally
{
    Log.CloseAndFlush();
}

