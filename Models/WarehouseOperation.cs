using System;

namespace WarehouseApp.Models
{
    public class WarehouseOperation
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public OperationType Type { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string Reason { get; set; } = string.Empty;

        public override string ToString()
        {
            string typeText = Type == OperationType.Income ? "Поступление" : "Списание";
            return $"{Id,-4} | {Date:dd.MM.yyyy HH:mm} | {typeText,-12} | {ProductName,-20} | {Quantity,-5} | {Reason}";
        }


    }
    


}