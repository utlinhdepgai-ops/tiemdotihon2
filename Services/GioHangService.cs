using System.Text.Json;
using TiemDoTiHon.Models;

namespace TiemDoTiHon.Services;

/// <summary>Giỏ hàng lưu trong Session (không cần đăng nhập vẫn mua được).</summary>
public class GioHangService
{
    private const string SessionKey = "GioHang";
    public const int SoLuongToiDaMoiDong = 20;

    private readonly IHttpContextAccessor _http;

    public GioHangService(IHttpContextAccessor http) => _http = http;

    private ISession Session => _http.HttpContext!.Session;

    public List<GioHangItem> LayDanhSach()
    {
        var json = Session.GetString(SessionKey);
        if (string.IsNullOrEmpty(json)) return new List<GioHangItem>();
        return JsonSerializer.Deserialize<List<GioHangItem>>(json) ?? new List<GioHangItem>();
    }

    public GioHangViewModel LayGioHang() => new() { Items = LayDanhSach() };

    public int DemSoLuong() => LayDanhSach().Sum(i => i.SoLuong);

    private void Luu(List<GioHangItem> items) =>
        Session.SetString(SessionKey, JsonSerializer.Serialize(items));

    /// <summary>Thêm sản phẩm; trả về số lượng thực tế của dòng đó sau khi thêm.</summary>
    public int Them(SanPham sp, string? kichCo, int soLuong, int gioiHan)
    {
        var items = LayDanhSach();
        var dong = items.FirstOrDefault(i => i.MaSanPham == sp.MaSanPham && i.KichCo == kichCo);
        if (dong == null)
        {
            dong = new GioHangItem
            {
                MaSanPham = sp.MaSanPham,
                TenSanPham = sp.TenSanPham,
                HinhAnh = sp.HinhAnh,
                KichCo = kichCo,
                DonGia = sp.GiaBan
            };
            items.Add(dong);
        }
        dong.DonGia = sp.GiaBan; // luôn lấy giá mới nhất
        dong.SoLuong = Math.Min(dong.SoLuong + soLuong, gioiHan);
        Luu(items);
        return dong.SoLuong;
    }

    public void CapNhat(string khoa, int soLuong)
    {
        var items = LayDanhSach();
        var dong = items.FirstOrDefault(i => i.Khoa == khoa);
        if (dong == null) return;
        if (soLuong <= 0) items.Remove(dong);
        else dong.SoLuong = Math.Min(soLuong, SoLuongToiDaMoiDong);
        Luu(items);
    }

    public void Xoa(string khoa)
    {
        var items = LayDanhSach();
        items.RemoveAll(i => i.Khoa == khoa);
        Luu(items);
    }

    public void LamTrong() => Session.Remove(SessionKey);

    public void Ghi(List<GioHangItem> items) => Luu(items);
}
