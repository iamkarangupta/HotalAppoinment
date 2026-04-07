using Azure;
using BAL.Data;
using BAL.Interface;
using BAL.JWTServices;
using DAL.DTO;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Reposetrory
{
    public class UserRigesterRepo : IUserRigester
    {
        private readonly IUser _userRepo;
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;     

        public UserRigesterRepo(AppDbContext context,IUser userRepo,JwtService jwt)
        {
            _context = context;
            _userRepo = userRepo;
           _jwtService = jwt;
        }

        public async Task<string> RegisterUser(RigesterDTO dto)
        {
            var existingUser = await _userRepo.GetUserByEmailAsync(dto.Email);

            if (existingUser != null)
            {
                return "Email already exists";
            }
            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = dto.Password, 
                Role = dto.Role,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepo.AddUser(user);

            return "User Registered Successfully";
        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _userRepo.GetAll();
        }

        public async Task<User?> GetUserById(int id)
        {
            return await _userRepo.GetUserByIdAsync(id);
        }

        public async Task<LoginResponce> Login(LoginDTO dto)
        {
            var loginResponse = new LoginResponce();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email && u.IsActive ==0);

            if (user == null)
            {
                loginResponse.Message = "User not found";
                loginResponse.Errors.Add("Invalid email or password");
                return loginResponse;
            }

            if (user.PasswordHash != dto.Password)
            {
                loginResponse.Message = "Invalid password";
                loginResponse.Errors.Add("Invalid email or password");
                return loginResponse;
            }

            string token = await _jwtService.GenerateToken(user.Id, user.Email, user.Role);

            if (user.Role == "Doctor")
            {
                var data = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == user.Id);

                if (data != null)
                {
                    loginResponse.Message = $"Welcome {user.Name}!";
                    loginResponse.Email = user.Email;
                    loginResponse.Role = user.Role;
                    loginResponse.UserId = user.Id;
                    loginResponse.drId = data.DoctorId;
                    loginResponse.Token = token;
                    return loginResponse;
                }
            }

            loginResponse.Message = $"Welcome {user.Name}!";
            loginResponse.Email = user.Email;
            loginResponse.Role = user.Role;
            loginResponse.UserId = user.Id;
            loginResponse.Token = token;
            return loginResponse;
        }
    }
}
