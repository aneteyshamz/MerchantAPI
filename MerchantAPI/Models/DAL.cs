using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MerchantAPI.Models
{
    public class DAL
    {
    }
    public class User
    {
        public string id { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public int is_active { get; set; }
        public string role { get; set; }
        public string merchantid { get; set; }
        public string isMerchant { get; set; }

        public string message { get; set; }
        public string token { get; set; }

        public string status { get; set; }
        public bool success { get; set; }
    }
    public class Customer
    {
        public string id { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public string digital_address { get; set; }
        public string mobile { get; set; }
        public int is_active { get; set; }
    }

    public class Transact
    {
        public string id { get; set; }
        public string custid { get; set; }
        public string transid { get; set; }
        public string trans_date { get; set; }
        public string payment_mode { get; set; }
        public string trans_status { get; set; }
        public string agentid { get; set; }

    }
    public  class Response
    {
        public string status { get; set; }
        public string message { get; set; }
        public string code { get; set; }
    }
    public class CountrySearchDto
    {
        [StringLength(3)]
        public string CountryCode { get; set; }

        [StringLength(100)]
        public string CountryName { get; set; }

        [StringLength(10)]
        public string SearchType { get; set; } = "CODE"; // CODE, ALL, NAME

        [StringLength(20)]
        public string SortBy { get; set; } = "Country"; // Country, Alpha2, Alpha3

        [StringLength(4)]
        public string SortDirection { get; set; } = "ASC"; // ASC, DESC
    }

    public class CountryResponseDto
    {
        public string CountryName { get; set; }
        public string Alpha2 { get; set; }
        public string Alpha3 { get; set; }
        public string DisplayName => $"{CountryName} ({Alpha2})";
    }

    public class CountryCodeValidationDto
    {
        [Required]
        [StringLength(3)]
        public string Code { get; set; }
    }

    public class Country
    {
        [Required]
        [StringLength(100)]
        public string CountryName { get; set; }

        [Required]
        [StringLength(2)]
        public string Alpha2 { get; set; }

        [Required]
        [StringLength(3)]
        public string Alpha3 { get; set; }
    }

    public class CountrySearchResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public List<Country> Countries { get; set; } = new List<Country>();
        public int TotalCount { get; set; }
    }
    public class Payment
    {
        public string merchantid { get; set; }
        public string merchantcode { get; set; }
        public float amount { get; set; }
        public string customer { get; set; }
        public string description { get; set; }
        public string transactionid { get; set; }
        public string signature { get; set; }

    }

    public class SMS
    {
        public string recipient { get; set; }
        public string sender_id { get; set; }
        public string message { get; set; }
    }

    public class TokenRes
    {
        public string Status { get; set; }
        public string TokenId { get; set; }
        public string Message { get; set; }
    }
}
