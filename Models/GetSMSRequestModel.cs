namespace bank_demo.Models
{
    public class GetSMSRequestModel
    {
        public SMSMessage Message { get; set; }
        public SMSConfiguration Configuration { get; set; }
    }
}
