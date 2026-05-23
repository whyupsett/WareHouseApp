using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WarehouseApp.Data;
using WarehouseApp.Models;

namespace WarehouseApp.Services
{
    public class StockMovementService : IStockMovementService
    {
        private readonly AppDbContext _context;

        public StockMovementService(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddStockInAsync(int productId, int quantity, string comment)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                throw new Exception("Товар не найден");

            if (quantity <= 0)
                throw new Exception("Количество должно быть больше 0");

            // Обновляем остаток
            product.Quantity += quantity;

            // Создаем запись о движении
            var movement = new StockMovement
            {
                ProductId = productId,
                Type = "In",
                Quantity = quantity,
                Date = DateTime.Now,
                Comment = comment ?? "Приход товара"
            };

            _context.StockMovements.Add(movement);
            await _context.SaveChangesAsync();
        }

        public async Task AddStockOutAsync(int productId, int quantity, string comment)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                throw new Exception("Товар не найден");

            if (quantity <= 0)
                throw new Exception("Количество должно быть больше 0");

            if (product.Quantity < quantity)
                throw new Exception($"Недостаточно товара на складе. Доступно: {product.Quantity}");

            // Обновляем остаток
            product.Quantity -= quantity;

            // Создаем запись о движении
            var movement = new StockMovement
            {
                ProductId = productId,
                Type = "Out",
                Quantity = quantity,
                Date = DateTime.Now,
                Comment = comment ?? "Расход товара"
            };

            _context.StockMovements.Add(movement);
            await _context.SaveChangesAsync();
        }

        public async Task<List<StockMovement>> GetMovementsByProductIdAsync(int productId)
        {
            return await _context.StockMovements
                .Where(m => m.ProductId == productId)
                .OrderByDescending(m => m.Date)
                .ToListAsync();
        }

        public async Task<int> GetCurrentStockAsync(int productId)
        {
            var product = await _context.Products.FindAsync(productId);
            return product?.Quantity ?? 0;
        }
    }
}