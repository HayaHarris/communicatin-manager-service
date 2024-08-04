using Elta.Software.Rob.Backend.CommunicationManageService.Component.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Models
{
    public class UnitInfo
    {
        public int Id { get; set; }
        public UnitTypes UnitType { get; set; }
    }

    public class NodeInfo
    {
        public int Id { get; set; }
       public string UnitName { get; set; }
      //  public string IpAddress { get; set; }
      //  public bool IsValid { get; set; }
      //  public PositionGPS Position { get; set; }
     //   public UnitInfo UnitInfo { get; set; }
       // public CommunicationType CommType { get; set; }

    }
}
