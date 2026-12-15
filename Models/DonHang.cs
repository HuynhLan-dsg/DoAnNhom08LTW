using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnNhom08LTW.Models
{
    public class DonHang
    {
        [Key]
        public int Id { get; set; }

        public string MaDonHang { get; set; }

        public int MaTaiKhoanId { get; set; }

        public DateTime NgayDat { get; set; }

        public string TenNguoiNhan { get; set; }

        public string SoDienThoai { get; set; }

        public string DiaChiGiao { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TongTien { get; set; }

        public string TrangThai { get; set; }

        public string? GhiChu { get; set; }

        public string PhuongThucThanhToan { get; set; }

        // Trạng thái thanh toán
        public string TrangThaiThanhToan { get; set; }
            = "ChuaThanhToan";

        // Phí vận chuyển
        [Column(TypeName = "decimal(18,2)")]
        public decimal PhiVanChuyen { get; set; }

        // Mã yêu cầu chống đặt hàng trùng
        [StringLength(36)]
        [Column(TypeName = "varchar(36)")]
        public string? MaYeuCau { get; set; }

        // Thông tin hủy đơn hàng
        [StringLength(500)]
        public string? LyDoHuy { get; set; }

        [Column(TypeName = "datetime2(0)")]
        public DateTime? NgayHuy { get; set; }

        [StringLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string? NguoiHuy { get; set; }

        // Thông tin tài khoản
        [ForeignKey("MaTaiKhoanId")]
        public TaiKhoan? TaiKhoan { get; set; }

        // Danh sách chi tiết đơn hàng
        public ICollection<ChiTietDonHang>? ChiTietDonHangs
        { get; set; }

        // Thông tin voucher
        public int? MaVoucherId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TienGiamVoucher { get; set; }

        [ForeignKey("MaVoucherId")]
        public Voucher? Voucher { get; set; }
    }
}