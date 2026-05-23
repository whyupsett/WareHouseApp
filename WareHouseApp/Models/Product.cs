using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseApp.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required]
        [MaxLength(50)]
        public string SKU { get; set; }  // Уникальный артикул

        [Required]
        public int Quantity { get; set; }  // Текущий остаток

        [ForeignKey("Category")]
        public int CategoryId { get; set; }

        // Навигационные свойства
        public virtual Category Category { get; set; }
        public virtual ICollection<StockMovement> StockMovements { get; set; }

        public Product()
        {
            StockMovements = new List<StockMovement>();
        }
    }
}