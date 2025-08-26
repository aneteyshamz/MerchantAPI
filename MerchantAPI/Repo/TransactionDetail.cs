using System;

namespace MerchantAPI.Repo
{
    public class TransactionDetail
    {
   
            public int Id { get; set; }
            public string SenderFirstName { get; set; }
            public string SenderLastName { get; set; }
            public string SenderMiddleName { get; set; }
            public string SenderAddress { get; set; }
            public string SenderGender { get; set; }
            public string SenderCity { get; set; }
            public string SenderState { get; set; }
            public string SenderZipCode { get; set; }
            public string SenderCountry { get; set; }
            public string SenderMobile { get; set; }
            public string SenderNationality { get; set; }
            public string SenderIdType { get; set; }
            public string SenderIdNumber { get; set; }
            public string SenderIssueCountry { get; set; }
            public string SenderIdIssueDate { get; set; }
            public string SenderIdExpiryDate { get; set; }
            public string SenderDoB { get; set; }
            public string SenderOccupation { get; set; }
            public string SenderSourceOfFunds { get; set; }
            public string SenderEmail { get; set; }
            public string PurposeOfRemittance { get; set; }
            public string ReceiverFirstName { get; set; }
            public string ReceiverLastName { get; set; }
            public string ReceiverMiddleName { get; set; }
            public string ReceiverAddress { get; set; }
            public string ReceiverCity { get; set; }
            public string ReceiverState { get; set; }
            public string ReceiverContactNumber { get; set; }
            public string ReceiverCountry { get; set; }
            public string ReceiverIdType { get; set; }
            public string ReceiverIdNumber { get; set; }
            public string ReceiverIdExpiry { get; set; }
            public string ReceiverDoB { get; set; }
            public decimal TransferAmount { get; set; }
            public string RemitCurrency { get; set; }
            public string PayOutCurrency { get; set; }
            public string BankName { get; set; }
            public string BankBranchName { get; set; }
            public string BankBranchCode { get; set; }
            public string BankAccountNumber { get; set; }
            public string SwiftCode { get; set; }
            public string TransactionId { get; set; }
            public string MerchantId { get; set; }
        
    

}
}
