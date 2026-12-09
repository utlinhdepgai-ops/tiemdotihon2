using System.ComponentModel.DataAnnotations;

namespace TiemDoTiHon.Models;

/// <summary>Một dòng trong giỏ hàng (lưu trong session dạng JSON).</summary>
public class GioHangItem
{
    public int MaSanPham { get; set; }
    public string TenSanPham { get; set; } = string.Empty;
    public string? HinhAnh { get; set; }
    public string? KichCo { get; set; }
    public decimal DonGia { get; set; }
    public int SoLuong { get; set; }

    public decimal ThanhTien => DonGia * SoLuong;
    public string Khoa => $"{MaSanPham}|{KichCo}";
}

public class GioHangViewModel
{
    public List<GioHangItem> Items { get; set; } = new();
    public decimal TamTinh => Items.Sum(i => i.ThanhTien);
    public decimal PhiVanChuyen => PhiShip.Tinh(TamTinh);
    public decimal TongTien => TamTinh + PhiVanChuyen;
    public int TongSoLuong => Items.Sum(i => i.SoLuong);
}

public static class PhiShip
{
    public const decimal MienPhiTu = 499_000;
    public const decimal MacDinh = 30_000;

    public static decimal Tinh(decimal tamTinh) => tamTinh == 0 || tamTinh >= MienPhiTu ? 0 : MacDinh;
}

public class DatHangViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận.")]
    [StringLength(100)]
    [Display(Name = "Họ tên người nhận")]
    public string HoTenNhan { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại gồm 10 chữ số, bắt đầu bằng 0.")]
    [Display(Name = "Số điện thoại")]
    public string SoDienThoai { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng.")]
    [StringLength(300, MinimumLength = 10, ErrorMessage = "Địa chỉ cần ghi rõ số nhà, phường/xã, quận/huyện, tỉnh/thành.")]
    [Display(Name = "Địa chỉ giao hàng")]
    public string DiaChiGiao { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Ghi chú cho shop")]
    public string? GhiChu { get; set; }

    [Display(Name = "Lưu thông tin cho lần mua sau")]
    public bool LuuThongTin { get; set; } = true;

    public GioHangViewModel GioHang { get; set; } = new();
}
