using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ConnectorTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double PowerKw { get; set; }
        public decimal PricePerHour { get; set; }

        public List<ChargingStationDto> ChargingStations { get; set; }
    }
}
