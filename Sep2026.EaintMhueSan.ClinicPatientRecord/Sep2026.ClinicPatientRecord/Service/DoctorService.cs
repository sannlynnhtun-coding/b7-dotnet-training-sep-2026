using Sep2026.ClinicPatientRecord.API.Interfaces.Repositories;
using Sep2026.ClinicPatientRecord.API.Interfaces.Services;
using Sep2026.ClinicPatientRecord.API.Models;

namespace Sep2026.ClinicPatientRecord.API.Service
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;

        public DoctorService(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        // Get all doctors
        public async Task<List<Doctor>> GetAllAsync()
        {
            return await _doctorRepository.GetAllAsync();
        }
    }
}