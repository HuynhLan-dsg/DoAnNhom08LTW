using System.Text.RegularExpressions;
using DoAnNhom08LTW.Models;
using DoAnNhom08LTW.Models.ViewModels.Admin;
using DoAnNhom08LTW.Repositories.Interfaces;
using DoAnNhom08LTW.Services.Interfaces;

namespace DoAnNhom08LTW.Services.Implementations
{
    public class AdminVoucherService : IAdminVoucherService
    {
        private static readonly Regex VoucherCodeRegex = new(@"^[A-Za-z0-9_-]+$", RegexOptions.Compiled);
        private readonly IAdminVoucherRepository _voucherRepository;

        public AdminVoucherService(IAdminVoucherRepository voucherRepository)
        {
            _voucherRepository = voucherRepository;
        }

        public async Task<IEnumerable<Voucher>> GetAllAsync(string? keyword = null, bool? trangThai = null, string? tinhTrang = null)
        {
            return await _voucherRepository.GetAllAsync(keyword, trangThai, tinhTrang);
        }

        public async Task<Dictionary<int, int>> GetOrderUsageCountsAsync(IEnumerable<int> voucherIds)
        {
            return await _voucherRepository.GetOrderUsageCountsAsync(voucherIds);
        }

        public async Task<VoucherFormViewModel?> GetFormByIdAsync(int id)
        {
            var voucher = await _voucherRepository.GetByIdAsync(id);
            if (voucher == null) return null;

            return new VoucherFormViewModel
            {
                Id = voucher.Id,
                MaVoucher = voucher.MaVoucher,
                TenVoucher = voucher.TenVoucher,
                LoaiGiam = PromotionHelper.NormalizeType(voucher.LoaiGiam),
                GiaTriGiam = voucher.GiaTriGiam,
                DonHangToiThieu = voucher.DonHangToiThieu,
                GiamToiDa = voucher.GiamToiDa,
                SoLuong = voucher.SoLuong,
                NgayBatDau = voucher.NgayBatDau,
                NgayKetThuc = voucher.NgayKetThuc,
                TrangThai = voucher.TrangThai
            };
        }

        public async Task<(bool success, string message)> CreateAsync(VoucherFormViewModel model)
        {
            var code = VoucherHelper.NormalizeCode(model.MaVoucher);
            var validationError = await ValidateVoucherAsync(model, code, null);
            if (validationError != null)
            {
                return (false, validationError);
            }

            var normalizedType = PromotionHelper.NormalizeType(model.LoaiGiam);
            var entity = new Voucher
            {
                MaVoucher = code,
                TenVoucher = model.TenVoucher.Trim(),
                LoaiGiam = normalizedType,
                GiaTriGiam = model.GiaTriGiam,
                DonHangToiThieu = model.DonHangToiThieu,
                GiamToiDa = model.GiamToiDa,
                SoLuong = model.SoLuong,
                NgayBatDau = TruncateMilliseconds(model.NgayBatDau),
                NgayKetThuc = TruncateMilliseconds(model.NgayKetThuc),
                TrangThai = model.TrangThai
            };

            await _voucherRepository.AddAsync(entity);
            await _voucherRepository.SaveAsync();

            return (true, $"Thêm voucher \"{entity.MaVoucher}\" thành công");
        }

        public async Task<(bool success, string message)> UpdateAsync(VoucherFormViewModel model)
        {
            var existing = await _voucherRepository.GetByIdAsync(model.Id);
            if (existing == null)
            {
                return (false, "Không tìm thấy voucher");
            }

            var code = VoucherHelper.NormalizeCode(model.MaVoucher);
            var validationError = await ValidateVoucherAsync(model, code, model.Id);
            if (validationError != null)
            {
                return (false, validationError);
            }

            existing.MaVoucher = code;
            existing.TenVoucher = model.TenVoucher.Trim();
            existing.LoaiGiam = PromotionHelper.NormalizeType(model.LoaiGiam);
            existing.GiaTriGiam = model.GiaTriGiam;
            existing.DonHangToiThieu = model.DonHangToiThieu;
            existing.GiamToiDa = model.GiamToiDa;
            existing.SoLuong = model.SoLuong;
            existing.NgayBatDau = TruncateMilliseconds(model.NgayBatDau);
            existing.NgayKetThuc = TruncateMilliseconds(model.NgayKetThuc);
            existing.TrangThai = model.TrangThai;

            await _voucherRepository.UpdateAsync(existing);
            return (true, $"Cập nhật voucher \"{existing.MaVoucher}\" thành công");
        }

        public async Task<(bool success, string message)> ToggleStatusAsync(int id)
        {
            var existing = await _voucherRepository.GetByIdAsync(id);
            if (existing == null)
            {
                return (false, "Không tìm thấy voucher");
            }

            existing.TrangThai = !existing.TrangThai;
            await _voucherRepository.UpdateAsync(existing);

            var statusText = existing.TrangThai ? "kích hoạt" : "tạm tắt";
            return (true, $"Đã {statusText} voucher \"{existing.MaVoucher}\" thành công");
        }

        private async Task<string?> ValidateVoucherAsync(VoucherFormViewModel model, string code, int? excludeId)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return "Vui lòng nhập mã voucher";
            }

            if (code.Length > 30)
            {
                return "Mã voucher tối đa 30 ký tự";
            }

            if (!VoucherCodeRegex.IsMatch(code))
            {
                return "Mã voucher chỉ gồm chữ không dấu, số, dấu gạch ngang hoặc gạch dưới";
            }

            if (await _voucherRepository.ExistsByCodeAsync(code, excludeId))
            {
                return $"Mã voucher \"{code}\" đã tồn tại trong hệ thống";
            }

            if (string.IsNullOrWhiteSpace(model.TenVoucher))
            {
                return "Vui lòng nhập tên voucher";
            }

            if (model.TenVoucher.Trim().Length > 150)
            {
                return "Tên voucher tối đa 150 ký tự";
            }

            var normalizedType = PromotionHelper.NormalizeType(model.LoaiGiam);
            if (normalizedType != PromotionHelper.PhanTram && normalizedType != PromotionHelper.SoTien)
            {
                return "Loại giảm giá không hợp lệ";
            }

            if (model.GiaTriGiam <= 0)
            {
                return "Giá trị giảm phải lớn hơn 0";
            }

            if (normalizedType == PromotionHelper.PhanTram && model.GiaTriGiam > 100)
            {
                return "Giá trị giảm theo phần trăm phải nằm trong khoảng 0% đến 100%";
            }

            if (model.DonHangToiThieu < 0)
            {
                return "Đơn hàng tối thiểu phải lớn hơn hoặc bằng 0";
            }

            if (model.GiamToiDa.HasValue && model.GiamToiDa.Value <= 0)
            {
                return "Mức giảm tối đa phải lớn hơn 0 hoặc để trống";
            }

            if (model.SoLuong < 0)
            {
                return "Số lượt sử dụng phải lớn hơn hoặc bằng 0";
            }

            if (model.NgayKetThuc < model.NgayBatDau)
            {
                return "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu";
            }

            return null;
        }

        private static DateTime TruncateMilliseconds(DateTime value)
        {
            return new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, value.Second, value.Kind);
        }
    }
}
