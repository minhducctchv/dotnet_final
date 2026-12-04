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
- **Xóa hàng hóa (`/Home/Delete/{id}`)**: Bấm nút **Xóa** trên thẻ sản phẩm để mở trang xác nhận, sau đó bấm **Xác nhận xóa** (gửi POST) để xóa bản ghi khỏi SQL Server.

## Hướng dẫn làm tính năng Xóa hàng hóa (nhánh `delete`)

Khi giáo viên yêu cầu bổ sung chức năng xóa (`Delete`) từ nhánh gốc `master`, thực hiện theo 4 bước sau:

### Bước 1: Thêm cặp action `[HttpGet] Delete(int id)` và `[HttpPost, ActionName("Delete")] DeleteConfirmed(int id)` trong `Controllers/HomeController.cs`
- **`[HttpGet] Delete(int id)`**: Tìm sản phẩm cần xóa bằng `_db.HangHoas.Find(id)`, nạp `ViewBag.LoaiHangs` cho menu và `ViewBag.TenLoai` để hiển thị trang xác nhận.
- **`[HttpPost, ActionName("Delete")] DeleteConfirmed(int id)`**:
  - Vì C# không cho phép hai hàm cùng tên và cùng tham số `(int id)`, ta đặt tên hàm là `DeleteConfirmed` nhưng gắn `[ActionName("Delete")]` để vẫn khớp URL `POST /Home/Delete`.
  - Tìm bản ghi, gọi `_db.HangHoas.Remove(hangHoa)` rồi `_db.SaveChanges()` và chuyển về `Index`.

```csharp
[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public IActionResult DeleteConfirmed(int id)
{
    var hangHoa = _db.HangHoas.Find(id);
    if (hangHoa != null)
    {
        _db.HangHoas.Remove(hangHoa);
        _db.SaveChanges();
    }

    return RedirectToAction("Index");
}
```

### Bước 2: Tạo View xác nhận `Views/Home/Delete.cshtml`
- Hiển thị cảnh báo và thông tin sản phẩm sắp xóa để tránh xóa nhầm.
- Đặt `<form asp-action="Delete" method="post">` chứa `<input type="hidden" name="id" value="@Model.MaHang" />` cùng nút **Xác nhận xóa** và link **Hủy**.

### Bước 3: Thêm nút Xóa trong `Views/Shared/_ProductList.cshtml`
- Trong vòng lặp `@foreach (var item in Model)`, thêm nút dẫn sang trang xác nhận xóa:

```cshtml
<a asp-controller="Home" asp-action="Delete" asp-route-id="@item.MaHang" class="btn-card btn-delete">Xóa</a>
```

> **Mẹo khi thi cần xóa nhanh 1 click không tạo View `Delete.cshtml`**: Có thể đặt trực tiếp `<form asp-action="Delete" method="post" onsubmit="return confirm('Bạn có chắc muốn xóa?')">` kèm `<input type="hidden" name="id" value="@item.MaHang" />` ngay trong `_ProductList.cshtml`.

### Bước 4: Bổ sung CSS trong `wwwroot/css/site.css` và kiểm thử
- Thêm style `.card-actions`, `.btn-delete`, `.delete-box`, `.delete-warning`.
- Chạy `dotnet run`, tạo thử 1 hàng hóa mới rồi bấm **Xóa** → **Xác nhận xóa** để kiểm tra bản ghi đã biến mất khỏi trang chủ và SQL Server.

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
