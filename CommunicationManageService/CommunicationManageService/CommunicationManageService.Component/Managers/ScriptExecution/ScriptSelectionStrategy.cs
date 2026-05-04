using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Enums;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.ScriptExecution
{
    public interface IScriptSelector
    {
        string SelectScript(int vehicleId, string vehicleType, CommunicationType commType);
    }

    public class ScriptSelector : IScriptSelector
    {
        private readonly Dictionary<(string vehicleType, CommunicationType commType), string> _mapping;

        public ScriptSelector()
        {
            // legacy mapping kept for compatibility but primary mechanism uses convention-based paths
            _mapping = new Dictionary<(string, CommunicationType), string>(StringComparer.OrdinalIgnoreCase)
            {
                {("Drone", CommunicationType.Mesh), "run_mesh_drone.sh"},
                {("Drone", CommunicationType.Starlite_ADT), "run_starlite_adt_drone.sh"},
                {("UAV", CommunicationType.Starlite_GDT), "run_starlite_gdt_uav.sh"},
            };
        }

        public string SelectScript(int vehicleId, string vehicleType, CommunicationType commType)
        {
            // Convention: scripts are stored under scripts/{vehicleId}/{communicationType}.sh inside the image
            if (vehicleId <= 0)
                return null;

            var commName = commType.ToString().ToLowerInvariant();
            var relative = Path.Combine(vehicleId.ToString(), $"{commName}.sh");
            var absolute = GetAbsoluteScriptPath(relative);

            // Fallback: if not found by convention, try legacy mapping by vehicleType + commType
            if (!File.Exists(absolute))
            {
                if (!string.IsNullOrWhiteSpace(vehicleType) && _mapping.TryGetValue((vehicleType, commType), out var legacy))
                {
                    var legacyAbsolute = GetAbsoluteScriptPath(legacy);
                    if (File.Exists(legacyAbsolute))
                        return legacyAbsolute;
                }
            }

            return absolute;
        }

        private string GetAbsoluteScriptPath(string relativeOrAbsolute)
        {
            if (string.IsNullOrWhiteSpace(relativeOrAbsolute)) return null;
            if (Path.IsPathRooted(relativeOrAbsolute)) return relativeOrAbsolute;

            // Assume scripts are located under a 'scripts' folder next to the application base directory inside the image
            var baseDir = AppContext.BaseDirectory ?? Directory.GetCurrentDirectory();
            var candidate = Path.Combine(baseDir, "scripts", relativeOrAbsolute);
            return candidate;
        }
    }
}
