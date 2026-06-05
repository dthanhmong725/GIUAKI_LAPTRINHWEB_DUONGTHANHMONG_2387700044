using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList;
using BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Data;

namespace BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    public HomeController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        int pageSize = 5;

        var query = _context.Courses
            .Include(c => c.Category)
            .Include(c => c.Enrollments)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.Name.Contains(search));

        ViewBag.Search = search;
        ViewBag.CurrentUserId = User.Identity!.IsAuthenticated
            ? await _context.Users.FirstOrDefaultAsync(u => u.UserName == User.Identity.Name)
            : null;

        var pagedList = query.ToPagedList(page, pageSize);
        return View(pagedList);
    }
}
