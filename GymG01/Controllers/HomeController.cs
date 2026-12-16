using GymG01.Context;
using GymG01.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace GymG01.Controllers
{
    public class HomeController : Controller
    {
        private readonly GymDbContext _context;

        public HomeController(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;
            var threeDaysLater = now.AddDays(3);

            var totalMembers = await _context.Members.CountAsync();
            var activePlans = await _context.Memberships
                .CountAsync(m => m.StartDate <= now && m.EndDate >= now);
            var totalSessions = await _context.Sessions.CountAsync();

            var expiringList = await _context.Memberships
                .Where(m => m.EndDate >= now && m.EndDate <= threeDaysLater)
                .OrderBy(m => m.EndDate)
                .Select(m => new GymG01.Entities.MemberShips
                {
                    MemberId = m.MemberId,
                    PlanId = m.PlanId,
                    StartDate = m.StartDate,
                    EndDate = m.EndDate,
                    Member = new GymG01.Entities.Member { Id = m.MemberId, Name = m.Member.Name },
                    Plan = new GymG01.Entities.Plan { Id = m.PlanId, Name = m.Plan.Name }
                })
                .Take(4)
                .ToListAsync();

            var activeMemberships = await _context.Memberships
                .Include(m => m.Plan)
                .Where(m => m.EndDate >= now)
                .ToListAsync();

            var planBreakdown = activeMemberships
                .GroupBy(m => m.Plan != null ? m.Plan.Name : "Standard Plan")
                .Select(g => new
                {
                    PlanName = g.Key,
                    Count = g.Count(),
                    Percent = activeMemberships.Count > 0
                        ? (int)Math.Round((double)g.Count() / activeMemberships.Count * 100)
                        : 0
                })
                .OrderByDescending(x => x.Count)
                .Take(3)
                .ToList();

            var startOfDay = now.Date;
            var startOfWeek = now.Date.AddDays(-7);
            var startOfMonth = new DateTime(now.Year, now.Month, 1);

            ViewBag.TotalMembers = totalMembers;
            ViewBag.ActivePlans = activePlans;
            ViewBag.ExpiringCount = expiringList.Count;
            ViewBag.TotalSessions = totalSessions;
            ViewBag.ExpiringList = expiringList;
            ViewBag.PlanBreakdown = planBreakdown;

            ViewBag.NewMembersToday = await _context.Memberships.CountAsync(m => m.StartDate >= startOfDay);
            ViewBag.NewMembersWeek = await _context.Memberships.CountAsync(m => m.StartDate >= startOfWeek);
            ViewBag.NewMembersMonth = await _context.Memberships.CountAsync(m => m.StartDate >= startOfMonth);

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}