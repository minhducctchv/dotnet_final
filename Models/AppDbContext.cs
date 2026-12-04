using Microsoft.EntityFrameworkCore;

namespace web_final.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<LoaiHang> LoaiHangs { get; set; }
        public DbSet<HangHoa> HangHoas { get; set; }
    }
}
