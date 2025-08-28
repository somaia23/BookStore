using System.ComponentModel.DataAnnotations;

namespace LibiraryProject.ViewModels
{
    public class RoleViewModel
    {
        [Required]
        [Display(Name = "Role Name")]
        public string Name { get; set; }
    }
}
