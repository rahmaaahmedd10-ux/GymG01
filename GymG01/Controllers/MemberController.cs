using GymG01.Context;
using GymG01.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymG01.Controllers
{
    public class MemberController : Controller
    {
        private readonly GymDbContext _context;

        public MemberController(GymDbContext context)
        {
            _context = context;
        }

        // Index
        public async Task<IActionResult> Index()
        {
            var members = await _context.Members.ToListAsync();
            return View(members);
        }

        // Details
        public async Task<IActionResult> Details(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member is null)
                return NotFound();

            return View(member);
        }

        // Create (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Create (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Member member, IFormFile? imageFile)
        {
            if (imageFile is not null && imageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension) || !imageFile.ContentType.StartsWith("image/"))
                {
                    ModelState.AddModelError("imageFile", "مسموح برفع الصور فقط (jpg, jpeg, png, webp).");
                    return View(member);
                }

                if (imageFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("imageFile", "حجم الصورة لا يجب أن يتعدى 2 ميجا.");
                    return View(member);
                }

                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "members");
                Directory.CreateDirectory(folderPath);

                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(folderPath, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await imageFile.CopyToAsync(stream);

                member.ImageUrl = $"/images/members/{fileName}";
            }

            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Edit (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member is null)
                return NotFound();

            return View(member);
        }

        // Edit (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Member member, IFormFile? imageFile)
        {
            if (id != member.Id)
                return NotFound();

            var existingMember = await _context.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (existingMember is null)
                return NotFound();

            if (imageFile is not null && imageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension) || !imageFile.ContentType.StartsWith("image/"))
                {
                    ModelState.AddModelError("imageFile", "مسموح برفع الصور فقط (jpg, jpeg, png, webp).");
                    return View(member);
                }

                if (imageFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("imageFile", "حجم الصورة لا يجب أن يتعدى 2 ميجا.");
                    return View(member);
                }

                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "members");
                Directory.CreateDirectory(folderPath);

                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(folderPath, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await imageFile.CopyToAsync(stream);

                member.ImageUrl = $"/images/members/{fileName}";
            }
            else
            {
                // الاحتفاظ بالصورة القديمة لو مرفعش صورة جديدة
                member.ImageUrl = existingMember.ImageUrl;
            }

            _context.Members.Update(member);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Delete (GET)
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member is null)
                return NotFound();

            return View(member);
        }

        // Delete (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member is not null)
            {
                _context.Members.Remove(member);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}