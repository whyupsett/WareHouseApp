using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseApp.Models
{
    public class StockMovement
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }

        [Required]
        [MaxLength(10)]
        public string Type { get; set; }  // "In" (приход) или "Out" (расход)

        [Required]
        public int Quantity { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [MaxLength(500)]
        public string Comment { get; set; }

        // Навигационное свойство
        public virtual Product Product { get; set; }
    }
}