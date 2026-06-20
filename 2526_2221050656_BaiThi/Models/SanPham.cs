using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore;
namespace _2526_2221050656_BaiThi.Models;
public class SanPham
{
    [Key]
    [Required(ErrorMessage ="Mã sản phẩm không được để trống")]
    public string MaSanPham { get; set; }
    [Required(ErrorMessage ="Tên sản phẩm không được để trống")]
    [StringLength(100)]
    public string TenSanPham { get; set; }
    public string MaNCC{ get; set; }
    [ForeignKey("MaNcc")]
    public NhaCungCap NhaCungCaps 
}