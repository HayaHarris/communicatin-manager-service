using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Enums
{
    public enum EntityTypes
    {
        Home = 0,
        Vehicle = 1,
        GroundRelay = 2,
        AirRelay = 3
    }

    public enum CommunicationType
    {
        Mesh = 0,
        Starlite_ADT = 1,
        Starlite_GDT = 2,
        Selolar =3
    }
}
