using Microsoft.AspNetCore.Mvc;
using DoAnNhom08LTW.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;

using Microsoft.AspNetCore.Authorization;
namespace DoAnNhom08LTW.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }


        // 1. Hiển thị giỏ hàng
        [HttpGet]
        public IActionResult Index()
        {
            var model = _cartService.LayGioHang();

            return View(model);
        }


        // 2. Thêm sản phẩm vào giỏ hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ThemSanPham(
            int sanPhamId, int soLuong = 1,
            string? returnUrl = null)
        {
            bool ketQua = _cartService.ThemSanPham(
                sanPhamId, soLuong);

            if (ketQua)
            {
                TempData["ThanhCong"] =
                    "Đã thêm sản phẩm vào giỏ hàng.";
            }
            else
            {
                TempData["Loi"] =
                    "Sản phẩm hoặc số lượng mua không hợp lệ.";
            }

            // Quay lại trang khách hàng đang xem
            if (!string.IsNullOrEmpty(returnUrl)
                && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Index");
        }

        // Mua ngay sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MuaNgay(
            int sanPhamId, int soLuong = 1)
        {
            // Thêm sản phẩm vào giỏ hàng
            bool ketQua = _cartService.ThemSanPham(
                sanPhamId, soLuong);

            // Kiểm tra kết quả thêm sản phẩm
            if (!ketQua)
            {
                TempData["Loi"] =
                    "Sản phẩm hoặc số lượng mua không hợp lệ.";

                return RedirectToAction("Index");
            }

            // Bỏ chọn tất cả sản phẩm trong giỏ
            _cartService.ChonTatCa(false);

            // Chỉ chọn sản phẩm muốn mua ngay
            _cartService.ChonSanPham(sanPhamId, true);

            // Tạm thời chuyển đến giỏ hàng
            return RedirectToAction("Index");
        }

        // 3. Cập nhật số lượng sản phẩm


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CapNhatSoLuong(
            int sanPhamId, int soLuong)
        {
            bool ketQua = _cartService.CapNhatSoLuong(
                sanPhamId, soLuong);

            if (!ketQua)
            {
                TempData["Loi"] =
                    "Số lượng mua không hợp lệ hoặc vượt quá tồn kho.";
            }

            return RedirectToAction("Index");
        }


        // 4. Xóa sản phẩm khỏi giỏ hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult XoaSanPham(int sanPhamId)
        {
            _cartService.XoaSanPham(sanPhamId);

            TempData["ThanhCong"] =
                "Đã xóa sản phẩm khỏi giỏ hàng.";

            return RedirectToAction("Index");
        }


        // 5. Chọn hoặc bỏ chọn một sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChonSanPham(
            int sanPhamId, bool duocChon)
        {
            _cartService.ChonSanPham(
                sanPhamId, duocChon);

            return RedirectToAction("Index");
        }


        // 6. Chọn hoặc bỏ chọn tất cả sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChonTatCa(bool duocChon)
        {
            _cartService.ChonTatCa(duocChon);

            return RedirectToAction("Index");
        }
    }
}