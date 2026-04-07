using BAL.Data;
using BAL.Interface;
using DAL.DTO;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Reposetrory
{
    public class AdminServices : IAdmin
    {
        private readonly AppDbContext _context;
        public AdminServices(AppDbContext context)
        {
            _context = context;
        }


        public Task<List<UsersDTO>> GetAllUser()
        {
            var data = _context.Users.Select(x => new UsersDTO
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                PasswordHash = x.PasswordHash,
                Role = x.Role,
                CreatedOn = x.CreatedAt,
                IsActive = x.IsActive
            }).ToListAsync();
            return data;
        }

        public Task<List<AppointmentViewDTO>> GetAppointments()
        {
            var data = _context.Appointments.Include(x => x.Patient).Include(x => x.Doctor).Select(x => new AppointmentViewDTO
            {
                AppointmentId = x.AppointmentId,
                PatientName = x.Patient.Name,
                DoctorName = x.Doctor.Name,
                age = x.Patient.Age,
                gender = x.Patient.Gender,
                contactNo = x.Patient.ContactNo,
                Status = x.Status,
                TimeSlot = x.TimeSlot
            }
            ).ToListAsync();
            return data;
        }


        // Delete User by Admin
        public Task<string> DeleteUsers(int id)
        {
            var data = _context.Users.FirstOrDefault(x => x.Id == id);
            if (data.IsActive == 0)
            {
                data.IsActive = 1;
                _context.Users.Update(data);
                _context.SaveChanges();
                return Task.FromResult("User Deactive Successfully");
            }
            else if (data.IsActive == 1)
            {
                data.IsActive = 0;
                _context.Users.Update(data);
                _context.SaveChanges();
                return Task.FromResult("User Active Successfully");
            }
            return Task.FromResult("User Not Found");
        }


        // Delete Appointment by Admin

        public Task<string> DeleteAppointments(int id)
        {
            var data = _context.Appointments.FirstOrDefault(x => x.AppointmentId == id);
            if (data != null)
            {
                _context.Appointments.Remove(data);
                _context.SaveChanges();
                return Task.FromResult("Appointment Deleted Successfully");
            }
            return Task.FromResult("Appointment Not Found");
        }

    }
}
