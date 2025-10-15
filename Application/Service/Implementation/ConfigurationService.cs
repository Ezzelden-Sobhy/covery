using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.Service.Interface.Cache;
using Application.ViewModels;
using AutoMapper;
using Data.Service;
using Data.UnitOfWork;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Service.Implementation
{
    public class ConfigurationService : ServiceBase<Configuration>, IConfigurationService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        private readonly ICacheService _cache;

        public ConfigurationService(IMapper mapper, UnitOfWork uoW, ICacheService cache)
        {
            _mapper = mapper;
            _UoW = uoW;
            _cache = cache;
        }

        public async Task<string?> GetConfigSearchForAllCategories()
        {
            var key = "config_search_for_all_categories";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<string?>(key);

            // otherwise load from DB...
            var data = await _UoW.ConfigurationRepository.GetFirstProjectionAsync<ConfigSearchForAllCategories>(
                config: _mapper.ConfigurationProvider,
                ProjectionParameters: new { },
                predicate: e => !e.Hidden);

            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data?.SearchForAllCategoriesAttributes;
        }

        public async Task<bool> UpdateConfigSearchForAllCategories(string? filterDate = null)
        {
            try
            {
                var config = await _UoW.ConfigurationRepository.GetQuery().FirstOrDefaultAsync();

                if (config != null)
                {
                    config.SearchForAllCategoriesAttributes = filterDate;
                    _UoW.ConfigurationRepository.Update(config);
                    var result = await _UoW.SaveChangesAsync(false) > 0;
                    if (result)
                    {
                        PushLog(Message(CommandResultType.UpdateSuccess));
                        return true;
                    }

                }
            }
            catch (Exception ex)
            {
            }

            PushLog(Message(CommandResultType.CreationFailed));

            return false;
        }

        public async Task<bool> AddAsync(Configuration configuration)
        {
            try
            {
                await _UoW.ConfigurationRepository.AddAsync(configuration);
                var result = await _UoW.SaveChangesAsync(false) > 0;
                if (result)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {
            }

            PushLog(Message(CommandResultType.CreationFailed));

            return false;
        }

        public async Task<bool> UpdateAsync(Configuration configuration)
        {
            try
            {
                _UoW.ConfigurationRepository.Update(configuration);
                var result = await _UoW.SaveChangesAsync(false) > 0;
                if (result)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));

                    return true;
                }
            }
            catch (Exception ex)
            {
            }

            PushLog(Message(CommandResultType.UpdateFailed));

            return false;
        }




        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var Configuration = await _UoW.ConfigurationRepository.GetByIdAsync(id);
                if (Configuration != null)
                {
                    Configuration.Deleted = true;
                    await _UoW.SaveChangesAsync(isTransaction: false);
                    PushLog(Message(CommandResultType.DeleteSuccess));

                    return true;
                }
            }
            catch (Exception ex)
            {
            }

            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _UoW.ConfigurationRepository.Any(e => e.Id == id);
        }


        public async Task<IEnumerable<ConfigurationVM>> GetConfigurationVmAsync(bool hidden = false)
        {
            return await _UoW.ConfigurationRepository.GetProjectionAsync<ConfigurationVM>(
                config: _mapper.ConfigurationProvider,
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<Configuration?> GetConfigurationAsync(int id, bool hidden = false)
        {
            return await _UoW.ConfigurationRepository.GetFirstAsync(e =>
                e.Id == id && (hidden == false || e.Hidden != hidden));
        }

        public async Task<Configuration?> GetFirstConfigurationAsync(bool hidden = false)
        {
            var key = $"get_first_configuration_{hidden}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<Configuration>(key);

            // otherwise load from DB...
            var data = await _UoW.ConfigurationRepository.GetFirstAsync(e => (hidden == false || e.Hidden != hidden));

            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;
        }

        public async Task<bool> SendDateToOdooManually()
        {
            var key = "send_to_odoo";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<bool>(key);

            // otherwise load from DB...
            var data = await _UoW.ConfigurationRepository.GetQuery().Select(e => e.SendDataToOdooManually)
                .FirstOrDefaultAsync();

            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;
        }



        public async Task<bool> AddTaxToProduct()
        {
            var key = "price_included_tax";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<bool>(key);

            // otherwise load from DB...
            var data = await _UoW.ConfigurationRepository.GetQuery().Select(e => e.PriceIncludedTax)
                .FirstOrDefaultAsync();

            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;
        }

        public async Task<bool> EnableOrderAsync()
        {
            var key = "enable_order";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<bool>(key);

            // otherwise load from DB...
            var data = await _UoW.ConfigurationRepository.GetQuery().Select(e => e.EnableOrder).FirstOrDefaultAsync();

            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;

        }

        public async Task<bool> EnableCartAsync()
        {
            var key = "enable_cart";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<bool>(key);

            // otherwise load from DB...
            var data = await _UoW.ConfigurationRepository.GetQuery().Select(e => e.EnableCart).FirstOrDefaultAsync();

            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;
        }

        public async Task<int> ReturnOrderDurationAsync()
        {
            var key = "return_order_duration";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<int>(key);

            // otherwise load from DB...
            var data = await _UoW.ConfigurationRepository.GetQuery().Select(e => e.ReturnOrderDuration).FirstOrDefaultAsync();

            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;
        }

        public Task<string> GetCurrencyAsync(string language = "en")
        {
            var result = language == "ar" ? GetCurrencyArabicAsync() : GetCurrencyEnglishAsync();

            return result;
        }

        public async Task<string?> GetCurrencyArabicAsync()
        {
            var key = "currency_arabic";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<string>(key);

            // otherwise load from DB...
            var data = await _UoW.ConfigurationRepository
                .GetQuery()
                .Select(e => e.CurrencyArabic)
                .FirstOrDefaultAsync();

            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;
        }

        public async Task<string?> GetCurrencyEnglishAsync()
        {
            var key = "currency_english";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<string>(key);

            // otherwise load from DB...
            var data = await _UoW.ConfigurationRepository
                .GetQuery()
                .Select(e => e.CurrencyEnglish)
                .FirstOrDefaultAsync();

            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;
        }

        public async Task<IEnumerable<Configuration>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.ConfigurationRepository.GetAsync(predicate: e => hidden == false || e.Hidden != hidden,
                orderBy: e => e.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id));
        }


        public async Task<ConfigurationLightVM?> GetConfigurationWebAsync(string language)
        {
            var key = $"configuration_web_{language}";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<ConfigurationLightVM>(key);

            // otherwise load from DB...
            var data = await _UoW.ConfigurationRepository.GetFirstProjectionAsync<ConfigurationLightVM>(
                config: _mapper.ConfigurationProvider,
                ProjectionParameters: new { language },
                predicate: e => !e.Hidden);

            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;
        }

        public async Task<(bool EnableFreeShipping, decimal OrderTotalExceed)> GetFreeShippingConfigAsync()
        {
            //var key = "free_Shipping_Config";

            //if (await _cache.ExistsAsync(key))
            //{
            //    return await _cache.GetAsync<(bool, decimal)>(key);
            //}

            var data = await _UoW.ConfigurationRepository
                .GetQuery()
                .Select(e => new { e.EnableFreeShipping, e.OrderTatalExceed })
                .FirstOrDefaultAsync();


           // await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return (data.EnableFreeShipping, data.OrderTatalExceed);
        }


        public async Task<int> ReturnCartCleanupIntervalAsync()
        {
            var key = "return_cart_cleanup_interval";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<int>(key);

            // otherwise load from DB...
            var data = await _UoW.ConfigurationRepository.GetQuery().Select(e => e.CartCleanupInterval).FirstOrDefaultAsync();

            // then cache it for 0 minutes
            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;
        }

        public async Task<SmsMisrConfiguration?> GetSmsMisrConfigurationAsync()
        {
            var key = "sms_misr_configuration";

            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<SmsMisrConfiguration>(key);

            var configuration = await _UoW.ConfigurationRepository.GetQuery()
                .Select(c => new
                {
                    c.EnableVerification,
                    c.MaxVerificationAttempts,
                    c.VerificationAttemptPeriodHours,
                    c.SMSEnvironment,
                    c.SMSMisrUsername,
                    c.SMSMisrPassword,
                    c.SMSMisrSender,
                    c.SMSMisrSenderTest,
                    c.SMSArTemplateToken,
                    c.SMSEnTemplateToken,
                    c.SmsMisrBaseUrl,
                })
                .FirstOrDefaultAsync();

            var smsMisrConfig = new SmsMisrConfiguration
            {
                EnableVerification = configuration.EnableVerification,
                MaxVerificationAttempts = configuration.MaxVerificationAttempts,
                VerificationAttemptPeriodHours = configuration.VerificationAttemptPeriodHours,
                Environment = configuration.SMSEnvironment,
                Username = configuration.SMSMisrUsername ?? string.Empty,
                Password = configuration.SMSMisrPassword ?? string.Empty,
                Sender = configuration.SMSMisrSender ?? string.Empty,
                SenderTest = configuration.SMSMisrSenderTest ?? string.Empty,
                ArTemplateToken = configuration.SMSArTemplateToken ?? string.Empty,
                EnTemplateToken = configuration.SMSEnTemplateToken ?? string.Empty,
                BaseUrl = configuration.SmsMisrBaseUrl ?? string.Empty,
            };

            await _cache.SetAsync(key, smsMisrConfig, Config.AbsoluteExpirationMinute);

            return smsMisrConfig;
        }

        public async Task<VerificationConfiguration?> GetVerificationConfigurationAsync()
        {
            var key = "verification_configuration";

            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<VerificationConfiguration>(key);

            var configuration = await _UoW.ConfigurationRepository.GetQuery()
                .Select(c => new
                {
                    c.EnableVerification,
                    c.MaxVerificationAttempts,
                    c.VerificationAttemptPeriodHours,
                    c.OTPExpiryMinutes
                })
                .FirstOrDefaultAsync();

            var verificationConfig = new VerificationConfiguration
            {
                EnableVerification = configuration.EnableVerification,
                MaxVerificationAttempts = configuration.MaxVerificationAttempts,
                VerificationAttemptPeriodHours = configuration.VerificationAttemptPeriodHours,
                OTPExpiryMinutes = configuration.OTPExpiryMinutes
            };

            await _cache.SetAsync(key, verificationConfig, Config.AbsoluteExpirationMinute);

            return verificationConfig;
        }
        public async Task<bool> GetEnableVerificationAsync()
        {
            var key = "enable_verify";
            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<bool>(key);

            var data = await _UoW.ConfigurationRepository.GetQuery().Select(e => e.EnableVerification).FirstOrDefaultAsync();

            await _cache.SetAsync(key, data, Config.AbsoluteExpirationMinute);
            return data;
        }

        public async Task<PaymobConfiguration?> GetPaymobConfigurationAsync()
        {
            var key = "paymob_configuration";

            if (await _cache.ExistsAsync(key))
                return await _cache.GetAsync<PaymobConfiguration>(key);

            var configuration = await _UoW.ConfigurationRepository.GetQuery()
                .Select(c => new
                {
                    c.PaymobApiKey,
                    c.PaymobSecretKey,
                    c.PaymobPublicKey,
                    c.PaymobHMAC,
                    c.PaymobCardIntegrationId,
                    c.PaymobMobileWalletIntegrationId,
                    c.PaymobVaLUIntegrationId,
                    c.PaymobApplePayIntegrationId,
                    c.PaymobCashIntegrationId,
                    c.PaymobExpiration
                })
                .FirstOrDefaultAsync();

            var config = new PaymobConfiguration
            {
                PaymobApiKey = configuration?.PaymobApiKey ?? string.Empty,
                PaymobSecretKey = configuration?.PaymobSecretKey ?? string.Empty,
                PaymobPublicKey = configuration?.PaymobPublicKey ?? string.Empty,
                PaymobHMAC = configuration?.PaymobHMAC ?? string.Empty,
                PaymobCardIntegrationId = configuration?.PaymobCardIntegrationId ?? 0,
                PaymobMobileWalletIntegrationId = configuration?.PaymobMobileWalletIntegrationId ?? 0,
                PaymobVaLUIntegrationId = configuration?.PaymobVaLUIntegrationId ?? 0,
                PaymobApplePayIntegrationId = configuration?.PaymobApplePayIntegrationId ?? 0,
                PaymobCashIntegrationId = configuration?.PaymobCashIntegrationId ?? 0,
                PaymobExpiration = configuration?.PaymobExpiration ?? 0
            };

            await _cache.SetAsync(key, config, Config.AbsoluteExpirationMinute);

            return config;
        }
    }
}