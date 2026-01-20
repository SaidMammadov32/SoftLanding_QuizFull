using Microsoft.AspNetCore.Mvc.Rendering;
using SoftLanding.ViewModels.Profession;

namespace SoftLanding.Services.Interfaces
{
    public interface IProfessionService
    {
        Task<IEnumerable<ProfessionsUIVM>> GetAllAsync();
        Task<IEnumerable<ProfessionVM>> GetAllAdminAsync();
        Task<ProfessionDetailVM> GetByIdAsync(int id);
        Task CreateAsync(ProfessionCreateVM model);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id, ProfessionUpdateVM model);
        Task<SelectList> GetAllSelectedAsync();
    }
}
