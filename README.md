# web_final — Quản Lý Hàng Hóa (ASP.NET Core MVC cơ bản)

Ứng dụng web ASP.NET Core MVC cơ bản dành cho người mới bắt đầu, kết nối SQL Server (`QLHangHoa`) qua Entity Framework Core và đáp ứng đầy đủ các yêu cầu trong đề thi mẫu.

## Cấu trúc thư mục

```text
project_donet/
├── Controllers/
│   └── HomeController.cs
├── Models/
│   ├── AppDbContext.cs
│   ├── LoaiHang.cs
│   └── HangHoa.cs
├── Properties/
│   └── launchSettings.json
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml
│   │   └── Create.cshtml
│   └── Shared/
│       ├── _Layout.cshtml
│       ├── _Header.cshtml
│       ├── _Footer.cshtml
│       └── _ProductList.cshtml
├── wwwroot/
│   ├── css/site.css
│   └── images/
├── appsettings.json
├── Program.cs
├── web_final.csproj
├── .gitignore
├── knowledge.md                 # Tổng hợp kiến thức ASP.NET Core MVC cơ bản trong project
└── README.md
```

## Chức năng chính

- **Tách Layout cơ bản**: `_Layout.cshtml` gồm 3 phần Partial View là `_Header.cshtml`, `_ProductList.cshtml`, `_Footer.cshtml`.
- **Thanh điều hướng `LoaiHang`**: Load danh sách loại hàng từ SQL Server qua `ViewBag.LoaiHangs` và hiển thị trong `_Header.cshtml`.
- **Hiển thị hàng hóa**: Trang chủ hiển thị các sản phẩm từ bảng `HangHoa` có `Gia >= 100`.
- **Lọc theo loại hàng bằng AJAX**: Click vào từng loại hàng trên menu gọi `fetch('/Home/Filter?maLoai=...')` và cập nhật `#main-content` không tải lại trang.
- **Thêm hàng hóa mới (`/Home/Create`)**:
  - Chọn `MaLoai` từ dropdown, nhập `TenHang`, `Gia`, `Anh`.
  - Validate bằng Data Annotations trên server (`ModelState.IsValid`):
    - `Gia`: bắt buộc là số trong khoảng `100` đến `5000`.
    - `Anh`: tên file ảnh phải có đuôi `.jpg`, `.png`, `.gif` hoặc `.tiff`.
- **Cập nhật hàng hóa (`/Home/Edit/{id}`)**: Bấm nút **Sửa** trên từng sản phẩm để mở form có sẵn dữ liệu, giữ nguyên toàn bộ luật validation và lưu thay đổi vào SQL Server.

## Hướng dẫn làm tính năng Sửa hàng hóa (nhánh `update`)

Khi giáo viên yêu cầu bổ sung chức năng sửa (`Update` / `Edit`) từ nhánh gốc `master`, thực hiện theo 4 bước sau:

### Bước 1: Thêm cặp action `[HttpGet] Edit(int id)` và `[HttpPost] Edit(HangHoa model)` trong `Controllers/HomeController.cs`
- **`[HttpGet] Edit(int id)`**:
  - Tìm bản ghi bằng `_db.HangHoas.Find(id)`. Nếu `null` thì trả về `NotFound()`.
  - Nạp `ViewBag.LoaiHangs` cho menu và `ViewBag.MaLoai = new SelectList(loaiHangs, "MaLoai", "TenLoai", hangHoa.MaLoai)` (tham số thứ 4 để tự chọn sẵn loại hàng hiện tại).
  - Trả về `View(hangHoa)`.
- **`[HttpPost] Edit(HangHoa model)`**:
  - Kiểm tra `ModelState.IsValid` (tự áp dụng lại toàn bộ Data Annotations trên `HangHoa`).
  - Tìm lại bản ghi theo `model.MaHang`, cập nhật các trường `MaLoai`, `TenHang`, `Gia`, `Anh` rồi gọi `_db.SaveChanges()` và `RedirectToAction("Index")`. *(Cách ngắn hơn khi code nhanh: `_db.HangHoas.Update(model); _db.SaveChanges();`)*
  - Nếu lỗi validation thì nạp lại `ViewBag.LoaiHangs`, `ViewBag.MaLoai` và `return View(model);`.

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Edit(HangHoa model)
{
    if (ModelState.IsValid)
    {
        var existing = _db.HangHoas.Find(model.MaHang);
        if (existing == null) return NotFound();

        existing.MaLoai = model.MaLoai;
        existing.TenHang = model.TenHang;
        existing.Gia = model.Gia;
        existing.Anh = model.Anh;
        _db.SaveChanges();
        return RedirectToAction("Index");
    }

    var loaiHangs = _db.LoaiHangs.ToList();
    ViewBag.LoaiHangs = loaiHangs;
    ViewBag.MaLoai = new SelectList(loaiHangs, "MaLoai", "TenLoai", model.MaLoai);
    return View(model);
}
```

### Bước 2: Tạo View `Views/Home/Edit.cshtml`
- Copy cấu trúc form từ `Views/Home/Create.cshtml`, đổi `asp-action="Edit"`.
- **Quan trọng nhất (rất hay quên khi thi)**: Phải có thẻ ẩn lưu khóa chính để gửi `MaHang` lên khi submit:

```cshtml
<input type="hidden" asp-for="MaHang" />
```

### Bước 3: Thêm nút Sửa trong `Views/Shared/_ProductList.cshtml`
- Trong vòng lặp `@foreach (var item in Model)`, thêm link trỏ sang `Edit` kèm `asp-route-id="@item.MaHang"`:

```cshtml
<a asp-controller="Home" asp-action="Edit" asp-route-id="@item.MaHang" class="btn-card btn-edit">Sửa</a>
```

### Bước 4: Bổ sung CSS trong `wwwroot/css/site.css` và kiểm thử
- Thêm style `.card-actions`, `.btn-card`, `.btn-edit`.
- Chạy `dotnet run`, bấm **Sửa** trên 1 sản phẩm, thử nhập giá ngoài khoảng `100–5000` để kiểm tra validation, sau đó nhập dữ liệu hợp lệ và lưu để xác nhận cập nhật trong SQL Server.

## Yêu cầu & Cách chạy

- .NET SDK 10.0+
- Container SQL Server đang chạy trên cổng `1433` với database `QLHangHoa` (cấu hình trong `appsettings.json`).

```bash
dotnet run
```

Mở trình duyệt tại `http://localhost:5285` (hoặc URL hiển thị trên terminal).

## Kết nối cơ sở dữ liệu bằng IntelliJ IDEA

> Lưu ý: Công cụ **Database** tích hợp sẵn có trên **IntelliJ IDEA Ultimate** (và Rider / DataGrip).

1. Đảm bảo container Docker SQL Server (`sqlserver-local`) đang chạy trên cổng `1433`.
2. Trong IntelliJ IDEA, mở tab **Database** (ở thanh bên phải hoặc vào **View → Tool Windows → Database**).
3. Nhấn dấu **`+`** → chọn **Data Source** → **Microsoft SQL Server**.
4. Nhập thông tin kết nối ở tab **General**:
   - **Host**: `localhost`
   - **Port**: `1433`
   - **Authentication**: `User & Password`
   - **User**: `sa`
   - **Password**: mật khẩu `sa` trong `appsettings.json` (`Cud@123456`)
   - **Database**: `QLHangHoa`
5. Nếu bên dưới báo thiếu driver, nhấn **Download missing driver files**.
6. Bật bỏ qua lỗi chứng chỉ SSL local: chuyển sang tab **Advanced**, tìm thuộc tính `trustServerCertificate` và đặt giá trị thành `true` (hoặc thêm `;trustServerCertificate=true` vào cuối ô **URL**: `jdbc:sqlserver://localhost:1433;databaseName=QLHangHoa;trustServerCertificate=true`).
7. Nhấn **Test Connection** → thấy báo **Succeeded** rồi nhấn **OK** để lưu.
8. Mở rộng mục **QLHangHoa → dbo → tables** để xem và chỉnh sửa trực tiếp các bảng `LoaiHang`, `HangHoa`, `tblAccount`.
