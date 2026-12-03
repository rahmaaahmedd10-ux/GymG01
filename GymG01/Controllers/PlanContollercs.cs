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
            return View(plans);    //View (Model)
        }


        #region Edit Actions

        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                // Error Message -> Future
                return RedirectToAction(nameof(Index));
            }

            // You Cannot Update Plan Already Has Active Memberships
            // Has Memberships or NOT ?
            if (await planRepo.HasActiveMembershipsAsync(id, ct))
            {
                TempData["Error"] = "You cannot update a plan that already has active memberships.";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        #endregion
    }
}