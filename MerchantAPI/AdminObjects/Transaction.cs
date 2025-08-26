using System;

namespace MerchantAPI.AdminObjects
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public string ThirdPartyInvoice { get; set; }
        public string TransactionType { get; set; }
        public string ChannelUsed { get; set; }
        public string ChannelTransactionId { get; set; }
        public Guid App { get; set; }
        public decimal PayoutAmount { get; set; }
        public decimal UsdAmount { get; set; }
        public decimal Principal { get; set; }
        public decimal FX { get; set; }
        public decimal TransactionFee { get; set; }
        public decimal ClosingBalance { get; set; }
        public decimal OpeningBalance { get; set; }
        public string ReceiverContact { get; set; }
        public string TransactionStatus { get; set; }
        public DateTime TransactionDate { get; set; }
        public string ClientName { get; set; }
        public string AppName { get; set; }
        public int TotalCount { get; set; }  // For pagination
        public float TotalCreditAmount { get; set; }  // For pagination
        public float TotalDebitAmount { get; set; }  // For pagination
        public int ClientId { get; set; }
    }
}
