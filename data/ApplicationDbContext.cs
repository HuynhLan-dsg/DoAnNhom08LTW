using DoAnNhom08LTW.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace DoAnNhom08LTW.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaiKhoan> TaiKhoan { get; set; }
        public DbSet<SanPham> SanPham { get; set; }
        public DbSet<DanhMuc> DanhMuc { get; set; }
        public DbSet<KhuyenMai> KhuyenMai { get; set; }
        public DbSet<DonHang> DonHang { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHang { get; set; }
        public DbSet<Voucher> Voucher { get; set; }
        public DbSet<ThongBao> ThongBao { get; set; }
        public DbSet<TaiKhoanGoogle> TaiKhoanGoogles
        { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Bảng TaiKhoan: MaTaiKhoan là cột tự tính toán
            modelBuilder.Entity<TaiKhoan>(entity =>
            {
                entity.Property(e => e.MaTaiKhoan)
                    .HasComputedColumnSql("('TK' + CASE WHEN [Id] < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), [Id]), 4) ELSE CONVERT(VARCHAR(20), [Id]) END)", stored: true);
            });

            // 2. Bảng DanhMuc: MaDanhMuc là cột tự tính toán
            modelBuilder.Entity<DanhMuc>(entity =>
            {
                entity.Property(e => e.MaDanhMuc)
                    .HasComputedColumnSql("('DM' + CASE WHEN [Id] < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), [Id]), 4) ELSE CONVERT(VARCHAR(20), [Id]) END)", stored: true);
            });

            // 3. Bảng KhuyenMai: MaKhuyenMai là cột tự tính toán
            modelBuilder.Entity<KhuyenMai>(entity =>
            {
                entity.Property(e => e.MaKhuyenMai)
                    .HasComputedColumnSql("('KM' + CASE WHEN [Id] < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), [Id]), 4) ELSE CONVERT(VARCHAR(20), [Id]) END)", stored: true);
            });

            // 4. Bảng SanPham: MaSanPham là cột tự tính toán
            modelBuilder.Entity<SanPham>(entity =>
            {
                entity.Property(e => e.MaSanPham)
                    .HasComputedColumnSql("('SP' + CASE WHEN [Id] < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), [Id]), 4) ELSE CONVERT(VARCHAR(20), [Id]) END)", stored: true);
            });

            // 5. Bảng DonHang: MaDonHang là cột tự tính toán
            modelBuilder.Entity<DonHang>(entity =>
            {
                entity.Property(e => e.MaDonHang)
                    .HasComputedColumnSql("('DH' + CASE WHEN [Id] < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), [Id]), 4) ELSE CONVERT(VARCHAR(20), [Id]) END)", stored: true);
            });

            // 6. Bảng ChiTietDonHang
            modelBuilder.Entity<ChiTietDonHang>(entity =>
            {
                entity.Property(e => e.MaChiTiet)
                    .HasComputedColumnSql("('CT' + CASE WHEN [Id] < 10000 THEN RIGHT('0000' + CONVERT(VARCHAR(20), [Id]), 4) ELSE CONVERT(VARCHAR(20), [Id]) END)", stored: true);

                entity.Property(e => e.ThanhTien)
                    .HasComputedColumnSql("(CONVERT(DECIMAL(18,2), [SoLuong] * [DonGia]))", stored: true);
            });

            // 7. Bảng Voucher
            modelBuilder.Entity<Voucher>()
                .ToTable("Voucher");

            // Liên kết đơn hàng với voucher
            modelBuilder.Entity<DonHang>()
                .HasOne(dh => dh.Voucher)
                .WithMany()
                .HasForeignKey(dh => dh.MaVoucherId)
                .OnDelete(DeleteBehavior.NoAction);

            // 8. Bảng ThongBao
            modelBuilder.Entity<ThongBao>(entity =>
            {
                entity.ToTable("ThongBao");

                // Liên kết thông báo với tài khoản
                entity.HasOne(tb => tb.TaiKhoan)
                    .WithMany()
                    .HasForeignKey(tb => tb.MaTaiKhoanId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Liên kết thông báo với đơn hàng
                entity.HasOne(tb => tb.DonHang)
                    .WithMany()
                    .HasForeignKey(tb => tb.MaDonHangId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Ngăn tạo thông báo trùng
                entity.HasIndex(tb => new
                {
                    tb.MaDonHangId,
                    tb.LoaiThongBao
                })
                .IsUnique()
                .HasDatabaseName(
                    "UX_ThongBao_DonHang_LoaiThongBao");

                // Hỗ trợ truy vấn thông báo chưa đọc
                entity.HasIndex(tb => new
                {
                    tb.MaTaiKhoanId,
                    tb.DaDoc,
                    tb.NgayTao
                })
                .IsDescending(false, false, true)
                .HasDatabaseName(
                    "IX_ThongBao_TaiKhoan_DaDoc_NgayTao");

                entity.HasIndex(tb => tb.MaDonHangId)
                    .HasDatabaseName(
                        "IX_ThongBao_MaDonHangId");
            });
            // 9. Bảng TaiKhoanGoogle
            modelBuilder.Entity<TaiKhoanGoogle>(entity =>
            {
                // Ánh xạ đúng tên bảng SQL Server
                entity.ToTable("TaiKhoanGoogle");

                // Khóa chính
                entity.HasKey(e => e.Id);

                // GoogleId tối đa 255 ký tự
                entity.Property(e => e.GoogleId)
                    .HasMaxLength(255)
                    .IsUnicode(false)
                    .IsRequired();

                // Ngày liên kết
                entity.Property(e => e.NgayLienKet)
                    .HasColumnType("datetime2(0)")
                    .HasDefaultValueSql("SYSDATETIME()");

                // Quan hệ với TaiKhoan
                entity.HasOne(e => e.TaiKhoan)
                    .WithOne()
                    .HasForeignKey<TaiKhoanGoogle>(
                        e => e.MaTaiKhoanId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Mỗi GoogleId chỉ được sử dụng một lần
                entity.HasIndex(e => e.GoogleId)
                    .IsUnique()
                    .HasDatabaseName(
                        "UQ_TaiKhoanGoogle_GoogleId");

                // Mỗi tài khoản chỉ liên kết một Google
                entity.HasIndex(e => e.MaTaiKhoanId)
                    .IsUnique()
                    .HasDatabaseName(
                        "UQ_TaiKhoanGoogle_MaTaiKhoanId");
            });
        }
    }
}