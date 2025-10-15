using Amazon;
using Domain.Models;
using Domain.Models.Order;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Cryptography;

namespace Data.Service
{
    public static class Config
    {
        static Config()
        {
            UpdateProperties(Env);
        }

        public static SysEnvironment Env = SysEnvironment.Development;
        public static ReturnStatus ReturnStatus = ReturnStatus.Submitted;


        public static string RecaptchaSiteKey { get; set; } = "6LdIohUqAAAAAJCb5BUOgHPl42RPafubFXw_G4SP";
        public static int CategoryNavbarCount { get; set; } = 8;
        public static string ProjectName { get; set; } = "Covery Egypt";
        public static string SiteName { get; set; } = "Covery";
        public static string LogoPath { get; set; } = "/images/shared/logo.svg";
        public static string BaseS3URL { get; set; } = "";
        public static string BaseURL { get; set; } = "";
        public static string Placeholder { get; set; } = "images/front/placeholder.png";
        public static string ConnectionString { get; set; }
        public static string AWSAccessKey { get; set; } = "AKIARHJJM6NRNOUQDTXZ";
        public static string AWSSecretKey { get; set; } = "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";
        public static string AWSImagePath { get; set; } = "uploads/images/";
        public static string AWSFilePath { get; set; } = "uploads/files/";
        public static string AWSBucketAssets { get; set; } = "covery-assets";
        public static string AdminUserId { get; set; } = "0985d53e-5f60-4622-a1ab-2a6203ffc7d9";
        public static string Domain { get; set; }
        public static string OdooBaseUrl { get; set; }
        public static string OdooLoginUsername { get; set; }
        public static string OdooDBName { get; set; }
        public static string OdooLoginPassword { get; set; }
        public static string API { get; set; }
        public static string Website { get; set; }
        public static string JWTWebIssuer { get; set; }
        public static string JWTWebAudience { get; set; }
        public static string JWTWebKey { get; set; }
        public static string AssetsDomain { get; set; }
        public static string ImageflowS3Key { get; set; } = "/assets/";
        public static string ImageResizerAdmin { get; set; } = "?w=100&h=100&scale=both&mode=pad";
        public static string ImageResizerBox { get; set; } = "?w=600&h=600&scale=both&mode=pad";

        public static string ImageResizerBox_325 { get; set; } =
            "?w=325&h=325&scale=both&mode=pad&scale=both&mode=crop&bgcolor=white";

        public static string ImageResizerBanner { get; set; } = "?w=1920&scale=both&mode=pad";
        public static string PictureBaseURL { get; set; }
        public static string AssetsURL { get; set; } = "https://.com";
        public static string Environment { get; set; }

        public const string UserTrack = "UserTrack";
        public static RegionEndpoint RegionEndpoint { get; set; } = RegionEndpoint.EUCentral1;

        public static string FcmKeyFile { get; set; } = "  ";
        public static string FcmProjectName { get; set; } = "  ";
        public static string FcmSenderId { get; set; } = "4833091569380";
        public static string FcmServerKey { get; set; } = "AAAAc";
        public static TimeSpan AbsoluteExpirationMinute { get; set; } = TimeSpan.FromSeconds(1);

        public static string SecureKey { get; set; } = "ohkjgK+8Wk42dwUmU11k0jzQPGY4P8vSY7j34cgN4RY=";



        #region Paymob

        public static string PaymobBaseUrl { get; set; } = "https://accept.paymobsolutions.com/api";
        public static string PaymobAPIUrl { get; set; } = "https://accept.paymob.com";
        public static string PaymobCurrency { get; set; } = "EGP";
        public static string Country { get; set; } = "Egypt";
        public static string PaymobDeliveryNeeded { get; set; } = "false";
        public static string PaymobDummyInput { get; set; } = "N/A";
        public static string PaymobLockOrderWhenPaid { get; set; } = "false";
        public static decimal CentsPoundConverter { get; set; } = 100m;
        public static decimal CentsPound { get; set; } = 100;

       
        public static string GetPaymentLinkIntention(string clientSecret , string paymobPublicKey )
        {
            return $"https://accept.paymob.com/unifiedcheckout/?publicKey={paymobPublicKey}&clientSecret={clientSecret}";
        }



        #endregion




        private static void UpdateProperties(SysEnvironment env)
        {
            switch (env)
            {
                case SysEnvironment.Production:
                    Environment = "prod";
                    Domain = "coveryegypt.com";
                    Website = $"https://{Domain}";
                    JWTWebIssuer = "coveryegypt.com";
                    JWTWebAudience = "coveryegypt.com";
                    AssetsURL = "http://assets.coveryegypt.com/";
                    JWTWebKey = "29453559b5dbaV61f4V0ac335f9e89d8d321";
                    API = $"https://api.{Domain}";
                    AssetsDomain = "http://assets.coveryegypt.com/";
                    PictureBaseURL = $"{AssetsDomain}";
                    AssetsURL = ImageflowS3Key;
                    ConnectionString =
                        "Server=database-1-instance-1.ceyfycidduze.eu-central-1.rds.amazonaws.com;Port=5432;Database=coveryegypt_dev;User Id=postgres;Password=YAaYqvnAZZz4JI";


                    OdooBaseUrl = "   ";
                    OdooLoginUsername = " ";
                    OdooLoginPassword = " ";
                    OdooDBName = " ";
                    break;

                case SysEnvironment.Development:

                    Environment = "dev";
                    Domain = "coveryegypt.com";
                    Website = $"https://dev.{Domain}";
                    JWTWebIssuer = Domain;
                    JWTWebAudience = Domain;
                    JWTWebKey = "29453559b5dbaV61f4V0ac335f9e89d8d321";
                    API = $"https://api.{Domain}";
                    AssetsDomain = "http://assets.coveryegypt.com/";
                    PictureBaseURL = $"{AssetsDomain}";
                    AssetsURL = ImageflowS3Key;

                    //ConnectionString = "Server=localhost;Port=5432;Database=covery_dev;User Id=postgres;Password=2enCgT)4U";
                    ConnectionString =
                        "Server=3.69.22.2;Port=5432;Database=covery_dev;User Id=postgres;Password=2enCgT)4U";

                    OdooBaseUrl = "2bodoo-covery-staging-18998425.dev.odoo.com";
                    OdooLoginUsername = " ";
                    OdooLoginPassword = " ";
                    OdooDBName = " ";

                    break;

                case SysEnvironment.Local:

                    Environment = "local";
                    Domain = "localhost:7276";
                    Website = $"https://{Domain}";
                    JWTWebIssuer = Domain;
                    JWTWebAudience = Domain;
                    JWTWebKey = "29453559b5dbaV61f4V0ac335f9e89d8d321";
                    API = $"https://api.{Domain}";
                    AssetsDomain = "http://assets.coveryegypt.com/";
                    PictureBaseURL = $"{AssetsDomain}";
                    AssetsURL = ImageflowS3Key;
                    //ConnectionString = "Server=localhost;Port=5432;Database=covery_dev;User Id=postgres;Password=01023531960";
                    ConnectionString =
                        "Server=3.69.22.2;Port=5432;Database=covery_dev;User Id=postgres;Password=2enCgT)4U";

                    OdooBaseUrl = "   ";
                    OdooLoginUsername = " ";
                    OdooLoginPassword = " ";
                    OdooDBName = " ";

                    break;
            }
        }


        public static string GetSQSUrl(OperationType type)
        {
            string baseUrl = Config.Env switch
            {
                SysEnvironment.Production => "https://sqs.eu-west-1.amazonaws.com/841623599435/",
                SysEnvironment.Development => "https://sqs.eu-west-1.amazonaws.com/841623599435/",
                SysEnvironment.Local => "https://sqs.eu-west-1.amazonaws.com/841623599435/",
                _ => throw new InvalidOperationException("Invalid environment")
            };

            return type switch
            {
                OperationType.AddProduct or OperationType.EditProduct => $"{baseUrl}Product",
                OperationType.AddCategory or OperationType.EditCategory => $"{baseUrl}Brand_Category",
                OperationType.AddUser or OperationType.EditUser => $"{baseUrl}Customer",
                OperationType.AddWarehouse or OperationType.EditWarehouse => $"{baseUrl}Warehouse",
                _ => throw new ArgumentOutOfRangeException(nameof(type), "Invalid operation type")
            };
        }


        public static List<string> HiddenUsers()
        {
            return new List<string>()
            {
                "494b2239-5bd6-45e0-a2e4-b1b36ffb18ef", "74e5ca29-0135-4d98-8160-2a51394c8cec",
                "1b2d7150-805c-4863-885d-eb19093979e4", "fa4973c0-54a9-4322-9f01-b19ea83cd530"
            };
        }


        public static MemoryCacheEntryOptions GetCacheEntryOptionMinute()
        {
            return new MemoryCacheEntryOptions
            {
                // AbsoluteExpiration = DateTime.Now.AddMinutes(AbsoluteExpirationMinute),
                // SlidingExpiration = TimeSpan.FromMinutes(SlidingExpirationMinute),
                //
                AbsoluteExpiration = DateTime.Now.AddMinutes(5),
                SlidingExpiration = TimeSpan.FromMinutes(5),
                Size = 1024,
            };
        }


        public static bool OrderTrackProcess(OrderStatus status)
        {
            var valid = false;
            switch (status)
            {
                case OrderStatus.Submitted:
                case OrderStatus.Pending:
                case OrderStatus.Confirmed:
                case OrderStatus.OutForDelivery:
                case OrderStatus.Delivered:
                    valid = true;
                    break;
            }

            return valid;
        }

        public static string? GetIpAddress(IHttpContextAccessor _httpContextAccessor)
        {
            var ipAddress =
                string.IsNullOrEmpty(_httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString())
                    ? "0:0:0:1"
                    : _httpContextAccessor.HttpContext.Connection?.RemoteIpAddress?.ToString();
            return ipAddress;
        }

        
        public static string? GetPaymentStatus(OdooReturnStatus status)
        {
            string? html = null;
            switch (status)
            {
                case OdooReturnStatus.Pending:
                    html = "<span class='badge badge-warning'>Pending</span>";
                    break;
                case OdooReturnStatus.NotPaid:
                    html = "<span class='badge badge-danger'>Not Paid</span>";
                    break;
                case OdooReturnStatus.Paid:
                    html = "<span class='badge badge-success'>Paid</span>";
                    break;
                case OdooReturnStatus.Partial:
                    html = "<span class='badge badge-info'>Partial</span>";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(status), status, null);
            }
         
            return html;
        }

        public static string? GetUserId(IHttpContextAccessor _httpContextAccessor,
            UserManager<ApplicationUser> _userManager)
        {
            var updatedByUserId = _httpContextAccessor?.HttpContext?.User != null
                ? _userManager.GetUserId(_httpContextAccessor?.HttpContext?.User) ??
                  AdminUserId
                : AdminUserId;
            return updatedByUserId;
        }

    
    }
}