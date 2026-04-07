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
    public class ScheduleServices : ISchedule
    {
        private readonly AppDbContext _context;
        public ScheduleServices(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AddSchedule(int doctorUserId, ScheduleDTO dto)
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.DoctorId == doctorUserId);

            if (doctor == null)
            {
                return false;
            }

            var schedule = new DoctorSchedule
            {
                DoctorId = doctor.DoctorId,
                AvailableDate = dto.AvailableDate,
                TimeSlot = dto.TimeSlot,
                IsBooked = false
            };

            _context.DoctorSchedules.Add(schedule);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<ScheduleDTO>> GetSchedules(int doctorUserId)
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.UserId == doctorUserId);

            if (doctor == null) return new List<ScheduleDTO>();

            return await _context.DoctorSchedules
                .Where(s => s.DoctorId == doctor.DoctorId)
                .Select(s => new ScheduleDTO
                {
                    ScheduleId = s.ScheduleId,
                    AvailableDate = s.AvailableDate,
                    TimeSlot = s.TimeSlot,
                    IsBooked = s.IsBooked
                })
                .ToListAsync();
        }

        public async Task<bool> DeleteSchedule(int scheduleId)
        {
            var schedule = await _context.DoctorSchedules.FindAsync(scheduleId);

            if (schedule == null) return false;

            _context.DoctorSchedules.Remove(schedule);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
