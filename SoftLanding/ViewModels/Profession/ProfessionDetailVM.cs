using System.ComponentModel.DataAnnotations;

namespace SoftLanding.ViewModels.Profession
{
    public class ProfessionDetailVM
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
