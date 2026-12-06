using Sep2026.ClinicPatientRecord.API.Interfaces.Repositories;
using Sep2026.ClinicPatientRecord.API.Interfaces.Services;
using Sep2026.ClinicPatientRecord.API.Models;

namespace Sep2026.ClinicPatientRecord.API.Service
{
    public class TokenService : ITokenService
    {
        private readonly ITokenRepository _tokenRepository;

        public TokenService(ITokenRepository tokenRepository)
        {
            _tokenRepository = tokenRepository;
        }

        public async Task<Token> GenerateAsync(
            int patientId, int doctorId)
        {
            return await _tokenRepository.GenerateAsync(
                patientId, doctorId);
        }
    }
}