using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnNhom08LTW.Models
{
    // ===== PHẦN THƯ: MODEL VOUCHER =====
    public class Voucher
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string MaVoucher { get; set; } = "";

        [Required]
        [StringLength(150)]
        public string TenVoucher { get; set; } = "";

        [Required]
        [StringLength(20)]
        public string LoaiGiam { get; set; } = "";

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaTriGiam { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DonHangToiThieu { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? GiamToiDa { get; set; }

        public int SoLuong { get; set; }

        public DateTime NgayBatDau { get; set; }

        public DateTime NgayKetThuc { get; set; }

        public bool TrangThai { get; set; }
    }
    // ====================================
}