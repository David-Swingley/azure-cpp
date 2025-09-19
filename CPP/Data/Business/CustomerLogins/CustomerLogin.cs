using System.ComponentModel.DataAnnotations;

namespace CPP.Data.Business.CustomerLogins
{
    public class CustomerLogin
    {
        [Required]
        public long LoginId { get; set; }

        [Required]
        public long CustomerId { get; set; }

        [MaxLength(50)]
        [Display(Name = "Name", Description = "Sets the name for the login", Prompt = "Customer login name")]
        public string Name { get; set; }

        [Required]
        [MinLength(5)]
        [MaxLength(100)]
        [Display(Name = "Email", Description = "Sets the email for the customer login.", Prompt = "Unique customer email address")]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Send Notifications", Description = "Determines if user should receive system notifications", Prompt = "Determines if user should receive system notifications")]
        public bool SendNotifications { get; set; } = true;

        [Required]
        [Display(Name = "Login Type", Description = "Sets the login role", Prompt = "Sets the login role")]
        public byte LoginType { get; set; } = 1;

        [Required]
        [MinLength(5)]
        [MaxLength(50)]
        [Display(Name = "Password", Description = "Sets the login password", Prompt = "Sets the login password")]
        public string OldPassword { get; set; }

        public string LoginTypeString
        {
            get
            {
                return (ushort) LoginType switch
                {
                    CustomerLoginTypes.Admin => "Admin",
                    CustomerLoginTypes.User => "User",
                    CustomerLoginTypes.UserReadOnly => "User | Read-only",
                    _ => string.Empty
                };
            }
        }
        public string CustomerName { get; set; }

        public string NewPassword { get; set; }
    }
}
