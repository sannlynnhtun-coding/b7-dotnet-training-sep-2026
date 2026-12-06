using Sep2026.ClinicPatientRecord.API.Dto;
using Sep2026.ClinicPatientRecord.API.Models;

namespace Sep2026.ClinicPatientRecord.API.Interfaces.Services
{
    public interface IPatientService
    {
        Task<List<Patient>> GetAllAsync();

        Task<Patient?> GetByIdAsync(int id);

        Task<int> CreateAsync(PatientCreateDto dto);

        Task<bool> UpdateAsync(int id, PatientUpdateDto dto);

        Task<bool> DeleteAsync(int id);
    }
}