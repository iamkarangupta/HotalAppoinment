using BAL.Data;
using BAL.Interface;
using DAL.DTO;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Reposetrory
{
    public class AppointmentService : IAppointmentService
    {
        private readonly AppDbContext _context;

        public AppointmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> BookAppointment(int userId, BookAppointmentDTO dto)
        {

            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.UserId == userId);

            patient = new Patient
            {
                UserId = userId,
                Age = dto.Age,
                Name = dto.Name,
                Gender = dto.Gender,
                ContactNo = dto.ContactNo
            };

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            var appointment = new Appointment
            {
                PatientId = patient.PatientId,
                AppointmentDate = dto.Date,
                DoctorId = dto.DoctorId,
                TimeSlot = dto.TimeSlot,
                Notes = dto.Notes,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _context.Appointments.Add(appointment);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message);
            }

            return "Appointment Booked Successfully";
        }

        public async Task<List<AppointmentViewDTO>> GetAppointments(int userId)
        {
            var patientIds = await _context.Patients
                .Where(p => p.UserId == userId)
                .Select(p => p.PatientId)
                .ToListAsync();

           var data = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => patientIds.Contains(a.PatientId))
                .Select(a => new AppointmentViewDTO
                {
                    AppointmentId = a.AppointmentId,
                    PatientName = a.Patient.Name,
                    DoctorName = a.Doctor.Name,
                    age = a.Patient.Age,
                    gender = a.Patient.Gender,
                    contactNo = a.Patient.ContactNo,
                    AppointmentDate = a.AppointmentDate,
                    TimeSlot = a.TimeSlot,
                    Status = a.Status
                })
                .ToListAsync();

            return data;
        }
    
    
    
    }

}

