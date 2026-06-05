using Microsoft.AspNetCore.Identity;

namespace BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Models;

public class ApplicationUser : IdentityUser
{
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
