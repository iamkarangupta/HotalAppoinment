using BAL.Interface;
using DAL.DTO;
using DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserRigester _userService;

        public UserController(IUserRigester userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RigesterDTO dto)
        {
            if (dto == null)
            {
                return BadRequest("Invalid data");
            }

            var result = await _userService.RegisterUser(dto);

            if (result == "Email already exists")
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsers();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserById(id);

            if (user == null)
            {
                return NotFound("User not found");
            }

            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {          
            var result = await _userService.Login(dto);
            if (result.Errors != null && result.Errors.Count > 0)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

    }
}
