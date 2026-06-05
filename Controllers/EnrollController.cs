using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Data;
using BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Models;

namespace BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Controllers;

[Authorize(Roles = "Student")]
public class EnrollController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public EnrollController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Câu 6 — Đăng ký học phần
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login", "Account");

        var alreadyEnrolled = await _context.Enrollments
            .AnyAsync(e => e.UserId == user.Id && e.CourseId == id);

        if (!alreadyEnrolled)
        {
            _context.Enrollments.Add(new Enrollment
            {
                UserId = user.Id,
                CourseId = id,
                EnrollDate = DateTime.Now
            });
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đăng ký học phần thành công!";
        }
        else
        {
            TempData["Warning"] = "Bạn đã đăng ký học phần này rồi.";
        }

        return RedirectToAction("Index", "Home");
    }

    // Câu 6 — Hủy đăng ký
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login", "Account");

        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.UserId == user.Id && e.CourseId == id);

        if (enrollment != null)
        {
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Hủy đăng ký thành công.";
        }

        return RedirectToAction("Index", "Home");
    }

    // Câu 7 — My Courses
    [HttpGet]
    public async Task<IActionResult> MyCourses()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login", "Account");

        var enrollments = await _context.Enrollments
            .Where(e => e.UserId == user.Id)
            .Include(e => e.Course)
                .ThenInclude(c => c!.Category)
            .OrderByDescending(e => e.EnrollDate)
            .ToListAsync();

        return View(enrollments);
    }
}
