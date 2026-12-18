using System;

namespace WarehouseApp.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Article { get; set; } = string.Empty;
        public string Unit { get; set; } = "шт";
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public int MinStock { get; set; } = 5;
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"{Id,-4} | {Name,-20} | {Article,-12} | {Quantity,-6} {Unit,-4} | {Price,10:C} | Мин: {MinStock}";
        }





    }




}