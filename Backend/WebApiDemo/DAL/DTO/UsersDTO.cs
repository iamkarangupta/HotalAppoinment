using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.DTO
{
    public class UsersDTO
    {       
        public int Id { get; set; }
        public string Name { get; set; } 
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public int IsActive { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
