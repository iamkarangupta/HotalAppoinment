using DAL.DTO;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interface
{
    public interface IAdmin
    {
        Task<List<AppointmentViewDTO>> GetAppointments();
        Task<List<UsersDTO>> GetAllUser();
        Task<string> DeleteUsers(int id);
        Task<string> DeleteAppointments(int id);
    }
}
