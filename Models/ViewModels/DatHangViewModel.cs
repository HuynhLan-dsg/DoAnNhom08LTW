using System.ComponentModel.DataAnnotations;

namespace DoAnNhom08LTW.Models.ViewModels
{
    public class DatHangViewModel
    {
        // Thông tin người nhận
        [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận.")]
        [StringLength(100,
            ErrorMessage = "Họ tên không được quá 100 ký tự.")]
        public string TenNguoiNhan { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(@"^0[0-9]{9}$",
            ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0.")]
        public string SoDienThoai { get; set; } = "";

        // Thông tin địa chỉ
        [Range(1, int.MaxValue,
            ErrorMessage = "Vui lòng chọn tỉnh/thành phố.")]
        public int MaTinh { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Vui lòng chọn phường/xã.")]
        public int MaXa { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ cụ thể.")]
        [StringLength(150,
            ErrorMessage = "Địa chỉ không được quá 150 ký tự.")]
        public string DiaChiCuThe { get; set; } = "";

        [StringLength(200,
            ErrorMessage = "Ghi chú không được quá 200 ký tự.")]
        public string? GhiChu { get; set; }

        // Phương thức thanh toán (hỗ trợ cả COD và QR)
        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán.")]
        [RegularExpression(@"^(COD|QR)$",
            ErrorMessage = "Phương thức thanh toán không hợp lệ.")]
        public string PhuongThucThanhToan { get; set; } = "COD";

        // Danh sách sản phẩm được chọn
        public List<CartItemViewModel> SanPhams { get; set; }
            = new();

        // Thông tin voucher
        public int? VoucherId { get; set; }

        public string? MaVoucher { get; set; }

        public decimal TienGiamVoucher { get; set; }

        // Tạm tính
        public decimal TamTinh
        {
            get
            {
                decimal tong = 0;

                foreach (var sanPham in SanPhams)
                {
                    tong += sanPham.ThanhTien;
                }

                return tong;
            }
        }

        // Tiền hàng sau khi giảm voucher
        public decimal TienSauGiam
        {
            get
            {
                decimal tien = TamTinh - TienGiamVoucher;

                if (tien < 0)
                {
                    return 0;
                }

                return tien;
            }
        }

        // Phí vận chuyển
        public decimal PhiVanChuyen { get; set; }

        // Tổng tiền thanh toán
        public decimal TongThanhToan
        {
            get
            {
                return TienSauGiam + PhiVanChuyen;
            }
        }
    }
}