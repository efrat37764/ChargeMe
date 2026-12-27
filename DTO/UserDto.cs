using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string? Image { get; set; }

        public List<BookingDto> Bookings { get; set; }
        public List<ChargingStationDto> ChargingStations { get; set; }
    }
}
