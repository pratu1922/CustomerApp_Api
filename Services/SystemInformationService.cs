using bank_demo.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankingAPI.Services
{
    public interface ISystemInformationService
    {
        Task<List<GetSystemInfoModel>> GetSystemInfoAsync();
    }

    public class SystemInformationService : ISystemInformationService
    {
        private readonly IConfiguration _config;

        public SystemInformationService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<List<GetSystemInfoModel>> GetSystemInfoAsync()
        {
            var transactions = new List<GetSystemInfoModel>();

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            using var cmd = new SqlCommand("Coll_SystemInformation", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                transactions.Add(new GetSystemInfoModel
                {
                    //CellPhone = reader["CellPhone"].ToString(),
                    ShortName = reader["ShortName"].ToString(),
                    SMSAPI = reader["SMSAPI"].ToString(),
                });
            }

            return transactions;
        }
    }

}
