using DoAnNhom08LTW.Models.ViewModels;

namespace DoAnNhom08LTW.Services.Interfaces
{
    public interface ICartService
    {
        // Lấy thông tin giỏ hàng
        CartViewModel LayGioHang();

        // Thêm sản phẩm vào giỏ hàng
        bool ThemSanPham(int sanPhamId, int soLuong);

        // Cập nhật số lượng sản phẩm
        bool CapNhatSoLuong(int sanPhamId, int soLuong);

        // Xóa sản phẩm khỏi giỏ hàng
        void XoaSanPham(int sanPhamId);

        // Chọn hoặc bỏ chọn một sản phẩm
        void ChonSanPham(int sanPhamId, bool duocChon);

        // Chọn hoặc bỏ chọn tất cả sản phẩm
        void ChonTatCa(bool duocChon);

        // Lấy tổng số lượng sản phẩm
        int LayTongSoLuong();

        // Xóa các sản phẩm đã được chọn
        void XoaSanPhamDaChon();

        // ===== CHỌN VOUCHER =====
        string ChonVoucher(int voucherId);
        void BoVoucher();

    }
}