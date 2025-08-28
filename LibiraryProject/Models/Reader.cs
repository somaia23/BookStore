using System.ComponentModel.DataAnnotations;

namespace LibiraryProject.Models
{
    public class Reader
    {
        public int Id { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }

        public string Password { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.UtcNow;

    }
}
