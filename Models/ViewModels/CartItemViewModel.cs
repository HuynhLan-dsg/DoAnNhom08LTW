namespace DoAnNhom08LTW.Models.ViewModels
{
    public class CartItemViewModel
    {
        // Mã định danh sản phẩm
        public int SanPhamId { get; set; }

        // Tên sản phẩm
        public string TenSanPham { get; set; } = "";

        // Hình ảnh sản phẩm
        public string? HinhAnh { get; set; }

        // Giá bán ban đầu
        public decimal GiaBan { get; set; }

        // Đơn giá sau khi áp dụng khuyến mãi
        public decimal DonGia { get; set; }

        // Số lượng khách hàng muốn mua
        public int SoLuong { get; set; }

        // Số lượng sản phẩm còn trong kho
        public int SoLuongTon { get; set; }

        // Trạng thái chọn sản phẩm để thanh toán
        public bool DuocChon { get; set; } = true;

        // Kiểm tra sản phẩm có được giảm giá hay không
        public bool CoKhuyenMai => DonGia < GiaBan;

        // Kiểm tra số lượng mua có hợp lệ hay không
        public bool HopLe =>
            SoLuong > 0 && SoLuong <= SoLuongTon;

        // Tính thành tiền của sản phẩm
        public decimal ThanhTien => DonGia * SoLuong;
    }
}