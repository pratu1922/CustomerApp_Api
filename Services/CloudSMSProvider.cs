using bank_demo.Models;
using System.Web;

namespace BankingAPI.Services
{
    public interface ICloudSMSProvider
    {
        Task<string> SendSMS(GetSMSRequestModel message);
    }
    public class CloudSMSProvider
    {
        private readonly HttpClient _client;
        private readonly SMSConfigurations _smsConfigurations;

        public CloudSMSProvider(HttpClient client, SMSConfigurations smsConfigurations)
        {
            _client = client;
            _smsConfigurations = smsConfigurations;
        }

        public async Task<string> SendSMS(GetSMSRequestModel message)
        {
            var smsConfig = await _smsConfigurations.GetSMSConfigurationAsync();
            if (smsConfig == null)
                return "Failed: Could not retrieve SMS configuration.";

            string numbers = string.Join(",", message.Message.MobileNumbers);
            string encodedMsg = HttpUtility.UrlEncode(message.Message.Msg);

            string url = $"http://msg.icloudsms.com/rest/services/sendSMS/sendGroupSms?" +
                         $"AUTH_KEY={smsConfig.AUTH_KEY}" +
                         $"&message={encodedMsg}" +
                         $"&senderId={smsConfig.SenderId}" +
                         $"&routeId={smsConfig.RouteId}" +
                         $"&mobileNos={numbers}" +
                         $"&smsContentType=english";

            var response = await _client.GetAsync(url);
            return response.IsSuccessStatusCode
                ? await response.Content.ReadAsStringAsync()
                : $"Failed: {response.StatusCode}";
        }

    }
}
