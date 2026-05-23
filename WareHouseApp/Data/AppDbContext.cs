using Microsoft.EntityFrameworkCore;
using WarehouseApp.Models;

namespace WarehouseApp.Data
{
    public class AppDbContext : DbContext
    {
        // ДОБАВЬТЕ ЭТОТ КОНСТРУКТОР:
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }

        // УДАЛИТЕ ИЛИ ЗАКОММЕНТИРУЙТЕ метод OnConfiguring:
        // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // {
        //     optionsBuilder.UseSqlite("Data Source=warehouse.db");
        // }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Уникальный индекс для SKU
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.SKU)
                .IsUnique();

            // Настройка каскадного удаления
            modelBuilder.Entity<Product>()
                .HasMany(p => p.StockMovements)
                .WithOne(s => s.Product)
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Добавляем начальные данные (пример)
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Электроника" },
                new Category { Id = 2, Name = "Мебель" },
                new Category { Id = 3, Name = "Канцелярия" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Ноутбук", SKU = "NB001", Quantity = 10, CategoryId = 1 },
                new Product { Id = 2, Name = "Мышь", SKU = "MS001", Quantity = 50, CategoryId = 1 },
                new Product { Id = 3, Name = "Стол", SKU = "TB001", Quantity = 5, CategoryId = 2 }
            );
        }
    }
}