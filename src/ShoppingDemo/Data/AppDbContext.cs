using Microsoft.EntityFrameworkCore;
using ShoppingDemo.Models;

namespace ShoppingDemo.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 同一台購物車內，同一個商品只會有一筆明細（再加入就累加數量）
        modelBuilder.Entity<CartItem>()
            .HasIndex(i => new { i.CartId, i.ProductId })
            .IsUnique();

        // 刪除購物車 → 一併刪除明細；刪除商品 → 一併從購物車移除
        modelBuilder.Entity<Cart>()
            .HasMany(c => c.Items).WithOne(i => i.Cart!)
            .HasForeignKey(i => i.CartId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<CartItem>()
            .HasOne(i => i.Product).WithMany()
            .HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Cascade);

        // 刪除商品不影響歷史訂單：OrderItem.ProductId 設為 NULL，名稱與單價是快照
        modelBuilder.Entity<Order>()
            .HasMany(o => o.Items).WithOne(i => i.Order!)
            .HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Product).WithMany()
            .HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.SetNull);

        // 種子資料（包含在 Migration 內，執行 dotnet ef database update 時寫入）
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "無線藍牙耳機", Category = "3C 配件", Price = 1290, Stock = 50, Description = "藍牙 5.3，單次續航 8 小時，附充電盒。" },
            new Product { Id = 2, Name = "機械式鍵盤（青軸）", Category = "3C 配件", Price = 2490, Stock = 30, Description = "87 鍵無數字區，適合桌面空間有限的使用者。" },
            new Product { Id = 3, Name = "USB-C 65W 快速充電器", Category = "3C 配件", Price = 890, Stock = 80, Description = "可同時為筆電與手機快充，體積輕巧。" },
            new Product { Id = 4, Name = "不鏽鋼保溫杯 500ml", Category = "居家生活", Price = 590, Stock = 100, Description = "雙層真空，保冷 24 小時、保溫 12 小時。" },
            new Product { Id = 5, Name = "北歐風陶瓷馬克杯", Category = "居家生活", Price = 320, Stock = 60, Description = "霧面釉色，容量 350ml，可微波、可洗碗機。" },
            new Product { Id = 6, Name = "香氛蠟燭（雪松與柑橘）", Category = "居家生活", Price = 450, Stock = 40, Description = "天然大豆蠟，燃燒時間約 40 小時。" },
            new Product { Id = 7, Name = "台灣高山烏龍茶 150g", Category = "美食伴手禮", Price = 680, Stock = 70, Description = "海拔 1,200 公尺茶園，花香明顯、回甘。" },
            new Product { Id = 8, Name = "手工鳳梨酥禮盒（8 入）", Category = "美食伴手禮", Price = 520, Stock = 45, Description = "土鳳梨內餡，奶香酥皮，送禮自用兩相宜。" },
            new Product { Id = 9, Name = "純棉短袖 T 恤", Category = "服飾配件", Price = 390, Stock = 120, Description = "台灣製，240 克重磅純棉，共有多種尺寸。" },
            new Product { Id = 10, Name = "防潑水輕量後背包", Category = "服飾配件", Price = 1180, Stock = 35, Description = "容量 20 公升，可放 15 吋筆電。" }
        );
    }
}
