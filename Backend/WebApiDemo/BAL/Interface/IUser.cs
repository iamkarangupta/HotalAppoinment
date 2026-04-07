using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interface
{
    public interface IUser
    {
        Task AddUser(User user);
        Task<User?> GetUserByIdAsync(int userId);
        Task<List<User>> GetAll();
        Task<User?> GetUserByEmailAsync(string email);
    }
}
