
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MerchantAPI.DataObjects;
using MerchantAPI.Models;
namespace MerchantAPI.Services
{




    public class BankManager
    {
        private readonly DataManager _dataManager;

        public BankManager(DataManager dataManager)
        {
            _dataManager = dataManager;
        }

        public async Task<List<Bank>> GetAllBanks()
        {
            return await _dataManager.ExecuteBanksProcedure(6);
        }

        public async Task<List<Bank>> GetAllBanksByCountry(string countryCode)
        {
            return await _dataManager.ExecuteBanksProcedure(1, countryCode: countryCode);
        }

        public async Task<List<Bank>> GetActiveBanks(string countryCode)
        {
            return await _dataManager.ExecuteBanksProcedure(2, countryCode: countryCode);
        }

        public async Task<Bank> ActivateBank(int entryId)
        {
            var result = await _dataManager.ExecuteBanksProcedure(3, entryId: entryId);
            return result.Count > 0 ? result[0] : null;
        }

        public async Task<Bank> DeactivateBank(int entryId)
        {
            var result = await _dataManager.ExecuteBanksProcedure(4, entryId: entryId);
            return result.Count > 0 ? result[0] : null;
        }

        public async Task<Bank> EditBank(
            int entryId,
            string bankCode = null,
            string bankName = null,
            string deliveryTime = null,
            double? bankLimit = null,
            string currencyCode = null)
        {
            var result = await _dataManager.ExecuteBanksProcedure(
                5,
                entryId: entryId,
                bankCode: bankCode,
                bankName: bankName,
                deliveryTime: deliveryTime,
                bankLimit: bankLimit,
                currencyCode: currencyCode);

            return result.Count > 0 ? result[0] : null;
        }
    }
}

