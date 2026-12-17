using System.ComponentModel.DataAnnotations;

namespace FirstMVC.Models
{
    public class LoginModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength (20, MinimumLength = 6)]
        public string Password { get; set; }
    }
}
