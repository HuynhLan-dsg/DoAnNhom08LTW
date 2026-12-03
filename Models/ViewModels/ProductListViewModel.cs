namespace DoAnNhom08LTW.Models.ViewModels
{
    public class ProductListViewModel
    {
        // Danh sách hiển thị
        public List<ProductItemViewModel> SanPhams
        { get; set; } = new();

        public List<DanhMuc> DanhMucs
        { get; set; } = new();

        public List<string> ThuongHieus
        { get; set; } = new();

        // Điều kiện tìm kiếm và lọc
        public string? TuKhoa { get; set; }

        public int? DanhMucId { get; set; }

        public string? ThuongHieu { get; set; }

        public decimal? GiaTu { get; set; }

        public decimal? GiaDen { get; set; }

        public string SapXep { get; set; } = "moi";

        // Phân trang
        public int TrangHienTai { get; set; } = 1;

        public int TongTrang { get; set; }

        public int TongSanPham { get; set; }
    }
}