using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NLog;
using System.Threading.Tasks;
using System;
using MerchantAPI.DataObjects;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MerchantAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CommissionController : ControllerBase
    {
        private readonly ICommissionService _commissionService;
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();

        public CommissionController(ICommissionService commissionService)
        {
            _commissionService = commissionService ?? throw new ArgumentNullException(nameof(commissionService));
        }

        [HttpPost]
        public async Task<IActionResult> CreateCommission([FromBody] CommissionCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _commissionService.CreateCommissionAsync(dto);

                if (result.Success)
                {
                    return Ok(result);
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in CreateCommission endpoint");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCommission(int id, [FromBody] CommissionUpdateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != dto.Id)
                {
                    return BadRequest("ID mismatch");
                }

                var includeProvider = !string.IsNullOrWhiteSpace(dto.Provider);
                var result = await _commissionService.UpdateCommissionAsync(dto, includeProvider);

                if (result.Success)
                {
                    return Ok(result);
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in UpdateCommission endpoint for Id: {id}");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }


        [HttpPut("update-by-country")]
        public async Task<IActionResult> UpdateCommissionByCountry([FromBody] CommissionCreateDto request)
        {
            DataManager data = new DataManager();
            try
            {
                Log.Info($"INFO: Updating commission by country. Country: {request.CountryCode}, ClientId: {request.ClientId}, Service: {request.Service}");

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

           
                {
                    var commissionRequest = new CommissionCreateDto
                    {
                        ClientId = request.ClientId,
                        Service = request.Service,
                        Type = "CREDIT", // Following existing pattern
                        Fee = request.Fee,
                        ServiceType = request.ServiceType,
                        CountryCode = request.CountryCode,
                        Provider = request.Provider,
                        LastUpdated = DateTime.UtcNow
                    };

                    var result = await data.UpdateCommissionByCountry(request.CountryCode, request.ClientId, request.Service, commissionRequest);

                    if (result.Success)
                    {
                        Log.Info($"INFO: Commission updated by country successfully. Country: {request.CountryCode}, Rows affected: {result.RowsAffected}");
                        return Ok(new Response
                        {
                            StatusCode = "200",
                            Message = $"Commission updated successfully for {request.CountryCode}",
                            TransactionId = result.RowsAffected.ToString(),
                            InvoiceNo = $"UPDC_{request.CountryCode}_{DateTime.UtcNow:yyyyMMddHHmmss}",
                            OperatorType = request.CountryCode
                        });
                    }
                    else
                    {
                        Log.Warn($"WARN: No commission records updated for Country: {request.CountryCode}: {result.Message}");
                        return Ok(new Response
                        {
                            StatusCode = "300",
                            Message = result.Message,
                            TransactionId = "0",
                            InvoiceNo = $"UPDC_{request.CountryCode}_{DateTime.UtcNow:yyyyMMddHHmmss}",
                            OperatorType = request.CountryCode
                        });
                    }
                }

                return Unauthorized(new Response
                {
                    StatusCode = "401",
                    Message = "Invalid API key",
                    TransactionId = null
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"ERROR: Exception in UpdateCommissionByCountry for Country: {request.CountryCode}");
                return StatusCode(500, new Response
                {
                    StatusCode = "500",
                    Message = "Internal server error",
                    TransactionId = null
                });
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCommission(int id)
        {
            try
            {
                var commission = await _commissionService.GetCommissionByIdAsync(id);

                if (commission == null)
                {
                    return NotFound();
                }

                return Ok(commission);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in GetCommission endpoint for Id: {id}");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpGet("client/{clientId}")]
        public async Task<IActionResult> GetCommissionsByClient(int clientId)
        {
            try
            {
                var commissions = await _commissionService.GetCommissionsByClientIdAsync(clientId);
                return Ok(commissions);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in GetCommissionsByClient endpoint for ClientId: {clientId}");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpGet("servicetype/{serviceType}")]
        public async Task<IActionResult> GetCommissionsByServiceType(string serviceType)
        {
            try
            {
                var commissions = await _commissionService.GetCommissionsByServiceTypeAsync(serviceType);
                return Ok(commissions);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in GetCommissionsByServiceType endpoint for ServiceType: {serviceType}");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        [HttpGet("collection/client/{clientId}")]
        public async Task<IActionResult> GetCollectionByClient(int clientId)
        {
            try
            {
                var collection = await _commissionService.GetCollectionByClientIdAsync(clientId);

                if (collection == null)
                {
                    return NotFound();
                }

                return Ok(collection);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in GetCollectionByClient endpoint for ClientId: {clientId}");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

   
     
        // NEW PAGINATION ENDPOINTS

        /// <summary>
        /// Get paginated commissions for grid display with filtering and sorting
        /// </summary>
        /// <param name="filter">Filter and pagination parameters</param>
        /// <returns>Paginated commission data</returns>
        [HttpGet("paginated")]
        public async Task<IActionResult> GetCommissionsPaginated([FromQuery] CommissionFilterDto filter)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _commissionService.GetCommissionsPaginatedAsync(filter);

                // Add response headers for pagination metadata
                Response.Headers.Add("X-Total-Count", result.Pagination.TotalRecords.ToString());
                Response.Headers.Add("X-Total-Pages", result.Pagination.TotalPages.ToString());
                Response.Headers.Add("X-Current-Page", result.Pagination.CurrentPage.ToString());
                Response.Headers.Add("X-Page-Size", result.Pagination.PageSize.ToString());

                return Ok(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetCommissionsPaginated endpoint");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get commission summary statistics for dashboard
        /// </summary>
        /// <returns>Commission summary data</returns>
        [HttpGet("summary")]
        public async Task<IActionResult> GetCommissionSummary()
        {
            try
            {
                var result = await _commissionService.GetCommissionSummaryAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetCommissionSummary endpoint");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get distinct service types for filter dropdown
        /// </summary>
        /// <returns>List of service types</returns>
        [HttpGet("service-types")]
        public async Task<IActionResult> GetServiceTypes()
        {
            try
            {
                var result = await _commissionService.GetDistinctServiceTypesAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetServiceTypes endpoint");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get distinct providers for filter dropdown
        /// </summary>
        /// <returns>List of providers</returns>
        [HttpGet("providers")]
        public async Task<IActionResult> GetProviders()
        {
            try
            {
                var result = await _commissionService.GetDistinctProvidersAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetProviders endpoint");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        /// <summary>
        /// Get distinct country codes for filter dropdown
        /// </summary>
        /// <returns>List of country codes</returns>
        [HttpGet("country-codes")]
        public async Task<IActionResult> GetCountryCodes()
        {
            try
            {
                var result = await _commissionService.GetDistinctCountryCodesAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in GetCountryCodes endpoint");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }

        /// <summary>
        /// Export commissions to CSV
        /// </summary>
        /// <param name="filter">Filter parameters</param>
        /// <returns>CSV file</returns>
        [HttpGet("export/csv")]
        public async Task<IActionResult> ExportCommissionsToCsv([FromQuery] CommissionFilterDto filter)
        {
            try
            {
                // Set large page size to get all records for export
                filter.PageSize = 50000;
                filter.PageNumber = 1;

                var result = await _commissionService.GetCommissionsPaginatedAsync(filter);

                var csv = GenerateCsv(result.Data);
                var fileName = $"commissions-export-{DateTime.Now:yyyyMMdd-HHmmss}.csv";

                return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", fileName);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error in ExportCommissionsToCsv endpoint");
                return StatusCode(500, new { Message = "Internal server error" });
            }
        }
        // Helper method for CSV generation
        private string GenerateCsv(System.Collections.Generic.List<CommissionGridDto> commissions)
        {
            var csv = new System.Text.StringBuilder();

            // Add header
            csv.AppendLine("Entry ID,Client ID,Client Name,Service,Type,Fee,Service Type,Last Updated,Country Code,Provider");

            // Add data rows
            foreach (var commission in commissions)
            {
                csv.AppendLine($"{commission.EntryId}," +
                              $"{commission.ClientId}," +
                              $"\"{commission.ClientName}\"," +
                              $"\"{commission.Service}\"," +
                              $"\"{commission.Type}\"," +
                              $"{commission.Fee}," +
                              $"\"{commission.ServiceType}\"," +
                              $"{commission.LastUpdated:yyyy-MM-dd HH:mm:ss}," +
                              $"\"{commission.CountryCode}\"," +
                              $"\"{commission.Provider}\"");
            }

            return csv.ToString();
        }
    }
}
