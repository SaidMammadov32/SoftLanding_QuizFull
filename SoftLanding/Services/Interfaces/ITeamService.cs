using Microsoft.AspNetCore.Mvc.Rendering;
using SoftLanding.ViewModels.Profession;
using SoftLanding.ViewModels.Team;

namespace SoftLanding.Services.Interfaces
{
    public interface ITeamService
    {
        Task<IEnumerable<TeamUIVM>> GetAllAsync();
        Task<IEnumerable<TeamVM>> GetAllAdminAsync();
        Task<TeamDetailVM> GetByIdAsync(int id);
        Task CreateAsync(TeamCreateVM model);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id, TeamUpdateVM model);
    }
}
