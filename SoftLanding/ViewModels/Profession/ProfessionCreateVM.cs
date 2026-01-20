using System.ComponentModel.DataAnnotations;

namespace SoftLanding.ViewModels.Profession
{
    public class ProfessionCreateVM
    {
        [Required]
        public string Name { get; set; }
    }
}
