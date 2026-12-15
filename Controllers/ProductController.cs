using DoAnNhom08LTW.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DoAnNhom08LTW.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        // 1. Danh sách, tìm kiếm, lọc và phân trang
        [HttpGet]
        public IActionResult Index(
            string? tuKhoa,
            int? danhMucId,
            string? thuongHieu,
            decimal? giaTu,
            decimal? giaDen,
            string sapXep = "moi",
            int trang = 1)
        {
            var model = _service.LayDanhSach(
                tuKhoa,
                danhMucId,
                thuongHieu,
                giaTu,
                giaDen,
                sapXep,
                trang);

            // ===== DANH SÁCH SẢN PHẨM AJAX =====

            Response.Headers["Vary"] = "X-Requested-With";
            Response.Headers["Cache-Control"] = "no-store";

            // Nếu yêu cầu được gửi bằng AJAX
            if (Request.Headers["X-Requested-With"]
                == "XMLHttpRequest")
            {
                return PartialView(
                    "_DanhSachSanPham", model);
            }


            // Nếu truy cập trang bình thường
            return View(model);
        }

        // 2. Chi tiết sản phẩm
        [HttpGet]
        public IActionResult Detail(int id)
        {
            var model = _service.LayChiTiet(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }
    }
}