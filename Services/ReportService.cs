using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseApp.Models;

namespace WarehouseApp.Services
{
    public class ReportService
    {
        private readonly ProductService _productService;
        private readonly OperationService _operationService;

        public ReportService(ProductService productService, OperationService operationService)
        {
            _productService = productService;
            _operationService = operationService;
        }

        public void ShowLowStockReport()
        {
            var lowStock = _productService.GetLowStockProducts();
            Console.WriteLine("\n=== ТОВАРЫ С НИЗКИМ ОСТАТКОМ ===");
            if (!lowStock.Any())
            {
                Console.WriteLine("Все товары в достаточном количестве.");
                return;
            }

            Console.WriteLine($"{"ID",-4} | {"Название",-25} | {"Остаток",-10} | {"Мин. остаток",-12}");
            Console.WriteLine(new string('-', 60));
            foreach (var p in lowStock)
            {
                Console.WriteLine($"{p.Id,-4} | {p.Name,-25} | {p.Quantity,-10} | {p.MinStock,-12}");
            }
        }

        public void ShowTotalWarehouseValue()
        {
            decimal total = _productService.Products.Sum(p => p.Quantity * p.Price);
            Console.WriteLine($"\n=== ОБЩАЯ СТОИМОСТЬ СКЛАДА ===");
            Console.WriteLine($"Общая стоимость всех товаров: {total:C}");
        }

        public void ShowFullWarehouseReport()
        {
            Console.WriteLine("\n=== ПОЛНЫЙ ОТЧЁТ О СОСТОЯНИИ СКЛАДА ===");
            Console.WriteLine($"Всего наименований товаров: {_productService.Products.Count}");
            Console.WriteLine($"Всего операций: {_operationService.Operations.Count}");
            
            decimal totalValue = _productService.Products.Sum(p => p.Quantity * p.Price);
            Console.WriteLine($"Общая стоимость склада: {totalValue:C}");

            var lowStock = _productService.GetLowStockProducts();
            Console.WriteLine($"Товаров с низким остатком: {lowStock.Count}");
            
            if (lowStock.Any())
            {
                Console.WriteLine("\nТребуется пополнение:");
                foreach (var p in lowStock)
                {
                    Console.WriteLine($" - {p.Name} (остаток {p.Quantity}, минимум {p.MinStock})");
                }
            }
        }

        public void ShowOperationHistory()
        {
            Console.WriteLine("\n=== ИСТОРИЯ СКЛАДСКИХ ОПЕРАЦИЙ ===");
            var ops = _operationService.Operations;
            if (!ops.Any())
            {
                Console.WriteLine("Операций пока нет.");
                return;
            }

            foreach (var op in ops.OrderByDescending(o => o.Date))
            {
                Console.WriteLine(op);
            }
        }


    }


    
}