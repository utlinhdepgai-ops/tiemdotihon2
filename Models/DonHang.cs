using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiemDoTiHon.Models;

[Table("DonHang")]
public class DonHang
{
    [Key]
    public int MaDonHang { get; set; }

    public int? MaNguoiDung { get; set; }

    [Required, StringLength(100)]
    public string HoTenNhan { get; set; } = string.Empty;

    [Required, StringLength(15)]
    public string SoDienThoai { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string DiaChiGiao { get; set; } = string.Empty;

    [StringLength(500)]
    public string? GhiChu { get; set; }

    [Column(TypeName = "decimal(18,0)")]
    public decimal TamTinh { get; set; }

    [Column(TypeName = "decimal(18,0)")]
    public decimal PhiVanChuyen { get; set; }

    [Column(TypeName = "decimal(18,0)")]
    public decimal TongTien { get; set; }

    [Required, StringLength(20)]
    public string PhuongThucThanhToan { get; set; } = "COD";

    [Required, StringLength(20)]
    public string TrangThai { get; set; } = TrangThaiDonHang.ChoXacNhan;

    public DateTime NgayDat { get; set; } = DateTime.Now;

    [ForeignKey(nameof(MaNguoiDung))]
    public NguoiDung? NguoiDung { get; set; }

    public ICollection<ChiTietDonHang> ChiTiets { get; set; } = new List<ChiTietDonHang>();
}

[Table("ChiTietDonHang")]
public class ChiTietDonHang
{
    [Key]
    public int MaChiTiet { get; set; }

    public int MaDonHang { get; set; }

    public int? MaSanPham { get; set; }

    [Required, StringLength(150)]
    public string TenSanPham { get; set; } = string.Empty;

    [StringLength(300)]
    public string? HinhAnh { get; set; }

    [StringLength(20)]
    public string? KichCo { get; set; }

    [Column(TypeName = "decimal(18,0)")]
    public decimal DonGia { get; set; }

    public int SoLuong { get; set; }

    [NotMapped]
    public decimal ThanhTien => DonGia * SoLuong;

    [ForeignKey(nameof(MaDonHang))]
    public DonHang? DonHang { get; set; }

    [ForeignKey(nameof(MaSanPham))]
    public SanPham? SanPham { get; set; }
}

/// <summary>Trạng thái đơn hàng (khớp ràng buộc CHECK trong SQL).</summary>
public static class TrangThaiDonHang
{
    public const string ChoXacNhan = "ChoXacNhan";
    public const string DangGiao = "DangGiao";
    public const string DaGiao = "DaGiao";
    public const string DaHuy = "DaHuy";

    public static readonly string[] TatCa = [ChoXacNhan, DangGiao, DaGiao, DaHuy];

    public static string Ten(string trangThai) => trangThai switch
    {
        ChoXacNhan => "Chờ xác nhận",
        DangGiao => "Đang giao",
        DaGiao => "Đã giao",
        DaHuy => "Đã hủy",
        _ => trangThai
    };

    public static string Lop(string trangThai) => trangThai switch
    {
        ChoXacNhan => "tt-cho",
        DangGiao => "tt-giao",
        DaGiao => "tt-xong",
        DaHuy => "tt-huy",
        _ => ""
    };
}
