using Microsoft.Data.SqlClient;

namespace Sep2026.ClinicPatientRecord.API.Interfaces
{
    public interface IDatabaseConnection
    {
        SqlConnection GetConnection();
    }
}