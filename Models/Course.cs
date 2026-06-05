using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Models;

public class Course
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên học phần không được để trống")]
    [Display(Name = "Tên học phần")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Hình ảnh (URL hoặc đường dẫn)")]
    public string? Image { get; set; }

    [Required(ErrorMessage = "Số tín chỉ không được để trống")]
    [Range(1, 10, ErrorMessage = "Tín chỉ từ 1 đến 10")]
    [Display(Name = "Số tín chỉ")]
    public int Credits { get; set; }

    [Required(ErrorMessage = "Tên giảng viên không được để trống")]
    [Display(Name = "Giảng viên")]
    public string Lecturer { get; set; } = string.Empty;

    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    [NotMapped]
    [Display(Name = "Upload ảnh")]
    public IFormFile? ImageFile { get; set; }
}
