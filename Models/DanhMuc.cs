using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiemDoTiHon.Models;

[Table("DanhMuc")]
public class DanhMuc
{
    [Key]
    public int MaDanhMuc { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
    [StringLength(100)]
    [Display(Name = "Tên danh mục")]
    public string TenDanhMuc { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Display(Name = "Thứ tự")]
    public int ThuTu { get; set; }

    // Quan hệ một-nhiều: một danh mục có nhiều sản phẩm
    public ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
