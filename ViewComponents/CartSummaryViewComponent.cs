using Microsoft.AspNetCore.Mvc;
using DoAnNhom08LTW.Services.Interfaces;

namespace DoAnNhom08LTW.ViewComponents
{
    public class CartSummaryViewComponent : ViewComponent
    {
        private readonly ICartService _dichVuGioHang;

        public CartSummaryViewComponent(
            ICartService dichVuGioHang)
        {
            _dichVuGioHang = dichVuGioHang;
        }

        // ===== PHẦN THƯ: SỐ LƯỢNG GIỎ HÀNG =====

        public IViewComponentResult Invoke()
        {
            int tongSoLuong = 0;

            // Kiểm tra tài khoản đã đăng nhập chưa
            if (HttpContext.User.Identity?.IsAuthenticated == true)
            {
                tongSoLuong = _dichVuGioHang
                    .LayTongSoLuong();
            }

            // Truyền tổng số lượng sang View
            return View(tongSoLuong);
        }

        // ====================================
    }
}