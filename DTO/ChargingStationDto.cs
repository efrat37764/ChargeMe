using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ChargingStationDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string ConnectorTypeId { get; set; }
        public string ConnectorTypeName { get; set; }
        public string Barcode { get; set; }
        public string? Image { get; set; }
        public double PowerKw { get; set; }
        public decimal PricePerHour { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string HouseNumber { get; set; }

        public List<BookingDto> Bookings { get; set; }
    }
}