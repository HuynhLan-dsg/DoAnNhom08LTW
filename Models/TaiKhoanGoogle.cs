using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAnNhom08LTW.Models
{
    [Table("TaiKhoanGoogle")]
    public class TaiKhoanGoogle
    {
        [Key]
        public int Id { get; set; }

        public int MaTaiKhoanId { get; set; }

        [Required]
        [StringLength(255)]
        public string GoogleId { get; set; } = string.Empty;

        public DateTime NgayLienKet { get; set; }

        [ForeignKey(nameof(MaTaiKhoanId))]
        public TaiKhoan TaiKhoan { get; set; } = null!;
    }
}