namespace MerchantAPI.AdminObjects
{
    public class SettlementRequest
    {
          public int type {  get; set; }
        public string clientId { get; set; }
        public float amount { get; set; }
        public string bankAccount { get; set; }
        public string bankName { get; set; }
        public string swiftCode { get; set; }
        public string approver { get; set; }

        public int transId { get; set; }
    }

    public class FundingRequest
    {
        public int type { get; set; }
        public string clientId { get; set; }
        public float amount { get; set; }
        public string bankAccount { get; set; }
        public string bankName { get; set; }
        public string reference { get; set; }
        public string approver { get; set; }

        public int transId { get; set; }
    }
}
