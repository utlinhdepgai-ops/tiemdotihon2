using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemDoTiHon.Data;
using TiemDoTiHon.Helpers;
using TiemDoTiHon.Models;
//nsihdiwswdjkscn
namespace TiemDoTiHon.Controllers;

/// <summary>Đăng ký, đăng nhập, đăng xuất và trang từ chối truy cập.</summary>
public class AccountController : Controller
{
    private readonly TiemDoTiHonContext _db;

    public AccountController(TiemDoTiHonContext db) => _db = db;

    // ---------- ĐĂNG KÝ ----------
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new DangKyViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(DangKyViewModel model)
    {
        // Kiểm tra điền đủ thông tin + mật khẩu khớp (DataAnnotations: Required, Compare)
        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim().ToLowerInvariant();

        // Kiểm tra trùng email
        if (await _db.NguoiDungs.AnyAsync(u => u.Email == email))
        {
            ModelState.AddModelError(nameof(model.Email), "Email này đã được đăng ký. Vui lòng dùng email khác hoặc đăng nhập.");
            return View(model);
        }

        var nguoiDung = new NguoiDung
        {
            HoTen = model.HoTen.Trim(),
            Email = email,
            MatKhauHash = PasswordHasher.Hash(model.MatKhau), // băm trước khi lưu
            VaiTro = VaiTroNguoiDung.KhachHang,              // mặc định là khách hàng
            NgayTao = DateTime.Now
        };
        _db.NguoiDungs.Add(nguoiDung);
        await _db.SaveChangesAsync();

        TempData["ThongBao"] = "Đăng ký thành công! Mời bạn đăng nhập để ghé tiệm nhé.";
        return RedirectToAction(nameof(Login));
    }

    // ---------- ĐĂNG NHẬP ----------
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new DangNhapViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(DangNhapViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim().ToLowerInvariant();
        var nguoiDung = await _db.NguoiDungs.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);

        // Băm mật khẩu nhập vào (cùng muối) rồi đối chiếu với giá trị băm trong CSDL
        if (nguoiDung == null || !PasswordHasher.Verify(model.MatKhau, nguoiDung.MatKhauHash))
        {
            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
            return View(model);
        }

        // Thông tin định danh kèm vai trò
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, nguoiDung.MaNguoiDung.ToString()),
            new(ClaimTypes.Name, nguoiDung.HoTen),
            new(ClaimTypes.Email, nguoiDung.Email),
            new(ClaimTypes.Role, nguoiDung.VaiTro)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = model.GhiNho });

        TempData["ThongBao"] = $"Chào mừng {nguoiDung.HoTen} quay lại Tiệm Đồ Tí Hon!";

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return LocalRedirect(model.ReturnUrl);

        return nguoiDung.VaiTro == VaiTroNguoiDung.Admin
            ? RedirectToAction("Index", "QuanTri")
            : RedirectToAction("Index", "Home");
    }

    // ---------- ĐĂNG XUẤT ----------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["ThongBao"] = "Bạn đã đăng xuất. Hẹn gặp lại ở làng nấm xanh!";
        return RedirectToAction("Index", "Home");
    }

    // ---------- TỪ CHỐI TRUY CẬP ----------
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }
}
