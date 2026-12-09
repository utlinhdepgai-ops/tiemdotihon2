using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemDoTiHon.Data;
using TiemDoTiHon.Models;
using TiemDoTiHon.Services;

namespace TiemDoTiHon.Controllers;

/// <summary>Thanh toán: nhập thông tin nhận hàng, tạo đơn COD, trừ tồn kho.</summary>
public class DatHangController : Controller
{
    private readonly TiemDoTiHonContext _db;
    private readonly GioHangService _gio;

    public DatHangController(TiemDoTiHonContext db, GioHangService gio)
    {
        _db = db;
        _gio = gio;
    }

    private int? MaNguoiDungHienTai =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    // GET: /DatHang
    public async Task<IActionResult> Index()
    {
        var gio = _gio.LayGioHang();
        if (gio.Items.Count == 0) return RedirectToAction("Index", "GioHang");

        var vm = new DatHangViewModel { GioHang = gio };

        // Điền sẵn thông tin nếu đã đăng nhập
        if (MaNguoiDungHienTai is int id)
        {
            var nd = await _db.NguoiDungs.AsNoTracking().FirstOrDefaultAsync(u => u.MaNguoiDung == id);
            if (nd != null)
            {
                vm.HoTenNhan = nd.HoTen;
                vm.SoDienThoai = nd.SoDienThoai ?? "";
                vm.DiaChiGiao = nd.DiaChi ?? "";
            }
        }
        return View(vm);
    }

    // POST: /DatHang
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(DatHangViewModel model)
    {
        var items = _gio.LayDanhSach();
        if (items.Count == 0) return RedirectToAction("Index", "GioHang");
        model.GioHang = new GioHangViewModel { Items = items };

        if (!ModelState.IsValid) return View(model);

        // RepeatableRead: giữ khóa các dòng sản phẩm đã đọc tới khi lưu xong,
        // tránh hai người cùng mua món cuối cùng.
        await using var tx = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead);

        // Đọc lại tồn kho trong giao dịch để kiểm tra
        var ids = items.Select(i => i.MaSanPham).Distinct().ToList();
        var kho = await _db.SanPhams.Where(s => ids.Contains(s.MaSanPham)).ToDictionaryAsync(s => s.MaSanPham);

        foreach (var nhom in items.GroupBy(i => i.MaSanPham))
        {
            if (!kho.TryGetValue(nhom.Key, out var sp))
            {
                TempData["Loi"] = $"“{nhom.First().TenSanPham}” không còn bán. Vui lòng kiểm tra lại giỏ hàng.";
                return RedirectToAction("Index", "GioHang");
            }
            var can = nhom.Sum(i => i.SoLuong);
            if (can > sp.SoLuongTon)
            {
                TempData["Loi"] = $"“{sp.TenSanPham}” chỉ còn {sp.SoLuongTon} sản phẩm. Vui lòng kiểm tra lại giỏ hàng.";
                return RedirectToAction("Index", "GioHang");
            }
        }

        var donHang = new DonHang
        {
            MaNguoiDung = MaNguoiDungHienTai,
            HoTenNhan = model.HoTenNhan.Trim(),
            SoDienThoai = model.SoDienThoai.Trim(),
            DiaChiGiao = model.DiaChiGiao.Trim(),
            GhiChu = string.IsNullOrWhiteSpace(model.GhiChu) ? null : model.GhiChu.Trim(),
            PhuongThucThanhToan = "COD",
            TrangThai = TrangThaiDonHang.ChoXacNhan,
            NgayDat = DateTime.Now
        };

        foreach (var item in items)
        {
            var sp = kho[item.MaSanPham];
            donHang.ChiTiets.Add(new ChiTietDonHang
            {
                MaSanPham = sp.MaSanPham,
                TenSanPham = sp.TenSanPham,
                HinhAnh = sp.HinhAnh,
                KichCo = item.KichCo,
                DonGia = sp.GiaBan,          // giá lấy từ CSDL, không tin giá trong session
                SoLuong = item.SoLuong
            });
            sp.SoLuongTon -= item.SoLuong;
            sp.DaBan += item.SoLuong;
        }

        donHang.TamTinh = donHang.ChiTiets.Sum(c => c.DonGia * c.SoLuong);
        donHang.PhiVanChuyen = PhiShip.Tinh(donHang.TamTinh);
        donHang.TongTien = donHang.TamTinh + donHang.PhiVanChuyen;

        _db.DonHangs.Add(donHang);

        // Lưu thông tin nhận hàng vào tài khoản cho lần sau
        if (model.LuuThongTin && MaNguoiDungHienTai is int id)
        {
            var nd = await _db.NguoiDungs.FindAsync(id);
            if (nd != null)
            {
                nd.SoDienThoai = donHang.SoDienThoai;
                nd.DiaChi = donHang.DiaChiGiao;
            }
        }

        try
        {
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (Exception ex) when (ex is DbUpdateException or Microsoft.Data.SqlClient.SqlException)
        {
            TempData["Loi"] = "Có người vừa mua cùng sản phẩm, tồn kho đã thay đổi. Vui lòng kiểm tra lại giỏ hàng và đặt lại.";
            return RedirectToAction("Index", "GioHang");
        }

        _gio.LamTrong();

        // Lưu mã đơn vừa đặt để khách vãng lai vẫn xem được trang cảm ơn
        HttpContext.Session.SetInt32("DonVuaDat", donHang.MaDonHang);
        return RedirectToAction(nameof(ThanhCong), new { id = donHang.MaDonHang });
    }

    // GET: /DatHang/ThanhCong/1000
    public async Task<IActionResult> ThanhCong(int id)
    {
        var laChuDon = HttpContext.Session.GetInt32("DonVuaDat") == id;
        var donHang = await _db.DonHangs.AsNoTracking()
            .Include(d => d.ChiTiets)
            .FirstOrDefaultAsync(d => d.MaDonHang == id);

        if (donHang == null) return NotFound();
        if (!laChuDon && (MaNguoiDungHienTai == null || donHang.MaNguoiDung != MaNguoiDungHienTai))
            return NotFound();

        return View(donHang);
    }
}
