using MerchantAPI.Context;
using MerchantAPI.Models;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Threading.Tasks;
using System.Security.Claims;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using Newtonsoft.Json;
using MerchantAPI.Utilities;

namespace MerchantAPI.Repo
{
    
    public class Repository : IRepo
    {
        private readonly DapperContext _context;

        

        static HttpClient client = new HttpClient();
        
        IConfiguration configuration;
        private const string _alg = "HmacSHA256";

        public Repository(DapperContext context)
        {
             _context = context;
        }
        public Repository()
        {

        }

       /* public Repository(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }*/
        /*public Repository(IConfiguration _configuration)
        {
            configuration = _configuration;
        }*/


        public string GetPaySecret()
        {
            var sec = _context.GetPaySecret();
            return sec;
        }

        public object CustLookup(string cus)
        {
            object result = null;
            try
            {

                var procedureName = "nameLookup";
                var dyParam = new DynamicParameters();
                dyParam.Add("cusid", cus, DbType.String, ParameterDirection.Input);

                using (var connection = _context.CreateConnection())
                {
                    var pass = connection.Query(procedureName, dyParam, commandType: CommandType.StoredProcedure);
                    return pass;
                }

                
            }
            catch (Exception ex)
            {
                throw ex;
            }


            return result;
        }
        public async Task<Models.Response> SendSMS(SMS sm)
        {
            Models.Response res = new Models.Response();
            var key = _context.GetSMSApIKey();
            client.BaseAddress = new Uri(_context.GetSMSApi());
           
          var PJson = new StringContent(JsonConvert.SerializeObject(sm), Encoding.UTF8,
        "application/json");
            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + key);
            using var httpResponse =
                await client.PostAsync("/send", PJson);

            httpResponse.EnsureSuccessStatusCode();
            var r = httpResponse.Content.ReadAsStringAsync().Result;

            res = new Models.Response()
            {
                status = "0",
                message = "SMS Sent"

            };

            return res;

        }
        public string Pay(TokenRes tok)
        {
            Uri finalUrl = null;
            try
            {
                var returnUrl = "http://localhost:8100/tabs/tab2";
                var uriBuilder = new UriBuilder("https://payments.ezipaygh.com/checkout");
                var parameters = HttpUtility.ParseQueryString(string.Empty);
                parameters["token"] = tok.TokenId;
                parameters["returnurl"] = returnUrl;
                uriBuilder.Query = parameters.ToString();


                 finalUrl = uriBuilder.Uri;
                //var  request =  WebRequest.Create(finalUrl);
                return finalUrl.OriginalString;
            }
            catch (Exception ex)
            {
               
            }

            return finalUrl.OriginalString;
        }


       public static string GenerateHmac(string transactiondetails, string secret)
        {

            var encoding = new ASCIIEncoding();
            byte[] keyByte = encoding.GetBytes(secret);
            var hmacsha1 = new HMACSHA256(keyByte);
            byte[] messageBytes = encoding.GetBytes(transactiondetails);
            byte[] hashmessage = hmacsha1.ComputeHash(messageBytes);
            return ByteToString(hashmessage);
        }
        public static string ByteToString(byte[] buff)
        {
            string sbinary = buff.Aggregate("", (current, t) => current + t.ToString("x2"));

            return (sbinary);
        }
        public async Task<Models.Response> GetToken(Payment pay)
        {
            Models.Response res = new Models.Response();
          
            var apiKey = _context.GetPayApIKey().Trim();
            var amount = pay.amount;
            var transid = pay.transactionid.Trim();
            var cusid = pay.customer.Trim();
            var desc = pay.description.Trim();
            var sec = _context.GetPayApISecret();
            var HMacsec = Encoding.UTF8.GetBytes(_context.GetPayApISecret().Trim());
            
            var message1 = (apiKey + amount + cusid + transid);
            // var message = Encoding.UTF8.GetBytes(string.Join(":", new string[] { apiKey, amount, transid, cusid, sec }));
            try
            {
                Transact trans = new Transact()
                {
                    id = transid,
                    custid = cusid,
                    transid = transid,
                    agentid = pay.customer, // change to agentid
                    trans_date = DateTime.UtcNow.ToString(),
                    trans_status = "Initiated",
                    payment_mode = "",


                };
                // InsertTrans(trans); // insert initial transaction

                Payment payn = new Payment()
                {
                    merchantid = _context.GetPayApIKey(),
                    merchantcode = _context.GetPayApISecret(),
                    amount = amount,
                    customer = cusid.Trim(),
                    description = desc,
                    transactionid = transid,
                    signature = GenerateHmac(message1, sec)


                };


                if (client.BaseAddress == null)
                {
                    client.BaseAddress = new Uri(_context.GetPayApI());
                }
                    
                /*var payJson = new StringContent(
            System.Text.Json.JsonSerializer.Serialize(payn, _jsonSerializerOptions),
            Encoding.UTF8,
            "application/json");*/
                var PJson = new StringContent(JsonConvert.SerializeObject(payn), Encoding.UTF8,
            "application/json");

                var httpResponse =
                    await client.PostAsync("/api/requesttoken", PJson);

                httpResponse.EnsureSuccessStatusCode();
                var r = httpResponse.Content.ReadAsStringAsync().Result;
                //dynamic res = JArray.Parse(r);
                var result = JsonConvert.DeserializeObject<dynamic>(r);
                //var res = result["TokenId")

                var tok = new TokenRes()
                {
                    Status = result.StatusCode,
                    TokenId = result.TokenId,
                    Message = result.Message

                };

                var url = JsonConvert.SerializeObject(Pay(tok));

                res = new Models.Response()
                {
                    status = "Ok",
                    code = "1",
                    message = url.ToString()
                };
                // var tokid = result.TokenId;
            }
            catch(Exception ex)
            {

            }
            return res;
           
        } 

        public Models.Response InsertTrans(Transact trans)
        {
            Models.Response res = new Models.Response();
            var query = "insertTrans";
            var parameters = new DynamicParameters();
            parameters.Add("id", trans.id, DbType.String);
            parameters.Add("cusid", trans.custid, DbType.String);
            parameters.Add("transid", trans.transid, DbType.String);
            parameters.Add("trans_date", trans.trans_date, DbType.DateTime);
            parameters.Add("payment_mode", trans.payment_mode, DbType.String);
            parameters.Add("trans_status", trans.trans_status, DbType.String);
            parameters.Add("agentid", trans.agentid, DbType.String);


            using (var connection = _context.CreateConnection())
            {
                var resp =  connection.Execute(query, parameters,commandType: CommandType.StoredProcedure );
                var done = new Models.Response()
                {
                   // status = ,

                };
                return done;
            }


            return res;
        }
        public async Task<Models.Response> CallBack(Models.Response resp)
        {
             /*HttpClient client = new HttpClient();
            client.BaseAddress = new Uri("http://endpoint/status/");
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            */

            var query = "insertTransStatus";
            var parameters = new DynamicParameters();
            parameters.Add("tokenid", resp.code, DbType.String);
            parameters.Add("message", resp.message, DbType.String);
            parameters.Add("status", resp.status, DbType.String);


            using (var connection = _context.CreateConnection())
            {
                //var resp = await connection.QuerySingleAsync<int>(query, parameters);
                var done = new Models.Response()
                {
                 //   status = status,

                };
                return done;
            }
        }
        public void ErrorLog(string strMessage)
        {
            //'writes any error  to a log file.........
            System.IO.StreamWriter sw = null;
            try
            {
                string strLogFormat = DateTime.Now.ToString("dd-MMM-yyyy") + " " + DateTime.Now.ToLongTimeString().ToString() + " ==> ";
                //Dim strPathName As String = getFullPath(13)
                string strYear = DateTime.Now.Year.ToString();
                string strMonth = DateTime.Now.Month.ToString();
                string strDay = DateTime.Now.Day.ToString();
                string strErrorTime = strDay + "-" + strMonth + "-" + strYear;
                sw = new StreamWriter(strErrorTime + ".txt", true);
                sw.WriteLine(strLogFormat + strMessage);
                sw.Flush();
            }
            catch (Exception ex)
            {
                ErrorLog(ex.Message);
            }
            finally
            {
                if (sw.Equals(null) == false)
                {
                    sw.Dispose();
                    sw.Close();
                }
            }
        }

        private static string HashHMAC(byte[] key, byte[] message1)
        {
          
            using (HMAC hmac = HMACSHA256.Create(_alg))
            {
                // Hash the key.
                hmac.Key = key;
                hmac.ComputeHash(message1);
                return Convert.ToBase64String(hmac.Hash);
            }
        }

        public string GetHashedPassword(string password)
        {

            string _saltb = ConfigManager.AppSetting["AppSettings:Salt"];//_context.GetSalt();
            string key = string.Join(":", new string[] { password, _saltb });
            using (HMAC hmac = HMACSHA256.Create(_alg))
            {
                // Hash the key.
                hmac.Key = Encoding.UTF8.GetBytes(_saltb);
                hmac.ComputeHash(Encoding.UTF8.GetBytes(key));
                return Convert.ToBase64String(hmac.Hash);
            }
        }


        public User Login(string uname)
        {
            User user = new User();
            var success = false;

            try
            {
                var dyParam = new  DynamicParameters(); 
                dyParam.Add("username",uname ,DbType.String);

                //dyParam.Add("curresult", OracleDbType.RefCursor, ParameterDirection.Output);

                var conn = _context.CreateConnection();
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                if (conn.State == ConnectionState.Open)
                {
                    var query = "dbo.userProfile";

                    var reader = conn.ExecuteReader(query, param: dyParam, commandType: CommandType.StoredProcedure);

                    if (reader != null)
                    {
                        var tokenHandler = new JwtSecurityTokenHandler();
                        var key = Encoding.ASCII.GetBytes(_context.GetSecret());
                        var tokenDescriptor = new SecurityTokenDescriptor
                        {
                            Subject = new ClaimsIdentity(new Claim[]
                             {
                    new Claim(ClaimTypes.Name, uname.ToString())
                             }),
                            Expires = DateTime.UtcNow.AddDays(2),
                            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                        };
                        var token = tokenHandler.CreateToken(tokenDescriptor);
                        success = true;
                        while (reader.Read())
                        {
                            user = new User
                            {

                                //is_active = reader["STS"],
                                firstname = reader["firstname"].ToString().Trim(),
                                id = reader["id"].ToString().Trim(),
                                lastname = reader["lastname"].ToString().Trim(),
                                message = "Login successful",
                                //role = reader[""].ToString().Trim(),
                               // right = reader["PRO"].ToString().Trim(),
                                //limit = Double.Parse(reader["limit_"].ToString().Trim()),
                                token = tokenHandler.WriteToken(token),
                                merchantid = reader["merchantid"].ToString().Trim(),
                                isMerchant = reader["isMerchant"].ToString().Trim(),

                                success = true,
                                status = "1"
                                //pro = reader["PROFILE"].ToString().Trim()
                                //isAdmin = (reader["cuti"].ToString().Trim(), reader["dept"].ToString().Trim())
                            };
                        }

                    }
                    else
                    {
                        user = new User
                        {
                            status = "0",
                            message = "Login unsuccessful"
                        };
                    }

                    conn.Close();
                }
                else
                {
                    user = new User
                    {
                        success = false,
                        status = "0",
                        message = "Login failed! Verify username and password"
                    };
                }
            }
            catch (Exception ex)
            {
                user = new User
                {
                    status = "-1",
                    message = "An error occured!"
                };
                ErrorLog(ex.Message);
            }
            return user;
        }

        public string GetPassword(string uname)
        {
            var procedureName = "getPassword";
            var parameters = new DynamicParameters();
            parameters.Add("username", uname, DbType.String, ParameterDirection.Input);
            using (var connection = _context.CreateConnection())
            {
                var pass =  connection.QueryFirst(procedureName, parameters, commandType: CommandType.StoredProcedure);
                return pass.password;
            }
            
        }
        public User auth(string uname, string password)
        {
            User user = new User();
            int i_am_in = 0;

            object message = "";
            password = GetHashedPassword(password);

            //Data data = new Data(configuration);
            string strvalue = GetPassword(uname);
            //int i_preset = Convert.ToInt16(strvalue.Trim());

            i_am_in = String.Compare(password, strvalue.Split('|')[0].Trim());
            if (i_am_in == 0) //This means they are the same
            {
                user = this.Login(uname);
            }
            else
                user = new User
                {
                    status = "4",
                    message = "Password is not Correct"
                };

            // TimeSpan dt_expiry = DateTime.Now - Convert.ToDateTime(strvalue.Split('|')[1]);
            /*
            if (i_preset == 1)
            {
                if (dt_expiry.Days < 90) //This is checking the validity period of the password
                {
                    
                    //status.InnerHtml = "Password is not correct";
                }
                else
                {
                    user = new User
                    {
                        status = "5",
                        message = "Password has expired, please change",
                        id = uname
                    };


                }
            }
            else //We will send you to the password change screen
            {
                user = new User
                {
                    status = "6",
                    message = "Please change Password",
                    id = uname
                };
            }*/
            return user;
        }

        public async Task<IEnumerable<User>> GetUser()
        {
            var query = "SELECT * FROM dbo.user";
            using (var connection = _context.CreateConnection())
            {
                var companies = await connection.QueryAsync<User>(query);
                return companies.ToList();
            }
        }


       
    }
}
