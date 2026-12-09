using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemDoTiHon.Data;
using TiemDoTiHon.Models;
using TiemDoTiHon.Services;

namespace TiemDoTiHon.Controllers;

/// <summary>"Đơn hàng của tôi" – khách xem lịch sử, chi tiết và tự hủy đơn chờ xác nhận.</summary>
[Authorize]
public class DonHangController : Controller
{
    private readonly TiemDoTiHonContext _db;

    public DonHangController(TiemDoTiHonContext db) => _db = db;

    private int MaNguoiDung => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET: /DonHang
    public async Task<IActionResult> Index()
    {
        var ds = await _db.DonHangs.AsNoTracking()
            .Include(d => d.ChiTiets)
            .Where(d => d.MaNguoiDung == MaNguoiDung)
            .OrderByDescending(d => d.NgayDat)
            .ToListAsync();
        return View(ds);
    }

    // GET: /DonHang/ChiTiet/1000
    public async Task<IActionResult> ChiTiet(int id)
    {
        var don = await _db.DonHangs.AsNoTracking()
            .Include(d => d.ChiTiets)
            .FirstOrDefaultAsync(d => d.MaDonHang == id && d.MaNguoiDung == MaNguoiDung);
        if (don == null) return NotFound();
        return View(don);
    }

    // POST: /DonHang/Huy/1000
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Huy(int id)
    {
        var don = await _db.DonHangs.Include(d => d.ChiTiets)
            .FirstOrDefaultAsync(d => d.MaDonHang == id && d.MaNguoiDung == MaNguoiDung);
        if (don == null) return NotFound();

        if (don.TrangThai != TrangThaiDonHang.ChoXacNhan)
        {
            TempData["Loi"] = "Chỉ hủy được đơn đang chờ xác nhận. Vui lòng liên hệ tiệm để được hỗ trợ.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        await KhoHang.HoanKho(_db, don);
        don.TrangThai = TrangThaiDonHang.DaHuy;
        await _db.SaveChangesAsync();

        TempData["ThongBao"] = $"Đã hủy đơn hàng #{id}.";
        return RedirectToAction(nameof(ChiTiet), new { id });
    }
}
