using Dapper;
using MerchantAPI.AdminObjects;
using MerchantAPI.MerchantObjects;
using MerchantAPI.Repo;
using MerchantAPI.Utilities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq.Expressions;
using System.Threading.Tasks;
using MerchantAPI.Models;
using Microsoft.Extensions.Logging;
using MerchantAPI.Services;
using System.Diagnostics.Metrics;
using System.Linq;

namespace MerchantAPI.DataObjects
{
    public class DataManager
    {
        string dc = ConfigManager.AppSetting["ConnectionStrings:SqlConnection"];
        private readonly ILogger<DataManager> _logger;
        public AddResponse InsUpdCharges(CommissionsObject req)
        {
            AddResponse response = new AddResponse();
            using (SqlConnection con = new SqlConnection(dc))
            {
                using (SqlCommand cmd = new SqlCommand("SP_INS_UPD_COMMISSIONS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    //cmd.Parameters.Add("@phone", SqlDbType.VarChar).Value = number;
                    con.Open();
                    cmd.Parameters.AddWithValue("@ieng", SqlDbType.Int).Value = req.ieng;
                    cmd.Parameters.AddWithValue("@id", SqlDbType.Int).Value = req.Id;
                    cmd.Parameters.AddWithValue("@clientid", SqlDbType.VarChar).Value = req.ClientId;
                    cmd.Parameters.AddWithValue("@service", SqlDbType.VarChar).Value = req.Service;
                    cmd.Parameters.AddWithValue("@type", SqlDbType.VarChar).Value = req.Type;
                    cmd.Parameters.AddWithValue("@fee", SqlDbType.Float).Value = req.Fee;
                    cmd.Parameters.AddWithValue("@servicetype", SqlDbType.VarChar).Value = req.ServiceType;
                    cmd.Parameters.AddWithValue("@countrycode", SqlDbType.VarChar).Value = req.CountryCode;
                    cmd.Parameters.AddWithValue("@lastupdated", SqlDbType.Date).Value = req.LastUpdated;
                    var submitted = cmd.ExecuteNonQuery();
                    if (submitted > 0)
                    {
                        response = new AddResponse
                        {
                            status = "Success",
                            message = "Action Succesful",
                            code = "200"


                        };
                    }
                    else
                    {
                        response = new AddResponse
                        {
                            status = "Failed",
                            message = "Action Failed"


                        };
                    }
                    con.Close();



                }

                return response;
            }

        }

        public AddResponse InsUpdMerchant(MerchantObject req)
        {
            AddResponse response = new AddResponse();
            using (SqlConnection con = new SqlConnection(dc))
            {
                using (SqlCommand cmd = new SqlCommand("SP_INS_UPD_CLIENTS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    //cmd.Parameters.Add("@phone", SqlDbType.VarChar).Value = number;
                    con.Open();
                    cmd.Parameters.AddWithValue("@ieng", SqlDbType.Int).Value = req.ieng;
                    cmd.Parameters.AddWithValue("@clientid", SqlDbType.Int).Value = req.ClientId;
                    cmd.Parameters.AddWithValue("@clientname", SqlDbType.VarChar).Value = req.ClientName;
                    cmd.Parameters.AddWithValue("@description", SqlDbType.VarChar).Value = req.Description;
                    cmd.Parameters.AddWithValue("@location", SqlDbType.VarChar).Value = req.Location;
                    cmd.Parameters.AddWithValue("@contact", SqlDbType.VarChar).Value = req.Contact;
                    cmd.Parameters.AddWithValue("@email", SqlDbType.VarChar).Value = req.Email;
                    cmd.Parameters.AddWithValue("@active", SqlDbType.VarChar).Value = req.Active;
                    cmd.Parameters.AddWithValue("@lastupdated", SqlDbType.Date).Value = req.LastUpdated;
                    var submitted = cmd.ExecuteNonQuery();
                    if (submitted > 0)
                    {
                        response = new AddResponse
                        {
                            status = "Success",
                            message = "Action Succesful",
                            code = "200"


                        };
                    }
                    else
                    {
                        response = new AddResponse
                        {
                            status = "Failed",
                            message = "Action Failed"


                        };
                    }
                    con.Close();



                }

                return response;
            }

        }

        public AddResponse InsUpdUser(UserObjects req)
        {
            AddResponse response = new AddResponse();
            using (SqlConnection con = new SqlConnection(dc))
            {
                using (SqlCommand cmd = new SqlCommand("SP_INS_UPD_USERS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    //cmd.Parameters.Add("@phone", SqlDbType.VarChar).Value = number;
                    con.Open();
                    cmd.Parameters.AddWithValue("@ieng", SqlDbType.Int).Value = req.ieng;
                    cmd.Parameters.AddWithValue("@firstname", SqlDbType.Int).Value = req.firstname;
                    cmd.Parameters.AddWithValue("@lastname", SqlDbType.VarChar).Value = req.lastname;
                    cmd.Parameters.AddWithValue("@username", SqlDbType.VarChar).Value = req.username;
                    cmd.Parameters.AddWithValue("@password", SqlDbType.VarChar).Value = req.password;
                    cmd.Parameters.AddWithValue("@is_active", SqlDbType.VarChar).Value = req.is_active;
                    cmd.Parameters.AddWithValue("@clientid", SqlDbType.VarChar).Value = req.merchantid;
                    cmd.Parameters.AddWithValue("@isMerchant", SqlDbType.VarChar).Value = req.isMerchant;
                    cmd.Parameters.AddWithValue("@last_login", SqlDbType.Date).Value = req.last_login;
                    var submitted = cmd.ExecuteNonQuery();
                    if (submitted > 0)
                    {
                        response = new AddResponse
                        {
                            status = "Success",
                            message = "Action Succesful",
                            code = "200"


                        };
                    }
                    else
                    {
                        response = new AddResponse
                        {
                            status = "Failed",
                            message = "Action Failed"


                        };
                    }
                    con.Close();



                }

                return response;
            }

        }

        public AddResponse InsUpdApplication(ApplicationObject req)
        {
            AddResponse response = new AddResponse();
            using (SqlConnection con = new SqlConnection(dc))
            {
                using (SqlCommand cmd = new SqlCommand("SP_INS_UPD_APPLICATION", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    //cmd.Parameters.Add("@phone", SqlDbType.VarChar).Value = number;
                    con.Open();
                    cmd.Parameters.AddWithValue("@ieng", SqlDbType.Int).Value = req.ieng;
                    cmd.Parameters.AddWithValue("@clientid", SqlDbType.Int).Value = req.ClientId;
                    cmd.Parameters.AddWithValue("@appname", SqlDbType.VarChar).Value = req.AppName;
                    cmd.Parameters.AddWithValue("@description", SqlDbType.VarChar).Value = req.Description;
                    cmd.Parameters.AddWithValue("@apikey", SqlDbType.VarChar).Value = req.ApiKey;
                    cmd.Parameters.AddWithValue("@secretkey", SqlDbType.Float).Value = req.SecretKey;
                    cmd.Parameters.AddWithValue("@active", SqlDbType.Int).Value = req.Active;
                    cmd.Parameters.AddWithValue("@callbackurl", SqlDbType.VarChar).Value = req.CallbackUrl;
                    cmd.Parameters.AddWithValue("@discrate", SqlDbType.NChar).Value = req.DiscRate;
                    cmd.Parameters.AddWithValue("@date", SqlDbType.Date).Value = req.Date;
                    var submitted = cmd.ExecuteNonQuery();
                    if (submitted > 0)
                    {
                        response = new AddResponse
                        {
                            status = "Success",
                            message = "Action Succesful",
                            code = "200"


                        };
                    }
                    else
                    {
                        response = new AddResponse
                        {
                            status = "Failed",
                            message = "Action Failed"


                        };
                    }
                    con.Close();



                }

                return response;
            }

        }

        public AddResponse InsUpdService(CommissionsObject req)
        {
            AddResponse response = new AddResponse();
            using (SqlConnection con = new SqlConnection(dc))
            {
                using (SqlCommand cmd = new SqlCommand("SP_INS_UPD_COMMISSIONS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    //cmd.Parameters.Add("@phone", SqlDbType.VarChar).Value = number;
                    con.Open();
                    cmd.Parameters.AddWithValue("@ieng", SqlDbType.Int).Value = req.ieng;
                    cmd.Parameters.AddWithValue("@id", SqlDbType.Int).Value = req.Id;
                    cmd.Parameters.AddWithValue("@clientid", SqlDbType.VarChar).Value = req.ClientId;
                    cmd.Parameters.AddWithValue("@service", SqlDbType.VarChar).Value = req.Service;
                    cmd.Parameters.AddWithValue("@type", SqlDbType.VarChar).Value = req.Type;
                    cmd.Parameters.AddWithValue("@fee", SqlDbType.Float).Value = req.Fee;
                    cmd.Parameters.AddWithValue("@servicetype", SqlDbType.VarChar).Value = req.ServiceType;
                    cmd.Parameters.AddWithValue("@countrycode", SqlDbType.VarChar).Value = req.CountryCode;
                    cmd.Parameters.AddWithValue("@lastupdated", SqlDbType.Date).Value = req.LastUpdated;
                    var submitted = cmd.ExecuteNonQuery();
                    if (submitted > 0)
                    {
                        response = new AddResponse
                        {
                            status = "Success",
                            message = "Action Succesful",
                            code = "200"


                        };
                    }
                    else
                    {
                        response = new AddResponse
                        {
                            status = "Failed",
                            message = "Action Failed"


                        };
                    }
                    con.Close();



                }

                return response;
            }

        }

        public AddResponse InsUpdFunding(FundingObjects req)
        {
            AddResponse response = new AddResponse();
            using (SqlConnection con = new SqlConnection(dc))
            {
                using (SqlCommand cmd = new SqlCommand("SP_INS_UPD_FUNDING", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    //cmd.Parameters.Add("@phone", SqlDbType.VarChar).Value = number;
                    con.Open();
                    cmd.Parameters.AddWithValue("@ieng", SqlDbType.Int).Value = req.ieng;
                    cmd.Parameters.AddWithValue("@clientid", SqlDbType.Int).Value = req.ClientId;
                    cmd.Parameters.AddWithValue("@service", SqlDbType.VarChar).Value = req.Service;
                    cmd.Parameters.AddWithValue("@balance", SqlDbType.Float).Value = req.PayoutBalance;
                    cmd.Parameters.AddWithValue("@lastupdated", SqlDbType.Date).Value = req.LastUpdated;
                    var submitted = cmd.ExecuteNonQuery();
                    if (submitted > 0)
                    {
                        response = new AddResponse
                        {
                            status = "Success",
                            message = "Action Succesful",
                            code = "200"


                        };
                    }
                    else
                    {
                        response = new AddResponse
                        {
                            status = "Failed",
                            message = "Action Failed"


                        };
                    }
                    con.Close();



                }

                return response;
            }

        }


        public AddResponse InsUpdFX(FXRequest req)
        {
            AddResponse response = new AddResponse();
            using (SqlConnection con = new SqlConnection(dc))
            {
                using (SqlCommand cmd = new SqlCommand("SP_INS_UPD_EXCHANGERATE", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    //cmd.Parameters.Add("@phone", SqlDbType.VarChar).Value = number;
                    con.Open();
                    cmd.Parameters.AddWithValue("@ieng", SqlDbType.Int).Value = req.ieng;
                    cmd.Parameters.AddWithValue("@Currency", SqlDbType.VarChar).Value = req.currency;
                    cmd.Parameters.AddWithValue("@Rate", SqlDbType.Float).Value = req.rate;
                    cmd.Parameters.AddWithValue("@User", SqlDbType.VarChar).Value = req.user;

                    var submitted = cmd.ExecuteNonQuery();
                    if (submitted > 0)
                    {
                        response = new AddResponse
                        {
                            status = "Success",
                            message = "Action Succesful",
                            code = "200"


                        };
                    }
                    else
                    {
                        response = new AddResponse
                        {
                            status = "Failed",
                            message = "Action Failed"


                        };
                    }
                    con.Close();



                }

                return response;
            }

        }
        public object GetValues(int ieng, int cli)
        {
            object response = null;
            using (SqlConnection con = new SqlConnection(dc))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GET_VALUES", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    var procedure = "[SP_GET_VALUES]";
                    var values = new { ieng = ieng, clientid = cli };
                    response = con.Query(procedure, values, commandType: CommandType.StoredProcedure);


                }


            }


            return response;
        }

        public object GetFX(int ieng, string currency)
        {
            object response = null;
            using (SqlConnection con = new SqlConnection(dc))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GET_EXCHANGERATE", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    var procedure = "[SP_GET_EXCHANGERATE]";
                    var values = new { ieng = ieng, Currency = currency };
                    response = con.Query(procedure, values, commandType: CommandType.StoredProcedure);


                }


            }


            return response;
        }

        public object GetApps(int ieng, int clientid)
        {
            object response = null;
            using (SqlConnection con = new SqlConnection(dc))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GET_APPS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    var procedure = "[SP_GET_APPS]";
                    var values = new { ieng = ieng, clientid = clientid };
                    response = con.Query(procedure, values, commandType: CommandType.StoredProcedure);


                }


            }


            return response;
        }


        public async Task<(IEnumerable<Transaction>, int)> GetTransactionsAsync(int pageNumber, int pageSize, int clientId, int ieng, string selectedMerchant, string selectedTransactionType, string selectedType, DateTime? startDate, DateTime? endDate)
        {
            if (pageNumber < 1) pageNumber = 1;
            try
            {
                using (var connection = new SqlConnection(dc))
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@PageNumber", pageNumber, DbType.Int32);
                    parameters.Add("@PageSize", pageSize, DbType.Int32);
                    parameters.Add("@ClientId", clientId, DbType.String);
                    parameters.Add("@Ieng", ieng, DbType.Int32);
                    parameters.Add("@SelectedMerchant", selectedMerchant, DbType.String);
                    parameters.Add("@SelectedTransactionType", selectedTransactionType, DbType.String);
                    parameters.Add("@SelectedType", selectedType, DbType.String);
                    parameters.Add("@StartDate", startDate, DbType.DateTime);
                    parameters.Add("@EndDate", endDate, DbType.DateTime);

                    using (var multi = await connection.QueryMultipleAsync("SP_GET_TRANSACTIONS", parameters, commandType: CommandType.StoredProcedure))
                    {
                        
                        var transactions = await multi.ReadAsync<Transaction>();
                        var totalCount = await multi.ReadSingleAsync<int>();
                        return (transactions, totalCount);
                    }
                }
            } catch (Exception ex) {
                throw ex;

            }
        }
    





        public async Task<IEnumerable<Transaction>> GetTransactions(int ieng, int clientid, int pageNumber, int pageSize)
        {
            
            
            using (SqlConnection con = new SqlConnection(dc))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GET_TRANSACTIONS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    var procedure = "[SP_GET_TRANSACTIONS]";
                    var values = new { ieng = ieng, clientid = clientid, PageNumber = pageNumber, PageSize = pageSize };
                    var response = await con.QueryAsync<Transaction>(procedure, values, commandType: CommandType.StoredProcedure);


                    return response;

                }


            }


            

        }


        public FundingObjects GetFunding(int ieng, int clientid)
        {
            FundingObjects response = new FundingObjects();
            using (SqlConnection con = new SqlConnection(dc))
            {
                using (SqlCommand cmd = new SqlCommand("SP_INS_UPD_FUNDING", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    var procedure = "[SP_INS_UPD_FUNDING]";
                    var values = new { ieng = ieng, clientid = clientid ,service = "",balance = "", lastupdated = ""};
                    try
                    {
                        response = con.QueryFirst<FundingObjects>(procedure, values, commandType: CommandType.StoredProcedure);
                    }
                    catch
                    {
                        response = new FundingObjects();
                       
                    }

                }


            }


            return response;
        }


        public object GetUsers(int ieng, int clientid)
        {
            //FundingObjects response = new FundingObjects();
            object response = null;
            using (SqlConnection con = new SqlConnection(dc))
            {
                using (SqlCommand cmd = new SqlCommand("SP_INS_UPD_USERS", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    var procedure = "[SP_INS_UPD_USERS]";
                    var values = new { ieng = ieng, clientid = clientid, firstname = "", lastname = "", last_login = "", username = "", password = "", is_active = "", isMerchant = "" };
                    try
                    {
                        response = con.Query(procedure, values, commandType: CommandType.StoredProcedure);
                    }
                    catch
                    {
                        response = null;

                    }

                }


            }


            return response;
        }

        public async Task<IEnumerable<TransactionDetail>> GetTransactionDetails(int pageNumber, int pageSize, string merchantId,int ieng)
        {
            using (SqlConnection con = new SqlConnection(dc))
            {
                var parameters = new DynamicParameters();
                parameters.Add("PageNumber", pageNumber, DbType.Int32);
                parameters.Add("PageSize", pageSize, DbType.Int32);
                parameters.Add("MerchantId", merchantId, DbType.String);
                parameters.Add("@ieng", ieng, DbType.Int32);

                var remittances = await con.QueryAsync<TransactionDetail>(
                    "SelectAllRemittance",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return remittances;
            }
        }
        public async Task<TransactionDetail> GetRemittance(int id)
        {
            using (SqlConnection con = new SqlConnection(dc))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@TransactionId", id, DbType.Int32);

                var remittance = await con.QuerySingleOrDefaultAsync<TransactionDetail>(
                    "SP_GET_TransactionDetail",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return remittance;
            }
        }

        public async Task<CountrySearchResult> GetCountriesAsync(CountrySearchDto searchDto)
        {
            try
            {
               // Log.Info($"Getting countries with search type: {searchDto.SearchType}");

                using var connection = new SqlConnection(dc);
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@CountryCode", searchDto.CountryCode, DbType.String, size: 3);
                parameters.Add("@CountryName", searchDto.CountryName, DbType.String, size: 100);
                parameters.Add("@SearchType", searchDto.SearchType, DbType.String, size: 10);
                parameters.Add("@SortBy", searchDto.SortBy, DbType.String, size: 20);
                parameters.Add("@SortDirection", searchDto.SortDirection, DbType.String, size: 4);

                var countries = await connection.QueryAsync<CountryResultDto>(
                    "[dbo].[SP_GET_COUNTRIES_ENHANCED]",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 30
                );

                var countryList = countries.Select(c => new Country
                {
                    CountryName = c.Country,
                    Alpha2 = c.Alpha2,
                    Alpha3 = c.Alpha3
                }).ToList();

                //Log.Info($"Retrieved {countryList.Count} countries");

                return new CountrySearchResult
                {
                    Success = true,
                    Countries = countryList,
                    TotalCount = countryList.Count,
                    Message = "Countries retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                //Log.Error(ex, "Error retrieving countries");
                return new CountrySearchResult
                {
                    Success = false,
                    Message = $"Error retrieving countries: {ex.Message}",
                    Countries = new List<Country>(),
                    TotalCount = 0
                };
            }
        }

        public async Task<Country> GetCountryByCodeAsync(string countryCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(countryCode))
                    return null;

                //Log.Info($"Getting country by code: {countryCode}");

                using var connection = new SqlConnection(dc);
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@CountryCode", countryCode.Trim().ToUpper(), DbType.String, size: 3);

                var result = await connection.QueryFirstOrDefaultAsync<CountryResultDto>(
                    "[dbo].[SP_GET_COUNTRY_BY_CODE]",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: 30
                );

                if (result != null)
                {
                    return new Country
                    {
                        CountryName = result.Country,
                        Alpha2 = result.Alpha2,
                        Alpha3 = result.Alpha3
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                //Log.Error(ex, $"Error getting country by code: {countryCode}");
                return null;
            }
        }

        public async Task<List<Country>> GetAllCountriesAsync()
        {
            try
            {
                var searchDto = new CountrySearchDto { SearchType = "ALL" };
                var result = await GetCountriesAsync(searchDto);
                return result.Countries;
            }
            catch (Exception ex)
            {
                //Log.Error(ex, "Error getting all countries");
                return new List<Country>();
            }
        }

        public async Task<List<Country>> SearchCountriesByNameAsync(string countryName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(countryName))
                    return new List<Country>();

                var searchDto = new CountrySearchDto
                {
                    SearchType = "NAME",
                    CountryName = countryName.Trim()
                };

                var result = await GetCountriesAsync(searchDto);
                return result.Countries;
            }
            catch (Exception ex)
            {
                //Log.Error(ex, $"Error searching countries by name: {countryName}");
                return new List<Country>();
            }
        }

        public async Task<bool> ValidateCountryCodeAsync(string countryCode)
        {
            try
            {
                var country = await GetCountryByCodeAsync(countryCode);
                return country != null;
            }
            catch (Exception ex)
            {
                //Log.Error(ex, $"Error validating country code: {countryCode}");
                return false;
            }
        }

        public async Task<Country> ConvertCountryCodeAsync(string fromCode, string toFormat)
        {
            try
            {
                var country = await GetCountryByCodeAsync(fromCode);
                return country; // Returns the full country object with both Alpha2 and Alpha3
            }
            catch (Exception ex)
            {
               // Log.Error(ex, $"Error converting country code: {fromCode} to {toFormat}");
                return null;
            }
        }

        // Internal DTO for mapping stored procedure results
        internal class CountryResultDto
        {
            public string Country { get; set; }
            public string Alpha2 { get; set; }
            public string Alpha3 { get; set; }
        }

        public async Task<CommissionOperationResult> UpdateCommissionByCountry(string countryCode, int clientId, string service, CommissionCreateDto request)
        {
            try
            {
                //Log.Info($"INFO: Updating commission by country. Country: {countryCode}, ClientId: {clientId}, Service: {service}");

                using (var connection = new SqlConnection(dc))
                {
                    connection.Open();

                    var parameters = new DynamicParameters();
                    parameters.Add("@ieng", 4, DbType.Int32);
                    parameters.Add("@Id", null, DbType.Int32);
                    parameters.Add("@clientid", clientId, DbType.Int32);
                    parameters.Add("@service", service, DbType.String, size: 50);
                    parameters.Add("@type", request.Type, DbType.String, size: 50);
                    parameters.Add("@fee", request.Fee, DbType.Double);
                    parameters.Add("@servicetype", request.ServiceType, DbType.String, size: 50);
                    parameters.Add("@lastupdated", request.LastUpdated, DbType.Date);
                    parameters.Add("@countrycode", countryCode, DbType.AnsiStringFixedLength, size: 3);
                    parameters.Add("@provider", request.Provider, DbType.AnsiStringFixedLength, size: 3);

                    var result = await connection.QueryFirstOrDefaultAsync<CommissionOperationResult>(
                        "SP_INS_UPD_COMMISSIONS",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                    if (result?.Success == true)
                    {
                        //_logger.Info($"INFO: Successfully updated commission by country. Country: {countryCode}, Rows affected: {result.RowsAffected}");
                    }
                    else
                    {
                       // Log.Warn($"WARN: No commission records updated for Country: {countryCode}, ClientId: {clientId}, Service: {service}");
                    }

                    return result ?? new CommissionOperationResult { Success = false, Message = "No response from database" };
                }
            }
            catch (Exception ex)
            {
                //Log.Error(ex, $"ERROR: Exception in UpdateCommissionByCountry for Country: {countryCode}, ClientId: {clientId}");
                return new CommissionOperationResult
                {
                    Success = false,
                    Message = $"Error updating commission by country: {ex.Message}"
                };
            }
        }
        public async Task<IEnumerable<ConsolidatedDto>> GetConsolidatedStatment(int merchantId, DateTime startDate, DateTime endDate)
        {
            using (var connection = new SqlConnection(dc))
            {
                var parameters = new { MerchantId = merchantId, StartDate = startDate, EndDate = endDate };

                var result = await connection.QueryAsync<ConsolidatedDto>(
                    "SP_GET_ConsolidatedStatement",
                    parameters,
                    commandType: System.Data.CommandType.StoredProcedure);

                return result;
            }
        }


        public async Task<List<Bank>> ExecuteBanksProcedure(
            int action,
            string countryCode = null,
            int? entryId = null,
            string bankCode = null,
            string bankName = null,
            string deliveryTime = null,
            double? bankLimit = null,
            string currencyCode = null,
            string isActive = null,
            string provider = null)
        {
            var banks = new List<Bank>();

            using (var connection = new SqlConnection(dc))
            {
                using (var command = new SqlCommand("[dbo].[SP_BANKS_MANAGER]", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    command.Parameters.AddWithValue("@Action", action);

                    if (countryCode != null)
                        command.Parameters.AddWithValue("@CountryCode", countryCode);
                    else
                        command.Parameters.AddWithValue("@CountryCode", DBNull.Value);

                    if (entryId.HasValue)
                        command.Parameters.AddWithValue("@EntryId", entryId.Value);
                    else
                        command.Parameters.AddWithValue("@EntryId", DBNull.Value);

                    if (bankCode != null)
                        command.Parameters.AddWithValue("@BankCode", bankCode);
                    else
                        command.Parameters.AddWithValue("@BankCode", DBNull.Value);

                    if (bankName != null)
                        command.Parameters.AddWithValue("@BankName", bankName);
                    else
                        command.Parameters.AddWithValue("@BankName", DBNull.Value);

                    if (deliveryTime != null)
                        command.Parameters.AddWithValue("@DeliveryTime", deliveryTime);
                    else
                        command.Parameters.AddWithValue("@DeliveryTime", DBNull.Value);

                    if (bankLimit.HasValue)
                        command.Parameters.AddWithValue("@BankLimit", bankLimit.Value);
                    else
                        command.Parameters.AddWithValue("@BankLimit", DBNull.Value);

                    if (currencyCode != null)
                        command.Parameters.AddWithValue("@CurrencyCode", currencyCode);
                    else
                        command.Parameters.AddWithValue("@CurrencyCode", DBNull.Value);

                    if (isActive != null)
                        command.Parameters.AddWithValue("@IsActive", isActive);
                    else
                        command.Parameters.AddWithValue("@IsActive", DBNull.Value);
                    if (provider != null)
                        command.Parameters.AddWithValue("@Provider", provider);
                    else
                        command.Parameters.AddWithValue("@Provider", DBNull.Value);

                    await connection.OpenAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var bank = new Bank
                            {
                                EntryId = reader.GetInt32(reader.GetOrdinal("EntryId")),
                                // Safe handling of potentially null values
                                BankCode = reader.IsDBNull(reader.GetOrdinal("BankCode")) ?
                                    null : reader.GetString(reader.GetOrdinal("BankCode")),

                                BankName = reader.IsDBNull(reader.GetOrdinal("BankName")) ?
                                    null : reader.GetString(reader.GetOrdinal("BankName")),

                                DeliveryTime = reader.IsDBNull(reader.GetOrdinal("DeliveryTime")) ?
                                    null : reader.GetString(reader.GetOrdinal("DeliveryTime")).Trim(),

                                BankLimit = reader.IsDBNull(reader.GetOrdinal("BankLimit")) ?
                                    null : (double?)reader.GetDouble(reader.GetOrdinal("BankLimit")),

                                CurrencyCode = reader.IsDBNull(reader.GetOrdinal("CurrencyCode")) ?
                                    null : reader.GetString(reader.GetOrdinal("CurrencyCode")).Trim(),

                                IsActive = reader.IsDBNull(reader.GetOrdinal("IsActive")) ?
                                    null : reader.GetString(reader.GetOrdinal("IsActive")),

                                CountryCode = reader.IsDBNull(reader.GetOrdinal("CountryCode")) ?
                                    null : reader.GetString(reader.GetOrdinal("CountryCode")),
                                Provider = reader.IsDBNull(reader.GetOrdinal("Provider")) ?
                                    null : reader.GetString(reader.GetOrdinal("Provider"))
                            };

                            banks.Add(bank);
                        }
                    }
                }
            }

            return banks;
        }

    }
}
