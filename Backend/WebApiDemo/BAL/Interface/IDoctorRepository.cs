using BAL.Reposetrory;
using DAL.DTO;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interface
{
    public interface IDoctorRepository
    {
        Task<List<DoctorAppointmentDTO>> GetDoctorAppointments(int doctorUserId);
        Task<List<DoctorAppointmentDTO>> GetAllAppointments();
        Task<bool> UpdateAppointmentStatus(int appointmentId, string status);
        Task<List<ScheduleDTO>> GetScheduleDTOs(int doctorUserId);
        //  Find ALl Doctor 

        //Task<List<DoctorDTO>> GetAllDoctors();

    }
}
