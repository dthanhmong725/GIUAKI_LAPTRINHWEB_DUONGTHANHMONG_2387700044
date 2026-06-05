using System.ComponentModel.DataAnnotations;

namespace BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Models;

public class Enrollment
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [Required]
    public int CourseId { get; set; }
    public Course? Course { get; set; }

    [Display(Name = "Ngày đăng ký")]
    public DateTime EnrollDate { get; set; } = DateTime.Now;
}
