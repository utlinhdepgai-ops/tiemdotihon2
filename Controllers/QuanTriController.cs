using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemDoTiHon.Data;
using TiemDoTiHon.Models;

namespace TiemDoTiHon.Controllers;

/// <summary>Trang tổng quan cho quản trị viên.</summary>
[Authorize(Roles = VaiTroNguoiDung.Admin)]
public class QuanTriController : Controller
{
    private readonly TiemDoTiHonContext _db;

    public QuanTriController(TiemDoTiHonContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var dauThang = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var donHopLe = _db.DonHangs.Where(d => d.TrangThai != TrangThaiDonHang.DaHuy);

        ViewBag.DoanhThuThang = await donHopLe.Where(d => d.NgayDat >= dauThang).SumAsync(d => (decimal?)d.TongTien) ?? 0;
        ViewBag.DoanhThuDaGiao = await _db.DonHangs.Where(d => d.TrangThai == TrangThaiDonHang.DaGiao).SumAsync(d => (decimal?)d.TongTien) ?? 0;
        ViewBag.SoDonCho = await _db.DonHangs.CountAsync(d => d.TrangThai == TrangThaiDonHang.ChoXacNhan);
        ViewBag.SoDonDangGiao = await _db.DonHangs.CountAsync(d => d.TrangThai == TrangThaiDonHang.DangGiao);
        ViewBag.SoKhachHang = await _db.NguoiDungs.CountAsync(u => u.VaiTro == VaiTroNguoiDung.KhachHang);
        ViewBag.SoSanPham = await _db.SanPhams.CountAsync();

        ViewBag.SapHetHang = await _db.SanPhams.AsNoTracking()
            .Where(s => s.SoLuongTon <= 10)
            .OrderBy(s => s.SoLuongTon)
            .Take(6)
            .ToListAsync();

        ViewBag.DonMoi = await _db.DonHangs.AsNoTracking()
            .OrderByDescending(d => d.NgayDat)
            .Take(6)
            .ToListAsync();

        return View();
    }
}
