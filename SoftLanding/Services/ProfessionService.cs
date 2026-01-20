using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SoftLanding.Data;
using SoftLanding.Models;
using SoftLanding.Services.Interfaces;
using SoftLanding.ViewModels.Profession;

namespace SoftLanding.Services
{
    public class ProfessionService : IProfessionService
    {
        private readonly ApplicationDbContext _context;

        public ProfessionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(ProfessionCreateVM model)
        {
            var data = new Profession
            {
                Name = model.Name
            };
            await _context.Professions.AddAsync(data);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _context.Professions.FindAsync(id);
            _context.Professions.Remove(data);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<ProfessionVM>> GetAllAdminAsync()
        {
            var data = await _context.Professions.Select(p => new ProfessionVM
            {
                Id = p.Id,
                Name = p.Name,
                CreatedDate = p.CreatedDate
            }).ToListAsync();
            return data;
        }

        public async Task<IEnumerable<ProfessionsUIVM>> GetAllAsync()
        {
            var data = await _context.Professions.Select(p => new ProfessionsUIVM
            {
                Id = p.Id,
                Name = p.Name,
            }).ToListAsync();
            return data;
        }

        public async Task<SelectList> GetAllSelectedAsync()
        {
            var data = await _context.Professions.ToListAsync();
            return new SelectList(data, "Id", "Name");
        }

        public async Task<ProfessionDetailVM> GetByIdAsync(int id)
        {
            var data = await _context.Professions.FindAsync(id);
            return new ProfessionDetailVM
            {
                Id = data.Id,
                Name = data.Name,
                CreatedDate = data.CreatedDate
            };
        }

        public async Task UpdateAsync(int id, ProfessionUpdateVM model)
        {
            var data = await _context.Professions.FindAsync(id);
            data.Id = model.Id;
            data.Name = model.Name;

            await _context.SaveChangesAsync();
        }
    }
}
