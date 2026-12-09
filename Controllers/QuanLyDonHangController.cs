using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemDoTiHon.Data;
using TiemDoTiHon.Models;
using TiemDoTiHon.Services;

namespace TiemDoTiHon.Controllers;

/// <summary>Quản lý đơn hàng – chỉ quản trị viên.</summary>
[Authorize(Roles = VaiTroNguoiDung.Admin)]
public class QuanLyDonHangController : Controller
{
    /// <summary>Các bước chuyển trạng thái hợp lệ.</summary>
    private static readonly Dictionary<string, string[]> BuocTiepTheo = new()
    {
        [TrangThaiDonHang.ChoXacNhan] = [TrangThaiDonHang.DangGiao, TrangThaiDonHang.DaHuy],
        [TrangThaiDonHang.DangGiao] = [TrangThaiDonHang.DaGiao, TrangThaiDonHang.DaHuy],
        [TrangThaiDonHang.DaGiao] = [],
        [TrangThaiDonHang.DaHuy] = []
    };

    public static string[] CacBuoc(string trangThai) =>
        BuocTiepTheo.TryGetValue(trangThai, out var ds) ? ds : [];

    private readonly TiemDoTiHonContext _db;

    public QuanLyDonHangController(TiemDoTiHonContext db) => _db = db;

    // GET: /QuanLyDonHang?trangThai=ChoXacNhan&q=0901
    public async Task<IActionResult> Index(string? trangThai, string? q)
    {
        var query = _db.DonHangs.AsNoTracking().Include(d => d.ChiTiets).AsQueryable();

        if (!string.IsNullOrEmpty(trangThai) && TrangThaiDonHang.TatCa.Contains(trangThai))
            query = query.Where(d => d.TrangThai == trangThai);

        var tuKhoa = q?.Trim().TrimStart('#');
        if (!string.IsNullOrEmpty(tuKhoa))
        {
            if (int.TryParse(tuKhoa, out var ma))
                query = query.Where(d => d.MaDonHang == ma || d.SoDienThoai.Contains(tuKhoa));
            else
                query = query.Where(d => d.HoTenNhan.Contains(tuKhoa) || d.SoDienThoai.Contains(tuKhoa));
        }

        ViewBag.TrangThai = trangThai;
        ViewBag.Q = q;
        ViewBag.DemTheoTrangThai = await _db.DonHangs.GroupBy(d => d.TrangThai)
            .Select(g => new { g.Key, SoLuong = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.SoLuong);

        return View(await query.OrderByDescending(d => d.NgayDat).ToListAsync());
    }

    // GET: /QuanLyDonHang/ChiTiet/1000
    public async Task<IActionResult> ChiTiet(int id)
    {
        var don = await _db.DonHangs.AsNoTracking()
            .Include(d => d.ChiTiets)
            .Include(d => d.NguoiDung)
            .FirstOrDefaultAsync(d => d.MaDonHang == id);
        if (don == null) return NotFound();
        return View(don);
    }

    // POST: /QuanLyDonHang/CapNhatTrangThai/1000
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CapNhatTrangThai(int id, string trangThai)
    {
        var don = await _db.DonHangs.Include(d => d.ChiTiets).FirstOrDefaultAsync(d => d.MaDonHang == id);
        if (don == null) return NotFound();

        if (!CacBuoc(don.TrangThai).Contains(trangThai))
        {
            TempData["Loi"] = $"Không thể chuyển đơn từ “{TrangThaiDonHang.Ten(don.TrangThai)}” sang “{TrangThaiDonHang.Ten(trangThai)}”.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        if (trangThai == TrangThaiDonHang.DaHuy)
            await KhoHang.HoanKho(_db, don);

        don.TrangThai = trangThai;
        await _db.SaveChangesAsync();

        TempData["ThongBao"] = $"Đơn #{id} đã chuyển sang “{TrangThaiDonHang.Ten(trangThai)}”.";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }
}
