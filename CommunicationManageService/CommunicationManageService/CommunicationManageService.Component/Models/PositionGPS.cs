using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elta.Software.Rob.Backend.CommunicationManageService.Component.Models
{
    public class PositionGPS
    {
        public int Valid { get; set; }

        public double LatPos { get; set; }
        public double LongPos { get; set; }
        public double Speed { get; set; }
        public double Height { get; set; }
        public double Accuracy { get; set; }
        public double Vaccuracy { get; set; }
        public double Heading { get; set; }
        public double Pitch { get; set; }
        public double Roll { get; set; }
    }
}
