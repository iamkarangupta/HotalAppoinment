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

    public class DoctorRepository : IDoctorRepository
    {
        private readonly AppDbContext _context;
        public DoctorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<DoctorAppointmentDTO>> GetDoctorAppointments(int doctorUserId)
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.UserId == doctorUserId);

            if (doctor == null)
            {
                return new List<DoctorAppointmentDTO>();
            }

            var appointments = await _context.Appointments
                .Where(a => a.DoctorId == doctor.DoctorId)
                .Include(a => a.Patient)
                .Select(a => new DoctorAppointmentDTO
                {
                    AppointmentId = a.AppointmentId,
                    PatientName = a.Patient.Name,
                    AppointmentDate = a.AppointmentDate,
                    TimeSlot = a.TimeSlot,
                    Status = a.Status,
                    Notes = a.Notes
                })
                .ToListAsync();

            return appointments;
        }

        public async Task<bool> UpdateAppointmentStatus(int appointmentId, string status)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

            if (appointment == null)
            {
                return false;
            }

            appointment.Status = status;

            await _context.SaveChangesAsync();
            return true;
        }



        public async Task<List<DoctorAppointmentDTO>> GetAllAppointments()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Select(a => new DoctorAppointmentDTO
                {
                    AppointmentId = a.AppointmentId,
                    PatientName = a.Patient.Name,
                    Age = a.Patient.Age,
                    Gender = a.Patient.Gender,
                    AppointmentDate = a.AppointmentDate,
                    TimeSlot = a.TimeSlot,
                    Status = a.Status,
                    Notes = a.Notes
                })
                .ToListAsync();
            return appointments;
        }

        public Task<List<ScheduleDTO>> GetScheduleDTOs(int doctorUserId)
        {
           var doctor = _context.Doctors
                .FirstOrDefault(d => d.DoctorId == doctorUserId);
            if (doctor == null)
            {
                return Task.FromResult(new List<ScheduleDTO>());
            }
            var schedules = _context.DoctorSchedules
                .Where(s => s.DoctorId == doctor.DoctorId)
                .Select(s => new ScheduleDTO
                {
                    ScheduleId = s.ScheduleId,
                    AvailableDate = s.AvailableDate,
                    TimeSlot = s.TimeSlot,
                    IsBooked = s.IsBooked
                })
                .ToList();
            return Task.FromResult(schedules);
        }
    }
}

