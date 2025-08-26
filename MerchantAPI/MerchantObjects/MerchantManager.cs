using MerchantAPI.AdminObjects;
using MerchantAPI.DataObjects;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MerchantAPI.MerchantObjects
{
    public class MerchantManager
    {
        DataManager data = new DataManager();
        public FundingObjects GetFunds(int ieng, int clientid)
        {

            FundingObjects resp = new FundingObjects();
            resp = data.GetFunding(ieng, clientid);
            return resp;

        }

        public async Task<IEnumerable<Transaction>> GetTransactions(int ieng, int clientid, int pageNumber, int pageSize)
        {

          //new FundingObjects();
           return  await  data.GetTransactions(ieng, clientid,pageNumber,pageSize);
            

        }

    }
}
