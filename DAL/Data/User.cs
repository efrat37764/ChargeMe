using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Phone { get; set; }
        public string? Image { get; set; }
        public List<ChargingStation> ChargingStations { get; set; }
        public List<Booking> Bookings { get; set; }
    }
}