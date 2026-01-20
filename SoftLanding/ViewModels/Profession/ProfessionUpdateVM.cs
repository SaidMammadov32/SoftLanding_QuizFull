using System.ComponentModel.DataAnnotations;

namespace SoftLanding.ViewModels.Profession
{
    public class ProfessionUpdateVM
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
    }
}
