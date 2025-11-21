using bank_demo.Services;
using BankingAPI.Services;
using System.Web;

namespace bank_demo.Models
{
    public class SMSConfiguration
    {
        public string AUTH_KEY { get; set; }
        public string SenderId { get; set; }
        public int RouteId { get; set; }
    }
    public class SMSConfigurations
    {
        private readonly ISystemInformationService _systemInfoService;

        public SMSConfigurations(ISystemInformationService systemInfoService)
        {
            _systemInfoService = systemInfoService;
        }

        public async Task<SMSConfiguration> GetSMSConfigurationAsync()
        {
            try
            {
                var systemInfoList = await _systemInfoService.GetSystemInfoAsync();

                if (systemInfoList == null || systemInfoList.Count == 0)
                    return null;

                string smsApiUrl = systemInfoList[0].SMSAPI;

                if (string.IsNullOrEmpty(smsApiUrl))
                    return null;

                smsApiUrl = smsApiUrl
                    .Replace("#Message", "DummyMessage")
                    .Replace("#MobileNumber", "0000000000");

                string queryString = smsApiUrl.Substring(smsApiUrl.IndexOf('?') + 1);
                var queryParams = HttpUtility.ParseQueryString(queryString);

                string authKey = queryParams["AUTH_KEY"];
                string senderId = queryParams["senderId"];
                string routeIdStr = queryParams["routeId"];

                if (string.IsNullOrEmpty(authKey) || string.IsNullOrEmpty(senderId) || string.IsNullOrEmpty(routeIdStr))
                    return null;

                if (!int.TryParse(routeIdStr, out int routeId))
                    return null;

                return new SMSConfiguration
                {
                    AUTH_KEY = authKey,
                    SenderId = senderId,
                    RouteId = routeId
                };
            }
            catch
            {
                return null;
            }
        }
    }
}
