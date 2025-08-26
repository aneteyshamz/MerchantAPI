using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;


namespace MerchantAPI.Context
{
    public class DapperContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;
        private readonly string _getSalt;
        public DapperContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("SqlConnection");
            _getSalt = _configuration.GetSection("AppSettings").GetSection("Salt").Value;
        }
        public IDbConnection CreateConnection()
            => new SqlConnection(_connectionString);
      
            
        public string GetSecret()
        {
            
            var sec = _configuration.GetSection("AppSettings").GetSection("Secret").Value;
            return sec;
        }

        public string GetPaySecret()
        {

            var sec = _configuration.GetSection("AppSettings").GetSection("PaySecret").Value;
            return sec;
        }

        public string GetPayApI()
        {
            var payapi = _configuration.GetSection("AppSettings").GetSection("payApi").Value;
            return payapi;
        }

        public string GetPayApIKey()
        {
            var apikey = _configuration.GetSection("AppSettings").GetSection("apiKey").Value;
            return apikey;
        }

        public string GetSMSApi()
        {
            var apikey = _configuration.GetSection("AppSettings").GetSection("smsApi").Value;
            return apikey;
        }
        public string GetSMSApIKey()
        {
            var apikey = _configuration.GetSection("AppSettings").GetSection("smsKey").Value;
            return apikey;
        }

        public string GetPayApISecret()
        {
            var apisec = _configuration.GetSection("AppSettings").GetSection("apiSecret").Value;
            return apisec;
        }

        public string GetSalt()
        {

            var salt = _getSalt;
            return salt;
        }
    }
}
