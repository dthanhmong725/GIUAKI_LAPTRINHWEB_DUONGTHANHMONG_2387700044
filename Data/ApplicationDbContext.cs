using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Models;

namespace BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Course> Courses { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Enrollment> Enrollments { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Công nghệ thông tin" },
            new Category { Id = 2, Name = "Toán - Khoa học" },
            new Category { Id = 3, Name = "Kinh tế" }
        );

        builder.Entity<Course>().HasData(
            new Course { Id = 1, Name = "Lập trình Web", Credits = 3, Lecturer = "TS. Nguyễn Văn A", CategoryId = 1, Image = "https://placehold.co/400x200?text=Web" },
            new Course { Id = 2, Name = "Cơ sở dữ liệu", Credits = 3, Lecturer = "ThS. Trần Thị B", CategoryId = 1, Image = "https://placehold.co/400x200?text=Database" },
            new Course { Id = 3, Name = "Giải tích", Credits = 4, Lecturer = "GS. Lê Văn C", CategoryId = 2, Image = "https://placehold.co/400x200?text=Math" },
            new Course { Id = 4, Name = "Kinh tế vi mô", Credits = 3, Lecturer = "TS. Phạm Thị D", CategoryId = 3, Image = "https://placehold.co/400x200?text=Economics" },
            new Course { Id = 5, Name = "Lập trình C#", Credits = 3, Lecturer = "ThS. Hoàng Văn E", CategoryId = 1, Image = "https://placehold.co/400x200?text=CSharp" },
            new Course { Id = 6, Name = "Mạng máy tính", Credits = 3, Lecturer = "TS. Vũ Thị F", CategoryId = 1, Image = "https://placehold.co/400x200?text=Network" }
        );
    }
}
