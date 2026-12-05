# Sổ tay kiến thức & Code mẫu ASP.NET Core MVC CRUD (Làm bài thi OFFLINE)

Tài liệu này tổng hợp đầy đủ các kiến thức cốt lõi và đoạn code mẫu thực chiến của **ASP.NET Core MVC + Entity Framework Core + SQL Server** để bạn tra cứu và áp dụng nhanh khi làm bài thi CRUD.

---

## Mục lục

1. [Kiến trúc MVC & Vòng đời Request](#1-kiến-trúc-mvc--vòng-đời-request)
2. [Kết nối SQL Server & Entity Framework Core](#2-kết-nối-sql-server--entity-framework-core)
3. [Cắt Template HTML vào Layout, Partial View & ViewComponent](#3-cắt-template-html-vào-layout-partial-view--viewcomponent)
4. [Truyền dữ liệu từ Controller sang View](#4-truyền-dữ-liệu-từ-controller-sang-view)
5. [Code mẫu CRUD đầy đủ (Read – Details – Create – Edit – Delete)](#5-code-mẫu-crud-đầy-đủ-read--details--create--edit--delete)
6. [Validation (Kiểm tra dữ liệu) với Data Annotations](#6-validation-kiểm-tra-dữ-liệu-với-data-annotations)
7. [Lọc danh mục & Tìm kiếm không tải lại trang bằng AJAX](#7-lọc-danh-mục--tìm-kiếm-không-tải-lại-trang-bằng-ajax)
8. [Phân trang (Pagination)](#8-phân-trang-pagination)
9. [Upload ảnh / file cơ bản](#9-upload-ảnh--file-cơ-bản)
10. [Đăng nhập & Session cơ bản (khi đề có bảng Account)](#10-đăng-nhập--session-cơ-bản-khi-đề-có-bảng-account)
11. [Các lỗi thường gặp & Cách sửa nhanh khi thi](#11-các-lỗi-thường-gặp--cách-sửa-nhanh-khi-thi)

---

## 1. Kiến trúc MVC & Vòng đời Request

Ứng dụng ASP.NET Core MVC chia thành 3 tầng rõ ràng:
- **Model (`Models/`)**: Đại diện cho bảng dữ liệu, quy tắc kiểm tra dữ liệu (Validation) và lớp kết nối CSDL (`AppDbContext`).
- **View (`Views/`)**: File `.cshtml` kết hợp HTML + cú pháp Razor (`@...`).
- **Controller (`Controllers/`)**: Nhận HTTP Request từ trình duyệt, gọi `_db` xử lý dữ liệu và trả về `View()`, `PartialView()`, hoặc `RedirectToAction()`.

**Luồng xử lý một Request:**
```text
Trình duyệt gửi GET /Products/Edit/5
  -> Program.cs định tuyến theo "{controller=Home}/{action=Index}/{id?}"
  -> Gọi ProductsController.Edit(int id = 5)
  -> Controller dùng AppDbContext lấy bản ghi có Id = 5 từ SQL Server
  -> Trả về Views/Products/Edit.cshtml (bọc trong Views/Shared/_Layout.cshtml)
  -> Trình duyệt hiển thị HTML hoàn chỉnh
```

**Cấu hình cốt lõi trong `Program.cs`:**
```csharp
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

app.UseStaticFiles(); // Phục vụ file tĩnh trong wwwroot/ (CSS, JS, ảnh)
app.UseRouting();     // Bật định tuyến URL
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
```

---

## 2. Kết nối SQL Server & Entity Framework Core

### 2.1. Chuỗi kết nối (`appsettings.json`)
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=TenDatabaseThi;User Id=sa;Password=Cud@123456;TrustServerCertificate=True;"
}
```
> Luôn giữ `TrustServerCertificate=True;` để tránh lỗi chứng chỉ SSL khi kết nối SQL Server local/Docker.

### 2.2. Cách 1 (Nhanh nhất): Database-First Scaffold từ SQL Server có sẵn
Sau khi chạy file `.sql` của đề thi và sửa tên Database trong `appsettings.json`, chạy lệnh sau (chạy được **100% offline**):

```bash
dotnet build --no-restore
dotnet ef dbcontext scaffold "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer -o Models -c AppDbContext --data-annotations --force --no-build
```

Ý nghĩa các cờ:
- `-o Models`: Xuất các file Model vào thư mục `Models/`.
- `-c AppDbContext`: Đặt tên DbContext là `AppDbContext` (khớp sẵn với `Program.cs`).
- `--data-annotations`: Sinh sẵn `[Table]`, `[Key]`, `[StringLength]`...
- `--force`: Ghi đè các file cũ nếu đã tồn tại.
- `--no-build`: Không tự build/restore lại để tránh lỗi khi không có mạng.

### 2.3. Cách 2: Tự viết Model & `AppDbContext` thủ công
Nếu DB chỉ có 2–3 bảng đơn giản, bạn có thể tự tạo Model tương ứng bảng SQL:

```csharp
[Table("Category")]
public class Category
{
    [Key]
    public int CategoryId { get; set; }

    [Required, StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}

[Table("Product")]
public class Product
{
    [Key]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
    [StringLength(200)]
    public string ProductName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Giá không được để trống")]
    [Range(1, 1000000, ErrorMessage = "Giá phải từ 1 đến 1.000.000")]
    public decimal? Price { get; set; }

    public string? Image { get; set; }

    public int CategoryId { get; set; }

    [ForeignKey("CategoryId")]
    public Category? Category { get; set; } // Luôn để nullable (?)
}
```

Khai báo trong `Models/AppDbContext.cs`:
```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
}
```

### 2.4. Các câu lệnh LINQ thông dụng với `_db`
```csharp
// Lấy toàn bộ danh sách (kèm bảng khóa ngoại)
var list = _db.Products.Include(p => p.Category).ToList();

// Lọc có điều kiện + sắp xếp
var filtered = _db.Products
    .Where(p => p.Price >= 100 && p.CategoryId == 1)
    .OrderByDescending(p => p.Price)
    .ToList();

// Tìm kiếm gần đúng (SQL LIKE '%keyword%')
var searched = _db.Products
    .Where(p => p.ProductName.Contains(keyword))
    .ToList();

// Tìm 1 bản ghi theo khóa chính
var item1 = _db.Products.Find(id);
var item2 = _db.Products.Include(p => p.Category).FirstOrDefault(p => p.ProductId == id);

// Kiểm tra tồn tại / Đếm
bool exists = _db.Products.Any(p => p.ProductId == id);
int total = _db.Products.Count();

// Thêm / Sửa / Xóa (PHẢI gọi SaveChanges() mới lưu xuống SQL Server)
_db.Products.Add(model);
_db.SaveChanges();

_db.Products.Update(model);
_db.SaveChanges();

_db.Products.Remove(item);
_db.SaveChanges();
```

---

## 3. Cắt Template HTML vào Layout, Partial View & ViewComponent

### 3.1. Nguyên tắc ghép Template HTML
1. Copy toàn bộ folder tài nguyên của template (`css/`, `js/`, `images/`, `fonts/`, `vendor/`...) vào `wwwroot/`.
2. Mọi đường dẫn tài nguyên trong `.cshtml` **phải bắt đầu bằng `~/`** để không bị gãy khi vào route sâu như `/Home/Edit/5`:
   ```html
   <!-- SAI (sẽ lỗi 404 khi ở URL /Home/Edit/5) -->
   <link rel="stylesheet" href="css/style.css" />
   <img src="images/sp1.jpg" />

   <!-- ĐÚNG -->
   <link rel="stylesheet" href="~/css/style.css" />
   <img src="~/images/@item.Image" alt="@item.ProductName" />
   ```
3. Cắt file `index.html` mẫu thành 3 phần:
   - Header / Menu → `Views/Shared/_Header.cshtml` (nhúng bằng `<partial name="_Header" />`)
   - Nội dung chính → thay bằng `@RenderBody()` trong `Views/Shared/_Layout.cshtml`
   - Footer → `Views/Shared/_Footer.cshtml` (nhúng bằng `<partial name="_Footer" />`)

### 3.2. Dùng ViewComponent để load Menu động từ DB trên mọi trang
Thay vì phải viết `ViewBag.Categories = _db.Categories.ToList();` ở mọi Action:
1. Sửa `ViewComponents/MenuViewComponent.cs`:
   ```csharp
   public class MenuViewComponent : ViewComponent
   {
       private readonly AppDbContext _db;
       public MenuViewComponent(AppDbContext db) => _db = db;

       public IViewComponentResult Invoke()
       {
           var categories = _db.Categories.ToList();
           return View(categories);
       }
   }
   ```
2. Sửa `Views/Shared/Components/Menu/Default.cshtml`:
   ```cshtml
   @model IEnumerable<Category>
   @foreach (var cat in Model)
   {
       <li class="nav-item">
           <a class="nav-link" asp-controller="Home" asp-action="Index" asp-route-categoryId="@cat.CategoryId">
               @cat.CategoryName
           </a>
       </li>
   }
   ```
3. Gọi trong `Views/Shared/_Header.cshtml`:
   ```cshtml
   @await Component.InvokeAsync("Menu")
   ```

---

## 4. Truyền dữ liệu từ Controller sang View

| Cách truyền | Dùng khi nào | Ví dụ ở Controller | Ví dụ ở View |
| :--- | :--- | :--- | :--- |
| **`Model`** | Dữ liệu chính của trang (danh sách hoặc 1 đối tượng) | `return View(list);` | `@model IEnumerable<Product>` |
| **`ViewBag`** | Dữ liệu phụ (tiêu đề, `SelectList` dropdown, từ khóa tìm kiếm) | `ViewBag.CategoryId = new SelectList(_db.Categories, "CategoryId", "CategoryName");` | `<select asp-for="CategoryId" asp-items="ViewBag.CategoryId"></select>` |
| **`ViewData`** | Tương tự ViewBag (dạng Dictionary), hay dùng cho Title | `ViewData["Title"] = "Thêm mới";` | `<title>@ViewData["Title"]</title>` |
| **`TempData`** | Thông báo sống qua 1 lần `RedirectToAction` (thêm/xóa thành công) | `TempData["Success"] = "Đã lưu!";` | `@if (TempData["Success"] != null) { ... }` |

---

## 5. Code mẫu CRUD đầy đủ (Read – Details – Create – Edit – Delete)

Giả sử bảng chính là `Product` (khóa chính `ProductId`, khóa ngoại `CategoryId`).

### 5.1. Controller (`Controllers/ProductsController.cs` hoặc `HomeController.cs`)
```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using web_final.Models;

namespace web_final.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _db;

        public ProductsController(AppDbContext db)
        {
            _db = db;
        }

        // 1. READ: Danh sách + Lọc theo danh mục + Tìm kiếm
        public IActionResult Index(int? categoryId, string? keyword)
        {
            var query = _db.Products.Include(p => p.Category).AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(p => p.ProductName.Contains(keyword.Trim()));

            ViewBag.Keyword = keyword;
            ViewBag.CategoryId = categoryId;
            return View(query.ToList());
        }

        // 2. DETAILS: Xem chi tiết 1 bản ghi
        public IActionResult Details(int id)
        {
            var item = _db.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.ProductId == id);

            if (item == null) return NotFound();
            return View(item);
        }

        // 3. CREATE: Hiển thị form thêm mới
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(_db.Categories.ToList(), "CategoryId", "CategoryName");
            return View();
        }

        // 3. CREATE: Nhận dữ liệu & lưu vào SQL Server
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product model)
        {
            if (ModelState.IsValid)
            {
                _db.Products.Add(model);
                _db.SaveChanges();
                TempData["Success"] = "Thêm mới thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(_db.Categories.ToList(), "CategoryId", "CategoryName", model.CategoryId);
            return View(model);
        }

        // 4. EDIT: Hiển thị form sửa với dữ liệu cũ
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _db.Products.Find(id);
            if (item == null) return NotFound();

            ViewBag.CategoryId = new SelectList(_db.Categories.ToList(), "CategoryId", "CategoryName", item.CategoryId);
            return View(item);
        }

        // 4. EDIT: Lưu thay đổi vào SQL Server
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Product model)
        {
            if (id != model.ProductId) return BadRequest();

            if (ModelState.IsValid)
            {
                _db.Products.Update(model);
                _db.SaveChanges();
                TempData["Success"] = "Cập nhật thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(_db.Categories.ToList(), "CategoryId", "CategoryName", model.CategoryId);
            return View(model);
        }

        // 5. DELETE: Hiển thị trang xác nhận xóa
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var item = _db.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.ProductId == id);

            if (item == null) return NotFound();
            return View(item);
        }

        // 5. DELETE: Thực hiện xóa
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = _db.Products.Find(id);
            if (item != null)
            {
                _db.Products.Remove(item);
                _db.SaveChanges();
                TempData["Success"] = "Đã xóa thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
```

### 5.2. View `Index.cshtml` (Danh sách dạng bảng Bootstrap)
```cshtml
@model IEnumerable<Product>
@{
    ViewData["Title"] = "Danh sách sản phẩm";
}

<div class="d-flex justify-content-between align-items-center mb-3">
    <h2>@ViewData["Title"]</h2>
    <a asp-action="Create" class="btn btn-primary">+ Thêm mới</a>
</div>

@if (TempData["Success"] != null)
{
    <div class="alert alert-success">@TempData["Success"]</div>
}

<table class="table table-bordered table-hover align-middle">
    <thead class="table-light">
        <tr>
            <th>Mã</th>
            <th>Tên sản phẩm</th>
            <th>Danh mục</th>
            <th>Giá</th>
            <th>Ảnh</th>
            <th style="width: 210px;">Thao tác</th>
        </tr>
    </thead>
    <tbody>
        @foreach (var item in Model)
        {
            <tr>
                <td>@item.ProductId</td>
                <td>@item.ProductName</td>
                <td>@item.Category?.CategoryName</td>
                <td>@item.Price?.ToString("N0")</td>
                <td>
                    @if (!string.IsNullOrEmpty(item.Image))
                    {
                        <img src="~/images/@item.Image" alt="@item.ProductName" style="height: 50px;" />
                    }
                </td>
                <td>
                    <a asp-action="Details" asp-route-id="@item.ProductId" class="btn btn-sm btn-info text-white">Chi tiết</a>
                    <a asp-action="Edit" asp-route-id="@item.ProductId" class="btn btn-sm btn-warning">Sửa</a>
                    <a asp-action="Delete" asp-route-id="@item.ProductId" class="btn btn-sm btn-danger">Xóa</a>
                </td>
            </tr>
        }
    </tbody>
</table>
```

### 5.3. View `Create.cshtml` (Form Thêm mới)
```cshtml
@model Product
@{
    ViewData["Title"] = "Thêm mới sản phẩm";
}

<h2>@ViewData["Title"]</h2>
<hr />

<form asp-action="Create" method="post" class="col-md-6">
    <div asp-validation-summary="ModelOnly" class="text-danger mb-3"></div>

    <div class="mb-3">
        <label asp-for="CategoryId" class="form-label">Danh mục</label>
        <select asp-for="CategoryId" asp-items="ViewBag.CategoryId" class="form-select">
            <option value="">-- Chọn danh mục --</option>
        </select>
        <span asp-validation-for="CategoryId" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="ProductName" class="form-label"></label>
        <input asp-for="ProductName" class="form-control" />
        <span asp-validation-for="ProductName" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Price" class="form-label"></label>
        <input asp-for="Price" class="form-control" type="number" step="any" />
        <span asp-validation-for="Price" class="text-danger"></span>
    </div>

    <div class="mb-3">
        <label asp-for="Image" class="form-label"></label>
        <input asp-for="Image" class="form-control" placeholder="VD: img1.jpg" />
        <span asp-validation-for="Image" class="text-danger"></span>
    </div>

    <button type="submit" class="btn btn-primary">Lưu</button>
    <a asp-action="Index" class="btn btn-secondary">Quay lại</a>
</form>

@section Scripts {
    <partial name="_ValidationScriptsPartial" />
}
```

### 5.4. View `Edit.cshtml` (Form Cập nhật)
Giống `Create.cshtml`, chỉ thay `asp-action="Edit"` và **BẮT BUỘC thêm thẻ hidden cho khóa chính**:
```cshtml
<form asp-action="Edit" method="post" class="col-md-6">
    <input type="hidden" asp-for="ProductId" />
    ...
    <button type="submit" class="btn btn-warning">Cập nhật</button>
    <a asp-action="Index" class="btn btn-secondary">Quay lại</a>
</form>
```

### 5.5. View `Details.cshtml` (Xem chi tiết)
```cshtml
@model Product
@{
    ViewData["Title"] = "Chi tiết sản phẩm";
}

<h2>@Model.ProductName</h2>
<hr />
<dl class="row">
    <dt class="col-sm-3">Mã sản phẩm</dt>
    <dd class="col-sm-9">@Model.ProductId</dd>

    <dt class="col-sm-3">Danh mục</dt>
    <dd class="col-sm-9">@Model.Category?.CategoryName</dd>

    <dt class="col-sm-3">Giá</dt>
    <dd class="col-sm-9">@Model.Price?.ToString("N0")</dd>

    <dt class="col-sm-3">Ảnh</dt>
    <dd class="col-sm-9">
        @if (!string.IsNullOrEmpty(Model.Image))
        {
            <img src="~/images/@Model.Image" alt="@Model.ProductName" style="max-height: 200px;" />
        }
    </dd>
</dl>

<a asp-action="Edit" asp-route-id="@Model.ProductId" class="btn btn-warning">Sửa</a>
<a asp-action="Index" class="btn btn-secondary">Quay lại</a>
```

### 5.6. View `Delete.cshtml` (Xác nhận xóa)
```cshtml
@model Product
@{
    ViewData["Title"] = "Xác nhận xóa";
}

<h2 class="text-danger">Bạn có chắc chắn muốn xóa sản phẩm này?</h2>
<hr />
<p><strong>@Model.ProductName</strong> (Giá: @Model.Price?.ToString("N0"))</p>

<form asp-action="Delete" method="post">
    <input type="hidden" asp-for="ProductId" />
    <button type="submit" class="btn btn-danger">Xác nhận xóa</button>
    <a asp-action="Index" class="btn btn-secondary">Hủy</a>
</form>
```

---

## 6. Validation (Kiểm tra dữ liệu) với Data Annotations

Đặt các Attribute từ `System.ComponentModel.DataAnnotations` lên thuộc tính trong Model:

```csharp
[Required(ErrorMessage = "Trường này không được để trống")]
[StringLength(50, MinimumLength = 3, ErrorMessage = "Độ dài từ 3 đến 50 ký tự")]
[Range(100, 5000, ErrorMessage = "Giá phải từ 100 đến 5000")]
[RegularExpression(@"(?i)^.+\.(jpg|jpeg|png|gif|tiff)$", ErrorMessage = "Đuôi file ảnh không hợp lệ")]
[EmailAddress(ErrorMessage = "Email không đúng định dạng")]
[Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
[DataType(DataType.Date)]
```

**Hai lớp bảo vệ Validation:**
1. **Server-side (Bắt buộc)**: Kiểm tra `if (ModelState.IsValid)` trong Action `[HttpPost]`. Nếu sai, trả lại `return View(model);` để hiện lỗi ra `<span asp-validation-for="...">`.
2. **Client-side (Tùy chọn, đã có sẵn offline)**: Nhúng `<partial name="_ValidationScriptsPartial" />` trong `@section Scripts` của `Create.cshtml` và `Edit.cshtml`.

> **Bẫy cực hay gặp:** Nếu Model có Navigation Property như `public Category Category { get; set; }` (KHÔNG có dấu `?`) hoặc `public ICollection<Product> Products { get; set; }`, trong .NET 6–10 (`<Nullable>enable</Nullable>`), MVC sẽ coi nó là **Required** và làm `ModelState.IsValid` luôn là `false`!
> **Cách xử lý:** Luôn khai báo `public Category? Category { get; set; }` (có dấu `?`), hoặc dùng `[ValidateNever]` từ `Microsoft.AspNetCore.Mvc.ModelBinding.Validation`.

---

## 7. Lọc danh mục & Tìm kiếm không tải lại trang bằng AJAX

1. **Tách phần danh sách thành PartialView** `Views/Shared/_ItemList.cshtml` (chỉ chứa phần table/grid, không chứa header/footer).
2. Trong `Views/Home/Index.cshtml`, gọi:
   ```cshtml
   @model IEnumerable<Product>
   <partial name="_ItemList" model="Model" />
   ```
3. Trong **Controller**, thêm Action trả về `PartialView`:
   ```csharp
   public IActionResult Filter(int? categoryId, string? keyword)
   {
       var query = _db.Products.Include(p => p.Category).AsQueryable();
       if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
       if (!string.IsNullOrWhiteSpace(keyword)) query = query.Where(p => p.ProductName.Contains(keyword.Trim()));
       return PartialView("_ItemList", query.ToList());
   }
   ```
4. Trong **`wwwroot/js/site.js`**, gọi `fetch()` cập nhật vùng `#main-content`:
   ```javascript
   function filterItems(categoryId, keyword) {
       const params = new URLSearchParams();
       if (categoryId) params.append('categoryId', categoryId);
       if (keyword) params.append('keyword', keyword);

       fetch('/Home/Filter?' + params.toString())
           .then(res => res.text())
           .then(html => {
               document.getElementById('main-content').innerHTML = html;
           });
   }
   ```

---

## 8. Phân trang (Pagination)

### Cách 1: Tự viết đơn giản với `Skip` & `Take` (không cần thư viện)
```csharp
public IActionResult Index(int page = 1)
{
    int pageSize = 6;
    int totalItems = _db.Products.Count();
    int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

    var items = _db.Products
        .OrderBy(p => p.ProductId)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToList();

    ViewBag.CurrentPage = page;
    ViewBag.TotalPages = totalPages;
    return View(items);
}
```
Ở View:
```cshtml
<nav>
    <ul class="pagination">
        @for (int i = 1; i <= ViewBag.TotalPages; i++)
        {
            <li class="page-item @(i == ViewBag.CurrentPage ? "active" : "")">
                <a class="page-link" asp-action="Index" asp-route-page="@i">@i</a>
            </li>
        }
    </ul>
</nav>
```

### Cách 2: Dùng `X.PagedList.Mvc.Core` (đã cài sẵn offline)
```csharp
using X.PagedList.Extensions;

public IActionResult Index(int page = 1)
{
    int pageSize = 6;
    var pagedList = _db.Products.OrderBy(p => p.ProductId).ToPagedList(page, pageSize);
    return View(pagedList);
}
```
Ở View:
```cshtml
@using X.PagedList
@using X.PagedList.Mvc.Core
@model IPagedList<Product>

@Html.PagedListPager(Model, page => Url.Action("Index", new { page }))
```

---

## 9. Upload ảnh / file cơ bản

1. Ở `<form>` **bắt buộc** thêm `enctype="multipart/form-data"`:
   ```cshtml
   <form asp-action="Create" method="post" enctype="multipart/form-data">
       <input type="file" name="imageFile" class="form-control" accept=".jpg,.jpeg,.png,.gif" />
   </form>
   ```
2. Ở Action `[HttpPost] Create(Product model, IFormFile? imageFile)`:
   ```csharp
   if (imageFile != null && imageFile.Length > 0)
   {
       var fileName = Path.GetFileName(imageFile.FileName);
       var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
       using (var stream = new FileStream(savePath, FileMode.Create))
       {
           imageFile.CopyTo(stream);
       }
       model.Image = fileName;
   }
   ```

---

## 10. Đăng nhập & Session cơ bản (khi đề có bảng Account)

1. Bỏ comment `builder.Services.AddSession(...)` và `app.UseSession();` trong `Program.cs`.
2. Khi đăng nhập thành công:
   ```csharp
   HttpContext.Session.SetString("Username", user.Username);
   ```
3. Kiểm tra đã đăng nhập hay chưa trong Controller:
   ```csharp
   if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
       return RedirectToAction("Login", "Account");
   ```
4. Đăng xuất:
   ```csharp
   HttpContext.Session.Clear();
   return RedirectToAction("Login", "Account");
   ```

---

## 11. Các lỗi thường gặp & Cách sửa nhanh khi thi

| Triệu chứng / Lỗi | Nguyên nhân | Cách khắc phục |
| :--- | :--- | :--- |
| `Unable to load the service index for source https://api.nuget.org/...` | Đang mất mạng nhưng lệnh chạy restore online | Dùng `dotnet build --no-restore` và `dotnet run --no-restore` (hoặc `dotnet restore --source ~/.nuget/packages`). |
| `The certificate chain was issued by an authority that is not trusted` | Thiếu cờ bỏ qua SSL local SQL Server | Thêm `;TrustServerCertificate=True;` vào `DefaultConnection` trong `appsettings.json`. |
| Bấm Submit Create/Edit không lưu nhưng không thấy báo lỗi | Navigation Property không nullable làm `ModelState.IsValid == false` | Thêm `?` vào Navigation Property (VD: `public Category? Category { get; set; }`) hoặc kiểm tra lỗi bằng `<div asp-validation-summary="All"></div>`. |
| Sửa (Edit) bị báo `BadRequest` hoặc tự thêm bản ghi mới | Quên `<input type="hidden" asp-for="Id" />` trong `Edit.cshtml` | Thêm thẻ hidden chứa khóa chính vào bên trong `<form>`. |
| CSS / Ảnh ở trang `Edit/5` hoặc `Details/5` bị mất | Đường dẫn tương đối `css/site.css` thay vì `~/css/site.css` | Đổi toàn bộ đường dẫn tài nguyên trong View sang `~/...`. |
| Xóa bản ghi cha (Category) bị lỗi SQL Foreign Key | Bảng con (Product) vẫn đang tham chiếu tới khóa chính đó | Kiểm tra `_db.Products.Any(p => p.CategoryId == id)` trước khi xóa và hiện thông báo cho người dùng. |
| Thay đổi code trong Controller mà trình duyệt chưa cập nhật | Chưa dừng & chạy lại `dotnet run` | Nhấn `Ctrl + C` ở terminal rồi chạy lại `dotnet run --no-restore`. |
