namespace BankingAPI.Models
{
    public class NEFTTransactionRequest
    {
        public string DeviceId { get; set; }
        public int SubSchemeId { get; set; }
        public int? AccountNumber { get; set; }
        public int? CustomerId { get; set; }
        public int PaymentTypeId { get; set; }
        public int BranchId { get; set; }
        public string TransactionDate { get; set; }
        public decimal NeftAmount { get; set; }
        public decimal NeftCharges { get; set; }
        public string BenificiaryCode { get; set; }
        public string BenificiaryRemark { get; set; }
        public string BenificiaryIFSCCode { get; set; }
        public string BenificiaryAccountNumber { get; set; }
        public string BenificiaryAccountHolderName { get; set; }
        public string BenificiaryBranchName { get; set; }
        public string BenificiaryBankName { get; set; }
        public bool IsFileGenerate { get; set; }
        public string UserName { get; set; }
        public string BenificiaryMobileNo { get; set; }
        public string BenificiaryEmail { get; set; }
        public string EntryBy { get; set; }
        public bool IsApproved { get; set; }
        public string ApprovedStatus { get; set; }
        public int? ApprovalCode { get; set; }
    }

    public class NeftTransactionResponse
    {
        public int Id { get; set; }
        public DateTime TransactionDate { get; set; }
        public string BenificiaryAccountHolderName { get; set; }
        public string BenificiaryAccountNumber { get; set; }
        public decimal Amount { get; set; }
        public string BenificiaryBankName { get; set; }
        public string BenificiaryIFSCCode { get; set; }
        public string UniqueTransactionId { get; set; }
        public string PaymentTypeName { get; set; }
        // Add other fields as needed...
    }

    public class NeftLimit
    {
        public int id { get; set; }
        public string PaymentTypeName { get; set; }
        public decimal? MinLimit { get; set; }
        public decimal?  MaxLimit { get; set; }
        public decimal? TranactionCharges { get; set; }
    }

    public class NeftUniqueId
    {
        public int id { get; set; }
        public DateTime TransactionDate { get; set; }
        public string UniqueTransactionId { get; set; }
     
    }
}
