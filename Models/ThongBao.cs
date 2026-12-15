using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnNhom08LTW.Models
{
    public class ThongBao
    {
        [Key]
        public int Id { get; set; }

        // Tài khoản nhận thông báo
        public int MaTaiKhoanId { get; set; }

        // Đơn hàng liên quan
        public int MaDonHangId { get; set; }

        [Required]
        [StringLength(150)]
        public string TieuDe { get; set; } = "";

        [Required]
        [StringLength(500)]
        public string NoiDung { get; set; } = "";

        // Phân loại thông báo
        [Required]
        [StringLength(30)]
        [Column(TypeName = "varchar(30)")]
        public string LoaiThongBao { get; set; } = "";

        // Trạng thái đọc thông báo
        public bool DaDoc { get; set; } = false;

        // Thời gian tạo thông báo
        [Column(TypeName = "datetime2(0)")]
        public DateTime NgayTao { get; set; }
            = DateTime.Now;

        // Liên kết với tài khoản
        [ForeignKey("MaTaiKhoanId")]
        public TaiKhoan? TaiKhoan { get; set; }

        // Liên kết với đơn hàng
        [ForeignKey("MaDonHangId")]
        public DonHang? DonHang { get; set; }
    }
}