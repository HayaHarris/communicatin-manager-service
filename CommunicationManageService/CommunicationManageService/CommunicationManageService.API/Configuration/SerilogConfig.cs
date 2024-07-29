using Microsoft.Extensions.Configuration;
using Serilog.Sinks.Elasticsearch;
using Serilog.Sinks.SystemConsole.Themes;
using Serilog;
using System.Reflection;
using System;

namespace Elta.Software.Rob.Backend.CommunicationManageService.API.Configuration
{
    public static class SerilogConfig
    {
        public static ILogger GetLogger(
            string _env,
            IConfiguration _config)
        {
            var elasticSearchData = _config.GetSection("ElasticSearch");
            var _elasticSearchUri = elasticSearchData["Uri"];

            Log.Logger = new LoggerConfiguration()
                // .MinimumLevel.Override("Microsoft", _logEventLevel)
                .Enrich.FromLogContext()
                .WriteTo.Console(theme: SystemConsoleTheme.Colored)
                .WriteTo.Debug()
                .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(_elasticSearchUri))
                {
                    AutoRegisterTemplate = true,
                    AutoRegisterTemplateVersion = AutoRegisterTemplateVersion.ESv6,
                    IndexFormat = $"{Assembly.GetExecutingAssembly().GetName().Name!.ToLower().Replace(".", "-")}-{_env?.ToLower().Replace(".", "-")}-{DateTime.UtcNow:yyyy-MM}"
                })
                .ReadFrom.Configuration(_config)
                .CreateLogger();

            return Log.Logger;

        }
    }
}
