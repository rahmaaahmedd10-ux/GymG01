using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymG01.Context;

namespace GymG01.Controllers
{
    public class PlanController(GymDbContext context) : Controller
    {
        public IActionResult IndexTest() => View();

        public async Task<IActionResult> Index()
        {
            var plans = await context.Plans.ToListAsync();
            return View(plans);
        }
    }
}