using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DeviationReportDto
    {
        //Id, BookingId, ReportedByUserId,
        //CreatedAt, DeviationDuration
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int ReportedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int DeviationDuration { get; set; }
    }
}
