using System.Globalization;

namespace TiemDoTiHon.Helpers;

public static class Format
{
    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

    /// <summary>189000 -> "189.000đ"</summary>
    public static string Tien(decimal soTien) => soTien.ToString("#,##0", Vi) + "đ";

    /// <summary>Ảnh sản phẩm, có ảnh thay thế khi trống.</summary>
    public static string Anh(string? duongDan) =>
        string.IsNullOrWhiteSpace(duongDan) ? "/images/no-image.svg" : duongDan;

    /// <summary>Cắt ngắn mô tả cho thẻ sản phẩm.</summary>
    public static string RutGon(string? text, int doDai = 90)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        return text.Length <= doDai ? text : text[..doDai].TrimEnd() + "…";
    }
}
