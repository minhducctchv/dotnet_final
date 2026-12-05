using Microsoft.EntityFrameworkCore;

namespace web_final.Models
{
    /*
     * =========================================================================
     * HƯỚNG DẪN CẬP NHẬT AppDbContext KHI NHẬN SCRIPT SQL CỦA ĐỀ THI
     * =========================================================================
     *
     * CÁCH 1 (NHANH NHẤT - Khuyên dùng: Database-First Scaffold):
     *   1. Chạy file .sql của đề thi để tạo Database trên SQL Server.
     *   2. Cập nhật tên Database trong appsettings.json.
     *   3. Chạy lệnh sau tại thư mục gốc project (chạy được 100% OFFLINE):
     *
     *      dotnet ef dbcontext scaffold "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer -o Models -c AppDbContext --data-annotations --force
     *
     *      -> Lệnh này sẽ tự động sinh toàn bộ các class Model (bảng) + file AppDbContext.cs vào thư mục Models/.
     *      -> Sau đó kiểm tra lại các Validation ([Required], [Range], [RegularExpression]...) trong các file Model vừa sinh.
     *
     * CÁCH 2 (Tạo Model thủ công - Code / Mapping trực tiếp với bảng có sẵn):
     *   1. Tạo các class Model tương ứng từng bảng trong thư mục Models/ (tham khảo file SampleEntity.cs).
     *   2. Khai báo mỗi bảng là 1 thuộc tính DbSet<TenModel> bên dưới:
     *
     *      public DbSet<Category> Categories { get; set; }
     *      public DbSet<Product> Products { get; set; }
     *
     *   3. Tên bảng được map qua attribute [Table("TenBangTrongSQL")] ở trên class Model.
     */
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // TODO: Khai báo các DbSet tương ứng với các bảng trong CSDL của đề thi
        // Ví dụ:
        // public DbSet<LoaiSanPham> LoaiSanPhams { get; set; }
        // public DbSet<SanPham> SanPhams { get; set; }
    }
}
