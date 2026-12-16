using DoAnNhom08LTW.Data;
using DoAnNhom08LTW.Models;
using DoAnNhom08LTW.Models.ViewModels.Admin;
using DoAnNhom08LTW.Repositories.Interfaces;
using DoAnNhom08LTW.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace DoAnNhom08LTW.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ApplicationDbContext _context;

        public OrderService(
            IOrderRepository orderRepository,
            ApplicationDbContext context)
        {
            _orderRepository = orderRepository;
            _context = context;
        }

        public async Task<IEnumerable<DonHang>> GetAllOrdersAsync(
            string? status = null, string? keyword = null, string? paymentStatus = null)
        {
            return await _orderRepository.GetAllAsync(status, keyword, paymentStatus);
        }

        public async Task<IEnumerable<DonHang>> GetOrdersByUserAsync(
            int userId)
        {
            return await _orderRepository.GetByUserIdAsync(userId);
        }

        public async Task<DonHang?> GetOrderDetailAsync(int id)
        {
            return await _context.DonHang
                .Include(dh => dh.TaiKhoan)
                .Include(dh => dh.Voucher)
                .Include(dh => dh.ChiTietDonHangs!)
                .ThenInclude(ct => ct.SanPham)
                .FirstOrDefaultAsync(dh => dh.Id == id);
        }

        // Admin xác nhận đơn hàng
        public async Task<(bool success, string message)>
            ConfirmOrderAsync(int id)
        {
            return await CapNhatTrangThaiAsync(
                id, "DaXacNhan", null, null);
        }

        // Admin hủy đơn hàng
        public async Task<(bool success, string message)>
            CancelOrderAsync(int id, string? reason = null)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                reason = "Cửa hàng hủy đơn hàng";
            }

            return await CapNhatTrangThaiAsync(
                id, "DaHuy", reason, null);
        }

        // Admin cập nhật trạng thái giao hàng
        public async Task<(bool success, string message)>
            UpdateDeliveryStatusAsync(int id, string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                return (false, "Trạng thái không hợp lệ");
            }

            return await CapNhatTrangThaiAsync(
                id,
                OrderStatusHelper.Normalize(newStatus),
                "Cửa hàng hủy đơn hàng",
                null);
        }

        // Khách hàng tự hủy đơn hàng
        public async Task<(bool success, string message)>
            HuyDonHangKhachAsync(
                int id, int maTaiKhoan, string lyDo)
        {
            if (string.IsNullOrWhiteSpace(lyDo))
            {
                return (false, "Vui lòng nhập lý do hủy đơn hàng");
            }

            if (maTaiKhoan <= 0)
            {
                return (false, "Tài khoản không hợp lệ");
            }

            return await CapNhatTrangThaiAsync(
                id, "DaHuy", lyDo, maTaiKhoan);
        }

        // Xử lý chung việc cập nhật trạng thái đơn hàng
        private async Task<(bool success, string message)>
            CapNhatTrangThaiAsync(
                int id,
                string trangThaiMoi,
                string? lyDo,
                int? maTaiKhoanKhach)
        {
            if (!OrderStatusHelper.AllStatuses.Contains(trangThaiMoi))
            {
                return (false, "Trạng thái đơn hàng không hợp lệ");
            }

            using var giaoDich =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var donHang = await _context.DonHang
                    .Include(dh => dh.Voucher)
                    .Include(dh => dh.ChiTietDonHangs!)
                    .ThenInclude(ct => ct.SanPham)
                    .FirstOrDefaultAsync(dh => dh.Id == id);

                if (donHang == null)
                {
                    return (false, "Không tìm thấy đơn hàng");
                }

                string trangThaiCu =
                    OrderStatusHelper.Normalize(donHang.TrangThai);

                // Kiểm tra quyền sở hữu đơn hàng
                if (maTaiKhoanKhach.HasValue)
                {
                    if (donHang.MaTaiKhoanId != maTaiKhoanKhach.Value)
                    {
                        return (false, "Không tìm thấy đơn hàng");
                    }

                    if (trangThaiCu != "ChoXacNhan"
                        || trangThaiMoi != "DaHuy")
                    {
                        return (false,
                            "Bạn chỉ được hủy đơn đang chờ xác nhận");
                    }
                }

                // Kiểm tra việc chuyển trạng thái
                if (!OrderStatusHelper.IsValidTransition(
                    trangThaiCu, trangThaiMoi))
                {
                    return (false,
                        "Không thể chuyển trạng thái đơn hàng");
                }

                if (trangThaiMoi == "DaHuy")
                {
                    if (donHang.TrangThaiThanhToan == "DaThanhToan")
                    {
                        return (false,
                            "Đơn đã thanh toán cần được xử lý hoàn tiền trước");
                    }

                    if (string.IsNullOrWhiteSpace(lyDo))
                    {
                        return (false, "Vui lòng nhập lý do hủy");
                    }

                    lyDo = lyDo.Trim();

                    if (lyDo.Length > 500)
                    {
                        return (false,
                            "Lý do hủy không được vượt quá 500 ký tự");
                    }

                    // Hoàn lại số lượng sản phẩm
                    RestoreStock(donHang);

                    // Hoàn lại lượt sử dụng voucher
                    if (donHang.Voucher != null)
                    {
                        donHang.Voucher.SoLuong += 1;
                    }

                    // Lưu thông tin hủy đơn
                    donHang.LyDoHuy = lyDo;
                    donHang.NgayHuy = DateTime.Now;

                    if (maTaiKhoanKhach.HasValue)
                    {
                        donHang.NguoiHuy = "KhachHang";
                    }
                    else
                    {
                        donHang.NguoiHuy = "Admin";
                    }
                }

                // Đơn COD giao thành công được ghi nhận đã thanh toán
                if (trangThaiMoi == "DaGiao"
                    && donHang.PhuongThucThanhToan == "COD")
                {
                    donHang.TrangThaiThanhToan = "DaThanhToan";
                }

                donHang.TrangThai = trangThaiMoi;

                // Tạo thông báo cùng với việc cập nhật đơn hàng
                TaoThongBao(donHang, trangThaiMoi);

                await _context.SaveChangesAsync();
                await giaoDich.CommitAsync();

                // Trả về thông báo theo trạng thái đơn hàng
                if (trangThaiMoi == "DaHuy")
                {
                    return (true, "Đã hủy đơn hàng "
                        + donHang.MaDonHang + " thành công");
                }
                else
                {
                    return (true, "Đã cập nhật đơn hàng "
                        + donHang.MaDonHang + " thành công");
                }
            }
            catch
            {
                await giaoDich.RollbackAsync();

                _context.ChangeTracker.Clear();

                return (false,
                    "Không thể cập nhật đơn hàng. Vui lòng thử lại");
            }
        }

        // Hoàn lại tồn kho sản phẩm
        private static void RestoreStock(DonHang order)
        {
            if (order.ChiTietDonHangs == null)
            {
                return;
            }

            foreach (var detail in order.ChiTietDonHangs)
            {
                if (detail.SanPham != null && detail.SoLuong > 0)
                {
                    detail.SanPham.SoLuongTon += detail.SoLuong;
                }
            }
        }

        // Tạo thông báo khi trạng thái đơn hàng thay đổi
        private void TaoThongBao(
            DonHang donHang, string trangThai)
        {
            string tieuDe = "";
            string noiDung = "";
            string loaiThongBao = "";

            if (trangThai == "DaXacNhan")
            {
                tieuDe = "Đơn hàng đã được xác nhận";

                noiDung = "Đơn hàng " + donHang.MaDonHang
                    + " đã được cửa hàng xác nhận và đang chuẩn bị hàng.";

                loaiThongBao = "DaXacNhan";
            }
            else if (trangThai == "DangGiao")
            {
                tieuDe = "Đơn hàng đang được giao";

                noiDung = "Đơn hàng " + donHang.MaDonHang
                    + " đang được vận chuyển đến bạn.";

                loaiThongBao = "DangGiao";
            }
            else if (trangThai == "DaGiao")
            {
                tieuDe = "Giao hàng thành công";

                noiDung = "Đơn hàng " + donHang.MaDonHang
                    + " đã được giao thành công. Cảm ơn bạn đã mua hàng.";

                loaiThongBao = "DaGiao";
            }
            else if (trangThai == "DaHuy")
            {
                if (donHang.NguoiHuy == "KhachHang")
                {
                    tieuDe = "Hủy đơn hàng thành công";

                    noiDung = "Bạn đã hủy đơn hàng "
                        + donHang.MaDonHang + " thành công.";

                    loaiThongBao = "KhachHangHuy";
                }
                else
                {
                    tieuDe = "Đơn hàng đã bị hủy";

                    noiDung = "Cửa hàng đã hủy đơn hàng "
                        + donHang.MaDonHang
                        + ". Lý do: " + donHang.LyDoHuy;

                    loaiThongBao = "AdminHuy";
                }
            }

            if (string.IsNullOrEmpty(loaiThongBao))
            {
                return;
            }

            if (noiDung.Length > 500)
            {
                noiDung = noiDung.Substring(0, 500);
            }

            var thongBao = new ThongBao
            {
                MaTaiKhoanId = donHang.MaTaiKhoanId,
                MaDonHangId = donHang.Id,
                TieuDe = tieuDe,
                NoiDung = noiDung,
                LoaiThongBao = loaiThongBao,
                DaDoc = false,
                NgayTao = DateTime.Now
            };

            _context.ThongBao.Add(thongBao);
        }
    }
}