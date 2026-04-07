using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.DTO
{
    public class LoginResponce
    {
        public string Message { get; set; }
        public string Role { get; set; }
        public string Email { get; set; }
        public int UserId { get; set; }
        public int drId { get; set; }
        public string? Token { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
