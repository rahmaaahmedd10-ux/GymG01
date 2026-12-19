using GymG01.Context;
using GymG01.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GymG01.Controllers
{
    public class SessionController : Controller
    {
        private readonly GymDbContext _context;

        public SessionController(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Sessions
                .Include(s => s.Trainer)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(s =>
                    s.Description.ToLower().Contains(term) ||
                    (s.Trainer != null && s.Trainer.Name.ToLower().Contains(term)));
            }

            var sessions = await query
                .OrderBy(s => s.StartDate)
                .ToListAsync();

            ViewData["Search"] = search;
            return View(sessions);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Trainers = new SelectList(await _context.Trainers.ToListAsync(), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Session session)
        {
            ModelState.Remove("Trainer");

            if (ModelState.IsValid)
            {
                _context.Sessions.Add(session);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Trainers = new SelectList(await _context.Trainers.ToListAsync(), "Id", "Name", session.TrainerId);
            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var session = await _context.Sessions.FindAsync(id);
            if (session == null)
                return NotFound();

            ViewBag.Trainers = new SelectList(await _context.Trainers.ToListAsync(), "Id", "Name", session.TrainerId);
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Session session)
        {
            if (id != session.Id)
                return BadRequest();

            ModelState.Remove("Trainer");

            if (ModelState.IsValid)
            {
                var existing = await _context.Sessions.FindAsync(id);
                if (existing == null)
                    return NotFound();

                existing.Description = session.Description;
                existing.Capacity = session.Capacity;
                existing.StartDate = session.StartDate;
                existing.EndDate = session.EndDate;
                existing.TrainerId = session.TrainerId;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Trainers = new SelectList(await _context.Trainers.ToListAsync(), "Id", "Name", session.TrainerId);
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var session = await _context.Sessions.FindAsync(id);
            if (session != null)
            {
                _context.Sessions.Remove(session);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}