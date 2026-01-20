using System.ComponentModel.DataAnnotations;

namespace SoftLanding.ViewModels.Account
{
    public class LoginUIVM
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
