using MerchantAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace MerchantAPI.Repo
{
    public interface IRepo
    {
        public Task<IEnumerable<User>> GetUser();
        public string GetPaySecret();
        public void ErrorLog(string strMessage);
        public  Task<Models.Response> CallBack(Models.Response resp);
        public object CustLookup(string cus);
        public Task<Models.Response> GetToken(Payment pay);
        public string GetHashedPassword(string password);
        public User Login(string uname);
        public string GetPassword(string uname);
        public User auth(string uname, string password);

    }
}
