using Sep2026.ClinicPatientRecord.API.Models;

namespace Sep2026.ClinicPatientRecord.API.Interfaces.Services
{
    public interface ITokenService
    {
        Task<Token> GenerateAsync(int patientId, int doctorId);
    }
}