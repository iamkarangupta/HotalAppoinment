using BAL.Reposetrory;
using DAL.DTO;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interface
{
    public interface IPatientRepository
    {
        Task<Patient?> GetPatient(int id);
        Task<List<PatientDto>> GetAllPatients();
        Task AddAsync(Patient patient);

    }
}
