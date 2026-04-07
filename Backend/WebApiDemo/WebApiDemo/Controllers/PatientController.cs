using BAL.Interface;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiDemo.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IPatientRepository _patientRepo;

        public PatientController(IPatientRepository patientRepo)
        {
            _patientRepo = patientRepo;
        }

        [Authorize]
        [HttpPost("add")]
        public async Task<IActionResult> AddPatient([FromBody] Patient patient)
        {
            if (patient == null)
                return BadRequest("Invalid data");

            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);

            patient.UserId = userId;

            await _patientRepo.AddAsync(patient);

            return Ok("Patient saved successfully");
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Patient")]
        public async Task<IActionResult> GetAllPatients()
        {
            var data = await _patientRepo.GetAllPatients();
            return Ok(data);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPatient(int id)
        {
            var patient = await _patientRepo.GetPatient(id);

            if (patient == null)
                return NotFound("Patient not found");
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);

            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            if (role == "Admin")
                return Ok(patient);

            if (patient.UserId != userId)
                return Forbid("You are not allowed to access this data");

            return Ok(patient);
        }

    }
}
