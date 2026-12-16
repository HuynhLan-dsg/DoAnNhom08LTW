using System.ComponentModel.DataAnnotations;
using System.Globalization;
using DoAnNhom08LTW.Models;

namespace DoAnNhom08LTW.Models.ViewModels.Admin
{
    public class VoucherFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nhập mã voucher")]
        [StringLength(30, ErrorMessage = "Mã voucher tối đa 30 ký tự")]
        [RegularExpression(@"^[A-Za-z0-9_-]+$", ErrorMessage = "Mã voucher chỉ gồm chữ không dấu, số, dấu gạch ngang hoặc gạch dưới")]
        [Display(Name = "Mã voucher")]
        public string MaVoucher { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nhập tên voucher")]
        [StringLength(150, ErrorMessage = "Tên voucher tối đa 150 ký tự")]
        [Display(Name = "Tên voucher")]
        public string TenVoucher { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chọn loại giảm giá")]
        [Display(Name = "Loại giảm")]
        public string LoaiGiam { get; set; } = PromotionHelper.PhanTram;

        [Required(ErrorMessage = "Nhập giá trị giảm")]
        [Range(0.01, 999999999, ErrorMessage = "Giá trị giảm phải lớn hơn 0")]
        [Display(Name = "Giá trị giảm")]
        public decimal GiaTriGiam { get; set; }

        [Required(ErrorMessage = "Nhập đơn hàng tối thiểu")]
        [Range(0, 999999999, ErrorMessage = "Đơn hàng tối thiểu phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Đơn hàng tối thiểu (VNĐ)")]
        public decimal DonHangToiThieu { get; set; }

        [Range(0.01, 999999999, ErrorMessage = "Giảm tối đa phải lớn hơn 0")]
        [Display(Name = "Giảm tối đa (VNĐ)")]
        public decimal? GiamToiDa { get; set; }

        [Required(ErrorMessage = "Nhập số lượt sử dụng")]
        [Range(0, 1000000, ErrorMessage = "Số lượt sử dụng phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Số lượt sử dụng")]
        public int SoLuong { get; set; }

        [Required(ErrorMessage = "Chọn ngày bắt đầu")]
        [Display(Name = "Ngày bắt đầu")]
        [DataType(DataType.DateTime)]
        public DateTime NgayBatDau { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Chọn ngày kết thúc")]
        [Display(Name = "Ngày kết thúc")]
        [DataType(DataType.DateTime)]
        public DateTime NgayKetThuc { get; set; } = DateTime.Today.AddDays(30).AddHours(23).AddMinutes(59);

        [Display(Name = "Kích hoạt")]
        public bool TrangThai { get; set; } = true;
    }

    public static class VoucherHelper
    {
        public const string ConHieuLuc = "ConHieuLuc";
        public const string SapApDung = "SapApDung";
        public const string HetLuot = "HetLuot";
        public const string HetHan = "HetHan";
        public const string TamTat = "TamTat";

        public static string NormalizeCode(string? maVoucher)
        {
            return string.IsNullOrWhiteSpace(maVoucher)
                ? string.Empty
                : maVoucher.Trim().ToUpperInvariant();
        }

        public static string GetStatusText(Voucher voucher)
        {
            var now = DateTime.Now;
            if (!voucher.TrangThai) return "Tạm tắt";
            if (now < voucher.NgayBatDau) return "Sắp áp dụng";
            if (now > voucher.NgayKetThuc) return "Đã hết hạn";
            if (voucher.SoLuong <= 0) return "Hết lượt";
            return "Đang hoạt động";
        }

        public static string FormatMoney(decimal amount)
        {
            var viCulture = CultureInfo.GetCultureInfo("vi-VN");
            return $"{amount.ToString("N0", viCulture)} ₫";
        }
    }
}
