using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data
{
    public class ConnectorType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double PowerKw { get; set; }
        public decimal PricePerHour { get; set; }
        public List<ChargingStation> ChargingStations { get; set; }
    }
}
