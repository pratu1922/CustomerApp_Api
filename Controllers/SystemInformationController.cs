using bank_demo.Models;
using BankingAPI.Models;
using BankingAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BankingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemInformationController : ControllerBase
    {
        private readonly ISystemInformationService _systemInfoService;

        public SystemInformationController(ISystemInformationService systemInfoService)
        {
            _systemInfoService = systemInfoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetSystemInfo()
        {
            var transactions = await _systemInfoService.GetSystemInfoAsync();

            return Ok(new
            {
                success = true,
                data = transactions
            });
        }
    }
}
