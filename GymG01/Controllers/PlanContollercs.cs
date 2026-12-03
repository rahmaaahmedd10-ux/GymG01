using GymG01.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymG01.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepo;

        public PlanController(IPlanRepository planRepo)
        {
            this.planRepo = planRepo;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetPlansAsync();
            return View(plans);
        }
    }
}