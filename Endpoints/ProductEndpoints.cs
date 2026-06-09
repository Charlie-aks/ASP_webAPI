using Microsoft.EntityFrameworkCore;
using Day3_WebApi.Data;
using Day3_WebApi.Models;
using MiniValidation;

namespace Day3_WebApi.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products");

        group.MapGet("/", GetAllProducts);
        group.MapGet("/{id}", GetProductById);
        
        // Endpoint dùng để test Global Exception Handler
        group.MapGet("/error-test", () => {
            throw new Exception("Đây là một lỗi mô phỏng (Simulated Error) từ hệ thống!");
        });
        
        // Cần đăng nhập để Thêm, Sửa, Xóa
        group.MapPost("/", CreateProduct).RequireAuthorization();
        group.MapPut("/{id}", UpdateProduct).RequireAuthorization();
        
        // Nâng cao: Chỉ Admin mới được Xóa
        group.MapDelete("/{id}", DeleteProduct).RequireAuthorization(policy => policy.RequireRole("Admin"));
    }

    // 1. GET: Lấy danh sách sản phẩm (có hỗ trợ phân trang và tìm kiếm)
    private static async Task<IResult> GetAllProducts(
        AppDbContext db, 
        string? search, 
        int page = 1, 
        int pageSize = 10)
    {
        var query = db.Products.AsQueryable();

        // Tìm kiếm theo tên
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.Name.ToLower().Contains(search.ToLower()));
        }

        // Tính tổng số lượng
        var totalCount = await query.CountAsync();

        // Lấy dữ liệu phân trang, kèm theo thông tin Danh mục (JOIN bảng Category)
        var products = await query
            .Include(p => p.Category)
            .OrderByDescending(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = new PagedResult<Product>
        {
            Items = products,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };

        return Results.Ok(result);
    }

    // 2. GET: Lấy chi tiết
    private static async Task<IResult> GetProductById(int id, AppDbContext db)
    {
        var product = await db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
        return product != null ? Results.Ok(product) : Results.NotFound(new { Message = "Không tìm thấy sản phẩm" });
    }

    // 3. POST: Thêm mới (sử dụng DTO và Validation)
    private static async Task<IResult> CreateProduct(ProductCreateDto dto, AppDbContext db)
    {
        // Kiểm tra tính hợp lệ của dữ liệu (Validation)
        if (!MiniValidator.TryValidate(dto, out var errors))
        {
            return Results.ValidationProblem(errors);
        }

        // Kiểm tra Danh mục có tồn tại không
        if (!await db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
        {
            return Results.BadRequest(new { Message = "Danh mục không tồn tại" });
        }

        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Description = dto.Description,
            CategoryId = dto.CategoryId
        };

        db.Products.Add(product);
        await db.SaveChangesAsync();

        return Results.Created($"/api/products/{product.Id}", product);
    }

    // 4. PUT: Cập nhật
    private static async Task<IResult> UpdateProduct(int id, ProductUpdateDto dto, AppDbContext db)
    {
        if (!MiniValidator.TryValidate(dto, out var errors))
        {
            return Results.ValidationProblem(errors);
        }

        if (!await db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
        {
            return Results.BadRequest(new { Message = "Danh mục không tồn tại" });
        }

        var product = await db.Products.FindAsync(id);
        if (product == null)
        {
            return Results.NotFound(new { Message = "Không tìm thấy sản phẩm để cập nhật" });
        }

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Description = dto.Description;
        product.CategoryId = dto.CategoryId;

        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    // 5. DELETE: Xóa
    private static async Task<IResult> DeleteProduct(int id, AppDbContext db)
    {
        var product = await db.Products.FindAsync(id);
        if (product == null)
        {
            return Results.NotFound(new { Message = "Không tìm thấy sản phẩm để xóa" });
        }

        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }
}
