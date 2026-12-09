using Microsoft.EntityFrameworkCore;
using TiemDoTiHon.Data;
using TiemDoTiHon.Models;

namespace TiemDoTiHon.Services;

public static class KhoHang
{
    /// <summary>Trả lại số lượng vào kho khi đơn bị hủy (chưa gọi SaveChanges).</summary>
    public static async Task HoanKho(TiemDoTiHonContext db, DonHang don)
    {
        var ids = don.ChiTiets.Where(c => c.MaSanPham.HasValue).Select(c => c.MaSanPham!.Value).Distinct().ToList();
        var kho = await db.SanPhams.Where(s => ids.Contains(s.MaSanPham)).ToDictionaryAsync(s => s.MaSanPham);

        foreach (var ct in don.ChiTiets)
        {
            if (ct.MaSanPham is int ma && kho.TryGetValue(ma, out var sp))
            {
                sp.SoLuongTon += ct.SoLuong;
                sp.DaBan = Math.Max(0, sp.DaBan - ct.SoLuong);
            }
        }
    }
}
