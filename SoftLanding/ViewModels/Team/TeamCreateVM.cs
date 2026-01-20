using System.ComponentModel.DataAnnotations;

namespace SoftLanding.ViewModels.Team
{
    public class TeamCreateVM
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string Title { get; set; }
        public IFormFile? Image { get; set; }
        public int ProfessionId { get; set; }
    }
}
