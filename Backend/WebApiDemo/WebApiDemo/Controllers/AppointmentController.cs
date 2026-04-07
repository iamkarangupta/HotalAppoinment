using BAL.Interface;
using DAL.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _service;
        private readonly IHttpContextAccessor _httpContext;

        public AppointmentController(IAppointmentService service, IHttpContextAccessor httpContext)
        {
            _service = service;
            _httpContext = httpContext;
        }

        private int GetUserIdFromHeader()
        {
            var context = _httpContext.HttpContext;

            if (context.Request.Headers.TryGetValue("UserId", out var userId))
            {
                return int.Parse(userId);
            }

            throw new Exception("UserId not found in header");
        }

        [HttpPost("book")]
        public async Task<IActionResult> Book([FromBody] BookAppointmentDTO dto)
        {
            var userId = GetUserIdFromHeader();

            var result = await _service.BookAppointment(userId, dto);

            return Ok(new { message = "Appointment Booked Successfully" });
        }

        [HttpGet("my-appointments")]
        public async Task<IActionResult> GetALlAppinment(
         [FromHeader(Name = "userId")] int userId)
        {
            var result = await _service.GetAppointments(userId);
            return Ok(result);
        }
    }
}
