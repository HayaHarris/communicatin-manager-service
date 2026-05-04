using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Enums;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.ScriptExecution
{
    public class ScriptExecutionResult
    {
        public bool Success { get; set; }
        public int ExitCode { get; set; }
        public string Output { get; set; }
        public string Error { get; set; }
    }

    public class ExecutionService : IExecutionService
    {
        private readonly IScriptSelector _selector;
        private readonly ILogger<ExecutionService> _logger;

        public ExecutionService(IScriptSelector selector, ILogger<ExecutionService> logger)
        {
            _selector = selector;
            _logger = logger;
        }

        public async Task<ScriptExecutionResult> ExecuteScriptAsync(int vehicleId, string vehicleType, CommunicationType communicationType)
        {
            var script = _selector.SelectScript(vehicleId, vehicleType, communicationType);
            if (string.IsNullOrEmpty(script))
            {
                _logger.LogWarning("No script found for vehicleType={VehicleType} commType={CommType}", vehicleType, communicationType);
                return new ScriptExecutionResult { Success = false, ExitCode = -1, Error = "No script found for the given parameters" };
            }

            try
            {
                // For safety, do not use shell expansion. Assume script is executable or use interpreter.
                var startInfo = new ProcessStartInfo
                {
                    FileName = script,
                    Arguments = vehicleId.ToString(),
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = new Process { StartInfo = startInfo };
                process.Start();

                var output = await process.StandardOutput.ReadToEndAsync();
                var error = await process.StandardError.ReadToEndAsync();

                process.WaitForExit();

                var exit = process.ExitCode;

                var result = new ScriptExecutionResult
                {
                    Success = exit == 0,
                    ExitCode = exit,
                    Output = output,
                    Error = error
                };

                if (!result.Success)
                {
                    _logger.LogError("Script '{Script}' failed with exit {ExitCode}. Error: {Error}", script, exit, error);
                }
                else
                {
                    _logger.LogInformation("Script '{Script}' executed successfully. Output: {Output}", script, output);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to execute script");
                return new ScriptExecutionResult { Success = false, ExitCode = -2, Error = ex.Message };
            }
        }
    }
}
