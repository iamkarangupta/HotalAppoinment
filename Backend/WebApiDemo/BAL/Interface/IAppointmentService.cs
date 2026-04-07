using DAL.DTO;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interface
{
    public interface IAppointmentService
    {
        Task<string> BookAppointment(int userId, BookAppointmentDTO dto);
        Task<List<AppointmentViewDTO>> GetAppointments(int userId);
    }
}
