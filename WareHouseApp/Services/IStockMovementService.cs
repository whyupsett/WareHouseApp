using System.Collections.Generic;
using System.Threading.Tasks;
using WarehouseApp.Models;

namespace WarehouseApp.Services
{
    public interface IStockMovementService
    {
        Task AddStockInAsync(int productId, int quantity, string comment);
        Task AddStockOutAsync(int productId, int quantity, string comment);
        Task<List<StockMovement>> GetMovementsByProductIdAsync(int productId);
        Task<int> GetCurrentStockAsync(int productId);
    }
}