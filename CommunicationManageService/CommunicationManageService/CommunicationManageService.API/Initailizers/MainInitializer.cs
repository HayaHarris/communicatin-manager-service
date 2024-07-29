using System.Collections.Generic;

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
