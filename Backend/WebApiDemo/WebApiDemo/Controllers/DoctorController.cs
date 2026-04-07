using BAL.Data;
using BAL.Interface;
using DAL.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApiDemo.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorRepository _doctorService;
        private readonly ISchedule _scheduleService;
        private readonly AppDbContext _context;
        public DoctorController(IDoctorRepository doctorService, ISchedule scheduleService,AppDbContext context)
        {
            _doctorService = doctorService;
            _scheduleService = scheduleService;
            _context = context;
        }


        [HttpGet("appointments/{userId}")]
        [Authorize(Roles = "Doctor,Admin")]
        public async Task<IActionResult> GetAppointments(int userId)
        {
            var result = await _doctorService.GetDoctorAppointments(userId);
            return Ok(result);
        }


        [HttpPut("appointment/status")]
        [Authorize(Roles = "Doctor,Admin")]
        public async Task<IActionResult> UpdateStatus(int appointmentId, string status)
        {
            var result = await _doctorService.UpdateAppointmentStatus(appointmentId, status);

            if (!result)
                return NotFound("Appointment not found");

            return Ok( new { massage = "Status Updated" });
        }


        [HttpGet("appointments")]
        [Authorize(Roles = "Doctor,Admin")]
        public async Task<IActionResult> GetAllAppointments()
        {
            var result = await _doctorService.GetAllAppointments();
            return Ok(result);
        }



        ///// <summary>
        ///   Doctor can Manage schedule and add schedule and update schedule delete schedule
        ///

        [HttpPost("schedule/{doctorUserId}")]
        [Authorize(Roles = "Doctor,Admin")]
        public async Task<IActionResult> AddSchedule(int doctorUserId, ScheduleDTO dto)
        {
            var result = await _scheduleService.AddSchedule(doctorUserId, dto);
            if (!result)
            {
                return NotFound(new { message = "Doctor not found" });
            }
            return Ok(new { message = "Schedule Added" });
        }


        [HttpGet("schedule/{doctorUserId}")]
        [Authorize(Roles = "Doctor,Admin")]
        public async Task<IActionResult> GetSchedule(int doctorUserId)
        {
            var result = await _scheduleService.GetSchedules(doctorUserId);
            return Ok(result);
        }

        [HttpDelete("schedule/{scheduleId}")]
        [Authorize(Roles = "Doctor,Admin")]
        public async Task<IActionResult> DeleteSchedule(int scheduleId)
        {
            var result = await _scheduleService.DeleteSchedule(scheduleId);
            if (!result)
                return NotFound("Schedule not found");
            return Ok("Schedule Deleted");
        }

        [HttpGet("schedule/all/{doctorUserId}")]
        [Authorize(Roles = "Doctor,Admin")]
        public async Task<IActionResult> GetAllManageSchedule(int doctorUserId)
        {
            var result = await _doctorService.GetScheduleDTOs(doctorUserId);
            return Ok(result);
        }


        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllDoctors()
        {
            var data = await _context.Doctors.ToListAsync();
            return Ok(data);
        }
    }
}
