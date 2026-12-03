using GymG01.Entities;
using GymG01.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymG01.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepo;
        private readonly IMemberShipRepository membershipRepo;

        public PlanController(IPlanRepository planRepo, IMemberShipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetPlansAsync();
            return View(plans);
        }

        #region Edit Actions

        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var HasMemberships = await membershipRepo
                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships)
            {
                TempData["Error"] = "You cannot update a plan that already has active memberships.";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Plan plan, CancellationToken ct)
        {
            var planDB = await planRepo.GetByIdAsync(plan.Id, ct);
            if (planDB is null || !planDB.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var HasMemberships = await membershipRepo
                .AnyAsync(M => M.PlanId == plan.Id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships)
            {
                return RedirectToAction(nameof(Index));
            }

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateTime.Now;

            await planRepo.UpdateAsync(ct);

            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}