using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database
{
    internal class Weather
    {
        public int id { get; set; }
        public string MeasuredBy { get; set; } = string.Empty;
        public DateTime MeasurementDate { get; set; }
    }
}
