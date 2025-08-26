using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using MerchantAPI.Models;
using MerchantAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace MerchantAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BanksController : ControllerBase
    {
        private readonly BankManager _bankManager;
        

        public BanksController(BankManager bankManager)
        {
            _bankManager = bankManager;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bank>>> GetAllBanks()
        {
            try
            {
                var banks = await _bankManager.GetAllBanks();
                return Ok(banks);
            }
                catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/Banks/all/{countryCode}
        [HttpGet("all/{countryCode}")]
        public async Task<ActionResult<IEnumerable<Bank>>> GetAllBanksByCountry(string countryCode)
        {
            try
            {
                var banks = await _bankManager.GetAllBanksByCountry(countryCode);
                return Ok(banks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/Banks/active/{countryCode}
        [HttpGet("active/{countryCode}")]
        public async Task<ActionResult<IEnumerable<Bank>>> GetActiveBanks(string countryCode)
        {
            try
            {
                var banks = await _bankManager.GetActiveBanks(countryCode);
                return Ok(banks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PATCH: api/Banks/activate/{id}
        [HttpPatch("activate/{id}")]
        public async Task<ActionResult<Bank>> ActivateBank(int id)
        {
            try
            {
                var bank = await _bankManager.ActivateBank(id);
                if (bank == null)
                {
                    return NotFound($"Bank with ID {id} not found");
                }
                return Ok(bank);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PATCH: api/Banks/deactivate/{id}
        [HttpPatch("deactivate/{id}")]
        public async Task<ActionResult<Bank>> DeactivateBank(int id)
        {
            try
            {
                var bank = await _bankManager.DeactivateBank(id);
                if (bank == null)
                {
                    return NotFound($"Bank with ID {id} not found");
                }
                return Ok(bank);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PUT: api/Banks/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<Bank>> EditBank(int id, [FromBody] BankUpdateModel model)
        {
            try
            {
                var bank = await _bankManager.EditBank(
                    id,
                    model.BankCode,
                    model.BankName,
                    model.DeliveryTime,
                    model.BankLimit,
                    model.CurrencyCode);

                if (bank == null)
                {
                    return NotFound($"Bank with ID {id} not found");
                }
                return Ok(bank);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }

    // Model for updating bank details
    public class BankUpdateModel
    {
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string DeliveryTime { get; set; }
        public double? BankLimit { get; set; }
        public string CurrencyCode { get; set; }
    }
}