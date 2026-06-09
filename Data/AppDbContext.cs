using Microsoft.EntityFrameworkCore;
using Day3_WebApi.Models;

namespace Day3_WebApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Khai báo quan hệ: 1 Category - Nhiều Product
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        // Seed 2 Danh mục mặc định
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Điện tử" },
            new Category { Id = 2, Name = "Đồ gia dụng" }
        );

        // Seed 1 tài khoản Admin mặc định (Mật khẩu: Admin@123 -> đã băm đơn giản)
        // Lưu ý: Trong thực tế nên dùng thư viện mã hóa mạnh như BCrypt/Argon2
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = 1,
            Username = "admin",
            PasswordHash = "admin123", // Code minh họa, ở AuthEndpoints sẽ so sánh đơn giản
            Role = "Admin"
        });
    }
}
