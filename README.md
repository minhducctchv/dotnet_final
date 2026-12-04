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
- **Tìm kiếm hàng hóa theo tên (`/Home/Filter?maLoai=...&keyword=...`)**: Nhập từ khóa vào ô tìm kiếm trên thanh header để lọc danh sách sản phẩm theo `TenHang` bằng AJAX, kết hợp trực tiếp với loại hàng đang chọn.

## Hướng dẫn làm tính năng Tìm kiếm (nhánh `search`)

Khi giáo viên yêu cầu bổ sung chức năng tìm kiếm theo tên (kết hợp lọc loại hàng bằng AJAX) từ nhánh gốc `master`, thực hiện theo 4 bước sau:

### Bước 1: Mở rộng `Index`, `Filter` và `LayDanhSachHangHoa` trong `Controllers/HomeController.cs`
- Thêm tham số tùy chọn `string? keyword` vào `Index(int? maLoai, string? keyword)`, `Filter(int? maLoai, string? keyword)` và `LayDanhSachHangHoa(int? maLoai, string? keyword = null)`.
- Trong `LayDanhSachHangHoa`, nếu `!string.IsNullOrWhiteSpace(keyword)` thì lọc thêm bằng LINQ `Contains` (EF Core dịch sang `LIKE N'%...%'` trong SQL Server):

```csharp
if (!string.IsNullOrWhiteSpace(keyword))
{
    var tuKhoa = keyword.Trim();
    query = query.Where(h => h.TenHang.Contains(tuKhoa));
    ViewBag.Heading = $"{ViewBag.Heading} — Tìm kiếm: \"{tuKhoa}\"";
    ViewBag.Keyword = tuKhoa;
}
```

### Bước 2: Thêm ô tìm kiếm trong `Views/Shared/_Header.cshtml`
- Đặt form tìm kiếm trên thanh điều hướng, gắn `onsubmit="timKiemHangHoa(event)"` để chặn reload trang và gọi AJAX:

```cshtml
<form asp-controller="Home" asp-action="Index" method="get" class="search-form" onsubmit="timKiemHangHoa(event)">
    <input type="text" id="search-input" name="keyword" value="@ViewBag.Keyword" placeholder="Tìm tên hàng..." />
    <button type="submit" class="btn-search">Tìm</button>
</form>
```

### Bước 3: Cập nhật JavaScript AJAX trong `Views/Shared/_Layout.cshtml`
- Lưu loại hàng đang chọn vào biến `currentMaLoai`.
- Gom logic gọi `fetch('/Home/Filter?...')` vào hàm `taiDanhSachHangHoa()` dùng `URLSearchParams` để gửi đồng thời cả `maLoai` và `keyword`:

```javascript
var currentMaLoai = '';

function taiDanhSachHangHoa() {
    var keywordInput = document.getElementById('search-input');
    var keyword = keywordInput ? keywordInput.value.trim() : '';

    var params = new URLSearchParams();
    if (currentMaLoai) params.append('maLoai', currentMaLoai);
    if (keyword) params.append('keyword', keyword);

    var url = params.toString() ? '/Home/Filter?' + params.toString() : '/Home/Filter';
    fetch(url)
        .then(function (res) { return res.text(); })
        .then(function (html) {
            document.getElementById('main-content').innerHTML = html;
        });
}
```

- Khi click menu loại hàng (`locHangHoa`) hoặc submit tìm kiếm (`timKiemHangHoa`), chỉ cần cập nhật `currentMaLoai` (nếu đổi loại) và gọi `taiDanhSachHangHoa()`.

### Bước 4: Bổ sung CSS trong `wwwroot/css/site.css` và kiểm thử
- Thêm style `.search-form`, `.search-form input`, `.btn-search`.
- Chạy `dotnet run`, thử gõ từ khóa vào ô tìm kiếm rồi bấm **Tìm** (không reload trang), sau đó bấm chuyển qua từng loại hàng trên menu để kiểm tra lọc kết hợp `maLoai + keyword`. Xóa trắng ô tìm kiếm và bấm **Tìm** để hiển thị lại toàn bộ danh sách.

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
