using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.WebEncoders;
using Microsoft.EntityFrameworkCore;
using TiemDoTiHon.Data;
using TiemDoTiHon.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Giữ nguyên chữ tiếng Việt trong HTML (không đổi thành &#x...;)
builder.Services.Configure<WebEncoderOptions>(o =>
    o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

// Ngữ cảnh CSDL dùng chuỗi kết nối "TiemDoTiHonDB" trong appsettings.json
builder.Services.AddDbContext<TiemDoTiHonContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TiemDoTiHonDB")));

// Xác thực bằng cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";              // chưa đăng nhập -> chuyển tới đây
        options.AccessDeniedPath = "/Account/AccessDenied"; // không đủ quyền -> chuyển tới đây
        options.LogoutPath = "/Account/Logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.Name = "TiemDoTiHon.Auth";
        options.Cookie.HttpOnly = true;
    });

builder.Services.AddAuthorization();

// Giỏ hàng lưu trong Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(2);
    options.Cookie.Name = "TiemDoTiHon.GioHang";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<GioHangService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();      // phục vụ cả ảnh tải lên lúc chạy (wwwroot/uploads)
app.UseRouting();
app.UseSession();

app.UseAuthentication();   // phải đứng trước UseAuthorization
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
