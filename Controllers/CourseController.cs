using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Data;
using BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Models;

namespace BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Controllers;

[Authorize(Roles = "Admin")]
public class CourseController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public CourseController(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // Danh sách
    public async Task<IActionResult> Index()
    {
        var courses = await _context.Courses.Include(c => c.Category).ToListAsync();
        return View(courses);
    }

    // Create
    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course course)
    {
        // Xử lý upload file ảnh
        if (course.ImageFile != null && course.ImageFile.Length > 0)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(course.ImageFile.FileName);
            var savePath = Path.Combine(_env.WebRootPath, "images", fileName);
            Directory.CreateDirectory(Path.Combine(_env.WebRootPath, "images"));
            using var stream = new FileStream(savePath, FileMode.Create);
            await course.ImageFile.CopyToAsync(stream);
            course.Image = "/images/" + fileName;
        }
        // Nếu không upload file thì giữ nguyên Image URL đã nhập

        if (ModelState.IsValid)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Thêm học phần thành công!";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
        return View(course);
    }

    // Edit
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null) return NotFound();
        ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name", course.CategoryId);
        return View(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Course course)
    {
        if (id != course.Id) return NotFound();

        // Xử lý upload file ảnh mới
        if (course.ImageFile != null && course.ImageFile.Length > 0)
        {
            var fileName = Guid.NewGuid() + Path.GetExtension(course.ImageFile.FileName);
            var savePath = Path.Combine(_env.WebRootPath, "images", fileName);
            Directory.CreateDirectory(Path.Combine(_env.WebRootPath, "images"));
            using var stream = new FileStream(savePath, FileMode.Create);
            await course.ImageFile.CopyToAsync(stream);
            course.Image = "/images/" + fileName;
        }

        if (ModelState.IsValid)
        {
            _context.Update(course);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Cập nhật học phần thành công!";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Categories = new SelectList(_context.Categories, "Id", "Name");
        return View(course);
    }

    // Details
    public async Task<IActionResult> Details(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Category)
            .Include(c => c.Enrollments)
            .ThenInclude(e => e.User)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (course == null) return NotFound();
        return View(course);
    }

    // Delete
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var course = await _context.Courses.Include(c => c.Category).FirstOrDefaultAsync(c => c.Id == id);
        if (course == null) return NotFound();
        return View(course);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course != null)
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Xóa học phần thành công!";
        }
        return RedirectToAction(nameof(Index));
    }
}
