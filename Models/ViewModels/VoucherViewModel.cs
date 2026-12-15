namespace DoAnNhom08LTW.Models.ViewModels
{
    // ===== VIEWMODEL VOUCHER =====
    public class VoucherViewModel
    {
        public int Id { get; set; }

        public string MaVoucher { get; set; } = "";

        public string TenVoucher { get; set; } = "";

        public string LoaiGiam { get; set; } = "";

        public decimal GiaTriGiam { get; set; }

        public decimal DonHangToiThieu { get; set; }

        public decimal? GiamToiDa { get; set; }

        public int SoLuong { get; set; }

        public DateTime NgayKetThuc { get; set; }

        public bool CoTheSuDung { get; set; }

        public string LyDo { get; set; } = "";

        public decimal TienGiam { get; set; }
    }
    // ====================================
}