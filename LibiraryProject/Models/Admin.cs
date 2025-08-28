using System.ComponentModel.DataAnnotations;

namespace LibiraryProject.Models
{
    public class Admin
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "UserName is Required")]
        [StringLength(50, MinimumLength = 3)]
        public string userName { get; set; } = "";
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Password is Required")]
        [MinLength(6)]
        public string? Password { get; set; }
    }
}
