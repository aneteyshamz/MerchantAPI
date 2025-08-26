using MerchantAPI.Repo;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
//using System.Web.Http.Cors;
using Microsoft.AspNetCore.Cors;
using MerchantAPI.AdminObjects;
using MerchantAPI.DataObjects;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;
//using System.Web.Http.Cors;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MerchantAPI.Controllers
{
    [EnableCors("MyPolicy")]
    [Route("api/[controller]")]
    [ApiController]
    public class MerchantController : ControllerBase
    {

        internal readonly IRepo _repo;
        private readonly TransactionContext _context;
        //Repository _repo = new Repository();
        public MerchantController(IRepo repo)
        {
            _repo = repo;
        }
     




        /*  [HttpGet]
          public async Task<IActionResult> GetUsers()
          {
              try
              {
                  var companies = await _repo.GetUser();
                  return Ok(User);
              }
              catch (Exception ex)
              {
                  //log error
                  return StatusCode(500, ex.Message);
              }
          }*/

        // GET: api/<TransactController>
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            try
            {
                var result = await _repo.GetUser();
                if (result == null)
                    return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                //log error
                return StatusCode(500, ex.Message);
            }
        }

        // GET: api/Login
        [HttpGet("login")]
        public IActionResult auth(string uname, string password)
        {
            try
            {
                var result =  _repo.auth(uname,password);
                if (result == null)
                    return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                //log error
                return StatusCode(500, ex.Message);
            }
        }

        [Route("commissions")]
        [HttpPost]

        public IActionResult Charges([FromBody] CommissionsObject req)
        {
            AdminManager admin = new AdminManager();
            try
            {
                var result = admin.Commissions(req);
                if (result == null)
                    return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                //log error
                return StatusCode(500, ex.Message);
            }
        }
        [Route("transactions")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactions(
        int ieng, int clientId, int pageNumber, int pageSize, 
        string selectedMerchant = null, string selectedTransactionType = null, string selectedType = null,
        DateTime? startDate = null, DateTime? endDate = null)
        {
            DataManager data = new DataManager();
            //var offset = (pageNumber - 1) * pageSize;
            var (transactions, totalCount) = await data.GetTransactionsAsync(
                        pageNumber, pageSize, clientId, ieng, selectedMerchant, selectedTransactionType, selectedType, startDate, endDate);

            return Ok(new { Data = transactions, TotalCount = totalCount });
            /*MerchantManager merch = new MerchantManager();
            
            var response = await merch.GetTransactions(ieng, clientId, pageNumber, pageSize);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);*/
        }


        [Route("transactionDetails")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransactionDetail>>> GetTransactionsDetails(
        int transid)
        {
            DataManager data = new DataManager();
            //var offset = (pageNumber - 1) * pageSize;
            var transactionsDet = await data.GetRemittance(transid);
                       
            return Ok(transactionsDet);
            /*MerchantManager merch = new MerchantManager();
            
            var response = await merch.GetTransactions(ieng, clientId, pageNumber, pageSize);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);*/
        }


        [Route("transact")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransactionDetail>>> GetRemittances([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string merchantId = null, [FromQuery] int ieng = 1)
        {
            DataManager data = new DataManager();
            var remittances = await data.GetTransactionDetails(pageNumber, pageSize, merchantId,ieng);
            return Ok(remittances);
        }

        // GET: api/Remittance/5


        // GET: api/Login


        // GET: api/Login


        // POST: api/CallBack



        // GET api/<TransactController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<TransactController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<TransactController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<TransactController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
