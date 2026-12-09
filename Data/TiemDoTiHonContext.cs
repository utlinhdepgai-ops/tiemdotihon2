using Microsoft.EntityFrameworkCore;
using TiemDoTiHon.Models;

namespace TiemDoTiHon.Data;

public class TiemDoTiHonContext : DbContext
{
    public TiemDoTiHonContext(DbContextOptions<TiemDoTiHonContext> options) : base(options) { }

    public DbSet<NguoiDung> NguoiDungs => Set<NguoiDung>();
    public DbSet<DanhMuc> DanhMucs => Set<DanhMuc>();
    public DbSet<SanPham> SanPhams => Set<SanPham>();
    public DbSet<DonHang> DonHangs => Set<DonHang>();
    public DbSet<ChiTietDonHang> ChiTietDonHangs => Set<ChiTietDonHang>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NguoiDung>(e =>
        {
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.NgayTao).HasDefaultValueSql("SYSDATETIME()");
            e.ToTable(t => t.HasCheckConstraint("CK_NguoiDung_VaiTro", "VaiTro IN (N'Admin', N'KhachHang')"));
        });

        modelBuilder.Entity<SanPham>(e =>
        {
            e.Property(x => x.NgayTao).HasDefaultValueSql("SYSDATETIME()");
            e.HasOne(x => x.DanhMuc)
             .WithMany(d => d.SanPhams)
             .HasForeignKey(x => x.MaDanhMuc)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DonHang>(e =>
        {
            e.HasOne(x => x.NguoiDung)
             .WithMany(u => u.DonHangs)
             .HasForeignKey(x => x.MaNguoiDung)
             .OnDelete(DeleteBehavior.SetNull);
            e.ToTable(t => t.HasCheckConstraint("CK_DonHang_TrangThai",
                "TrangThai IN (N'ChoXacNhan', N'DangGiao', N'DaGiao', N'DaHuy')"));
        });

        modelBuilder.Entity<ChiTietDonHang>(e =>
        {
            e.HasOne(x => x.DonHang)
             .WithMany(d => d.ChiTiets)
             .HasForeignKey(x => x.MaDonHang)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.SanPham)
             .WithMany()
             .HasForeignKey(x => x.MaSanPham)
             .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
