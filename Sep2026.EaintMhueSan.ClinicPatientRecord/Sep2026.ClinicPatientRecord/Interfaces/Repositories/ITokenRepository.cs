using Sep2026.ClinicPatientRecord.API.Models;

namespace Sep2026.ClinicPatientRecord.API.Interfaces.Repositories
{
    public interface ITokenRepository
    {
        Task<Token> GenerateAsync(int patientId, int doctorId);
    }
}