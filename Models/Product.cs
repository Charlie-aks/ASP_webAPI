namespace Day3_WebApi.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;

    // Foreign Key liên kết với bảng Category
    public int CategoryId { get; set; }
    
    // Navigation property: Sản phẩm thuộc về 1 danh mục
    public Category? Category { get; set; }
}
