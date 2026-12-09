using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TiemDoTiHon.Models;

[Table("SanPham")]
public class SanPham : IValidatableObject
{
    [Key]
    public int MaSanPham { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Tên sản phẩm dài từ 2 đến 150 ký tự.")]
    [Display(Name = "Tên sản phẩm")]
    public string TenSanPham { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Mô tả tối đa 2000 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập giá bán.")]
    [Range(1000, 100_000_000, ErrorMessage = "Giá bán phải từ 1.000đ đến 100.000.000đ.")]
    [Column(TypeName = "decimal(18,0)")]
    [Display(Name = "Giá bán (đ)")]
    public decimal GiaBan { get; set; }

    [Range(1000, 100_000_000, ErrorMessage = "Giá gốc phải từ 1.000đ đến 100.000.000đ.")]
    [Column(TypeName = "decimal(18,0)")]
    [Display(Name = "Giá gốc (đ) – để trống nếu không giảm giá")]
    public decimal? GiaGoc { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập số lượng tồn.")]
    [Range(0, 100_000, ErrorMessage = "Số lượng tồn phải từ 0 đến 100.000.")]
    [Display(Name = "Số lượng tồn")]
    public int SoLuongTon { get; set; }

    [Display(Name = "Đã bán")]
    public int DaBan { get; set; }

    [StringLength(50)]
    [Display(Name = "Màu sắc")]
    public string? MauSac { get; set; }

    [StringLength(100)]
    [RegularExpression(@"^[^,]+(,[^,]+)*$", ErrorMessage = "Nhập các size cách nhau bởi dấu phẩy, ví dụ: S,M,L,XL")]
    [Display(Name = "Kích cỡ (cách nhau dấu phẩy)")]
    public string? KichCo { get; set; }

    [StringLength(100)]
    [Display(Name = "Chất liệu")]
    public string? ChatLieu { get; set; }

    [StringLength(300)]
    [Display(Name = "Đường dẫn hình ảnh")]
    public string? HinhAnh { get; set; }

    [Display(Name = "Sản phẩm nổi bật")]
    public bool NoiBat { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn danh mục.")]
    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục.")]
    [Display(Name = "Danh mục")]
    public int MaDanhMuc { get; set; }

    [Display(Name = "Ngày tạo")]
    public DateTime NgayTao { get; set; } = DateTime.Now;

    [ForeignKey(nameof(MaDanhMuc))]
    [ValidateNever]
    public DanhMuc? DanhMuc { get; set; }

    // ---------- Thuộc tính tính toán (không lưu CSDL) ----------
    [NotMapped]
    public bool DangGiamGia => GiaGoc.HasValue && GiaGoc.Value > GiaBan;

    [NotMapped]
    public int PhanTramGiam => DangGiamGia ? (int)Math.Round((1 - GiaBan / GiaGoc!.Value) * 100) : 0;

    [NotMapped]
    public bool HetHang => SoLuongTon <= 0;

    [NotMapped]
    public List<string> DanhSachKichCo =>
        string.IsNullOrWhiteSpace(KichCo)
            ? new List<string>()
            : KichCo.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (GiaGoc.HasValue && GiaGoc.Value < GiaBan)
            yield return new ValidationResult("Giá gốc phải lớn hơn hoặc bằng giá bán.", new[] { nameof(GiaGoc) });
    }
}
