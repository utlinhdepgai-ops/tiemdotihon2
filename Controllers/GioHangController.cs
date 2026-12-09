using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemDoTiHon.Data;
using TiemDoTiHon.Services;

namespace TiemDoTiHon.Controllers;

/// <summary>Giỏ hàng: xem, thêm, cập nhật số lượng, xóa.</summary>
public class GioHangController : Controller
{
    private readonly TiemDoTiHonContext _db;
    private readonly GioHangService _gio;

    public GioHangController(TiemDoTiHonContext db, GioHangService gio)
    {
        _db = db;
        _gio = gio;
    }

    // GET: /GioHang
    public async Task<IActionResult> Index()
    {
        await DongBoVoiKho();
        return View(_gio.LayGioHang());
    }

    // POST: /GioHang/Them
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Them(int maSanPham, string? kichCo, int soLuong = 1, bool muaNgay = false)
    {
        var sp = await _db.SanPhams.AsNoTracking().FirstOrDefaultAsync(s => s.MaSanPham == maSanPham);
        if (sp == null) return NotFound();

        if (sp.HetHang)
        {
            TempData["Loi"] = "Sản phẩm này đang tạm hết hàng.";
            return RedirectToAction("Details", "Home", new { id = maSanPham });
        }

        var sizes = sp.DanhSachKichCo;
        if (sizes.Count > 0)
        {
            if (sizes.Count == 1 && string.IsNullOrEmpty(kichCo)) kichCo = sizes[0];
            if (string.IsNullOrEmpty(kichCo) || !sizes.Contains(kichCo))
            {
                TempData["Loi"] = "Vui lòng chọn kích cỡ trước khi thêm vào giỏ.";
                return RedirectToAction("Details", "Home", new { id = maSanPham });
            }
        }
        else kichCo = null;

        soLuong = Math.Clamp(soLuong, 1, GioHangService.SoLuongToiDaMoiDong);

        // Tổng số lượng của sản phẩm này trong giỏ (mọi size) không vượt tồn kho
        var daCo = _gio.LayDanhSach().Where(i => i.MaSanPham == sp.MaSanPham && i.KichCo != kichCo).Sum(i => i.SoLuong);
        var gioiHan = Math.Min(GioHangService.SoLuongToiDaMoiDong, Math.Max(0, sp.SoLuongTon - daCo));
        if (gioiHan == 0)
        {
            TempData["Loi"] = $"Giỏ hàng đã có đủ số lượng tồn kho của “{sp.TenSanPham}”.";
            return RedirectToAction(nameof(Index));
        }

        var thucTe = _gio.Them(sp, kichCo, soLuong, gioiHan);

        if (muaNgay) return RedirectToAction("Index", "DatHang");

        TempData["ThongBao"] = thucTe < soLuong
            ? $"Đã thêm “{sp.TenSanPham}” – chỉ còn {gioiHan} sản phẩm nên số lượng được giới hạn."
            : $"Đã thêm “{sp.TenSanPham}”{(kichCo != null ? $" (size {kichCo})" : "")} vào giỏ hàng.";
        return RedirectToAction("Details", "Home", new { id = maSanPham });
    }

    // POST: /GioHang/CapNhat
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CapNhat(string khoa, int? soLuong, int? soLuongNhap)
    {
        // soLuong: từ nút +/−  |  soLuongNhap: khi gõ trực tiếp vào ô số lượng
        _gio.CapNhat(khoa, soLuong ?? soLuongNhap ?? 1);
        await DongBoVoiKho();
        return RedirectToAction(nameof(Index));
    }

    // POST: /GioHang/Xoa
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Xoa(string khoa)
    {
        _gio.Xoa(khoa);
        TempData["ThongBao"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Cập nhật giá mới nhất, bỏ sản phẩm đã bị xóa và giới hạn theo tồn kho.</summary>
    private async Task DongBoVoiKho()
    {
        var items = _gio.LayDanhSach();
        if (items.Count == 0) return;

        var ids = items.Select(i => i.MaSanPham).Distinct().ToList();
        var kho = await _db.SanPhams.AsNoTracking().Where(s => ids.Contains(s.MaSanPham)).ToDictionaryAsync(s => s.MaSanPham);

        var canhBao = new List<string>();
        foreach (var nhom in items.GroupBy(i => i.MaSanPham).ToList())
        {
            if (!kho.TryGetValue(nhom.Key, out var sp))
            {
                items.RemoveAll(i => i.MaSanPham == nhom.Key);
                canhBao.Add($"“{nhom.First().TenSanPham}” không còn bán");
                continue;
            }
            var conLai = sp.SoLuongTon;
            foreach (var dong in nhom)
            {
                dong.DonGia = sp.GiaBan;
                dong.TenSanPham = sp.TenSanPham;
                dong.HinhAnh = sp.HinhAnh;
                if (dong.SoLuong > conLai)
                {
                    dong.SoLuong = conLai;
                    canhBao.Add($"“{sp.TenSanPham}” chỉ còn {sp.SoLuongTon} sản phẩm");
                }
                conLai -= dong.SoLuong;
            }
            items.RemoveAll(i => i.MaSanPham == nhom.Key && i.SoLuong <= 0);
        }
        _gio.Ghi(items);

        if (canhBao.Count > 0)
            TempData["Loi"] = "Giỏ hàng đã được cập nhật: " + string.Join("; ", canhBao.Distinct()) + ".";
    }
}
