using DoAnNhom08LTW.Models;
using DoAnNhom08LTW.Models.ViewModels;

namespace DoAnNhom08LTW.Services.Interfaces
{
    public interface IDatHangService
    {
        // Lấy thông tin đặt hàng
        DatHangViewModel? LayThongTinDatHang(
            int maTaiKhoan);

        // Lấy danh sách tỉnh thành và phường xã
        List<TinhThanhViewModel> LayDanhSachDiaChi();

        // Kiểm tra và ghép địa chỉ giao hàng
        string? LayDiaChiGiao(
            int maTinh,
            int maXa,
            string diaChiCuThe);

        // Tính phí vận chuyển
        decimal TinhPhiVanChuyen(
            int maTinh,
            decimal tienSauGiam);

        // Tạo đơn hàng COD
        KetQuaDatHangViewModel TaoDonHangCOD(
            int maTaiKhoan,
            DatHangViewModel thongTin,
            string maYeuCau,
            DatHangViewModel thongTinDaXacNhan);

        // Lấy thông tin đơn hàng của khách hàng
        DonHang? LayDonHang(
            int donHangId,
            int maTaiKhoan);
    }
}