using DoAnNhom08LTW.Filters;
using DoAnNhom08LTW.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoAnNhom08LTW.Controllers
{
    [BlockAdminFromUserArea]
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _dichVuGioHang;

        public CartController(ICartService dichVuGioHang)
        {
            _dichVuGioHang = dichVuGioHang;
        }


        // 1. Hiển thị trang giỏ hàng
        [HttpGet]
        public IActionResult Index()
        {
            var moHinh = _dichVuGioHang.LayGioHang();

            return View(moHinh);
        }


        // ===== PHẦN THƯ: XỬ LÝ AJAX =====

        // 2. Trả kết quả sau khi thao tác giỏ hàng
        private IActionResult TraKetQua(
            bool thanhCong,
            string thongBao,
            string? returnUrl = null)
        {
            // Kiểm tra yêu cầu có phải AJAX không
            if (Request.Headers["X-Requested-With"]
                == "XMLHttpRequest")
            {
                return Json(new
                {
                    thanhCong = thanhCong,
                    thongBao = thongBao,
                    tongSoLuong = _dichVuGioHang
                        .LayTongSoLuong()
                });
            }

            // Xử lý khi gửi form thông thường
            if (thanhCong)
            {
                TempData["ThanhCong"] = thongBao;
            }
            else
            {
                TempData["Loi"] = thongBao;
            }

            // Quay về trang trước đó nếu đường dẫn hợp lệ
            if (!string.IsNullOrEmpty(returnUrl)
                && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }


        // 3. Lấy nội dung giỏ hàng để cập nhật giao diện
        [HttpGet]
        [ResponseCache(
            NoStore = true,
            Location = ResponseCacheLocation.None)]
        public IActionResult NoiDung()
        {
            var moHinh = _dichVuGioHang.LayGioHang();

            return PartialView(
                "_NoiDungGioHang", moHinh);
        }


        // 4. Thêm sản phẩm vào giỏ hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ThemSanPham(
            int sanPhamId,
            int soLuong = 1,
            string? returnUrl = null)
        {
            // Kiểm tra dữ liệu gửi lên
            if (!ModelState.IsValid)
            {
                return TraKetQua(
                    false,
                    "Dữ liệu sản phẩm không hợp lệ.",
                    returnUrl);
            }

            // Gọi Service để thêm sản phẩm
            bool ketQua = _dichVuGioHang
                .ThemSanPham(sanPhamId, soLuong);

            if (ketQua)
            {
                return TraKetQua(
                    true,
                    "Đã thêm sản phẩm vào giỏ hàng.",
                    returnUrl);
            }
            else
            {
                return TraKetQua(
                    false,
                    "Sản phẩm không hợp lệ hoặc số lượng vượt quá tồn kho.",
                    returnUrl);
            }
        }


        // 5. Mua ngay sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MuaNgay(
            int sanPhamId, int soLuong = 1)
        {
            if (!ModelState.IsValid)
            {
                TempData["Loi"] =
                    "Dữ liệu sản phẩm không hợp lệ.";

                return RedirectToAction("Index");
            }

            bool ketQua = _dichVuGioHang
                .ThemSanPham(sanPhamId, soLuong);

            if (ketQua)
            {
                // Bỏ chọn tất cả sản phẩm trong giỏ
                _dichVuGioHang.ChonTatCa(false);

                // Chỉ chọn sản phẩm vừa mua ngay
                _dichVuGioHang.ChonSanPham(
                    sanPhamId, true);

                return RedirectToAction("Index");
            }
            else
            {
                TempData["Loi"] =
                    "Sản phẩm không hợp lệ hoặc vượt quá tồn kho.";

                return RedirectToAction("Index");
            }
        }


        // 6. Tăng hoặc giảm số lượng sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CapNhatSoLuong(
            int sanPhamId, int soLuong)
        {
            if (!ModelState.IsValid)
            {
                return TraKetQua(
                    false,
                    "Số lượng sản phẩm không hợp lệ.");
            }

            bool ketQua = _dichVuGioHang
                .CapNhatSoLuong(sanPhamId, soLuong);

            if (ketQua)
            {
                return TraKetQua(
                    true,
                    "Đã cập nhật số lượng.");
            }
            else
            {
                return TraKetQua(
                    false,
                    "Số lượng không hợp lệ hoặc vượt quá tồn kho.");
            }
        }


        // 7. Xóa sản phẩm khỏi giỏ hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult XoaSanPham(int sanPhamId)
        {
            if (!ModelState.IsValid || sanPhamId <= 0)
            {
                return TraKetQua(
                    false,
                    "Sản phẩm không hợp lệ.");
            }

            _dichVuGioHang.XoaSanPham(sanPhamId);

            return TraKetQua(
                true,
                "Đã xóa sản phẩm khỏi giỏ hàng.");
        }


        // 8. Chọn hoặc bỏ chọn từng sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChonSanPham(
            int sanPhamId, bool duocChon)
        {
            if (!ModelState.IsValid || sanPhamId <= 0)
            {
                return TraKetQua(
                    false,
                    "Dữ liệu sản phẩm không hợp lệ.");
            }

            _dichVuGioHang.ChonSanPham(
                sanPhamId, duocChon);

            return TraKetQua(
                true,
                "Đã cập nhật lựa chọn.");
        }


        // 9. Chọn hoặc bỏ chọn tất cả sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChonTatCa(bool duocChon)
        {
            if (!ModelState.IsValid)
            {
                return TraKetQua(
                    false,
                    "Dữ liệu lựa chọn không hợp lệ.");
            }

            _dichVuGioHang.ChonTatCa(duocChon);

            return TraKetQua(
                true,
                "Đã cập nhật lựa chọn.");
        }

        // ===== ÁP DỤNG VOUCHER =====

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChonVoucher(int voucherId)
        {
            if (!ModelState.IsValid || voucherId <= 0)
            {
                return TraKetQua(false, "Voucher không hợp lệ");
            }

            string lyDo =
                _dichVuGioHang.ChonVoucher(voucherId);

            if (lyDo != "")
            {
                return TraKetQua(false, lyDo);
            }

            return TraKetQua(true, "Áp dụng voucher thành công");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BoVoucher()
        {
            _dichVuGioHang.BoVoucher();

            return TraKetQua(true, "Đã bỏ voucher");
        }

        
    }
}