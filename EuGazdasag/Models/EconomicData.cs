using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EuGazdasag.Models
{
    public class EconomicData
    {
        public string CountryName { get; set; }
        public DateTime Year { get; set; }
        public double GdpGrowth { get; set; }
        public double Inflation { get; set; }

    }
}
