using BAL.Data;
using BAL.Interface;
using DAL.DTO;
using DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

public class PatientRepository :IPatientRepository
{
    private readonly AppDbContext _context;
    private readonly IHttpContextAccessor _httpContext;

    public PatientRepository(AppDbContext context, IHttpContextAccessor httpContext)
    {
        _context = context;
        _httpContext = httpContext;
    }
    private int GetUserIdFromHeader()
    {
        var httpContext = _httpContext.HttpContext;

        if (httpContext.Request.Headers.TryGetValue("UserId", out var userIdValue))
        {
            return int.Parse(userIdValue);
        }

        throw new Exception("UserId not found in headers");
    }
    public async Task AddAsync(Patient patient)
    {
        var userId = GetUserIdFromHeader();

        var existingPatient = await _context.Patients
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (existingPatient != null)
        {
            existingPatient.Age = patient.Age;
            existingPatient.Gender = patient.Gender;
            existingPatient.ContactNo = patient.ContactNo;

            _context.Patients.Update(existingPatient);
        }
        else
        {
            patient.UserId = userId;
            await _context.Patients.AddAsync(patient);
        }

        await _context.SaveChangesAsync();
    }
    public async Task<List<PatientDto>> GetAllPatients()
    {
        return await _context.Patients
            .Include(p => p.User)
            .Include(p => p.Appointments)
            .ThenInclude(a => a.Doctor)
            .SelectMany(p => p.Appointments.DefaultIfEmpty(), (p, a) => new PatientDto
            {
                Name = p.User != null ? p.User.Name : "",
                UserId = p.UserId,
                Age = p.Age,
                Gender = p.Gender,
                ContactNumber = p.ContactNo,

                DoctorName = a != null && a.Doctor != null ? a.Doctor.Name : "",
                Date = a != null ? DateOnly.FromDateTime(a.AppointmentDate) : DateOnly.MinValue,
                DisaseType = a != null ? a.Notes : ""
            })
            .ToListAsync();
    }
    public async Task<Patient?> GetPatient(int id)
    {
        return await _context.Patients
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.PatientId == id);
    }

   
}