namespace MerchantAPI.Utilities
{
    public class Response
    {
        public string StatusCode { get; set; }

        public string Message { get; set; }

        public string TransactionId { get; set; }

        public string InvoiceNo { get; set; }
    }
}