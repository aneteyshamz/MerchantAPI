using System;

namespace MerchantAPI.AdminObjects
{
    public class ConsolidatedDto
    {
        
            public int ClientId { get; set; }
            public string ClientName { get; set; }
            public int TransactionId { get; set; }
            public string InvoiceNo { get; set; }
            public int ServiceRequested { get; set; }
            public string ChannelUsed { get; set; }
            public string TransactionType { get; set; }
            public decimal? TransactionAmount { get; set; }
            public DateTime? TransactionStarted { get; set; }
            public DateTime? TransactionEnded { get; set; }
            public int WalletEntryId { get; set; }
            public string WalletService { get; set; }
            public string WalletTransactionType { get; set; }
            public decimal WalletTransactionAmount { get; set; }
            public decimal OpeningBalance { get; set; }
            public decimal ClosingBalance { get; set; }
            public DateTime WalletTransactionDate { get; set; }
            public int DisbursementEntryId { get; set; }
            public string DisbursementService { get; set; }
            public decimal DisbursementBalance { get; set; }
            public DateTime DisbursementLastUpdated { get; set; }
        }
    }

