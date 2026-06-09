using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Day3_WebApi.Models;

public class Category
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    // Navigation property: Một danh mục có nhiều sản phẩm
    // Sử dụng JsonIgnore nếu không muốn khi gọi Category nó trả luôn cả danh sách Product khổng lồ
    // Hoặc xử lý IgnoreCycles ở Program.cs
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
