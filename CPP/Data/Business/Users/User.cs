using CPP.Data.Business.Roles;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CPP.Data.Business.Users {
    public class User {
        [Required]
        public long UserId { get; set; } = 0;

        [Required]
        [MinLength(5)]
        [MaxLength(50)]
        [Display(Name = "User Name", Description = "Sets the username for a user.", Prompt = "Unique username for the system")]
        public string UserName { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "First Name", Prompt = "User's first name")]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Last Name", Prompt = "User's last name")]
        public string LastName { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Email Address", Prompt = "User's email address")]
        public string Email { get; set; }


        [MaxLength(50)]
        [Display(Name = "New Password", Prompt = "Set a new password")]
        public string NewPassword { get; set; }

        public short LoginAttempts { get; set; } = 0;


        public bool MustChangePassword { get; set; } = true;


        [Required]
        [Display(Name = "User Active")]
        public bool Active { get; set; } = true;

        [Required]
        [Display(Name = "Role", Description = "Sets the role for a user.", Prompt = "Please select a role")]
        public long RoleId { get; set; } = 0;

        public Role Role { get; set; } = null;
    }
}
