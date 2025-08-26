using MerchantAPI.Repo;
using MerchantAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MerchantAPI.Models;
using System.Net.Http;
using Microsoft.AspNetCore.Cors;
//using System.Web.Http.Cors;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MerchantAPI.Controllers
{
    [EnableCors("MyPolicy")]
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {

        internal readonly IRepo _repo;
        
        public DashboardController(IRepo repo)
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


        // GET: api/Login
        [HttpGet("clookup")]
        public IActionResult CusLookup(string cusid)
        {
            try
            {
                var result = _repo.CustLookup(cusid);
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
        [HttpPost("initiate")]
        public async Task<IActionResult> getToken([FromBody] Payment pay)
        {
            try
            {
                var result = _repo.GetToken(pay);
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

        // POST: api/CallBack
        [HttpPost("callback")]
        [AllowAnonymous]
        public IActionResult callBack(string provider, string returnUrl)
        {
            var redirectUrl = Url.Action("PaymentCallBack", "Transact", new { ReturnUrl = returnUrl });
                return new ChallengeResult(provider);

        }

        // POST: api/PaymentCallback
        [HttpPost("PaymentCallback")]
        [AllowAnonymous]
        public async Task<IActionResult> PaymentCallBack([FromBody] Models.Response res)
        {
            var result = await _repo.CallBack(res);
            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);

        }
       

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
