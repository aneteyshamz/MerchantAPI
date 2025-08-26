using Dapper;
using MerchantAPI.Services;
using MerchantAPI.Utilities;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System;

using System.Linq;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using NLog;
using MerchantAPI.Models;
using MerchantAPI.DataObjects;

namespace MerchantAPI.Services
{
    public interface ICommissionRepository
    {
        Task<CommissionResponseDto> CreateCommissionAsync(CommissionCreateDto dto);
        Task<CommissionResponseDto> UpdateCommissionAsync(CommissionUpdateDto dto, bool includeProvider = false);
        Task<Commission> GetCommissionByIdAsync(int id);
        Task<List<Commission>> GetCommissionsByClientIdAsync(int clientId);
        Task<List<Commission>> GetCommissionsByServiceTypeAsync(string serviceType);
        Task<bool> CommissionExistsAsync(int clientId, string service, string countryCode);
        Task<Collection> GetCollectionByClientIdAsync(int clientId);
        Task<PaginatedResultDto<CommissionGridDto>> GetCommissionsPaginatedAsync(CommissionFilterDto filter);
        Task<CommissionSummaryDto> GetCommissionSummaryAsync();
        Task<List<string>> GetDistinctServiceTypesAsync();
        Task<List<string>> GetDistinctProvidersAsync();
        Task<List<string>> GetDistinctCountryCodesAsync();
    }
}

// DataAccess/CommissionRepository.cs


    public class CommissionRepository : ICommissionRepository
    {
        private readonly string _connectionString;
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();

        public CommissionRepository()
        {
            _connectionString = ConfigManager.AppSetting["ConnectionStrings:SqlConnection"];
        }

        public async Task<CommissionResponseDto> CreateCommissionAsync(CommissionCreateDto dto)
        {
            try
            {
                Log.Info($"Creating commission for ClientId: {dto.ClientId}, Service: {dto.Service}");

                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@ieng", (int)CommissionOperationType.Insert, DbType.Int32);
                parameters.Add("@Id", null, DbType.Int32);
                parameters.Add("@clientid", dto.ClientId, DbType.Int32);
                parameters.Add("@service", dto.Service, DbType.String, size: 50);
                parameters.Add("@type", dto.Type, DbType.String, size: 50);
                parameters.Add("@fee", dto.Fee, DbType.Double);
                parameters.Add("@servicetype", dto.ServiceType, DbType.String, size: 50);
                parameters.Add("@lastupdated", dto.LastUpdated, DbType.Date);
                parameters.Add("@countrycode", dto.CountryCode, DbType.AnsiStringFixedLength, size: 3);
                parameters.Add("@provider", dto.Provider, DbType.AnsiStringFixedLength, size: 3);

                var result = await connection.QueryFirstOrDefaultAsync<CommissionResponseDto>(
                    "[dbo].[SP_INS_UPD_COMMISSIONS]",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 30
                );

                Log.Info($"Commission creation result: {result?.Success}, Message: {result?.Message}");
                return result ?? new CommissionResponseDto { Success = false, Message = "No response from database" };
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error creating commission for ClientId: {dto.ClientId}");
                return new CommissionResponseDto
                {
                    Success = false,
                    Message = $"Database error: {ex.Message}"
                };
            }
        }

        public async Task<CommissionResponseDto> UpdateCommissionAsync(CommissionUpdateDto dto, bool includeProvider = false)
        {
            try
            {
                var operationType = includeProvider ? CommissionOperationType.UpdateWithProvider : CommissionOperationType.UpdateWithoutProvider;
                Log.Info($"Updating commission Id: {dto.Id}, Operation: {operationType}");

                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@ieng", (int)operationType, DbType.Int32);
                parameters.Add("@Id", dto.Id, DbType.Int32);
                parameters.Add("@clientid", dto.ClientId, DbType.Int32);
                parameters.Add("@service", string.Empty, DbType.String, size: 50); // Not used in updates
                parameters.Add("@type", string.Empty, DbType.String, size: 50); // Not used in updates
                parameters.Add("@fee", dto.Fee, DbType.Double);
                parameters.Add("@servicetype", dto.ServiceType, DbType.String, size: 50);
                parameters.Add("@lastupdated", dto.LastUpdated, DbType.Date);
                parameters.Add("@countrycode", string.Empty, DbType.AnsiStringFixedLength, size: 3); // Not used in updates
                parameters.Add("@provider", dto.Provider ?? string.Empty, DbType.AnsiStringFixedLength, size: 3);

                var result = await connection.QueryFirstOrDefaultAsync<CommissionResponseDto>(
                    "[dbo].[SP_INS_UPD_COMMISSIONS]",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 30
                );

                Log.Info($"Commission update result: {result?.Success}, Message: {result?.Message}");
                return result ?? new CommissionResponseDto { Success = false, Message = "No response from database" };
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error updating commission Id: {dto.Id}");
                return new CommissionResponseDto
                {
                    Success = false,
                    Message = $"Database error: {ex.Message}"
                };
            }
        }

        public async Task<Commission> GetCommissionByIdAsync(int id)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var sql = @"
                    SELECT EntryId, ClientId, Service, Type, Fee, ServiceType, 
                           LastUpdated, CountryCode, Provider
                    FROM [dbo].[Commissions] 
                    WHERE EntryId = @Id";

                var result = await connection.QueryFirstOrDefaultAsync<Commission>(sql, new { Id = id });
                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error retrieving commission by Id: {id}");
                return null;
            }
        }

        public async Task<List<Commission>> GetCommissionsByClientIdAsync(int clientId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var sql = @"
                    SELECT EntryId, ClientId, Service, Type, Fee, ServiceType, 
                           LastUpdated, CountryCode, Provider
                    FROM [dbo].[Commissions] 
                    WHERE ClientId = @ClientId
                    ORDER BY LastUpdated DESC";

                var result = await connection.QueryAsync<Commission>(sql, new { ClientId = clientId });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error retrieving commissions for ClientId: {clientId}");
                return new List<Commission>();
            }
        }

        public async Task<List<Commission>> GetCommissionsByServiceTypeAsync(string serviceType)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var sql = @"
                    SELECT EntryId, ClientId, Service, Type, Fee, ServiceType, 
                           LastUpdated, CountryCode, Provider
                    FROM [dbo].[Commissions] 
                    WHERE ServiceType = @ServiceType
                    ORDER BY LastUpdated DESC";

                var result = await connection.QueryAsync<Commission>(sql, new { ServiceType = serviceType });
                return result.ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error retrieving commissions for ServiceType: {serviceType}");
                return new List<Commission>();
            }
        }

        public async Task<bool> CommissionExistsAsync(int clientId, string service, string countryCode)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var sql = @"
                    SELECT COUNT(1)
                    FROM [dbo].[Commissions] 
                    WHERE ClientId = @ClientId AND Service = @Service AND CountryCode = @CountryCode";

                var count = await connection.QuerySingleAsync<int>(sql, new
                {
                    ClientId = clientId,
                    Service = service,
                    CountryCode = countryCode
                });

                return count > 0;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error checking commission existence for ClientId: {clientId}");
                return false;
            }
        }

        public async Task<Collection> GetCollectionByClientIdAsync(int clientId)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                await connection.OpenAsync();

                var sql = @"
                    SELECT Id, ClientId, Service, Balance, LastUpdated, Provider
                    FROM [dbo].[Collections] 
                    WHERE ClientId = @ClientId";

                var result = await connection.QueryFirstOrDefaultAsync<Collection>(sql, new { ClientId = clientId });
                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error retrieving collection for ClientId: {clientId}");
                return null;
            }
        }
    public async Task<PaginatedResultDto<CommissionGridDto>> GetCommissionsPaginatedAsync(CommissionFilterDto filter)
    {
        try
        {
            Log.Info($"Getting paginated commissions - Page: {filter.PageNumber}, Size: {filter.PageSize}");

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@PageNumber", filter.PageNumber, DbType.Int32);
            parameters.Add("@PageSize", filter.PageSize, DbType.Int32);
            parameters.Add("@SortColumn", filter.SortColumn, DbType.String, size: 50);
            parameters.Add("@SortDirection", filter.SortDirection.ToString(), DbType.String, size: 4);
            parameters.Add("@SearchTerm", filter.SearchTerm, DbType.String, size: 100);
            parameters.Add("@ClientId", filter.ClientId, DbType.Int32);
            parameters.Add("@ServiceType", filter.ServiceType, DbType.String, size: 50);
            parameters.Add("@CountryCode", filter.CountryCode, DbType.AnsiStringFixedLength, size: 3);
            parameters.Add("@Provider", filter.Provider, DbType.AnsiStringFixedLength, size: 3);
            parameters.Add("@DateFrom", filter.DateFrom, DbType.Date);
            parameters.Add("@DateTo", filter.DateTo, DbType.Date);

            var results = await connection.QueryAsync<CommissionGridResultDto>(
                "[dbo].[SP_GET_COMMISSIONS_PAGINATED]",
                parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 60
            );

            var resultList = results.ToList();
            var firstResult = resultList.FirstOrDefault();

            var paginatedResult = new PaginatedResultDto<CommissionGridDto>
            {
                Data = resultList.Select(r => new CommissionGridDto
                {
                    EntryId = r.EntryId,
                    ClientId = r.ClientId,
                    ClientName = r.ClientName ?? "Unknown Client",
                    Service = r.Service,
                    Type = r.Type,
                    Fee = r.Fee,
                    ServiceType = r.ServiceType,
                    LastUpdated = r.LastUpdated,
                    CountryCode = r.CountryCode,
                    Provider = r.Provider
                }).ToList(),
                Pagination = new PaginationMetadata
                {
                    CurrentPage = firstResult?.CurrentPage ?? filter.PageNumber,
                    PageSize = firstResult?.PageSize ?? filter.PageSize,
                    TotalRecords = firstResult?.TotalRecords ?? 0,
                    TotalPages = firstResult?.TotalPages ?? 0
                }
            };

            Log.Info($"Retrieved {paginatedResult.Data.Count} commissions out of {paginatedResult.Pagination.TotalRecords} total");
            return paginatedResult;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error getting paginated commissions");
            return new PaginatedResultDto<CommissionGridDto>();
        }
    }

    public async Task<CommissionSummaryDto> GetCommissionSummaryAsync()
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                    SELECT 
                        COUNT(*) as TotalCommissions,
                        ISNULL(SUM(Fee), 0) as TotalFees,
                        COUNT(DISTINCT ClientId) as ActiveClients,
                        MAX(LastUpdated) as LastUpdate
                    FROM [dbo].[Commissions];

                    SELECT TOP 1 ServiceType, COUNT(*) as Count
                    FROM [dbo].[Commissions]
                    GROUP BY ServiceType
                    ORDER BY COUNT(*) DESC;

                    SELECT TOP 1 Provider, COUNT(*) as Count
                    FROM [dbo].[Commissions]
                    GROUP BY Provider
                    ORDER BY COUNT(*) DESC;";

            using var multi = await connection.QueryMultipleAsync(sql);

            var summary = await multi.ReadFirstOrDefaultAsync<CommissionSummaryDto>();
            var topServiceType = await multi.ReadFirstOrDefaultAsync<dynamic>();
            var topProvider = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (summary != null)
            {
                summary.TopServiceType = topServiceType?.ServiceType ?? "N/A";
                summary.TopProvider = topProvider?.Provider ?? "N/A";
            }

            return summary ?? new CommissionSummaryDto();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error getting commission summary");
            return new CommissionSummaryDto();
        }
    }

    public async Task<List<string>> GetDistinctServiceTypesAsync()
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                    SELECT DISTINCT ServiceType 
                    FROM [dbo].[Commissions] 
                    WHERE ServiceType IS NOT NULL 
                    ORDER BY ServiceType";

            var result = await connection.QueryAsync<string>(sql);
            return result.ToList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error getting distinct service types");
            return new List<string>();
        }
    }

    public async Task<List<string>> GetDistinctProvidersAsync()
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                    SELECT DISTINCT Provider 
                    FROM [dbo].[Commissions] 
                    WHERE Provider IS NOT NULL 
                    ORDER BY Provider";

            var result = await connection.QueryAsync<string>(sql);
            return result.ToList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error getting distinct providers");
            return new List<string>();
        }
    }

    public async Task<List<string>> GetDistinctCountryCodesAsync()
    {
        try
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                    SELECT DISTINCT CountryCode 
                    FROM [dbo].[Commissions] 
                    WHERE CountryCode IS NOT NULL 
                    ORDER BY CountryCode";

            var result = await connection.QueryAsync<string>(sql);
            return result.ToList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error getting distinct country codes");
            return new List<string>();
        }
    }

    // Internal DTO for mapping stored procedure results
    internal class CommissionGridResultDto : CommissionGridDto
    {
        public int TotalRecords { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}
    


// Services/ICommissionService.cs


    public interface ICommissionService
    {
        Task<CommissionResponseDto> CreateCommissionAsync(CommissionCreateDto dto);
        Task<CommissionResponseDto> UpdateCommissionAsync(CommissionUpdateDto dto, bool includeProvider = false);
        Task<Commission> GetCommissionByIdAsync(int id);
        Task<List<Commission>> GetCommissionsByClientIdAsync(int clientId);
        Task<List<Commission>> GetCommissionsByServiceTypeAsync(string serviceType);
        Task<bool> ValidateCommissionDataAsync(CommissionCreateDto dto);
        Task<Collection> GetCollectionByClientIdAsync(int clientId);

    Task<PaginatedResultDto<CommissionGridDto>> GetCommissionsPaginatedAsync(CommissionFilterDto filter);
    Task<CommissionSummaryDto> GetCommissionSummaryAsync();
    Task<List<string>> GetDistinctServiceTypesAsync();
    Task<List<string>> GetDistinctProvidersAsync();
    Task<List<string>> GetDistinctCountryCodesAsync();
    Task<bool> ValidateFilterAsync(CommissionFilterDto filter);

}


// Services/CommissionService.cs

    public class CommissionService : ICommissionService
    {
        private readonly ICommissionRepository _commissionRepository;
        private static readonly Logger Log = LogManager.GetCurrentClassLogger();

        public CommissionService(ICommissionRepository commissionRepository)
        {
            _commissionRepository = commissionRepository ?? throw new ArgumentNullException(nameof(commissionRepository));
        }

        public async Task<CommissionResponseDto> CreateCommissionAsync(CommissionCreateDto dto)
        {
            try
            {
                // Validate input
                if (!await ValidateCommissionDataAsync(dto))
                {
                    return new CommissionResponseDto
                    {
                        Success = false,
                        Message = "Invalid commission data provided"
                    };
                }

                Log.Info($"Creating commission for ClientId: {dto.ClientId}, Service: {dto.Service}, ServiceType: {dto.ServiceType}");

                // Check for duplicates
                var exists = await _commissionRepository.CommissionExistsAsync(dto.ClientId, dto.Service, dto.CountryCode);
                if (exists)
                {
                    Log.Warn($"Commission already exists for ClientId: {dto.ClientId}, Service: {dto.Service}, CountryCode: {dto.CountryCode}");
                    return new CommissionResponseDto
                    {
                        Success = false,
                        Message = "Commission already exists for this client, service, and country combination"
                    };
                }

                var result = await _commissionRepository.CreateCommissionAsync(dto);

                if (result.Success)
                {
                    Log.Info($"Successfully created commission for ClientId: {dto.ClientId}");
                }
                else
                {
                    Log.Error($"Failed to create commission for ClientId: {dto.ClientId}. Error: {result.Message}");
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in CreateCommissionAsync for ClientId: {dto?.ClientId}");
                return new CommissionResponseDto
                {
                    Success = false,
                    Message = $"Service error: {ex.Message}"
                };
            }
        }

        public async Task<CommissionResponseDto> UpdateCommissionAsync(CommissionUpdateDto dto, bool includeProvider = false)
        {
            try
            {
                Log.Info($"Updating commission Id: {dto.Id}, IncludeProvider: {includeProvider}");

                // Verify commission exists
                var existingCommission = await _commissionRepository.GetCommissionByIdAsync(dto.Id);
                if (existingCommission == null)
                {
                    return new CommissionResponseDto
                    {
                        Success = false,
                        Message = "Commission not found"
                    };
                }

                var result = await _commissionRepository.UpdateCommissionAsync(dto, includeProvider);

                if (result.Success)
                {
                    Log.Info($"Successfully updated commission Id: {dto.Id}");
                }
                else
                {
                    Log.Error($"Failed to update commission Id: {dto.Id}. Error: {result.Message}");
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in UpdateCommissionAsync for Id: {dto?.Id}");
                return new CommissionResponseDto
                {
                    Success = false,
                    Message = $"Service error: {ex.Message}"
                };
            }
        }

        public async Task<Commission> GetCommissionByIdAsync(int id)
        {
            try
            {
                return await _commissionRepository.GetCommissionByIdAsync(id);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in GetCommissionByIdAsync for Id: {id}");
                return null;
            }
        }

        public async Task<List<Commission>> GetCommissionsByClientIdAsync(int clientId)
        {
            try
            {
                return await _commissionRepository.GetCommissionsByClientIdAsync(clientId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in GetCommissionsByClientIdAsync for ClientId: {clientId}");
                return new List<Commission>();
            }
        }
    public async Task<PaginatedResultDto<CommissionGridDto>> GetCommissionsPaginatedAsync(CommissionFilterDto filter)
    {
        try
        {
            if (!await ValidateFilterAsync(filter))
            {
                Log.Warn($"Invalid filter parameters provided");
                return new PaginatedResultDto<CommissionGridDto>();
            }

            Log.Info($"Getting paginated commissions with filter - Page: {filter.PageNumber}, Size: {filter.PageSize}");

            var result = await _commissionRepository.GetCommissionsPaginatedAsync(filter);

            Log.Info($"Successfully retrieved {result.Data.Count} commissions from page {result.Pagination.CurrentPage}");
            return result;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error in GetCommissionsPaginatedAsync");
            return new PaginatedResultDto<CommissionGridDto>();
        }
    }

    public async Task<CommissionSummaryDto> GetCommissionSummaryAsync()
    {
        try
        {
            return await _commissionRepository.GetCommissionSummaryAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error in GetCommissionSummaryAsync");
            return new CommissionSummaryDto();
        }
    }

    public async Task<List<string>> GetDistinctServiceTypesAsync()
    {
        try
        {
            return await _commissionRepository.GetDistinctServiceTypesAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error in GetDistinctServiceTypesAsync");
            return new List<string>();
        }
    }

    public async Task<List<string>> GetDistinctProvidersAsync()
    {
        try
        {
            return await _commissionRepository.GetDistinctProvidersAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error in GetDistinctProvidersAsync");
            return new List<string>();
        }
    }

    public async Task<List<string>> GetDistinctCountryCodesAsync()
    {
        try
        {
            return await _commissionRepository.GetDistinctCountryCodesAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error in GetDistinctCountryCodesAsync");
            return new List<string>();
        }
    }

    public async Task<bool> ValidateFilterAsync(CommissionFilterDto filter)
    {
        if (filter == null) return false;
        if (filter.PageNumber < 1) return false;
        if (filter.PageSize < 1 || filter.PageSize > 1000) return false;

        // Validate date range
        if (filter.DateFrom.HasValue && filter.DateTo.HasValue && filter.DateFrom > filter.DateTo)
            return false;

        // Validate sort column
        var validSortColumns = new[] { "EntryId", "ClientId", "ClientName", "Service", "Type", "Fee", "ServiceType", "LastUpdated", "CountryCode", "Provider" };
        if (!string.IsNullOrEmpty(filter.SortColumn) && Array.IndexOf(validSortColumns, filter.SortColumn) == -1)
            return false;

        return true;
    }


public async Task<List<Commission>> GetCommissionsByServiceTypeAsync(string serviceType)
        {
            try
            {
                return await _commissionRepository.GetCommissionsByServiceTypeAsync(serviceType);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in GetCommissionsByServiceTypeAsync for ServiceType: {serviceType}");
                return new List<Commission>();
            }
        }

        public async Task<bool> ValidateCommissionDataAsync(CommissionCreateDto dto)
        {
            if (dto == null) return false;
            if (dto.ClientId <= 0) return false;
            if (string.IsNullOrWhiteSpace(dto.Service)) return false;
            if (string.IsNullOrWhiteSpace(dto.Type)) return false;
            if (dto.Fee < 0) return false;
            if (string.IsNullOrWhiteSpace(dto.ServiceType)) return false;
            if (string.IsNullOrWhiteSpace(dto.CountryCode)) return false;
            if (string.IsNullOrWhiteSpace(dto.Provider)) return false;

            return true;
        }

        public async Task<Collection> GetCollectionByClientIdAsync(int clientId)
        {
            try
            {
                return await _commissionRepository.GetCollectionByClientIdAsync(clientId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, $"Error in GetCollectionByClientIdAsync for ClientId: {clientId}");
                return null;
            }
        }

    public async Task<CountrySearchResult> SearchCountriesAsync(CountrySearchDto searchDto)
    {
        DataManager data = new DataManager();
        try
        {
            // Validate search parameters
            if (!IsValidSearchType(searchDto.SearchType))
            {
                return new CountrySearchResult
                {
                    Success = false,
                    Message = "Invalid search type. Must be CODE, ALL, or NAME.",
                    Countries = new List<Country>()
                };
            }

            Log.Info($"Searching countries with type: {searchDto.SearchType}");
            return await data.GetCountriesAsync(searchDto);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error in SearchCountriesAsync");
            return new CountrySearchResult
            {
                Success = false,
                Message = $"Service error: {ex.Message}",
                Countries = new List<Country>()
            };
        }
    }

    public async Task<Country> GetCountryByCodeAsync(string countryCode)
    {
        DataManager data = new DataManager();
        try
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                return null;

            return await data.GetCountryByCodeAsync(countryCode);
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"Error in GetCountryByCodeAsync for code: {countryCode}");
            return null;
        }
    }

    public async Task<List<CountryResponseDto>> GetAllCountriesAsync()
    {
        DataManager data = new DataManager();
        try
        {
            var countries = await data.GetAllCountriesAsync();
            return countries.Select(c => new CountryResponseDto
            {
                CountryName = c.CountryName,
                Alpha2 = c.Alpha2,
                Alpha3 = c.Alpha3
            }).ToList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error in GetAllCountriesAsync");
            return new List<CountryResponseDto>();
        }
    }

    public async Task<List<CountryResponseDto>> SearchCountriesByNameAsync(string countryName)
    {
        DataManager data = new DataManager();
        try
        {
            if (string.IsNullOrWhiteSpace(countryName))
                return new List<CountryResponseDto>();

            var countries = await data.SearchCountriesByNameAsync(countryName);
            return countries.Select(c => new CountryResponseDto
            {
                CountryName = c.CountryName,
                Alpha2 = c.Alpha2,
                Alpha3 = c.Alpha3
            }).ToList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"Error in SearchCountriesByNameAsync for name: {countryName}");
            return new List<CountryResponseDto>();
        }
    }

    public async Task<bool> ValidateCountryCodeAsync(string countryCode)
    {
        DataManager data = new DataManager();
        try
        {
            return await data.ValidateCountryCodeAsync(countryCode);
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"Error in ValidateCountryCodeAsync for code: {countryCode}");
            return false;
        }
    }

    public async Task<string> ConvertCountryCodeAsync(string fromCode, string toFormat)
    {
        DataManager data = new DataManager();
        try
        {
            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toFormat))
                return null;

            var country = await data.ConvertCountryCodeAsync(fromCode, toFormat);
            if (country == null)
                return null;

            return toFormat.ToUpper() switch
            {
                "ALPHA2" => country.Alpha2,
                "ALPHA3" => country.Alpha3,
                _ => null
            };
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"Error in ConvertCountryCodeAsync from {fromCode} to {toFormat}");
            return null;
        }
    }

    public async Task<bool> IsValidAlpha2CodeAsync(string code)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length != 2)
                return false;

            return await ValidateCountryCodeAsync(code);
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"Error in IsValidAlpha2CodeAsync for code: {code}");
            return false;
        }
    }

    public async Task<bool> IsValidAlpha3CodeAsync(string code)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length != 3)
                return false;

            return await ValidateCountryCodeAsync(code);
        }
        catch (Exception ex)
        {
            Log.Error(ex, $"Error in IsValidAlpha3CodeAsync for code: {code}");
            return false;
        }
    }

    public async Task<List<CountryResponseDto>> GetCountriesForDropdownAsync()
    {
        try
        {
            var countries = await GetAllCountriesAsync();
            return countries.OrderBy(c => c.CountryName).ToList();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error in GetCountriesForDropdownAsync");
            return new List<CountryResponseDto>();
        }
    }

    private bool IsValidSearchType(string searchType)
    {
        var validTypes = new[] { "CODE", "ALL", "NAME" };
        return !string.IsNullOrWhiteSpace(searchType) &&
               validTypes.Contains(searchType.ToUpper());
    }
}

