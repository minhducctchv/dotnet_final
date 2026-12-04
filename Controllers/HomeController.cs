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

        // Trang chủ: hiển thị hàng hóa có giá >= 100
        public IActionResult Index(int? maLoai)
        {
            ViewBag.LoaiHangs = _db.LoaiHangs.ToList();
            var danhSach = LayDanhSachHangHoa(maLoai);
            return View(danhSach);
        }

        // Lọc hàng hóa theo loại bằng AJAX (trả về PartialView)
        public IActionResult Filter(int? maLoai)
        {
            var danhSach = LayDanhSachHangHoa(maLoai);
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

        // Hiển thị form sửa hàng hóa
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var hangHoa = _db.HangHoas.Find(id);
            if (hangHoa == null)
            {
                return NotFound();
            }

            var loaiHangs = _db.LoaiHangs.ToList();
            ViewBag.LoaiHangs = loaiHangs;
            ViewBag.MaLoai = new SelectList(loaiHangs, "MaLoai", "TenLoai", hangHoa.MaLoai);
            return View(hangHoa);
        }

        // Xử lý cập nhật hàng hóa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(HangHoa model)
        {
            if (ModelState.IsValid)
            {
                var existing = _db.HangHoas.Find(model.MaHang);
                if (existing == null)
                {
                    return NotFound();
                }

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

        private List<HangHoa> LayDanhSachHangHoa(int? maLoai)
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

            return query.ToList();
        }
    }
}
