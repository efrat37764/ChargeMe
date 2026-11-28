using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Data
{
    public class DeviationReport
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; }    
        public int ReportedByUserId { get; set; }
        public User ReportedByUser { get; set; }
        public DateTime CreatedAt { get; set; }
        public int DeviationDuration { get; set; }
    }
}
