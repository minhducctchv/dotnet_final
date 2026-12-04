# Kiến thức ASP.NET Core MVC cơ bản trong project `web_final`

Tài liệu này tổng hợp các kiến thức **cơ bản nhất** của ASP.NET Core MVC & Entity Framework Core được dùng trong project `web_final`, kèm ví dụ trực tiếp từ source code để người mới dễ theo dõi và ôn tập.

---

## 1. Mô hình MVC (Model – View – Controller)

Ứng dụng được chia làm 3 phần rõ ràng:
- **Model** (`Models/`): Định nghĩa cấu trúc dữ liệu (`LoaiHang`, `HangHoa`), luật kiểm tra dữ liệu (Validation) và kết nối CSDL (`AppDbContext`).
- **View** (`Views/`): Các file giao diện `.cshtml` (HTML kết hợp cú pháp Razor `@...`).
- **Controller** (`Controllers/HomeController.cs`): Nhận yêu cầu từ trình duyệt, lấy/lưu dữ liệu qua Model rồi trả về View.

**Luồng chạy khi người dùng mở trang chủ (`/`):**
```text
Trình duyệt gửi GET /
  -> Program.cs định tuyến mặc định vào HomeController.Index()
  -> HomeController đọc LoaiHang và HangHoa (Gia >= 100) từ SQL Server
  -> Trả về Views/Home/Index.cshtml (được bọc trong Views/Shared/_Layout.cshtml)
  -> Trình duyệt nhận HTML và hiển thị
```

---

## 2. Cấu hình ứng dụng trong `Program.cs` và `appsettings.json`

### 2.1. Chuỗi kết nối SQL Server (`appsettings.json`)
Lưu thông tin kết nối CSDL tách riêng khỏi code C#:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=QLHangHoa;User Id=sa;Password=...;TrustServerCertificate=True;"
}
```

### 2.2. Khởi tạo ứng dụng (`Program.cs`)
```csharp
var builder = WebApplication.CreateBuilder(args);

// Bật MVC và đăng ký kết nối SQL Server cho AppDbContext
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.UseStaticFiles(); // Cho phép truy cập file tĩnh trong wwwroot (CSS, ảnh)
app.UseRouting();     // Bật định tuyến URL

// Quy tắc URL mặc định: /{TênController}/{TênAction}/{id}
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

---

## 3. Entity Framework Core cơ bản (Kết nối & thao tác SQL Server)

EF Core giúp làm việc với bảng SQL Server bằng class C# thay vì viết câu lệnh SQL thủ công.

### 3.1. Tạo Model tương ứng với bảng (`[Table]`, `[Key]`, `[Column]`)
```csharp
// Models/LoaiHang.cs
[Table("LoaiHang")]
public class LoaiHang
{
    [Key]
    public int MaLoai { get; set; }

    [Required]
    [StringLength(50)]
    public string TenLoai { get; set; } = string.Empty;
}
```

### 3.2. Tạo `DbContext` (`Models/AppDbContext.cs`)
Mỗi `DbSet<T>` đại diện cho một bảng trong SQL Server:
```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<LoaiHang> LoaiHangs { get; set; }
    public DbSet<HangHoa> HangHoas { get; set; }
}
```

### 3.3. Nhận `AppDbContext` trong Controller và truy vấn bằng LINQ
ASP.NET Core tự động truyền `AppDbContext` vào hàm khởi tạo của Controller:
```csharp
// Controllers/HomeController.cs
public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    // Lấy danh sách: SELECT * FROM LoaiHang
    var loaiHangs = _db.LoaiHangs.ToList();

    // Lọc dữ liệu: SELECT * FROM HangHoa WHERE Gia >= 100
    var hangHoas = _db.HangHoas.Where(h => h.Gia >= 100).ToList();

    // Tìm theo khóa chính
    var loai = _db.LoaiHangs.Find(maLoai);

    // Thêm mới vào CSDL: INSERT INTO HangHoa ...
    _db.HangHoas.Add(model);
    _db.SaveChanges();
}
```

---

## 4. Layout, `_ViewStart`, `_ViewImports` và Partial View

### 4.1. Dùng chung bố cục với `_Layout.cshtml` và `_ViewStart.cshtml`
- `Views/_ViewStart.cshtml` gán layout mặc định cho mọi trang:
```cshtml
@{
    Layout = "_Layout";
}
```
- `Views/Shared/_Layout.cshtml` chứa khung HTML chung và đặt `@RenderBody()` làm nơi chèn nội dung của từng trang con (`Index.cshtml`, `Create.cshtml`).

### 4.2. Tách giao diện thành Partial View (`<partial name="..." />`)
Partial View giúp chia nhỏ giao diện thành từng phần gọn gàng, dễ quản lý và tái sử dụng:
- `_Header.cshtml`: Thanh tiêu đề và menu loại hàng.
- `_Footer.cshtml`: Phần chân trang.
- `_ProductList.cshtml`: Lưới hiển thị sản phẩm (dùng chung cho cả `Index.cshtml` và kết quả lọc AJAX).

```cshtml
@* Views/Shared/_Layout.cshtml *@
<partial name="_Header" />

<main class="container main-content" id="main-content">
    @RenderBody()
</main>

<partial name="_Footer" />
```

### 4.3. Bật Tag Helpers trong `_ViewImports.cshtml`
File `Views/_ViewImports.cshtml` giúp các View dùng được `asp-controller`, `asp-action`, `asp-for`... mà không cần khai báo lại ở từng file:
```cshtml
@using web_final
@using web_final.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

---

## 5. Truyền dữ liệu từ Controller sang View

Project sử dụng 2 cách cơ bản nhất:

1. **Truyền trực tiếp qua `Model`** (cho dữ liệu chính của trang):
   - Controller: `return View(danhSach);`
   - View (`Index.cshtml` / `_ProductList.cshtml`):
     ```cshtml
     @model IEnumerable<web_final.Models.HangHoa>
     @foreach (var item in Model)
     {
         <h3>@item.TenHang</h3>
     }
     ```
2. **Truyền qua `ViewBag`** (cho dữ liệu phụ như danh sách menu, tiêu đề, dropdown):
   - Controller:
     ```csharp
     ViewBag.LoaiHangs = _db.LoaiHangs.ToList();
     ViewBag.Heading = "Danh sách hàng hóa";
     ViewBag.MaLoai = new SelectList(loaiHangs, "MaLoai", "TenLoai");
     ```
   - View (`_Header.cshtml`, `Create.cshtml`):
     ```cshtml
     var loaiHangs = ViewBag.LoaiHangs as List<LoaiHang> ?? new List<LoaiHang>();
     <select asp-for="MaLoai" asp-items="ViewBag.MaLoai"></select>
     ```

---

## 6. Lọc dữ liệu bằng AJAX và `PartialView`

Thay vì tải lại cả trang web khi bấm vào từng loại hàng, ta chỉ tải lại đúng phần danh sách sản phẩm bên trong `#main-content`:

1. **Controller** (`HomeController.cs`) có action `Filter` trả về `PartialView` (chỉ HTML của danh sách sản phẩm, không kèm `_Layout`):
   ```csharp
   public IActionResult Filter(int? maLoai)
   {
       var danhSach = LayDanhSachHangHoa(maLoai);
       return PartialView("_ProductList", danhSach);
   }
   ```
2. **Giao diện** (`_Layout.cshtml`) dùng hàm `fetch()` của JavaScript để gọi `/Home/Filter` và gắn HTML nhận được vào `#main-content`:
   ```javascript
   function locHangHoa(maLoai, el) {
       var url = maLoai ? '/Home/Filter?maLoai=' + maLoai : '/Home/Filter';

       fetch(url)
           .then(function (res) { return res.text(); })
           .then(function (html) {
               document.getElementById('main-content').innerHTML = html;
           });
   }
   ```

---

## 7. Xử lý Form (`[HttpGet]` / `[HttpPost]`) và Razor Tag Helpers

Một chức năng thêm mới chuẩn MVC luôn gồm 2 action cùng tên:
- **`[HttpGet] Create()`**: Hiển thị form trống và nạp dữ liệu cho dropdown `MaLoai`.
- **`[HttpPost] Create(HangHoa model)`**: Nhận dữ liệu người dùng nhập từ form (ASP.NET Core tự động gắn vào tham số `model` — gọi là **Model Binding**).

```csharp
// Controllers/HomeController.cs
[HttpPost]
public IActionResult Create(HangHoa model)
{
    if (ModelState.IsValid)
    {
        _db.HangHoas.Add(model);
        _db.SaveChanges();
        return RedirectToAction("Index"); // Lưu xong thì chuyển về trang chủ
    }

    // Nếu dữ liệu lỗi thì nạp lại dropdown và trả về form kèm thông báo lỗi
    var loaiHangs = _db.LoaiHangs.ToList();
    ViewBag.LoaiHangs = loaiHangs;
    ViewBag.MaLoai = new SelectList(loaiHangs, "MaLoai", "TenLoai", model.MaLoai);
    return View(model);
}
```

**Tag Helpers trong `Views/Home/Create.cshtml`:**
```cshtml
<form asp-action="Create" method="post">
    <select asp-for="MaLoai" asp-items="ViewBag.MaLoai"></select>
    <input asp-for="TenHang" type="text" />
    <span asp-validation-for="TenHang" class="error"></span>
</form>
```

---

## 8. Kiểm tra dữ liệu (Validation) với Data Annotations

Đặt trực tiếp các quy tắc kiểm tra ngay trên thuộc tính của Model `HangHoa`:

```csharp
// Models/HangHoa.cs
[Required(ErrorMessage = "Giá không được để trống")]
[Range(100, 5000, ErrorMessage = "Giá phải là số trong khoảng từ 100 đến 5000")]
public decimal? Gia { get; set; }

[Required(ErrorMessage = "Tên file ảnh không được để trống")]
[RegularExpression(@"(?i)^.+\.(jpg|png|gif|tiff)$",
    ErrorMessage = "Tên file ảnh phải có đuôi .jpg, .png, .gif hoặc .tiff")]
public string? Anh { get; set; }
```

- `[Required]`: Bắt buộc nhập.
- `[Range(100, 5000)]`: Giá trị số nằm trong đoạn `[100, 5000]`.
- `[RegularExpression(...)]`: Kiểm tra định dạng chuỗi (`(?i)` nghĩa là không phân biệt chữ hoa/thường).
- Khi người dùng bấm **Thêm mới**, `ModelState.IsValid` trong Controller sẽ tự kiểm tra toàn bộ các rule trên và đẩy thông báo lỗi ra thẻ `<span asp-validation-for="...">`.

---

## 9. Tài nguyên tĩnh trong `wwwroot`

- Toàn bộ CSS (`wwwroot/css/site.css`) và hình ảnh (`wwwroot/images/Img_1.jpg`...) đặt trong `wwwroot/`.
- Kích hoạt bằng `app.UseStaticFiles();` trong `Program.cs`.
- Trong View dùng dấu `~/` để trỏ về thư mục gốc `wwwroot/`:
  ```cshtml
  <link rel="stylesheet" href="~/css/site.css" />
  <img src="~/images/@item.Anh" alt="@item.TenHang" />
  ```
