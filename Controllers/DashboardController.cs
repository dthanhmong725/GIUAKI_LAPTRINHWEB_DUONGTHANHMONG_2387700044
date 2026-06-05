using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Data;
using BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Models;

namespace BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Controllers;

[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        // --- Card tổng quan ---
        ViewBag.TotalCourses     = await _context.Courses.CountAsync();
        ViewBag.TotalStudents    = (await _userManager.GetUsersInRoleAsync("Student")).Count;
        ViewBag.TotalEnrollments = await _context.Enrollments.CountAsync();
        ViewBag.TotalCategories  = await _context.Categories.CountAsync();

        // --- 1. Top 5 học phần được đăng ký nhiều nhất ---
        ViewBag.TopCourses = await _context.Courses
            .Select(c => new { c.Name, Count = c.Enrollments.Count })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToListAsync();

        // --- 2. Số học phần theo từng danh mục ---
        ViewBag.CoursesByCategory = await _context.Categories
            .Select(c => new { c.Name, Count = c.Courses.Count })
            .OrderByDescending(x => x.Count)
            .ToListAsync();

        // --- 3. Top 5 sinh viên đăng ký nhiều nhất ---
        var topStudentIds = await _context.Enrollments
            .GroupBy(e => e.UserId)
            .Select(g => new { UserId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .Select(x => x.UserId)
            .ToListAsync();

        var topStudentsList = await _userManager.Users
            .Where(u => topStudentIds.Contains(u.Id))
            .ToListAsync();

        ViewBag.TopStudents = topStudentIds
            .Select(id => topStudentsList.First(u => u.Id == id))
            .Select(u => new
            {
                u.UserName,
                u.Email,
                EnrollCount = _context.Enrollments.Count(e => e.UserId == u.Id)
            })
            .OrderByDescending(x => x.EnrollCount)
            .ToList();

        // --- 4. Số đăng ký theo tháng (12 tháng gần nhất) ---
        var twelveMonthsAgo = DateTime.Now.AddMonths(-12);
        ViewBag.EnrollmentsByMonth = await _context.Enrollments
            .Where(e => e.EnrollDate >= twelveMonthsAgo)
            .GroupBy(e => new { e.EnrollDate.Year, e.EnrollDate.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count()
            })
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToListAsync();

        // --- 5. Tất cả sinh viên đã đăng ký (cho bảng chi tiết) ---
        var studentIds = await _context.Enrollments
            .Select(e => e.UserId)
            .Distinct()
            .ToListAsync();
        var students = await _userManager.Users
            .Where(u => studentIds.Contains(u.Id))
            .Select(u => new
            {
                u.Id,
                u.UserName,
                u.Email,
                EnrollCount = _context.Enrollments.Count(e => e.UserId == u.Id)
            })
            .OrderByDescending(u => u.EnrollCount)
            .ToListAsync();
        ViewBag.AllStudentsWithEnrollments = students;

        // --- 6. Học phần chưa có ai đăng ký ---
        ViewBag.UnpopularCourses = await _context.Courses
            .Where(c => c.Enrollments.Count == 0)
            .Select(c => c.Name)
            .ToListAsync();

        return View();
    }
}
