using System.Collections.Generic;
using Elta.Software.Rob.Backend.CommunicationManageService.Component.Managers.Interfaces;

namespace Elta.Software.Rob.Backend.CommunicationManageService.API.Initailizers
{
    public class MainInitializer
    {
        public MainInitializer(IEnumerable<IInitializer> managers)
        {
            foreach (var manager in managers)
            {
                manager.Init();
            }
        }

    }
}
