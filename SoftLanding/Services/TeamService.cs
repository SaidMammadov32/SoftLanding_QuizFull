using Microsoft.EntityFrameworkCore;
using SoftLanding.Data;
using SoftLanding.Models;
using SoftLanding.Services.Interfaces;
using SoftLanding.ViewModels.Team;

namespace SoftLanding.Services
{
    public class TeamService : ITeamService
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public TeamService(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task CreateAsync(TeamCreateVM model)
        {
            var filename = _fileService.GenerateUniqueFileName(model.Image.FileName);
            var path = _fileService.GeneratePath("assets/images", filename);
            await _fileService.UpdateAsync(model.Image, path);

            var data = new Team
            {
                Name = model.Name,
                Title = model.Title,
                Image = filename,
                ProfessionId = model.ProfessionId
            };

            await _context.Teams.AddAsync(data);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _context.Teams.FindAsync(id);
            var oldPath = _fileService.GeneratePath("assets/images", data.Image);
            _fileService.Delete(oldPath);

            _context.Teams.Remove(data);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TeamVM>> GetAllAdminAsync()
        {
            var data = await _context.Teams.Include(p => p.Profession).Select(pr => new TeamVM
            {
                Id = pr.Id,
                Name = pr.Name,
                Title = pr.Title,
                Image = pr.Image,
                Profession = pr.Profession.Name,
                CreatedDate = pr.CreatedDate
            }).ToListAsync();
            return data;
        }

        public async Task<IEnumerable<TeamUIVM>> GetAllAsync()
        {
            var data = await _context.Teams.Include(p => p.Profession).Select(pr => new TeamUIVM
            {
                Name = pr.Name,
                Title = pr.Title,
                Image = pr.Image,
                Profession = pr.Profession.Name,
            }).ToListAsync();
            return data;
        }

        public async Task<TeamDetailVM> GetByIdAsync(int id)
        {
            var data = await _context.Teams.Include(p => p.Profession).FirstOrDefaultAsync(pr => pr.Id == id);
            return new TeamDetailVM
            {
                Id = data.Id,
                Name = data.Name,
                Title = data.Title,
                Image = data.Image,
                ProfessionId = data.ProfessionId,
                Profession = data.Profession.Name,
                CreatedDate = data.CreatedDate

            };
        }

        public async Task UpdateAsync(int id, TeamUpdateVM model)
        {
            var data = await _context.Teams.FindAsync(id);
            var oldPath = _fileService.GeneratePath("assets/images", data.Image);
            _fileService.Delete(oldPath);

            var filename = _fileService.GenerateUniqueFileName(model.Image.FileName);
            var path = _fileService.GeneratePath("assets/images", filename);
            await _fileService.UpdateAsync(model.Image, path);


            data.Id = model.Id;
            data.Name = model.Name;
            data.Title = model.Title;
            data.Image = filename;
            data.ProfessionId = model.ProfessionId;

            await _context.SaveChangesAsync();
        }
    }
}
