using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemDoTiHon.Data;
using TiemDoTiHon.Models;

namespace TiemDoTiHon.Controllers;

/// <summary>Trang chủ, trang cửa hàng (lọc/sắp xếp/phân trang) và chi tiết sản phẩm.</summary>
public class HomeController : Controller
{
    private const int SoSanPhamMoiTrang = 12;
    private static readonly string[] ThuTuSize = ["XS", "S", "M", "L", "XL", "XXL"];

    private readonly TiemDoTiHonContext _db;

    public HomeController(TiemDoTiHonContext db) => _db = db;

    // GET: /
    public async Task<IActionResult> Index()
    {
        var sp = _db.SanPhams.AsNoTracking().Include(s => s.DanhMuc);

        var vm = new TrangChuViewModel
        {
            DanhMucs = await _db.DanhMucs.AsNoTracking().OrderBy(d => d.ThuTu).ToListAsync(),
            HangMoi = await sp.OrderByDescending(s => s.NgayTao).Take(8).ToListAsync(),
            BanChay = await sp.OrderByDescending(s => s.DaBan).Take(4).ToListAsync(),
            GiamGia = await sp.Where(s => s.GiaGoc != null && s.GiaGoc > s.GiaBan)
                              .OrderByDescending(s => (s.GiaGoc!.Value - s.GiaBan) / s.GiaGoc!.Value)
                              .Take(4).ToListAsync(),
            NoiBat = await sp.Where(s => s.NoiBat).OrderByDescending(s => s.NgayTao).Take(4).ToListAsync()
        };

        var anh = await _db.SanPhams.AsNoTracking()
            .Select(s => new { s.MaDanhMuc, s.HinhAnh, s.DaBan })
            .ToListAsync();
        vm.AnhDanhMuc = anh.GroupBy(a => a.MaDanhMuc)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(a => a.DaBan).First().HinhAnh);

        return View(vm);
    }

    // GET: /Home/CuaHang?danhMuc=1&q=ao&gia=duoi-200&size=M&sapXep=gia-tang&giamGia=true&trang=2
    public async Task<IActionResult> CuaHang(int? danhMuc, string? q, string? gia, string? size,
                                             string? sapXep, bool giamGia = false, int trang = 1)
    {
        var query = _db.SanPhams.AsNoTracking().Include(s => s.DanhMuc).AsQueryable();
        var danhMucs = await _db.DanhMucs.AsNoTracking().OrderBy(d => d.ThuTu).ToListAsync();
        var tieuDe = "Tất cả sản phẩm";

        if (danhMuc.HasValue)
        {
            query = query.Where(s => s.MaDanhMuc == danhMuc.Value);
            tieuDe = danhMucs.FirstOrDefault(d => d.MaDanhMuc == danhMuc)?.TenDanhMuc ?? tieuDe;
        }

        var tuKhoa = q?.Trim();
        if (!string.IsNullOrEmpty(tuKhoa))
        {
            query = query.Where(s => s.TenSanPham.Contains(tuKhoa) || (s.MauSac != null && s.MauSac.Contains(tuKhoa)));
            tieuDe = $"Kết quả cho “{tuKhoa}”";
        }

        if (giamGia)
        {
            query = query.Where(s => s.GiaGoc != null && s.GiaGoc > s.GiaBan);
            if (!danhMuc.HasValue && string.IsNullOrEmpty(tuKhoa)) tieuDe = "Đang giảm giá";
        }

        query = gia switch
        {
            "duoi-200" => query.Where(s => s.GiaBan < 200_000),
            "200-400" => query.Where(s => s.GiaBan >= 200_000 && s.GiaBan <= 400_000),
            "tren-400" => query.Where(s => s.GiaBan > 400_000),
            _ => query
        };

        if (!string.IsNullOrWhiteSpace(size))
        {
            var mau = "," + size.Trim() + ",";
            query = query.Where(s => s.KichCo != null && ("," + s.KichCo + ",").Contains(mau));
        }

        sapXep ??= "moi";
        query = sapXep switch
        {
            "ban-chay" => query.OrderByDescending(s => s.DaBan),
            "gia-tang" => query.OrderBy(s => s.GiaBan),
            "gia-giam" => query.OrderByDescending(s => s.GiaBan),
            _ => query.OrderByDescending(s => s.NgayTao).ThenByDescending(s => s.MaSanPham)
        };

        var tongSo = await query.CountAsync();
        var tongTrang = Math.Max(1, (int)Math.Ceiling(tongSo / (double)SoSanPhamMoiTrang));
        trang = Math.Clamp(trang, 1, tongTrang);

        // Danh sách size có trong shop để làm bộ lọc
        var tatCaSize = (await _db.SanPhams.AsNoTracking().Where(s => s.KichCo != null).Select(s => s.KichCo!).ToListAsync())
            .SelectMany(k => k.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Distinct()
            .OrderBy(k => Array.IndexOf(ThuTuSize, k) is var i && i >= 0 ? i : 100)
            .ThenBy(k => k)
            .ToList();

        var vm = new CuaHangViewModel
        {
            SanPhams = await query.Skip((trang - 1) * SoSanPhamMoiTrang).Take(SoSanPhamMoiTrang).ToListAsync(),
            DanhMucs = danhMucs,
            KichCos = tatCaSize,
            DanhMuc = danhMuc,
            Q = tuKhoa,
            Gia = gia,
            Size = size,
            SapXep = sapXep,
            GiamGia = giamGia,
            Trang = trang,
            TongTrang = tongTrang,
            TongSo = tongSo,
            TieuDe = tieuDe
        };
        return View(vm);
    }

    // GET: /Home/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var sanPham = await _db.SanPhams.AsNoTracking()
            .Include(s => s.DanhMuc)
            .FirstOrDefaultAsync(s => s.MaSanPham == id);

        if (sanPham == null) return NotFound();

        ViewBag.LienQuan = await _db.SanPhams.AsNoTracking()
            .Include(s => s.DanhMuc)
            .Where(s => s.MaDanhMuc == sanPham.MaDanhMuc && s.MaSanPham != id)
            .OrderByDescending(s => s.DaBan)
            .Take(4)
            .ToListAsync();

        return View(sanPham);
    }

    public IActionResult ChinhSach() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
