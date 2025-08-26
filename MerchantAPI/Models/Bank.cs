using System;
using System.ComponentModel.DataAnnotations;

namespace MerchantAPI.Models
{
    public class Bank
    {
        public int EntryId { get; set; }

        [StringLength(100)]
        public string BankCode { get; set; }

        [StringLength(100)]
        public string BankName { get; set; }

        [StringLength(20)]
        public string DeliveryTime { get; set; }

        public double? BankLimit { get; set; }

        [StringLength(10)]
        public string CurrencyCode { get; set; }

        [StringLength(1)]
        public string IsActive { get; set; }

        [StringLength(50)]
        public string CountryCode { get; set; }
        [StringLength(50)]
        public string Provider { get; set; }
    }
}