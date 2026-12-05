/*
 * =========================================================================
 * JAVASCRIPT TÙY CHỈNH (wwwroot/js/site.js)
 * =========================================================================
 * HƯỚNG DẪN:
 * - File này đã được nhúng sẵn trong Views/Shared/_Layout.cshtml.
 * - Bên dưới là hàm mẫu gọi AJAX bằng fetch() (không cần internet, không tải lại trang)
 *   để lọc theo danh mục hoặc tìm kiếm và cập nhật vào #main-content.
 */

/*
// VÍ DỤ LỌC / TÌM KIẾM BẰNG AJAX (Bỏ comment và sửa URL theo Controller của bạn):

let currentCategoryId = '';

function filterItems(categoryId, el) {
    currentCategoryId = categoryId ?? '';

    // Cập nhật trạng thái active trên menu (nếu có)
    if (el) {
        document.querySelectorAll('.nav-link').forEach(link => link.classList.remove('active'));
        el.classList.add('active');
    }

    const keywordInput = document.getElementById('search-keyword');
    const keyword = keywordInput ? keywordInput.value.trim() : '';

    const params = new URLSearchParams();
    if (currentCategoryId) params.append('categoryId', currentCategoryId);
    if (keyword) params.append('keyword', keyword);

    fetch('/Home/Filter?' + params.toString())
        .then(res => res.text())
        .then(html => {
            const container = document.getElementById('main-content');
            if (container) container.innerHTML = html;
        })
        .catch(err => console.error('Lỗi tải dữ liệu AJAX:', err));
}
*/
