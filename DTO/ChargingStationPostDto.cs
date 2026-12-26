using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace DTO
{
    public class ChargingStationPostDto
    {
        public int UserId { get; set; }
        public string ConnectorTypeId { get; set; }
        public string Barcode { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string HouseNumber { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}