using Microsoft.EntityFrameworkCore;
using web_final.Models;

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// 1. ĐĂNG KÝ CÁC DỊCH VỤ (Dependency Injection - Services)
// =========================================================================

// Bật mô hình MVC (Controllers + Razor Views)
builder.Services.AddControllersWithViews();

// Đăng ký AppDbContext kết nối SQL Server bằng chuỗi "DefaultConnection" trong appsettings.json.
// LƯU Ý:
// - Khi nhận script SQL của đề thi: tạo DB trước -> sửa "TEN_DATABASE_THI" trong appsettings.json.
// - Nếu bạn dùng lệnh `dotnet ef dbcontext scaffold` tạo ra DbContext tên khác (VD: QlBanHangContext),
//   hãy đổi `AppDbContext` bên dưới thành tên DbContext mới tạo (hoặc giữ nguyên tên AppDbContext bằng cờ `-c AppDbContext`).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// (Tùy chọn) Nếu đề thi yêu cầu đăng nhập / lưu Session, bỏ comment 2 khối dưới đây:
// builder.Services.AddSession(options =>
// {
//     options.IdleTimeout = TimeSpan.FromMinutes(30);
//     options.Cookie.HttpOnly = true;
//     options.Cookie.IsEssential = true;
// });

var app = builder.Build();

// =========================================================================
// 2. CẤU HÌNH PIPELINE XỬ LÝ REQUEST (Middleware)
// =========================================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// Cho phép phục vụ file tĩnh (CSS, JS, ảnh, template) trong thư mục wwwroot/
app.UseStaticFiles();

// Bật định tuyến URL (Routing)
app.UseRouting();

// (Tùy chọn) Bật Session nếu đề thi có chức năng đăng nhập (đặt sau UseRouting, trước MapControllerRoute)
// app.UseSession();

app.UseAuthorization();

// Định tuyến mặc định: /{Controller}/{Action}/{id?}
// Khi mở http://localhost:5285 -> tự động gọi HomeController.Index()
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
