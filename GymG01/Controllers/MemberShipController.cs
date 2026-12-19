using GymG01.Context;
using GymG01.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GymG01.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly GymDbContext _context;

        public MemberShipController(GymDbContext context)
        {
            _context = context;
        }

        // Index
        public async Task<IActionResult> Index()
        {
            var memberships = await _context.Memberships
                .Include(m => m.Member)
                .Include(m => m.Plan)
                .ToListAsync();

            return View(memberships);
        }

        // Create (GET)
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId)
        {
            ViewBag.Members = new SelectList(await _context.Members.ToListAsync(), "Id", "Name", memberId);
            ViewBag.Plans = new SelectList(await _context.Plans.ToListAsync(), "Id", "Name");
            return View();
        }

        // Create (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MemberShips membership)
        {
            ModelState.Remove("Member");
            ModelState.Remove("Plan");

            if (ModelState.IsValid)
            {
                var exists = await _context.Memberships
                    .AnyAsync(m => m.MemberId == membership.MemberId && m.PlanId == membership.PlanId);

                if (exists)
                {
                    ModelState.AddModelError("", "This member already has a membership for the selected plan.");
                }
                else
                {
                    _context.Memberships.Add(membership);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Membership created successfully.";
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewBag.Members = new SelectList(await _context.Members.ToListAsync(), "Id", "Name", membership.MemberId);
            ViewBag.Plans = new SelectList(await _context.Plans.ToListAsync(), "Id", "Name", membership.PlanId);
            return View(membership);
        }

        // Edit (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int memberId, int planId)
        {
            var membership = await _context.Memberships
                .Include(m => m.Member)
                .Include(m => m.Plan)
                .FirstOrDefaultAsync(m => m.MemberId == memberId && m.PlanId == planId);

            if (membership == null)
                return NotFound();

            ViewBag.Members = new SelectList(await _context.Members.ToListAsync(), "Id", "Name", membership.MemberId);
            ViewBag.Plans = new SelectList(await _context.Plans.ToListAsync(), "Id", "Name", membership.PlanId);
            return View(membership);
        }

        // Edit (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int memberId, int planId, MemberShips membership)
        {
            if (memberId != membership.MemberId || planId != membership.PlanId)
                return BadRequest();

            ModelState.Remove("Member");
            ModelState.Remove("Plan");

            if (ModelState.IsValid)
            {
                var existing = await _context.Memberships
                    .FirstOrDefaultAsync(m => m.MemberId == memberId && m.PlanId == planId);

                if (existing == null)
                    return NotFound();

                existing.StartDate = membership.StartDate;
                existing.EndDate = membership.EndDate;

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Membership updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Members = new SelectList(await _context.Members.ToListAsync(), "Id", "Name", membership.MemberId);
            ViewBag.Plans = new SelectList(await _context.Plans.ToListAsync(), "Id", "Name", membership.PlanId);
            return View(membership);
        }

        // Delete (GET)
        [HttpGet]
        public async Task<IActionResult> Delete(int memberId, int planId)
        {
            var membership = await _context.Memberships
                .Include(m => m.Member)
                .Include(m => m.Plan)
                .FirstOrDefaultAsync(m => m.MemberId == memberId && m.PlanId == planId);

            if (membership == null)
                return NotFound();

            return View(membership);
        }

        // Delete (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int memberId, int planId)
        {
            var membership = await _context.Memberships
                .FirstOrDefaultAsync(m => m.MemberId == memberId && m.PlanId == planId);

            if (membership == null)
                return NotFound();

            _context.Memberships.Remove(membership);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Membership deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        // Cancel (POST) - for the Cancel button in Index.cshtml
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int memberId, int planId)
        {
            var membership = await _context.Memberships
                .FirstOrDefaultAsync(m => m.MemberId == memberId && m.PlanId == planId);

            if (membership == null)
            {
                TempData["ErrorMessage"] = "Membership not found.";
                return RedirectToAction(nameof(Index));
            }

            _context.Memberships.Remove(membership);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Membership cancelled successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}