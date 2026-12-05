using Microsoft.AspNetCore.Mvc;
using web_final.Models;

namespace web_final.ViewComponents
{
    /*
     * =========================================================================
     * VIEW COMPONENT MẪU (DÙNG KHI CẦN LOAD MENU / DANH MỤC TỪ DB VÀO LAYOUT)
     * =========================================================================
     * Tại sao dùng ViewComponent thay cho ViewBag?
     * - PartialView dùng ViewBag yêu cầu MỌI Action trong Controller phải gán ViewBag.Categories.
     * - ViewComponent tự truy vấn CSDL độc lập, nên mọi trang (Index, Create, Edit, Details...)
     *   đều tự có thanh Menu mà không cần lặp lại code trong từng Action!
     *
     * Cách gọi trong Views/Shared/_Header.cshtml hoặc _Layout.cshtml:
     *   @await Component.InvokeAsync("Menu")
     *
     * File giao diện tương ứng đặt tại:
     *   Views/Shared/Components/Menu/Default.cshtml
     */
    public class MenuViewComponent : ViewComponent
    {
        // TODO: Khi có DB, bỏ comment Constructor bên dưới để lấy dữ liệu bảng Danh Mục:
        // private readonly AppDbContext _db;
        //
        // public MenuViewComponent(AppDbContext db)
        // {
        //     _db = db;
        // }

        public IViewComponentResult Invoke()
        {
            // TODO: Thay danh sách rỗng bên dưới bằng:
            // var categories = _db.Categories.ToList();
            // return View(categories);

            var placeholderItems = new List<string>();
            return View(placeholderItems);
        }
    }
}
