using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;

namespace Domain.Models;

public class Configuration : EntityBase<int>
{


    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "Arabic Name")]
    public string ArName { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "English Name")]
    public string EnName { get; set; }

    [Display(Name = "Enable Cart")]
    public bool EnableCart { get; set; }
    [Display(Name = "Enable Order")]
    public bool EnableOrder { get; set; }


    [Display(Name = "Return Order Duration")]
    public int ReturnOrderDuration { get; set; }


    [DisplayName("Arabic Meta Description")]
    [UIHint("Textarea")]
    [MaxLength(500, ErrorMessage = "Maximum characters is 500 character")]
    public string? ArMetaDescription { get; set; }

    [DisplayName("English Meta Description")]
    [UIHint("Textarea")]
    [MaxLength(500, ErrorMessage = "Maximum characters is 500 character")]
    public string? EnMetaDescription { get; set; }


    [DisplayName("Arabic Footer Brief")]
    [UIHint("Textarea")]
    public string? ArFooterBrief { get; set; }

    [DisplayName("English Footer Brief")]
    [UIHint("Textarea")]
    public string? EnFooterBrief { get; set; }


    [DisplayName("Arabic Keywords")]
    [UIHint("Tag")]

    public string? ArKeywords { get; set; }

    [DisplayName("English Keywords")]
    [UIHint("Tag")]

    public string? EnKeywords { get; set; }

    public bool SendDataToOdooManually { get; set; }


    [DisplayName("Android Link")]

    public string? Android { get; set; }
    [DisplayName("IOS Link")]

    public string? IOS { get; set; }


    [DisplayName("Facebook Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? Facebook { get; set; }


    [DisplayName("Twitter Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? Twitter { get; set; }

    [DisplayName("Phone Number")]

    public string? PhoneNumber { get; set; }


    [DisplayName("Youtube Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? Youtube { get; set; }


    [DisplayName("LinkedIn Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? LinkedIn { get; set; }


    [DisplayName("Instagram Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? Instagram { get; set; }

    [DisplayName("Tiktok Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? Tiktok { get; set; }

    [DisplayName("Snapchat Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? Snapchat { get; set; }


    [DisplayName("Default Email Address")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? DefaultEmail { get; set; }


    [DisplayName("Default Email Name")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? DefaultEmailName { get; set; }


    [DisplayName("Default Notification Emails")]
    [MaxLength(500, ErrorMessage = "Maximum characters is 255 character")]
    [UIHint("Tag")]
    public string? DefaultNotificationEmails { get; set; }


    [DisplayName("Picture")]
    [UIHint("PicUploader")]

    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? SocialPicture { get; set; }


    [DisplayName("Login Banner")]
    [UIHint("PicUploader")]
    public string? LoginBanner { get; set; }

    [DisplayName("Sign UpBanner")]
    [UIHint("PicUploader")]
    public string? SignUpBanner { get; set; }

    [DisplayName("English Location")]
    public string? Location { get; set; }
    [DisplayName("Arabic Location")]
    public string? ArLocation { get; set; }


    [DisplayName("Currency English")]
    public string? CurrencyEnglish { get; set; }

    [DisplayName("Currency Arabic")]
    public string? CurrencyArabic { get; set; }



    [DisplayName("Website URL")]
    public string? WebsiteURL { get; set; }

    [DisplayName("Email Sender")]

    public string? EmailSender { get; set; }

    [DisplayName("Password Email Sender")]
    public string? PasswordEmailSender { get; set; }

    [DisplayName("Port")]
    public int? Port { get; set; }

    [DisplayName("Use SSL")]
    [DefaultValue(false)]
    public bool UseSSL { get; set; }

    [DisplayName("Price Included Tax")]
    [DefaultValue(false)]
    public bool PriceIncludedTax { get; set; }


    [DisplayName("Host")]
    public string? Host { get; set; }


    [DisplayName("Google Analytics Code")]
    [MaxLength(1000, ErrorMessage = "Maximum characters is 1000 character")]
    [UIHint("MiniEditor")]
    public string? GoogleAnalytics { get; set; }

    [DisplayName("Google Analytics Emails")]
    [MaxLength(1000, ErrorMessage = "Maximum characters is 1000 character")]
    public string? GoogleAnalyticsEmail { get; set; }

    [DisplayName("SEO Scripts")]
    [UIHint("Textarea")]
    public string? SEOScripts { get; set; }


    [DisplayName("Enable Subscription")]
    [DefaultValue(false)]
    public bool EnableSubscription { get; set; }

    [DisplayName("Enable OTP")]
    [DefaultValue(false)]
    public bool EnableOTP { get; set; }


    public int Tax { get; set; }

    public int CleanCartAfter { get; set; }

    public int CleanOrderAfter { get; set; }

    public SmsProvidersList SmsProvider { get; set; }

    [DisplayName("App Id")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? UnifonicAppId { get; set; }

    [DisplayName("Sender")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? UnifonicSender { get; set; }

    // public int HidePrice { get; set; }
    //
    // public int HideURL { get; set; }

    public string? SearchForAllCategoriesAttributes { get; set; }

    [DisplayName("Enable Free Shipping")]
    [DefaultValue(false)]
    public bool EnableFreeShipping { get; set; }

    [DisplayName("Order Total Exceed This Value")]
    public decimal OrderTatalExceed { get; set; }

    [Display(Name = "Cart Cleanup Interval")]
    public int CartCleanupInterval { get; set; }

    // SMS Misr Integration Fields
    [DisplayName("Enable Verification")]
    public bool EnableVerification { get; set; }

    [DisplayName("Max Verification Attempts")]
    public int MaxVerificationAttempts { get; set; }

    [DisplayName("Verification Attempt Period (Hours)")]
    public int VerificationAttemptPeriodHours { get; set; }
   
    [DisplayName("OTP Expiry Minutes")]
    public int OTPExpiryMinutes { get; set; }

    [DisplayName("SMS Environment")]
    public SmsMisrEnvironment SMSEnvironment { get; set; }

    [DisplayName("SMS Username")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? SMSMisrUsername { get; set; }

    [DisplayName("SMS Password")]
    public string? SMSMisrPassword { get; set; }
    
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [DisplayName("SMS Sender")]
    public string? SMSMisrSender { get; set; }

    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [DisplayName("SMS Sender Test")]
    public string? SMSMisrSenderTest { get; set; }

    [DisplayName("SMS Arabic Template Token")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? SMSArTemplateToken { get; set; }

    [DisplayName("SMS English Template Token")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? SMSEnTemplateToken { get; set; }

    [DisplayName("SMS Base URL")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? SmsMisrBaseUrl { get; set; }

    // Paymob Integration Fields
    [DisplayName("Paymob API Key")]
    public string? PaymobApiKey { get; set; }

    [DisplayName("Paymob Secret Key")]
    public string? PaymobSecretKey { get; set; }
    
    [DisplayName("Paymob Public Key")]
    public string? PaymobPublicKey { get; set; }

    [DisplayName("Paymob HMAC")]
    public string? PaymobHMAC { get; set; }

    [DisplayName("Paymob Card IntegrationId")]
    public int PaymobCardIntegrationId { get; set; }

    [DisplayName("Paymob Mobile Wallet IntegrationId")]
    public int PaymobMobileWalletIntegrationId { get; set; }

    [DisplayName("Paymob VaLU IntegrationId")]
    public int PaymobVaLUIntegrationId { get; set; }

    [DisplayName("Paymob Apple Pay IntegrationId")]
    public int PaymobApplePayIntegrationId { get; set; }
    
    [DisplayName("Paymob Cash IntegrationId")]
    public int PaymobCashIntegrationId { get; set; }

    [DisplayName("Paymob Expiration")]
    public int PaymobExpiration { get; set; }

}
public enum SmsMisrEnvironment
{
    [Display(Name = "Live")]
    Live = 1,

    [Display(Name = "Test")]
    Test = 2,
}
public enum SmsProvidersList
{
    Amazon = 0,
    Unifonic = 1
}
public class SMSProvider
{
    public SmsProvidersList SmsProvider { get; set; }
    public string? UnifonicAppId { get; set; }
    public string? UnifonicSender { get; set; }

}
public class ConfigurationVM
{
    [Required(ErrorMessage = "Required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [DisplayName("Name")]
    public string Name { get; set; }


    [DisplayName("Meta Description")]
    [MaxLength(500, ErrorMessage = "Maximum characters is 500 character")]
    public string? MetaDescription { get; set; }


    [DisplayName("Keywords")]
    public string? Keywords { get; set; }


    [DisplayName("Facebook Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? Facebook { get; set; }


    [DisplayName("Twitter Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? Twitter { get; set; }


    [DisplayName("Youtube Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? Youtube { get; set; }


    [DisplayName("LinkedIn Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? LinkedIn { get; set; }


    [DisplayName("Instragram Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? Instagram { get; set; }

    [DisplayName("Tiktok Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? Tiktok { get; set; }

    [DisplayName("Snapchat Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? Snapchat { get; set; }

    [DisplayName("WhatsApp Link")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? WhatsApp { get; set; }


    [DisplayName("DefaultEmail Address")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? DefaultEmail { get; set; }


    [DisplayName("Default Email Name")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? DefaultEmailName { get; set; }


    [DisplayName("Default Notification Emails")]
    [MaxLength(500, ErrorMessage = "Maximum characters is 255 character")]
    public string? DefaultNotificationEmails { get; set; }


    [DisplayName("Social Picture")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    public string? SocialPicture { get; set; }


    [DisplayName("Website URL")]
    public string? WebsiteURL { get; set; }

    [DisplayName("Email Sender")]
    [EmailAddress(ErrorMessage = "Enter a valid e-mail address")]
    public string? EmailSender { get; set; }

    [DisplayName("Password Email Sender")]
    public string? PasswordEmailSender { get; set; }

    [DisplayName("Port")]
    public int? Port { get; set; }

    [DisplayName("Use SSL")]
    [DefaultValue(false)]
    public bool UseSSL { get; set; }

    [DisplayName("Host")]
    public string? Host { get; set; }


    [DisplayName("Google Analytics Code")]
    [MaxLength(1000, ErrorMessage = "Maximum characters is 1000 character")]
    public string? GoogleAnalytics { get; set; }

    [DisplayName("Google Analytics Emails")]
    [MaxLength(1000, ErrorMessage = "Maximum characters is 1000 character")]
    public string? GoogleAnalyticsEmail { get; set; }

    [DisplayName("SEO Scripts")]
    public string? SEOScripts { get; set; }

    public string? SearchForAllCategoriesAttributes { get; set; }



}


#region Web ViewModels

public class ConfigurationLightVM
{
    public string? FooterBrief { get; set; }
    public string? Twitter { get; set; }
    public string? Facebook { get; set; }
    public string? Instagram { get; set; }
    public string? Location { get; set; }
    public string? LinkedIn { get; set; }
    public string? PhoneNumber { get; set; }
    public string? DefaultEmail { get; set; }
    public string? LoginBanner { get; set; }
    public string? SignUpBanner { get; set; }

}
public class TaxVM
{
    public int Tax { get; set; }
}
public class ConfigSearchForAllCategories
{
    public string? SearchForAllCategoriesAttributes { get; set; }
}
public class VerificationConfiguration
{
    public bool EnableVerification { get; set; }
    public int MaxVerificationAttempts { get; set; }
    public int VerificationAttemptPeriodHours { get; set; }
    public int OTPExpiryMinutes { get; set; }

}
public class SmsMisrConfiguration
{
    public bool EnableVerification { get; set; }
    public int MaxVerificationAttempts { get; set; }
    public int VerificationAttemptPeriodHours { get; set; }
    public SmsMisrEnvironment Environment { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string? Sender { get; set; }
    public string? SenderTest { get; set; }
    public string? ArTemplateToken { get; set; }
    public string? EnTemplateToken { get; set; }
    public string? BaseUrl { get; set; }
}

public class PaymobConfiguration
{
    public string? PaymobApiKey { get; set; }
    public string? PaymobSecretKey { get; set; }
    public string? PaymobPublicKey { get; set; }
    public string? PaymobHMAC { get; set; }
    public int PaymobCardIntegrationId { get; set; }
    public int PaymobMobileWalletIntegrationId { get; set; }
    public int PaymobVaLUIntegrationId { get; set; }
    public int PaymobApplePayIntegrationId { get; set; }
    public int PaymobCashIntegrationId { get; set; }
    public int PaymobExpiration { get; set; }

}
#endregion