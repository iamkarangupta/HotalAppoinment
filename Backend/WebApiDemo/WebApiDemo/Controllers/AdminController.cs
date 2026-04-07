using BAL.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdmin _admin;
        public AdminController(IAdmin admin)
        {
            _admin = admin;
        }

        [HttpGet("appointments")]
        public async Task<IActionResult> GetAppointments()
        {
            var data = await _admin.GetAppointments();
            return Ok(data);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUser()
        {
            var data = await _admin.GetAllUser();            
            return Ok(data);
        }


        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUsers(int id)
        {
            var data = await _admin.DeleteUsers(id);
            return Ok(new { massage = "User Deleted Successfully" });
        }


        // Delete Appointment by Admin

        [HttpDelete("appointments/{id}")]
        public async Task<IActionResult> DeleteAppointments(int id)
        {
            var data = await _admin.DeleteAppointments(id);
            return Ok(new { message = "Appointment Deleted Successfully" });
        }
    }
}
