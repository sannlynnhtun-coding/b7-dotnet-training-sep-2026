using Sep2026.ClinicPatientRecord.API.Models;

namespace Sep2026.ClinicPatientRecord.API.Interfaces.Services
{
    public interface IDoctorService
    {
        Task<List<Doctor>> GetAllAsync();
    }
}