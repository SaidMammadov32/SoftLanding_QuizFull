using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoftLanding.Services.Interfaces;
using SoftLanding.ViewModels.Team;

namespace SoftLanding.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class TeamController : Controller
    {
        private readonly ITeamService _service;
        private readonly IProfessionService _professionService;

        public TeamController(ITeamService service, IProfessionService professionService)
        {
            _service = service;
            _professionService = professionService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var data = await _service.GetAllAdminAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            if (id == null) return BadRequest();
            var data = await _service.GetByIdAsync(id);
            if (data == null) return NotFound();

            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Professions = await _professionService.GetAllSelectedAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(TeamCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Professions = await _professionService.GetAllSelectedAsync();
                return View(model);
            }
            await _service.CreateAsync(model);
            return RedirectToAction("Index");

        }

        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return BadRequest();
            var data = await _service.GetByIdAsync(id.Value);
            if (data == null) return NotFound();

            await _service.DeleteAsync(data.Id);
            return RedirectToAction("Index");
            
        }

        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id == null) return BadRequest();
            var data = await _service.GetByIdAsync(id.Value);
            if (data == null) return NotFound();

            ViewBag.Professions = await _professionService.GetAllSelectedAsync();
            return View(new TeamUpdateVM
            {
                Id = data.Id,
                Name = data.Name,
                Title = data.Title,
                
            });
        }

        [HttpPost]
        public async Task<IActionResult> Update(int? id,TeamUpdateVM model)
        {
            if (id == null) return BadRequest();
            if (!ModelState.IsValid)
            {
                ViewBag.Professions = await _professionService.GetAllSelectedAsync();
                return View(model);
            }
            var data = await _service.GetByIdAsync(id.Value);
            if (data == null) return NotFound();

            
            await _service.UpdateAsync(data.Id, model);
            return RedirectToAction("Index");

        }

    }
}
