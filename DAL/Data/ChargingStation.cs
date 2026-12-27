using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data
{
    public class Address
    {
        public string City { get; set; }
        public string Street { get; set; }
        public string HouseNumber { get; set; }
    }
    public class ChargingStation
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int ConnectorTypeId { get; set; }
        public ConnectorType ConnectorType { get; set; }
        public Address Address { get; set; }
        public string Barcode { get; set; }
        public string? Image { get; set; }
        public List<Booking> Bookings { get; set; }
    }
}
