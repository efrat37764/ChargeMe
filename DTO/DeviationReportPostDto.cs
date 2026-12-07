using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DeviationReportPostDto
    {
        public int BookingId { get; set; }
        public int ReportedByUserId { get; set; }
    }
}
