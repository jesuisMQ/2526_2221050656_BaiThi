using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore;
namespace _2526_2221050656_BaiThi.Models;
public class SanPham
{
    public string MaSanPham { get; set; }
    public string TenSanPham { get; set; }
    public string MaNCC{ get; set; }
    [ForeignKey("MaNcc")]
    public NhaCungCap NhaCungCaps 
}