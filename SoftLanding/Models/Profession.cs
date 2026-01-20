using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace SoftLanding.Models
{
    public class Profession : BaseEntity
    {
        [Required]
        public string Name { get; set; }
        public ICollection<Team> Teams { get; set; }
    }
}
