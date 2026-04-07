using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class DoctorSchedule
    {
        [Key]
        public int ScheduleId { get; set; }

        [ForeignKey("Doctor")]
        public int DoctorId { get; set; }

        [Required]
        public DateTime AvailableDate { get; set; }

        [Required, MaxLength(10)]
        public string TimeSlot { get; set; } = string.Empty; 

        public bool IsBooked { get; set; } = false;

        // Navigation
        public Doctor? Doctor { get; set; }
    }
}
