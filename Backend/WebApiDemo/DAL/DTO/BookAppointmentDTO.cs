using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.DTO
{
    public class BookAppointmentDTO
    {
      public DateTime Date { get; set; }
        public string TimeSlot { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string ContactNo { get; set; }

        public string? Notes { get; set; }

        public int DoctorId { get; set; }
    }
}

