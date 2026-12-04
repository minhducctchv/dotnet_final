using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using web_final.Models;

namespace web_final.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        // Trang chủ: hiển thị hàng hóa có giá >= 100 (hỗ trợ lọc loại & tìm kiếm)
        public IActionResult Index(int? maLoai, string? keyword)
        {
            ViewBag.LoaiHangs = _db.LoaiHangs.ToList();
            var danhSach = LayDanhSachHangHoa(maLoai, keyword);
            return View(danhSach);
        }

        // Lọc & tìm kiếm hàng hóa bằng AJAX (trả về PartialView)
        public IActionResult Filter(int? maLoai, string? keyword)
        {
            var danhSach = LayDanhSachHangHoa(maLoai, keyword);
            return PartialView("_ProductList", danhSach);
        }

        // Hiển thị form thêm hàng hóa mới
        [HttpGet]
        public IActionResult Create()
        {
            var loaiHangs = _db.LoaiHangs.ToList();
            ViewBag.LoaiHangs = loaiHangs;
            ViewBag.MaLoai = new SelectList(loaiHangs, "MaLoai", "TenLoai");
            return View();
        }

        // Xử lý thêm hàng hóa mới
        [HttpPost]
        public IActionResult Create(HangHoa model)
        {
            if (ModelState.IsValid)
            {
                _db.HangHoas.Add(model);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }

            var loaiHangs = _db.LoaiHangs.ToList();
            ViewBag.LoaiHangs = loaiHangs;
            ViewBag.MaLoai = new SelectList(loaiHangs, "MaLoai", "TenLoai", model.MaLoai);
            return View(model);
        }

        private List<HangHoa> LayDanhSachHangHoa(int? maLoai, string? keyword = null)
        {
            var query = _db.HangHoas.Where(h => h.Gia >= 100);

            if (maLoai.HasValue)
            {
                query = query.Where(h => h.MaLoai == maLoai.Value);
                var loai = _db.LoaiHangs.Find(maLoai.Value);
                ViewBag.Heading = loai != null ? loai.TenLoai : "Danh sách hàng hóa";
            }
            else
            {
                ViewBag.Heading = "Danh sách hàng hóa";
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var tuKhoa = keyword.Trim();
                query = query.Where(h => h.TenHang.Contains(tuKhoa));
                ViewBag.Heading = $"{ViewBag.Heading} — Tìm kiếm: \"{tuKhoa}\"";
                ViewBag.Keyword = tuKhoa;
            }

            return query.ToList();
        }
    }
}
