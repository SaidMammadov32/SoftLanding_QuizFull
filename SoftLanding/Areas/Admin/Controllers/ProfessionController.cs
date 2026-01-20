using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoftLanding.Services.Interfaces;
using SoftLanding.ViewModels.Profession;

namespace SoftLanding.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles ="Admin")]
    public class ProfessionController : Controller
    {
        private readonly IProfessionService _prfessionService;

        public ProfessionController(IProfessionService prfessionService)
        {
            _prfessionService = prfessionService;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _prfessionService.GetAllAdminAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            if (id == null) return BadRequest();
            var data = await _prfessionService.GetByIdAsync(id);
            if (data == null) return NotFound();

            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(ProfessionCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            await _prfessionService.CreateAsync(model);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return BadRequest();
            var data = await _prfessionService.GetByIdAsync(id.Value);
            if(data == null) return NotFound();

            await _prfessionService.DeleteAsync(data.Id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id == null) return BadRequest();
            var data = await _prfessionService.GetByIdAsync(id.Value);
            if (data == null) return NotFound();

            return View(new ProfessionUpdateVM
            {
                Id = data.Id,
                Name = data.Name

            });


        }
        [HttpPost]
        public async Task<IActionResult> Update(int? id, ProfessionUpdateVM model)
        {
            if (!ModelState.IsValid) return BadRequest();
            if (id == null) return BadRequest();
            var data = await _prfessionService.GetByIdAsync(id.Value);
            if (data == null) return NotFound();


            await _prfessionService.UpdateAsync(data.Id, model);
            return RedirectToAction("Index");

        }
    }
}
