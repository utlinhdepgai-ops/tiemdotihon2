namespace TiemDoTiHon.Models;

/// <summary>Trang chủ kiểu shop thời trang: nhiều khu vực sản phẩm.</summary>
public class TrangChuViewModel
{
    public List<DanhMuc> DanhMucs { get; set; } = new();
    public List<SanPham> HangMoi { get; set; } = new();
    public List<SanPham> BanChay { get; set; } = new();
    public List<SanPham> GiamGia { get; set; } = new();
    public List<SanPham> NoiBat { get; set; } = new();
    /// <summary>Ảnh đại diện cho từng danh mục (lấy từ sản phẩm bán chạy nhất của danh mục).</summary>
    public Dictionary<int, string?> AnhDanhMuc { get; set; } = new();
}

/// <summary>Trang danh sách sản phẩm có bộ lọc + phân trang.</summary>
public class CuaHangViewModel
{
    public List<SanPham> SanPhams { get; set; } = new();
    public List<DanhMuc> DanhMucs { get; set; } = new();
    public List<string> KichCos { get; set; } = new();

    public int? DanhMuc { get; set; }
    public string? Q { get; set; }
    public string? Gia { get; set; }       // duoi-200 | 200-400 | tren-400
    public string? Size { get; set; }
    public string SapXep { get; set; } = "moi"; // moi | ban-chay | gia-tang | gia-giam
    public bool GiamGia { get; set; }

    public int Trang { get; set; } = 1;
    public int TongTrang { get; set; } = 1;
    public int TongSo { get; set; }

    public string TieuDe { get; set; } = "Tất cả sản phẩm";

    /// <summary>Tạo bộ tham số route giữ nguyên bộ lọc hiện tại, ghi đè một vài giá trị.</summary>
    public Dictionary<string, string> Route(
        int? danhMuc = -1, string? gia = "\0", string? size = "\0", string? sapXep = null, int trang = 1, bool? giamGia = null)
    {
        var d = new Dictionary<string, string>();
        var dm = danhMuc == -1 ? DanhMuc : danhMuc;
        if (dm.HasValue) d["danhMuc"] = dm.Value.ToString();
        if (!string.IsNullOrEmpty(Q)) d["q"] = Q;
        var g = gia == "\0" ? Gia : gia;
        if (!string.IsNullOrEmpty(g)) d["gia"] = g;
        var s = size == "\0" ? Size : size;
        if (!string.IsNullOrEmpty(s)) d["size"] = s;
        var sx = sapXep ?? SapXep;
        if (sx != "moi") d["sapXep"] = sx;
        if (giamGia ?? GiamGia) d["giamGia"] = "true";
        if (trang > 1) d["trang"] = trang.ToString();
        return d;
    }
}
