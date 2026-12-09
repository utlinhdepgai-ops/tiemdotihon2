using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TiemDoTiHon.Data;
using TiemDoTiHon.Models;

namespace TiemDoTiHon.Controllers;

/// <summary>Quản lý sản phẩm – chỉ quản trị viên đã đăng nhập mới truy cập được.</summary>
[Authorize(Roles = VaiTroNguoiDung.Admin)]
public class QuanLySanPhamController : Controller
{
    private static readonly string[] DuoiAnhHopLe = [".jpg", ".jpeg", ".png", ".gif", ".webp"];
    private const long KichThuocAnhToiDa = 2 * 1024 * 1024; // 2 MB

    private readonly TiemDoTiHonContext _db;
    private readonly IWebHostEnvironment _env;

    public QuanLySanPhamController(TiemDoTiHonContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    // GET: /QuanLySanPham
    public async Task<IActionResult> Index()
    {
        var ds = await _db.SanPhams.AsNoTracking()
            .Include(s => s.DanhMuc)
            .OrderByDescending(s => s.MaSanPham)
            .ToListAsync();
        return View(ds);
    }

    // GET: /QuanLySanPham/Create
    public async Task<IActionResult> Create()
    {
        await NapDanhSachDanhMuc();
        return View(new SanPham());
    }

    // POST: /QuanLySanPham/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("TenSanPham,MoTa,GiaBan,GiaGoc,SoLuongTon,MauSac,KichCo,ChatLieu,HinhAnh,NoiBat,MaDanhMuc")] SanPham sanPham,
        IFormFile? anhTaiLen)
    {
        await KiemTraDanhMuc(sanPham.MaDanhMuc);
        var duongDanAnh = await LuuAnhTaiLen(anhTaiLen);

        if (!ModelState.IsValid)
        {
            await NapDanhSachDanhMuc(sanPham.MaDanhMuc);
            return View(sanPham);
        }

        if (duongDanAnh != null) sanPham.HinhAnh = duongDanAnh;
        sanPham.KichCo = ChuanHoaSize(sanPham.KichCo);
        sanPham.NgayTao = DateTime.Now;

        _db.SanPhams.Add(sanPham);
        await _db.SaveChangesAsync();

        TempData["ThongBao"] = $"Đã thêm sản phẩm \"{sanPham.TenSanPham}\".";
        return RedirectToAction(nameof(Index));
    }

    // GET: /QuanLySanPham/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var sanPham = await _db.SanPhams.FindAsync(id);
        if (sanPham == null) return NotFound();

        await NapDanhSachDanhMuc(sanPham.MaDanhMuc);
        return View(sanPham);
    }

    // POST: /QuanLySanPham/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("MaSanPham,TenSanPham,MoTa,GiaBan,GiaGoc,SoLuongTon,MauSac,KichCo,ChatLieu,HinhAnh,NoiBat,MaDanhMuc")] SanPham input,
        IFormFile? anhTaiLen)
    {
        if (id != input.MaSanPham) return BadRequest();

        var sanPham = await _db.SanPhams.FindAsync(id);
        if (sanPham == null) return NotFound();

        await KiemTraDanhMuc(input.MaDanhMuc);
        var duongDanAnh = await LuuAnhTaiLen(anhTaiLen);

        if (!ModelState.IsValid)
        {
            await NapDanhSachDanhMuc(input.MaDanhMuc);
            return View(input);
        }

        // Chỉ cập nhật các trường được phép sửa (giữ nguyên ngày tạo)
        sanPham.TenSanPham = input.TenSanPham;
        sanPham.MoTa = input.MoTa;
        sanPham.GiaBan = input.GiaBan;
        sanPham.GiaGoc = input.GiaGoc;
        sanPham.SoLuongTon = input.SoLuongTon;
        sanPham.MauSac = input.MauSac;
        sanPham.KichCo = ChuanHoaSize(input.KichCo);
        sanPham.ChatLieu = input.ChatLieu;
        sanPham.NoiBat = input.NoiBat;
        sanPham.MaDanhMuc = input.MaDanhMuc;
        sanPham.HinhAnh = duongDanAnh ?? input.HinhAnh;

        await _db.SaveChangesAsync();

        TempData["ThongBao"] = $"Đã cập nhật sản phẩm \"{sanPham.TenSanPham}\".";
        return RedirectToAction(nameof(Index));
    }

    // GET: /QuanLySanPham/Delete/5  (trang xác nhận)
    public async Task<IActionResult> Delete(int id)
    {
        var sanPham = await _db.SanPhams.AsNoTracking()
            .Include(s => s.DanhMuc)
            .FirstOrDefaultAsync(s => s.MaSanPham == id);
        if (sanPham == null) return NotFound();
        return View(sanPham);
    }

    // POST: /QuanLySanPham/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var sanPham = await _db.SanPhams.FindAsync(id);
        if (sanPham == null) return NotFound();

        _db.SanPhams.Remove(sanPham);
        await _db.SaveChangesAsync();

        TempData["ThongBao"] = $"Đã xóa sản phẩm \"{sanPham.TenSanPham}\".";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Hàm hỗ trợ ----------
    /// <summary>" s, m ,L " -> "S,M,L"</summary>
    private static string? ChuanHoaSize(string? kichCo)
    {
        if (string.IsNullOrWhiteSpace(kichCo)) return null;
        var ds = kichCo.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                       .Select(s => s.Length <= 4 ? s.ToUpperInvariant() : s)
                       .Distinct();
        return string.Join(",", ds);
    }

    private async Task NapDanhSachDanhMuc(int? chon = null)
    {
        var ds = await _db.DanhMucs.AsNoTracking().OrderBy(d => d.MaDanhMuc).ToListAsync();
        ViewBag.DanhMucs = new SelectList(ds, nameof(DanhMuc.MaDanhMuc), nameof(DanhMuc.TenDanhMuc), chon);
    }

    private async Task KiemTraDanhMuc(int maDanhMuc)
    {
        if (maDanhMuc > 0 && !await _db.DanhMucs.AnyAsync(d => d.MaDanhMuc == maDanhMuc))
            ModelState.AddModelError(nameof(SanPham.MaDanhMuc), "Danh mục không tồn tại.");
    }

    /// <summary>Lưu ảnh tải lên vào wwwroot/uploads, trả về đường dẫn web hoặc null nếu không có ảnh.</summary>
    private async Task<string?> LuuAnhTaiLen(IFormFile? file)
    {
        if (file == null || file.Length == 0) return null;

        var duoi = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!DuoiAnhHopLe.Contains(duoi))
        {
            ModelState.AddModelError("anhTaiLen", "Chỉ nhận ảnh .jpg, .jpeg, .png, .gif hoặc .webp.");
            return null;
        }
        if (file.Length > KichThuocAnhToiDa)
        {
            ModelState.AddModelError("anhTaiLen", "Ảnh tối đa 2 MB.");
            return null;
        }
        if (!ModelState.IsValid) return null; // không lưu file nếu biểu mẫu còn lỗi

        var thuMuc = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(thuMuc);
        var tenFile = $"{Guid.NewGuid():N}{duoi}";
        await using var stream = System.IO.File.Create(Path.Combine(thuMuc, tenFile));
        await file.CopyToAsync(stream);
        return $"/uploads/{tenFile}";
    }
}
