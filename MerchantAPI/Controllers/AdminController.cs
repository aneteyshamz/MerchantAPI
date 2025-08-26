using MerchantAPI.AdminObjects;
using MerchantAPI.DataObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MerchantAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        AdminManager admin = new AdminManager();
        [Route("commissions")]
        [HttpPost]

        public IActionResult Charges([FromBody] CommissionsObject req)
        {
            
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

        [Route("getvalues")]
        [HttpGet]
        public ActionResult Get(int ieng, int cli)
        {
            Object response = "";
            response = admin.GetValues(ieng,cli);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [Route("getfx")]
        [HttpGet]
        public ActionResult GetFX(int ieng,string currency)
        {
            Object response = "";
            response = admin.GetFX(ieng, currency);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }
        [Route("getapps")]
        [HttpGet]
        public ActionResult GetApps(int ieng,int clientid)
        {
            Object response = "";
            response = admin.GetApps(ieng,clientid);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [HttpGet("consolidated-statement")]
        public async Task<ActionResult<IEnumerable<ConsolidatedDto>>> GetConsolidatedStatement(int merchantId, DateTime startDate, DateTime endDate)
        {
            DataManager data = new DataManager();

            var response = data.GetConsolidatedStatment(merchantId,startDate,endDate);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [Route("getacct")]
        [HttpGet]
        public ActionResult GetUsers(int ieng, int clientid)
        {
            Object response = "";
            response = admin.GetUsers(ieng, clientid);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }
        [Route("getfunds")]
        [HttpGet]
        public ActionResult GetFunds(int ieng, int clientid)
        {
            Object response = "";
            response = admin.GetFunds(ieng, clientid);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [Route("merchants")]
        [HttpPost]

        public IActionResult AddMerchant([FromBody] MerchantObject req)
        {

            try
            {
                var result = admin.AddMerchant(req);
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

        [Route("addfx")]
        [HttpPost]

        public IActionResult AddFx([FromBody] FXRequest req)
        {

            try
            {
                var result = admin.AddFX(req);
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

        [Route("application")]
        [HttpPost]

        public IActionResult AddApplication([FromBody] ApplicationObject req)
        {

            try
            {
                var result = admin.AddApplication(req);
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
        [Route("users")]
        [HttpPost]

        public IActionResult AddUser([FromBody] UserObjects req)
        {

            try
            {
                var result = admin.AddUser(req);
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



        [Route("service")]
        [HttpPost]

        public IActionResult AddService([FromBody] CommissionsObject req)
        {

            try
            {
                var result = admin.AddService(req);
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
        
        [Route("funding")]
        [HttpPost]

        public async Task<IActionResult> AddFunding([FromBody] FundingRequest req)
        {
            if (req == null)
            {
                return BadRequest();
            }

            try
            {
                var result = await admin.AddFunding(req);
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


        [Route("mvfunding")]
        [HttpPost]

        public IActionResult MvFunding([FromBody] SettlementRequest req)
        {

            try
            {
                var result = admin.MoveFunding(req);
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

        [Route("refund")]
        [HttpPost]

        public IActionResult Refund( string tid)
        {

            try
            {
                var result = admin.Refund(tid);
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

        [Route("status")]
        [HttpPost]

        public IActionResult Status(string tid)
        {

            try
            {
                var result = admin.Refund(tid);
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



        private const string BaseUrl = "https://egaprod.ezipay.global/EZGlobalAPI/";
        //private const string BaseUrl = "http://localhost:39839/";

        [Route("getBanks")]
        [HttpPost]
        public async Task<IActionResult> GetBanks([FromBody] string country)
        {
            var client = new RestClient(BaseUrl);
            var request = new RestRequest("api/getBanks", Method.Post);
            request.AddQueryParameter("country", country);

            var response = await client.ExecuteAsync(request);
            if (!response.IsSuccessful)
            {
                return StatusCode((int)response.StatusCode, response.Content);
            }

            return Ok(response.Content);
        }

        [Route("getBanksFL")]
        [HttpPost]
        public async Task<IActionResult> GetBanksFL([FromBody] BankRequestFL requestModel)
        {
            var client = new RestClient(BaseUrl);
            var request = new RestRequest("api/getBanksFL", Method.Post);
            request.AddJsonBody(requestModel);

            var response = await client.ExecuteAsync(request);
            if (!response.IsSuccessful)
            {
                return StatusCode((int)response.StatusCode, response.Content);
            }

            return Ok(response.Content);
        }

        [Route("getBanksLN")]
        [HttpPost]
        public async Task<IActionResult> GetBanksLN([FromBody] BankRequestLN requestModel)
        {
            try
            {
                if (requestModel == null)
                {
                    return BadRequest("Request model cannot be null.");
                }
                if (string.IsNullOrEmpty(requestModel.PaymentMode) || string.IsNullOrEmpty(requestModel.PayCountry) || string.IsNullOrEmpty(requestModel.Currency))
                {
                    return BadRequest("PaymentMode, PayCountry, and Currency are required fields.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
            try
            {
                var client = new RestClient(BaseUrl);
                var request = new RestRequest("api/getBanksLN", Method.Post);
                request.AddQueryParameter("paymentMode", requestModel.PaymentMode);
                request.AddQueryParameter("payCountry", requestModel.PayCountry);
                request.AddQueryParameter("currency", requestModel.Currency);

                try
                {
                    var response = await client.ExecuteAsync(request);
                    if (!response.IsSuccessful)
                    {
                        return StatusCode((int)response.StatusCode, response.Content);
                    }

                    return Ok(response.Content);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, ex.Message);
                }
                

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }

    public class BankRequestFL
    {
        public string Country { get; set; }
        public string Currency { get; set; }
    }

    public class BankRequestLN
    {
        public string PaymentMode { get; set; }
        public string PayCountry { get; set; }
        public string Currency { get; set; }
    }


}

