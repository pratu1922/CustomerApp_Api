using BankingAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NEFTTransactionController : ControllerBase
    {
        private readonly IConfiguration _config;

        public NEFTTransactionController(IConfiguration config)
        {
            _config = config;
        }


        [HttpGet("GetNeftTransactions/{customerId}/{FromDate}/{ToDate}")]
        public async Task<IActionResult> GetNeftTransactions(int customerId,string FromDate,string ToDate)
        {
            var transactions = new List<NeftTransactionResponse>();

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            using var cmd = new SqlCommand("App_GetNEFTTransactionByCustomer", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@CustomerId", customerId);
            cmd.Parameters.AddWithValue("@FromDate", FromDate);
            cmd.Parameters.AddWithValue("@ToDate", ToDate);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                transactions.Add(new NeftTransactionResponse
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    TransactionDate = reader.GetDateTime(reader.GetOrdinal("TransactionDate")),
                    BenificiaryAccountHolderName = reader["BenificiaryAccountHolderName"].ToString(),
                    BenificiaryAccountNumber = reader["BenificiaryAccountNumber"].ToString(),
                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                    BenificiaryBankName = reader["BenificiaryBankName"].ToString(),
                    BenificiaryIFSCCode = reader["BenificiaryIFSCCode"].ToString(),
                    UniqueTransactionId = reader["UniqueTransactionId"].ToString(),
                    PaymentTypeName = reader["PaymentTypeName"].ToString()
                });
            }

            return Ok(new
            {
                success = true,
                data = transactions
            });
        }

        [HttpGet("GetNeftTransactionsLimit")]
        public async Task<IActionResult> GetNeftTransactionsLimit()
        {
            var transactions = new List<NeftLimit>();

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            using var cmd = new SqlCommand("App_GetNeftLimits", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                transactions.Add(new NeftLimit
                {
                    id = reader.IsDBNull(reader.GetOrdinal("Id"))
                ? 0  // or default(int) or null, based on your property type
                : reader.GetInt32(reader.GetOrdinal("Id")),
                    PaymentTypeName = reader["PaymentTypeName"].ToString(),
                    MinLimit = reader.IsDBNull(reader.GetOrdinal("MinLimit"))
                        ? (decimal?)null
                        : reader.GetDecimal(reader.GetOrdinal("MinLimit")),
                    MaxLimit = reader.IsDBNull(reader.GetOrdinal("MaxLimit"))
                        ? (decimal?)null
                        : reader.GetDecimal(reader.GetOrdinal("MaxLimit"))
                });
            }


            return Ok(new
            {
                success = true,
                data = transactions
            });
        }

        [HttpGet("GetNeftTransactionsCharges/{Amount}")]
        public async Task<IActionResult> GetNeftTransactionsCharges(decimal Amount)
        {
            var transactions = new List<NeftLimit>();

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            using var cmd = new SqlCommand("App_GetAmountCharges", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Amount", Amount);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                transactions.Add(new NeftLimit
                {
                    TranactionCharges = reader.IsDBNull(reader.GetOrdinal("TranactionCharges"))
                        ? (decimal?)null
                        : reader.GetDecimal(reader.GetOrdinal("TranactionCharges")),
                });
            }

            return Ok(new
            {
                success = true,
                data = transactions
            });
        }


        [HttpGet("GetNeftUniqueID/{CustomerID}/{AccountNumber}/{TransactionDate}")]
        public async Task<IActionResult> GetNeftUniqueID(int CustomerID, int AccountNumber, string TransactionDate)
        {
            var transactions = new List<NeftUniqueId>();

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            using var cmd = new SqlCommand("App_GetNEFTUniqueIDByCustomer", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@CustomerID", CustomerID);
            cmd.Parameters.AddWithValue("@AccountNumber", AccountNumber);
            cmd.Parameters.AddWithValue("@TransactionDate", TransactionDate);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                transactions.Add(new NeftUniqueId
                {
                    id = reader.GetInt32(reader.GetOrdinal("Id")),
                    TransactionDate = reader.GetDateTime(reader.GetOrdinal("TransactionDate")),
                    UniqueTransactionId = reader.GetString(reader.GetOrdinal("UniqueTransactionId"))
                });
            }

            return Ok(new
            {
                success = true,
                data = transactions
            });
        }
        [HttpPost("AddNEFTTransaction")]
        public async Task<IActionResult> AddNEFTTransaction([FromBody] NEFTTransactionRequest model)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            using var cmd = new SqlCommand("App_PostNEFTTransaction", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@DeviceId", model.DeviceId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@SubSchemeId", model.SubSchemeId);
            cmd.Parameters.AddWithValue("@AccountNumber", model.AccountNumber ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@CustomerId", model.CustomerId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PaymentTypeId", model.PaymentTypeId);
            cmd.Parameters.AddWithValue("@BranchId", model.BranchId);
            cmd.Parameters.AddWithValue("@TransactionDate", model.TransactionDate);
            cmd.Parameters.AddWithValue("@NeftAmount", model.NeftAmount);
            cmd.Parameters.AddWithValue("@NeftCharges", model.NeftCharges);
            cmd.Parameters.AddWithValue("@BenificiaryCode", model.BenificiaryCode ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@BenificiaryRemark", model.BenificiaryRemark ?? "");
            cmd.Parameters.AddWithValue("@BenificiaryIFSCCode", model.BenificiaryIFSCCode ?? "");
            cmd.Parameters.AddWithValue("@BenificiaryAccountNumber", model.BenificiaryAccountNumber ?? "");
            cmd.Parameters.AddWithValue("@BenificiaryAccountHolderName", model.BenificiaryAccountHolderName ?? "");
            cmd.Parameters.AddWithValue("@BenificiaryBranchName", model.BenificiaryBranchName ?? "");
            cmd.Parameters.AddWithValue("@BenificiaryBankName", model.BenificiaryBankName ?? "");
            cmd.Parameters.AddWithValue("@IsFileGenerate", model.IsFileGenerate);
            cmd.Parameters.AddWithValue("@UserName", model.UserName ?? "system");
            cmd.Parameters.AddWithValue("@BenificiaryMobileNo", model.BenificiaryMobileNo ?? "");
            cmd.Parameters.AddWithValue("@BenificiaryEmail", model.BenificiaryEmail ?? "");
            cmd.Parameters.AddWithValue("@entryby", model.EntryBy ?? "Phone");
            cmd.Parameters.AddWithValue("@IsApproved", model.IsApproved);
            cmd.Parameters.AddWithValue("@ApprovedStatus", (object)model.ApprovedStatus ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ApprovalCode", (object)model.ApprovalCode ?? DBNull.Value);

            // Return value
            var returnTable = new DataTable();
            using var reader = await cmd.ExecuteReaderAsync();
            returnTable.Load(reader);

            if (returnTable.Rows.Count > 0)
            {
                string uniqueTransactionId = returnTable.Rows[0]["UniqueTransactionId"].ToString();
                return Ok(new
                {
                    success = true,
                    message = "NEFT transaction posted successfully.",
                    uniqueTransactionId
                });
            }

            return BadRequest(new { success = false, message = "Transaction failed or returned no data." });
        }

        [HttpPost("GenerateNEFTFile")]
        public async Task<IActionResult> GenerateNEFTFile([FromBody] NEFTFileRequest model)
        {
            if (string.IsNullOrWhiteSpace(model.NeftTranNo))
            {
                return BadRequest(new { success = false, message = "Invalid NEFT Transaction Number." });
            }

            try
            {
                using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await conn.OpenAsync();

                using var cmd = new SqlCommand("Util_CreateNEFTFile", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@NeftTranNo", model.NeftTranNo);

                await cmd.ExecuteNonQueryAsync();

                return Ok(new
                {
                    success = true,
                    message = "NEFT file created successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error generating NEFT file.",
                    error = ex.Message
                });
            }
        }


    }
}
