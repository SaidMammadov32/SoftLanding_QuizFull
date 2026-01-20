using Microsoft.AspNetCore.Mvc;
using SoftLanding.Services.Interfaces;

namespace SoftLanding.ViewComponents
{
    public class AboutViewComponent : ViewComponent
    {
        private readonly ITeamService _teamService;

        public AboutViewComponent(ITeamService teamService)
        {
            _teamService = teamService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var data = await _teamService.GetAllAsync();
            return View(data);
        }
    }
}
