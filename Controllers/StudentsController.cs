using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApp.Data;
using StudentApp.Models;

namespace StudentApp.Controllers;

[Authorize]
public class StudentsController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public StudentsController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
    {
        const int pageSize = 5;
        pageNumber = Math.Max(pageNumber, 1);

        var query = _context.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            searchString = searchString.Trim();
            query = query.Where(s =>
                s.FirstName.Contains(searchString) ||
                s.LastName.Contains(searchString) ||
                s.Specialty.Contains(searchString));
        }

        var totalCount = await query.CountAsync();
        var students = await query
            .OrderBy(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.SearchString = searchString;
        ViewBag.PageNumber = pageNumber;
        ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return View(students);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var student = await _context.Students.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);
        if (student == null) return NotFound();
        return View(student);
    }
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("FirstName,LastName,Specialty")] Student student, IFormFile? avatar)
    {
        if (avatar != null && avatar.Length > 0)
        {
            var ext = Path.GetExtension(avatar.FileName).ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png" };

            if (avatar.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("", "Файл 2 МБ-тан үлкен болмауы керек.");
            }
            else if (!allowed.Contains(ext))
            {
                ModelState.AddModelError("", "Тек .jpg, .jpeg және .png файлдарына рұқсат.");
            }
            else
            {
                var uploadDir = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadDir);

                var fileName = Guid.NewGuid() + ext;
                var fullPath = Path.Combine(uploadDir, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await avatar.CopyToAsync(stream);
                }
                student.ProfileImagePath = "/uploads/" + fileName;
            }
        }

        if (!ModelState.IsValid) return View(student);

        _context.Add(student);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));

    }
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var student = await _context.Students.FindAsync(id);
        if (student == null) return NotFound();
        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, Student student, IFormFile? avatar)
    {
        if (id != student.Id) return NotFound();

        if (avatar != null && avatar.Length > 0)
        {
            var ext = Path.GetExtension(avatar.FileName).ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png" };

            if (avatar.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("", "Файл 2 МБ-тан үлкен болмауы керек.");
            }
            else if (!allowed.Contains(ext))
            {
                ModelState.AddModelError("", "Тек .jpg, .jpeg және .png файлдарына рұқсат.");
            }
            else
            {
                var uploadDir = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadDir);

                var fileName = Guid.NewGuid() + ext;
                var fullPath = Path.Combine(uploadDir, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await avatar.CopyToAsync(stream);
                }
                student.ProfileImagePath = "/uploads/" + fileName;
            }
        }

        if (!ModelState.IsValid) return View(student);

        _context.Update(student);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}