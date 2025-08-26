using MerchantAPI.DataObjects;
using MerchantAPI.Repo;
using MerchantAPI.Utilities;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MerchantAPI.AdminObjects
{
    public class AdminManager
    {
        string Ega = ConfigManager.AppSetting["AppSettings:GlobalAPI"];
        DataManager data = new DataManager();
        Repository repo = new Repository();
        // Add this field to the AdminManager class
        private readonly ILogger<AdminManager> log;
       

        public AddResponse Commissions(CommissionsObject req)
        {
            AddResponse resp = new AddResponse();
            resp = data.InsUpdCharges(req);
            return resp;

        }
        public AddResponse AddMerchant(MerchantObject req)
        {
            AddResponse resp = new AddResponse();
            resp = data.InsUpdMerchant(req);
            return resp;

        }
        public async Task<AddResponse> AddFunding(FundingRequest req)
        {
            //var exist = GetFunds(3, req.ClientId);
            AddResponse resp = new AddResponse();
            var payload = JsonConvert.SerializeObject(req, Newtonsoft.Json.Formatting.Indented);

            //log.LogInformation("INFO: Json payload " + payload + " created successfully");//log payload
            var client = new RestClient();
            var request = new RestRequest(Ega + "Accounts/prefund", Method.Post);
            // request.AddHeader("Authorization", "Token " + CollectToken);
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", payload, ParameterType.RequestBody);
            RestResponse response = await client.ExecuteAsync(request);
            var respo = JsonConvert.DeserializeObject(response.Content.ToString());
            //log.Info("INFO: Result received: " + cat);
           if (respo != null && respo.ToString() == "Updated")
            {
                //return cat;
                // Replace this line:
                // log.Info("INFO: Json payload " + payload + " created successfully");//log payload

                // With the following line:
                //log.LogInformation("INFO: Json payload {Payload} created successfully", payload);//log payload
                resp = new AddResponse
                {
                    status = "Successful",
                    code = "200",
                    message = "Transfer Successful",
                    walletid = req.clientId
                };
            }
            else
            {
                resp = new AddResponse
                {
                    status = "Failed",
                    code = "404",
                    message = "Transfer Failed",


                };

            
        }
            return resp;
        }
        public async Task<AddResponse> MoveFunding(SettlementRequest req)
        {
            var exist = GetFunds(3, int.Parse(req.clientId));
            AddResponse resp = new AddResponse();
            
            
               if(exist.CollectBalance < req.amount)
                {
                    resp = new AddResponse
                    {
                        status = "Failed",
                        code = "404",
                        message = "Balance not enough to perform transaction",


                    };
                }

            else

            {


                var payload = JsonConvert.SerializeObject(req, Newtonsoft.Json.Formatting.Indented);

                //log.Info("INFO: Json payload " + payload + " created successfully");//log payload
                var client = new RestClient();
                var request = new RestRequest(Ega + "Accounts/settlements", Method.Post);
               // request.AddHeader("Authorization", "Token " + CollectToken);
                request.AddHeader("Content-Type", "application/json");
                request.AddParameter("application/json", payload, ParameterType.RequestBody);
                RestResponse response = await client.ExecuteAsync(request);
                //resp = JsonConvert.DeserializeObject(response.Content.ToString());
                //log.Info("INFO: Result received: " + cat);
                if (response != null && response.Content.ToString() == "Updated")
                {
                    //return cat;
                    resp = new AddResponse
                    {
                        status = "Successful",
                        code = "200",
                        message = "Transfer Successful",
                        walletid = req.clientId
                    };
                }
                else
                {
                    resp = new AddResponse
                    {
                        status = "Failed",
                        code = "404",
                        message = "Transfer Failed",


                    };

                }
            }
            return resp;
        }

        public AddResponse AddApplication(ApplicationObject req)
        {
            AddResponse resp = new AddResponse();
            resp = data.InsUpdApplication(req);
            return resp;

        }

        public AddResponse AddFX(FXRequest req)
        {
            AddResponse resp = new AddResponse();
            resp = data.InsUpdFX(req);
            return resp;

        }
        public AddResponse AddUser(UserObjects req)
        {

            req.password = repo.GetHashedPassword(req.password);
            AddResponse resp = new AddResponse();
            resp = data.InsUpdUser(req);
            return resp;

        }
        public AddResponse AddService(CommissionsObject req)
        {
            AddResponse resp = new AddResponse();
            resp = data.InsUpdService(req);
            return resp;

        }
        public Object GetValues(int ieng, int cli)
        {
            Object resp = "";
            resp = data.GetValues(ieng, cli);
            return resp;

        }
        public Object GetFX(int ieng, string currency)
        {
            Object resp = "";
            resp = data.GetFX(ieng, currency);
            return resp;

        }

        public Object GetApps(int ieng, int clientid)
        {
            Object resp = "";
            resp = data.GetApps(ieng, clientid);
            return resp;

        }
        public Object GetUsers(int ieng, int clientid)
        {
            Object resp = "";
            resp = data.GetUsers(ieng, clientid);
            return resp;

        }
        public FundingObjects GetFunds(int ieng, int clientid)
        {

            FundingObjects resp = new FundingObjects();
            resp = data.GetFunding(ieng, clientid);
            return resp;

        }
   

        public AddResponse Refund(string tid)
        {

            AddResponse resp = new AddResponse();
            var client = new RestClient();
           
            var request = new RestRequest(Ega + "refund?code=" + tid,Method.Post);
            RestResponse response = client.Execute(request);
            if (response != null)
            {

                resp = new AddResponse
                {
                    code = "200",
                    message = "Refund Successful",
                    status = "Successful",

                };

                return resp;
            }
            else
            {
                //resp = data.GetFunding(ieng, clientid);
                resp = new AddResponse
                {
                    code = "404",
                    message = "Refund Failed",
                    status = "Failed",

                };
                return resp;
            }
        }


        public AddResponse Status(string tid)
        {

            AddResponse resp = new AddResponse();
            var client = new RestClient();
           
            var request = new RestRequest(Ega + "Refund?code=" + tid,Method.Post);
            RestResponse response = client.Execute(request);
            //resp = data.GetFunding(ieng, clientid);
            resp = new AddResponse
            {
                code = "200",
                message = "Refund Successful",
                status = "Successful",

            };
            return resp;

        }

        // Add a constructor to initialize the logger
   
    }
}
