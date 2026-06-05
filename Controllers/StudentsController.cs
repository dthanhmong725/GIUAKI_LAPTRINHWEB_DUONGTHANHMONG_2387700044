using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Data;
using BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Models;

namespace BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Controllers;

[Authorize(Roles = "Admin")]
public class StudentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public StudentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var students = await _userManager.GetUsersInRoleAsync("Student");
        var studentList = new List<StudentViewModel>();

        foreach (var student in students)
        {
            var enrollments = await _context.Enrollments
                .Where(e => e.UserId == student.Id)
                .Include(e => e.Course)
                    .ThenInclude(c => c!.Category)
                .ToListAsync();

            studentList.Add(new StudentViewModel
            {
                User = student,
                Enrollments = enrollments
            });
        }

        return View(studentList.OrderByDescending(s => s.Enrollments.Count).ThenBy(s => s.User.UserName));
    }

    public async Task<IActionResult> Details(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var enrollments = await _context.Enrollments
            .Where(e => e.UserId == id)
            .Include(e => e.Course)
                .ThenInclude(c => c!.Category)
            .OrderByDescending(e => e.EnrollDate)
            .ToListAsync();

        var vm = new StudentViewModel { User = user, Enrollments = enrollments };
        return View(vm);
    }
}

public class StudentViewModel
{
    public ApplicationUser User { get; set; } = null!;
    public List<Enrollment> Enrollments { get; set; } = new();
}
