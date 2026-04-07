using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.DTO
{
    public class DoctorAppointmentDTO
    {
        public int AppointmentId { get; set; }
        public string PatientName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public int Age { get; set; }          
        public string Gender { get; set; }
        public string TimeSlot { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
    }
}
