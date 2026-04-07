using DAL.DTO;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interface
{
    public interface IUserRigester
    {
        Task<string> RegisterUser(RigesterDTO dto);
        Task<List<User>> GetAllUsers();
        Task<User?> GetUserById(int id);
        Task<LoginResponce?> Login(LoginDTO dtologin);
    }
}
