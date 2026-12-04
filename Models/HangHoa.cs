using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web_final.Models
{
    [Table("HangHoa")]
    public class HangHoa
    {
        [Key]
        public int MaHang { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn loại hàng")]
        public int MaLoai { get; set; }

        [Required(ErrorMessage = "Tên hàng không được để trống")]
        [StringLength(50, ErrorMessage = "Tên hàng tối đa 50 ký tự")]
        public string TenHang { get; set; } = string.Empty;

        [Required(ErrorMessage = "Giá không được để trống")]
        [Range(100, 5000, ErrorMessage = "Giá phải là số trong khoảng từ 100 đến 5000")]
        [Column(TypeName = "numeric(18, 0)")]
        public decimal? Gia { get; set; }

        [Required(ErrorMessage = "Tên file ảnh không được để trống")]
        [StringLength(100)]
        [RegularExpression(@"(?i)^.+\.(jpg|png|gif|tiff)$",
            ErrorMessage = "Tên file ảnh phải có đuôi .jpg, .png, .gif hoặc .tiff")]
        public string? Anh { get; set; }
    }
}
