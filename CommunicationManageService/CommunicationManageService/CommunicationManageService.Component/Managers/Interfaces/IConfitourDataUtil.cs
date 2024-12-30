using Elta.Software.Rob.Backend.CommunicationManageService.Component.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces
{
    public interface IConfitourDataUtil
    {
        IList<CommunicationUnits> ConfitourUnits { get; }
        IList<MeshTelemetry> MeshTelemetries { get; }
        IList<StarliteTelemetry> GDTTelemetries { get; }

    }
}
