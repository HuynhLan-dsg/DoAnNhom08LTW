namespace DoAnNhom08LTW.Models.ViewModels
{
    public class ProductItemViewModel
    {
        public SanPham SanPham { get; set; } = new();

        public decimal GiaSauGiam { get; set; }

        public bool CoKhuyenMai =>
            GiaSauGiam < SanPham.GiaBan;

        public bool ConHang =>
            SanPham.SoLuongTon > 0;
    }
}