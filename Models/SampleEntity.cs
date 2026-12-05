using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web_final.Models
{
    /*
     * =========================================================================
     * FILE MẪU MODEL + VALIDATION (THAM KHẢO - CHƯA DÙNG TRONG DB)
     * =========================================================================
     * Cách dùng khi nhận đề thi:
     * - Nếu dùng Scaffold (`dotnet ef dbcontext scaffold`), bạn có thể xóa file này
     *   và copy các Data Annotations mẫu bên dưới dán vào Model thật để Validate.
     * - Nếu tự viết Model thủ công, copy/đổi tên file này theo đúng tên bảng trong SQL.
     *
     * LƯU Ý QUAN TRỌNG KHI LÀM CRUD:
     * 1. Thuộc tính khóa ngoại dạng Navigation Property (VD: `public LoaiHang? LoaiHang { get; set; }`)
     *    NÊN ĐỂ NULLABLE (`?`) để tránh lỗi `ModelState.IsValid == false` khi Submit form Create/Edit!
     * 2. Kiểu số (`decimal?`, `int?`) nên để nullable kèm `[Required]` để thông báo lỗi tiếng Việt đẹp hơn.
     * 3. Tên cột trong SQL khác tên thuộc tính C# thì dùng `[Column("TenCotSQL")]`.
     */

    // [Table("TenBangTrongSQL")]
    public class SampleEntity
    {
        // Khóa chính (Primary Key)
        [Key]
        public int Id { get; set; }

        // Bắt buộc nhập + giới hạn độ dài chuỗi
        [Display(Name = "Tên mục")]
        [Required(ErrorMessage = "Tên không được để trống")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên phải từ 2 đến 100 ký tự")]
        public string Name { get; set; } = string.Empty;

        // Kiểm tra giá trị số trong khoảng [min, max]
        [Display(Name = "Đơn giá")]
        [Required(ErrorMessage = "Giá không được để trống")]
        [Range(100, 5000, ErrorMessage = "Giá phải nằm trong khoảng từ 100 đến 5000")]
        public decimal? Price { get; set; }

        // Kiểm tra định dạng chuỗi bằng Regex (VD: kiểm tra đuôi file ảnh .jpg, .png, .gif, .tiff)
        [Display(Name = "Ảnh")]
        [RegularExpression(@"(?i)^.+\.(jpg|jpeg|png|gif|tiff)$",
            ErrorMessage = "Tên file ảnh phải có đuôi .jpg, .jpeg, .png, .gif hoặc .tiff")]
        public string? Image { get; set; }

        // Ví dụ khóa ngoại (Foreign Key)
        // [Display(Name = "Danh mục")]
        // [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        // public int CategoryId { get; set; }

        // Navigation Property (BẮT BUỘC thêm dấu ? để không làm fail ModelState khi submit form!)
        // [ForeignKey("CategoryId")]
        // public Category? Category { get; set; }
    }
}
