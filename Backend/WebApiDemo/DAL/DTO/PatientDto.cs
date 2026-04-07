using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.DTO
{
    public class PatientDto
    {
        public string Name { get; set; }
        public int UserId { get; set; }
        public int? Age { get; set; }
        public string Gender { get; set; }
        public string ContactNumber { get; set; }
        public DateOnly Date { get; set; }
        public string DisaseType { get; set; }
        public string DoctorName { get; set; }
    }
}


