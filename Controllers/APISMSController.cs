using bank_demo.Models;
using BankingAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class APISMSController : ControllerBase
    {
        private readonly CloudSMSProvider _smsService;

        public APISMSController(CloudSMSProvider smsService)
        {
            _smsService = smsService;
        }

        [HttpPost]
        public async Task<IActionResult> SendSMS([FromBody] GetSMSRequestModel message)
        {
            if (message == null || message.Message == null || message.Message.MobileNumbers == null || message.Message.MobileNumbers.Count == 0)
            {
                return BadRequest(new
                {
                    success = false,
                    error = "Invalid request: missing message or mobile numbers."
                });
            }

            var result = await _smsService.SendSMS(message);

            return Ok(new
            {
                success = true,
                response = result
            });
        }
    }
}
