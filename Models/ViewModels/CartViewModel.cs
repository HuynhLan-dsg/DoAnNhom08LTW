using System.Linq;

namespace DoAnNhom08LTW.Models.ViewModels
{
    public class CartViewModel
    {
        // Danh sách sản phẩm trong giỏ hàng
        public List<CartItemViewModel> SanPhams { get; set; }
            = new();

        // Tổng số lượng sản phẩm trong giỏ hàng
        public int TongSoLuong =>
            SanPhams.Sum(sp => sp.SoLuong);

        // Tổng số lượng sản phẩm được chọn
        public int TongSoLuongChon =>
            SanPhams.Where(sp => sp.DuocChon)
                    .Sum(sp => sp.SoLuong);

        // Tổng tiền của các sản phẩm được chọn
        public decimal TongTien =>
            SanPhams.Where(sp => sp.DuocChon)
                    .Sum(sp => sp.ThanhTien);

        // Kiểm tra giỏ hàng có trống hay không
        public bool GioHangTrong =>
            SanPhams.Count == 0;

        // Kiểm tra tất cả sản phẩm đã được chọn hay chưa
        public bool ChonTatCa =>
            SanPhams.Count > 0 &&
            SanPhams.All(sp => sp.DuocChon);

        // Kiểm tra điều kiện chuyển sang thanh toán
        public bool CoTheThanhToan =>
            SanPhams.Any(sp => sp.DuocChon) &&
            SanPhams.Where(sp => sp.DuocChon)
                    .All(sp => sp.HopLe);
    }
}