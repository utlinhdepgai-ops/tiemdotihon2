using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiemDoTiHon.Data;

namespace TiemDoTiHon.ViewComponents;

/// <summary>Thanh menu danh mục trên đầu mọi trang (đọc từ CSDL).</summary>
public class MenuDanhMucViewComponent : ViewComponent
{
    private readonly TiemDoTiHonContext _db;

    public MenuDanhMucViewComponent(TiemDoTiHonContext db) => _db = db;

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var ds = await _db.DanhMucs.AsNoTracking().OrderBy(d => d.ThuTu).ToListAsync();
        return View(ds);
    }
}
