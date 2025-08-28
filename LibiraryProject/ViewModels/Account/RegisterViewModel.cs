using LibiraryProject.Validation;
using System.ComponentModel.DataAnnotations;

namespace LibiraryProject.ViewModels.Account
{
    public class RegisterViewModel
    {
        [Required]
        [NoDigitStart]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }

        [Required]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
    }
}
