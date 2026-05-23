using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using WarehouseApp.Data;
using WarehouseApp.Models;
using WarehouseApp.Services;
using WarehouseApp.Views;

namespace WarehouseApp
{
    public partial class App : Application
    {
        private IServiceProvider _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite("Data Source=warehouse.db"));

            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IStockMovementService, StockMovementService>();
            services.AddTransient<MainWindow>();

            _serviceProvider = services.BuildServiceProvider();

            // Создание базы данных и добавление категорий
            using (var scope = _serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                context.Database.EnsureCreated();

                // ПРОВЕРКА И ДОБАВЛЕНИЕ КАТЕГОРИЙ
                if (!context.Categories.Any())
                {
                    System.Diagnostics.Debug.WriteLine("Добавляем категории в базу данных...");
                    context.Categories.AddRange(
                        new Category { Name = "Электроника" },
                        new Category { Name = "Мебель" },
                        new Category { Name = "Канцелярия" },
                        new Category { Name = "Одежда" },
                        new Category { Name = "Продукты" }
                    );
                    context.SaveChanges();
                    System.Diagnostics.Debug.WriteLine("Категории добавлены!");
                }
                else
                {
                    var count = context.Categories.Count();
                    System.Diagnostics.Debug.WriteLine($"В базе уже есть {count} категорий");
                    foreach (var cat in context.Categories)
                    {
                        System.Diagnostics.Debug.WriteLine($"- {cat.Name}");
                    }
                }


                var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
                mainWindow.Show();
            }
        }
    }
}