# ASP.NET Core MVC — Starter Project (Nhánh `init`, sẵn sàng làm bài OFFLINE)

Project mẫu **ASP.NET Core MVC (.NET 10.0)** đã được khởi tạo sạch sẽ, **chưa có chức năng nghiệp vụ**, nhưng đã **tải sẵn toàn bộ NuGet packages, EF Core CLI và thư viện Frontend** để bạn có thể làm bài thi CRUD hoàn toàn **không cần Internet**.

> Tài liệu lý thuyết + code mẫu chi tiết cho mọi chức năng CRUD, Validation, AJAX, Phân trang, Upload ảnh xem tại: **[knowledge.md](./knowledge.md)**.

---

## 1. Những gì đã được chuẩn bị sẵn (OFFLINE)

### NuGet Packages (đã khai báo trong `web_final.csproj` và cache sẵn trong `~/.nuget/packages`)
- `Microsoft.EntityFrameworkCore.SqlServer` (`10.0.5`) — Kết nối và truy vấn SQL Server qua EF Core.
- `Microsoft.EntityFrameworkCore.Design` (`10.0.5`) — Hỗ trợ `dotnet ef dbcontext scaffold` (Database-First) và Migrations.
- `Microsoft.EntityFrameworkCore.Tools` (`10.0.5`) — Công cụ EF Core cho Package Manager Console.
- `X.PagedList.Mvc.Core` (`10.6.0`) — Hỗ trợ phân trang nhanh (nếu đề bài yêu cầu).

### CLI Tool (đã cấu hình local trong `.config/dotnet-tools.json`)
- `dotnet-ef` (`10.0.5`) — Chạy trực tiếp lệnh `dotnet ef ...` ngay trong thư mục project mà không cần mạng.

### Thư viện Frontend Offline (`wwwroot/lib/`)
- **Bootstrap 5** (`wwwroot/lib/bootstrap/dist/css/bootstrap.min.css`, `bootstrap.bundle.min.js`)
- **jQuery** (`wwwroot/lib/jquery/dist/jquery.min.js`)
- **jQuery Validation & Unobtrusive** (`wwwroot/lib/jquery-validation/...`, `wwwroot/lib/jquery-validation-unobtrusive/...`) — Nhúng sẵn trong `Views/Shared/_ValidationScriptsPartial.cshtml`.

---

## 2. Cấu trúc thư mục & File mẫu

Mọi file code mẫu đều đã có **chú thích tiếng Việt (`TODO` & hướng dẫn)** ngay bên trong:

```text
project_donet/
├── .config/
│   └── dotnet-tools.json                # Khai báo tool dotnet-ef 10.0.5 chạy offline
├── Controllers/
│   └── HomeController.cs                # Controller sạch + khung comment sẵn CRUD & AJAX
├── Models/
│   ├── AppDbContext.cs                  # DbContext mẫu + hướng dẫn Scaffold / tự khai báo DbSet
│   ├── SampleEntity.cs                  # Model mẫu minh họa Data Annotations Validation
│   └── ErrorViewModel.cs                # Model hiển thị trang lỗi chuẩn MVC
├── ViewComponents/
│   └── MenuViewComponent.cs             # ViewComponent mẫu để load Menu/Danh mục từ DB
├── Views/
│   ├── _ViewImports.cshtml              # Import namespace & bật Tag Helpers
│   ├── _ViewStart.cshtml                # Gán Layout mặc định = "_Layout"
│   ├── Home/
│   │   └── Index.cshtml                 # Trang chủ sạch + hướng dẫn thay bằng bảng/card CRUD
│   └── Shared/
│       ├── _Layout.cshtml               # Khung Layout Bootstrap 5 + hướng dẫn cắt Template
│       ├── _Header.cshtml               # Partial View Header/Navbar
│       ├── _Footer.cshtml               # Partial View Footer
│       ├── _ValidationScriptsPartial.cshtml # Script validation phía Client (offline)
│       ├── Error.cshtml                 # Trang hiển thị lỗi
│       └── Components/Menu/Default.cshtml   # View của MenuViewComponent
├── wwwroot/
│   ├── css/site.css                     # CSS tùy chỉnh + style lỗi validation
│   ├── js/site.js                       # JS tùy chỉnh + hàm mẫu fetch() AJAX
│   ├── images/                          # Thư mục trống chờ copy ảnh từ Template đề thi
│   └── lib/                             # Bootstrap, jQuery, jQuery Validation (offline)
├── scripts/
│   └── README.md                        # Nơi đặt file .sql của đề thi & cách chạy
├── Properties/
│   └── launchSettings.json              # Cấu hình chạy local (http://localhost:5285)
├── appsettings.json                     # Chuỗi kết nối SQL Server (chỉ cần đổi tên Database)
├── Program.cs                           # Khởi tạo MVC, đăng ký AppDbContext, StaticFiles, Routing
├── web_final.csproj                     # File project đã khai báo sẵn các NuGet packages
├── knowledge.md                         # Sổ tay kiến thức & code mẫu CRUD đầy đủ
└── README.md                            # File hướng dẫn này
```

---

## 3. Lệnh Build & Chạy OFFLINE (Không có Internet)

> **Rất quan trọng:** Khi phòng thi ngắt Internet, luôn thêm cờ `--no-restore` để `dotnet` không cố kết nối lên `nuget.org`:

```bash
# Build dự án offline
dotnet build --no-restore

# Chạy dự án offline
dotnet run --no-restore
```

Mở trình duyệt tại: `http://localhost:5285`

> Nếu lỡ chạy `dotnet clean` hoặc cần restore lại các package đã tải sẵn trong máy mà không có mạng:
> ```bash
> dotnet restore --source ~/.nuget/packages
> ```

---

## 4. Quy trình làm bài thi từ A → Z (Khi nhận tài nguyên thi)

Khi giám thị phát thư mục tài nguyên (gồm **Đề bài**, **Template HTML/CSS/JS/Ảnh**, và **Script SQL**), hãy làm lần lượt theo **6 bước** sau:

### Bước 1: Tạo CSDL từ Script SQL & Cập nhật `appsettings.json`
1. Copy file `.sql` của đề thi vào thư mục `scripts/`.
2. Chạy script trên SQL Server (xem hướng dẫn chi tiết trong `scripts/README.md` hoặc mục 5 bên dưới).
3. Mở `appsettings.json`, thay `TEN_DATABASE_THI` bằng đúng tên Database vừa tạo:
   ```json
   "DefaultConnection": "Server=localhost,1433;Database=TenDatabaseThat;User Id=sa;Password=Cud@123456;TrustServerCertificate=True;"
   ```

### Bước 2: Sinh Model & `AppDbContext` từ CSDL (Database-First)
Chạy lệnh sau tại thư mục gốc project (**chạy được 100% offline**):

```bash
dotnet ef dbcontext scaffold "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer -o Models -c AppDbContext --data-annotations --force --no-build
```
*(Nếu chưa build trước, chạy `dotnet build --no-restore` trước rồi chạy lệnh trên, hoặc bỏ `--no-build` nếu máy đã restore xong.)*

- Lệnh sẽ tự động sinh toàn bộ các file Model tương ứng các bảng và ghi đè `Models/AppDbContext.cs`.
- **Kiểm tra nhanh sau khi Scaffold:**
  - Xóa file mẫu `Models/SampleEntity.cs` nếu không cần dùng nữa.
  - Bổ sung các thuộc tính Validation (`[Required]`, `[Range]`, `[RegularExpression]`...) vào Model theo yêu cầu đề bài.
  - Đảm bảo các thuộc tính **Navigation Property** (khóa ngoại dạng object) có dấu `?` (nullable) để không làm lỗi `ModelState.IsValid` khi thêm/sửa!

### Bước 3: Ghép Template HTML vào Layout
1. Copy toàn bộ các thư mục `css`, `js`, `images`, `fonts`, `vendor`... từ Template đề thi vào `wwwroot/`.
2. Mở file `index.html` của Template:
   - Thẻ `<link>` CSS → dán vào `<head>` của `Views/Shared/_Layout.cshtml`, đổi đường dẫn sang `~/...` (ví dụ `href="~/css/style.css"`).
   - Phần Header / Menu → dán vào `Views/Shared/_Header.cshtml`.
   - Phần Footer → dán vào `Views/Shared/_Footer.cshtml`.
   - Phần thân danh sách dữ liệu → xóa khỏi `_Layout.cshtml`, giữ nguyên `@RenderBody()` ở vị trí đó.
   - Thẻ `<script>` cuối trang → dán trước `</body>` của `_Layout.cshtml`, đổi đường dẫn sang `~/...`.
3. Chạy `dotnet run --no-restore` để kiểm tra giao diện Template đã hiển thị đủ CSS/ảnh chưa.

### Bước 4: Hiển thị Danh sách (Read) & Menu/Lọc
1. Mở `Controllers/HomeController.cs`, bỏ comment phần inject `AppDbContext _db`.
2. Trong `Index()`, truy vấn danh sách từ `_db.<TenBang>.Include(...).ToList()` và truyền sang `Views/Home/Index.cshtml`.
3. Nếu có Menu danh mục: dùng `ViewComponents/MenuViewComponent.cs` (gọi `@await Component.InvokeAsync("Menu")` trong `_Header.cshtml`) hoặc truyền qua `ViewBag`.
4. Nếu đề yêu cầu lọc/tìm kiếm không tải lại trang: tách phần danh sách ra PartialView (VD: `Views/Shared/_ItemList.cshtml`), viết Action `Filter` trả về `PartialView(...)` và gọi bằng `fetch()` trong `wwwroot/js/site.js`.

### Bước 5: Hoàn thiện CRUD (Create – Details – Edit – Delete) + Validation
1. **Create**: Viết `[HttpGet] Create()` (nạp `SelectList` cho dropdown khóa ngoại) và `[HttpPost] Create(Model)` kiểm tra `ModelState.IsValid` → `_db.Add()` → `_db.SaveChanges()` → `RedirectToAction("Index")`. Tạo `Views/Home/Create.cshtml` và gắn `_ValidationScriptsPartial`.
2. **Details**: Viết `Details(int id)` lấy 1 bản ghi kèm `.Include(...)` → tạo `Views/Home/Details.cshtml`.
3. **Edit**: Viết `[HttpGet] Edit(int id)` lấy bản ghi cũ và `[HttpPost] Edit(int id, Model)` → `_db.Update()` → `_db.SaveChanges()`. Tạo `Views/Home/Edit.cshtml` (nhớ thẻ `<input type="hidden" asp-for="Id" />`!).
4. **Delete**: Viết `[HttpGet] Delete(int id)` (trang xác nhận) và `[HttpPost, ActionName("Delete")] DeleteConfirmed(int id)` → `_db.Remove()` → `_db.SaveChanges()`. Tạo `Views/Home/Delete.cshtml`.

### Bước 6: Kiểm thử toàn bộ trước khi nộp bài
- [ ] Trang chủ hiển thị đúng dữ liệu & ảnh từ SQL Server.
- [ ] Lọc theo danh mục / Tìm kiếm hoạt động đúng.
- [ ] Thêm mới hợp lệ → lưu được vào SQL Server; nhập sai quy tắc Validation → báo lỗi đúng thông điệp.
- [ ] Xem chi tiết / Sửa / Xóa hoạt động trơn tru, không bị lỗi 404 hoặc NullReference.
- [ ] Kiểm tra lại thông tin Họ tên / MSSV (nếu đề bài yêu cầu hiển thị trên Header/Footer).

---

## 5. Kết nối SQL Server bằng IntelliJ IDEA / Rider

1. Đảm bảo container Docker SQL Server đang chạy trên cổng `1433`.
2. Mở tab **Database** (bên phải hoặc **View → Tool Windows → Database**).
3. Nhấn **`+`** → **Data Source** → **Microsoft SQL Server**.
4. Nhập thông tin kết nối:
   - **Host**: `localhost` | **Port**: `1433`
   - **Authentication**: `User & Password`
   - **User**: `sa` | **Password**: `Cud@123456` (theo `appsettings.json`)
   - **Database**: tên DB sau khi chạy script SQL
5. Chuyển tab **Advanced** → đặt `trustServerCertificate` = `true` (hoặc thêm `;trustServerCertificate=true` vào cuối URL).
6. Nhấn **Test Connection** → thấy **Succeeded** → **OK**.
