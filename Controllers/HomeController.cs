using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using web_final.Models;

namespace web_final.Controllers
{
    /*
     * =========================================================================
     * CONTROLLER MẪU (STARTER) - CHƯA CÓ CHỨC NĂNG NGHIỆP VỤ
     * =========================================================================
     * Khi bắt đầu làm bài thi:
     * 1. Bạn có thể code trực tiếp trong HomeController hoặc tạo Controller mới (VD: ProductsController.cs).
     * 2. Bỏ comment phần tiêm `AppDbContext _db` ở Constructor để truy vấn SQL Server.
     * 3. Tham khảo khung code CRUD (Read / Details / Create / Edit / Delete / Filter AJAX)
     *    được ghi chú sẵn bên dưới và chi tiết hơn trong file `knowledge.md`.
     */
    public class HomeController : Controller
    {
        // TODO (Bước 1): Bỏ comment 2 phần dưới khi đã cấu hình xong AppDbContext & Database
        // private readonly AppDbContext _db;
        //
        // public HomeController(AppDbContext db)
        // {
        //     _db = db;
        // }

        // =====================================================================
        // 1. READ - DANH SÁCH (GET: / hoặc /Home/Index)
        // =====================================================================
        public IActionResult Index()
        {
            // TODO: Khi có DB, thay thế bằng truy vấn thật:
            // var list = _db.SanPhams.Include(x => x.LoaiSanPham).ToList();
            // ViewBag.Categories = _db.LoaiSanPhams.ToList();
            // return View(list);

            return View();
        }

        /*
        // =====================================================================
        // 2. FILTER / SEARCH BẰNG AJAX (GET: /Home/Filter?categoryId=...&keyword=...)
        // =====================================================================
        public IActionResult Filter(int? categoryId, string? keyword)
        {
            var query = _db.SanPhams.AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(x => x.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x => x.Name.Contains(keyword.Trim()));
            }

            // Trả về PartialView để JS cập nhật vào #main-content mà không reload trang
            return PartialView("_ItemList", query.ToList());
        }

        // =====================================================================
        // 3. DETAILS - XEM CHI TIẾT (GET: /Home/Details/5)
        // =====================================================================
        public IActionResult Details(int id)
        {
            var item = _db.SanPhams
                .Include(x => x.Category)
                .FirstOrDefault(x => x.Id == id);

            if (item == null) return NotFound();
            return View(item);
        }

        // =====================================================================
        // 4. CREATE - THÊM MỚI (GET hiển thị Form, POST lưu vào DB)
        // =====================================================================
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(_db.Categories.ToList(), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SampleEntity model)
        {
            if (ModelState.IsValid)
            {
                _db.SanPhams.Add(model);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            // Nếu dữ liệu không hợp lệ -> nạp lại dropdown và trả về form kèm lỗi
            ViewBag.CategoryId = new SelectList(_db.Categories.ToList(), "Id", "Name", model.CategoryId);
            return View(model);
        }

        // =====================================================================
        // 5. EDIT - CẬP NHẬT (GET lấy dữ liệu cũ, POST lưu thay đổi)
        // =====================================================================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _db.SanPhams.Find(id);
            if (item == null) return NotFound();

            ViewBag.CategoryId = new SelectList(_db.Categories.ToList(), "Id", "Name", item.CategoryId);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, SampleEntity model)
        {
            if (id != model.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                _db.SanPhams.Update(model);
                _db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(_db.Categories.ToList(), "Id", "Name", model.CategoryId);
            return View(model);
        }

        // =====================================================================
        // 6. DELETE - XÓA (GET trang xác nhận, POST thực hiện xóa)
        // =====================================================================
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var item = _db.SanPhams.Find(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = _db.SanPhams.Find(id);
            if (item != null)
            {
                _db.SanPhams.Remove(item);
                _db.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
        */

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
