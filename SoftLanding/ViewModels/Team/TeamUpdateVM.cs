using System.ComponentModel.DataAnnotations;

namespace SoftLanding.ViewModels.Team
{
    public class TeamUpdateVM
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Title { get; set; }
        public IFormFile Image { get; set; }
        public int ProfessionId { get; set; }
    }
}
