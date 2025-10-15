using Application.Service.Interface.Base;
using Domain.Models;

namespace Application.Service.Interface
{
    public interface IConfigurationService : IService
    {
        public Task<IEnumerable<Configuration>> GetAllAsync(bool hidden = false);
        Task<IEnumerable<ConfigurationVM>> GetConfigurationVmAsync(bool hidden = false);
        public Task<Configuration?> GetConfigurationAsync(int id, bool hidden = false);
        public Task<Configuration?> GetFirstConfigurationAsync( bool hidden = false);
        public Task<bool> SendDateToOdooManually();
        public Task<string> GetCurrencyAsync(string language);
        public Task<string?> GetCurrencyArabicAsync();
        public Task<string?> GetCurrencyEnglishAsync();
        public Task<string?> GetConfigSearchForAllCategories();
        public Task<bool> UpdateConfigSearchForAllCategories(string? filterDate = null);

        public Task<bool> AddAsync(Configuration configuration);
        public Task<bool> UpdateAsync(Configuration configuration);
        public Task<bool> DeleteAsync(int id);
        public Task<bool> AnyAsync(int id);
        public Task<ConfigurationLightVM?> GetConfigurationWebAsync(string language);
        public Task<bool> AddTaxToProduct();
        public Task<bool> EnableOrderAsync();
        public Task<bool> EnableCartAsync();
        public Task<int> ReturnOrderDurationAsync();

        Task<(bool EnableFreeShipping, decimal OrderTotalExceed)> GetFreeShippingConfigAsync();
        Task<int> ReturnCartCleanupIntervalAsync();
        Task<VerificationConfiguration?> GetVerificationConfigurationAsync();
        Task<SmsMisrConfiguration?> GetSmsMisrConfigurationAsync();
        Task<bool> GetEnableVerificationAsync();
        Task<PaymobConfiguration?> GetPaymobConfigurationAsync();
    }
}
