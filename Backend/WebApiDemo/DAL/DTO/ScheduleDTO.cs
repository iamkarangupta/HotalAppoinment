using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.DTO
{
    public class ScheduleDTO
    {
        public int ScheduleId { get; set; }
        public DateTime AvailableDate { get; set; }
        public string TimeSlot { get; set; }
        public bool IsBooked { get; set; }
    }
}
