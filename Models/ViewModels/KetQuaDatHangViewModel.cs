namespace DoAnNhom08LTW.Models.ViewModels
{
    public class KetQuaDatHangViewModel
    {
        // Kết quả đặt hàng
        public bool ThanhCong { get; set; }

        // Nội dung thông báo
        public string ThongBao { get; set; } = "";

        // Id đơn hàng
        public int DonHangId { get; set; }

        // Mã đơn hàng
        public string MaDonHang { get; set; } = "";

        // Tổng tiền thanh toán
        public decimal TongTien { get; set; }
    }
}