
using MerchantAPI.Models;
using Microsoft.AspNetCore.Mvc;
using NLog;
using System;
using System.Threading.Tasks;

namespace EZGlobalAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[ApiKeyAuth]
    public class CountryController : ControllerBase
    {
        //private readonly ICountryService _countryService;
        CommissionService _countryService;
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();

        /*public CountryController(ICountryService countryService)
        {
            _countryService = countryService ?? throw new ArgumentNullException(nameof(countryService));
        }*/

        /// <summary>
        /// Search countries with various filters
        /// </summary>
        /// <param name="searchDto">Search parameters</param>
        /// <returns>Country search results</returns>
        [HttpPost("search")]
        public async Task<IActionResult> SearchCountries([FromBody] CountrySearchDto searchDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _countryService.SearchCountriesAsync(searchDto);

                if (result.Success)
                {
                    return Ok(result);
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in SearchCountries endpoint");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get country by Alpha-2 or Alpha-3 code
        /// </summary>
        /// <param name="code">Country code (Alpha-2 or Alpha-3)</param>
        /// <returns>Country information</returns>
        [HttpGet("{code}")]
        public async Task<IActionResult> GetCountryByCode(string code)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(code))
                {
                    return BadRequest(new { Message = "Country code is required" });
                }

                var country = await _countryService.GetCountryByCodeAsync(code);

                if (country == null)
                {
                    return NotFound(new { Message = "Country not found" });
                }

                var response = new CountryResponseDto
                {
                    CountryName = country.CountryName,
                    Alpha2 = country.Alpha2,
                    Alpha3 = country.Alpha3
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in GetCountryByCode endpoint for code: {code}");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get all countries
        /// </summary>
        /// <returns>List of all countries</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCountries()
        {
            try
            {
                var countries = await _countryService.GetAllCountriesAsync();
                return Ok(countries);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetAllCountries endpoint");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        /// <summary>
        /// Search countries by name
        /// </summary>
        /// <param name="name">Country name (partial match)</param>
        /// <returns>Matching countries</returns>
        [HttpGet("search/{name}")]
        public async Task<IActionResult> SearchCountriesByName(string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                {
                    return BadRequest(new { Message = "Country name is required" });
                }

                var countries = await _countryService.SearchCountriesByNameAsync(name);
                return Ok(countries);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in SearchCountriesByName endpoint for name: {name}");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        /// <summary>
        /// Validate if a country code exists
        /// </summary>
        /// <param name="validation">Validation request</param>
        /// <returns>Validation result</returns>
        [HttpPost("validate")]
        public async Task<IActionResult> ValidateCountryCode([FromBody] CountryCodeValidationDto validation)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var isValid = await _countryService.ValidateCountryCodeAsync(validation.Code);

                return Ok(new
                {
                    Code = validation.Code,
                    IsValid = isValid,
                    Message = isValid ? "Valid country code" : "Invalid country code"
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in ValidateCountryCode endpoint for code: {validation?.Code}");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        /// <summary>
        /// Convert country code between Alpha-2 and Alpha-3 formats
        /// </summary>
        /// <param name="fromCode">Source country code</param>
        /// <param name="toFormat">Target format (ALPHA2 or ALPHA3)</param>
        /// <returns>Converted country code</returns>
        [HttpGet("convert/{fromCode}/{toFormat}")]
        public async Task<IActionResult> ConvertCountryCode(string fromCode, string toFormat)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toFormat))
                {
                    return BadRequest(new { Message = "Both source code and target format are required" });
                }

                var convertedCode = await _countryService.ConvertCountryCodeAsync(fromCode, toFormat);

                if (convertedCode == null)
                {
                    return NotFound(new { Message = "Country not found or invalid format" });
                }

                return Ok(new
                {
                    FromCode = fromCode,
                    ToFormat = toFormat,
                    ConvertedCode = convertedCode
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in ConvertCountryCode endpoint from {fromCode} to {toFormat}");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get countries formatted for dropdown lists
        /// </summary>
        /// <returns>Countries sorted by name</returns>
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetCountriesForDropdown()
        {
            try
            {
                var countries = await _countryService.GetCountriesForDropdownAsync();
                return Ok(countries);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetCountriesForDropdown endpoint");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }
    }
}