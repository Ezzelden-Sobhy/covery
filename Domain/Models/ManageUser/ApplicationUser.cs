using Domain.Models.ManageUser;
using Domain.Models.Product;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Domain.Models
{
    // Add profile data for application users by adding properties to the ApplicationUser class

    public class ApplicationUser : IdentityUser<string>
    {
        public string? CreatedById { get; set; }
        public string? UpdatedById { get; set; }
        public int? OdooCustomerId { get; set; }
        public Provider Provider { get; set; } = Provider.Web;
        public UserInfo? UserInfo { get; set; }
        public LoginInfo? LoginInfo { get; set; }
        public BankInfo? BankInfo { get; set; }
        public MediaInfo? MediaInfo { get; set; }
        public OtherInfo? OtherInfo { get; set; }
        public string? JWT { get; set; }
        public string? GoogleAccessToken { get; set; }
        public string? IdToken { get; set; }

        [Display(Name = "Deleted")]
        [DefaultValue(false)]
        public bool Deleted { get; set; }

        [Display(Name = "Active")]
        public bool Active { get; set; }
       
        [Display(Name = "Is Migrated")]
        [DefaultValue(false)]
        public bool IsMigrated { get; set; } // Flag for PHP-migrated users

        [Display(Name = "First Time Login")]
        [DefaultValue(false)]
        public bool FirstTimeLogin { get; set; } // Flag for first login attempt
        public virtual ICollection<ApplicationUserRole>? UserRoles { get; } = new List<ApplicationUserRole>();

        public ICollection<SNSSubscription>? SNSSubscription { get; set; }
        public ICollection<UserFavorite>?  UserFavorites { get; set; }


        [Display(Name = "Created On Utc")]
        public DateTime CreatedOnUtc { get; set; } = Extantion.AddUtcTime();

        [Display(Name = "Updated On Utc")]
        public DateTime UpdatedOnUtc { get; set; } = Extantion.AddUtcTime();
        public ICollection<UserAddress>? UserAddresses { get; set; }

        public ICollection<UserOTP>? UserOTPs { get; set; }
        public ApplicationUser? CreatedBy { get; set; }
        public ApplicationUser? UpdatedBy { get; set; }

    }
}
