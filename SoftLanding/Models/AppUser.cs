using Microsoft.AspNetCore.Identity;

namespace SoftLanding.Models
{
    public class AppUser : IdentityUser
    {
        public string Fullname { get; set; }
    }
}
