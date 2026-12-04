using Sep2026.ClinicPatientRecord.API.Models;


namespace Sep2026.ClinicPatientRecord.API.Interfaces.Repositories
{
    public interface IDoctorRepository
    {
        Task<List<Doctor>> GetAllAsync();
    }
}
