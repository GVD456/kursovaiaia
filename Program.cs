using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WarehouseApp.Models;
using WarehouseApp.Services;
using WarehouseApp.Storage;

namespace WarehouseApp
{
        class Program
    {
        private static ProductService _productService = new ProductService();
        private static OperationService _operationService = new OperationService();
        private static ReportService _reportService = new ReportService(_productService, _operationService);
        
        private static readonly string DataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
        private static readonly string ProductsFile = Path.Combine(DataDir, "products.json");
        private static readonly string OperationsFile = Path.Combine(DataDir, "operations.json");

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            LoadData();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ СКЛАДОМ ===");
                Console.WriteLine("1. Управление товарами");
                Console.WriteLine("2. Складские операции (поступление/списание)");
                Console.WriteLine("3. Отчёты и контроль остатков");
                Console.WriteLine("4. Поиск товаров");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите пункт: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": ProductsMenu(); break;
                    case "2": OperationsMenu(); break;
                    case "3": ReportsMenu(); break;
                    case "4": SearchMenu(); break;
                    case "0": 
                        SaveData();
                        Console.WriteLine("Данные сохранены. До свидания!");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void LoadData()
        {
            var products = JsonStorage.Load<List<Product>>(ProductsFile);
            if (products != null)
                _productService.LoadProducts(products);

            var operations = JsonStorage.Load<List<WarehouseOperation>>(OperationsFile);
            if (operations != null)
                _operationService.LoadOperations(operations);
        }



        static void SaveData()
        {
            // если нет папки Data
            Directory.CreateDirectory(DataDir);
            
            JsonStorage.Save(_productService.Products.ToList(), ProductsFile);
            JsonStorage.Save(_operationService.Operations.ToList(), OperationsFile);
        }


        static void ProductsMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== УПРАВЛЕНИЕ ТОВАРАМИ ===");
                Console.WriteLine("1. Показать все товары");
                Console.WriteLine("2. Добавить товар");
                Console.WriteLine("3. Редактировать товар");
                Console.WriteLine("4. Удалить товар");
                Console.WriteLine("0. Назад");
                Console.Write("\nВыберите действие: ");

                switch (Console.ReadLine())
                {
                    case "1": ShowAllProducts(); break;
                    case "2": AddProduct(); break;
                    case "3": EditProduct(); break;
                    case "4": DeleteProduct(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор."); Console.ReadKey(); break;
                }
            }
        }

        static void ShowAllProducts()
        {
            Console.Clear();
            Console.WriteLine("=== СПИСОК ТОВАРОВ ===");
            var products = _productService.Products;
            if (!products.Any())
            {
                Console.WriteLine("Товаров нет.");
            }
            else
            {
                Console.WriteLine($"{"ID",-4} | {"Название",-20} | {"Артикул",-12} | {"Кол-во",-8} | {"Цена",10} | {"Мин.остаток",-12}");
                Console.WriteLine(new string('-', 85));
                foreach (var p in products)
                {
                    Console.WriteLine($"{p.Id,-4} | {p.Name,-20} | {p.Article,-12} | {p.Quantity,-6} {p.Unit,-4} | {p.Price,10:C} | {p.MinStock,-12}");
                }
            }
            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }

        static void AddProduct()
        {
            Console.Clear();
            Console.WriteLine("=== ДОБАВЛЕНИЕ ТОВАРА ===");
            try
            {
                Console.Write("Название: ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Артикул: ");
                string article = Console.ReadLine() ?? "";

                Console.Write("Единица измерения (по умолчанию 'шт'): ");
                string unit = Console.ReadLine() ?? "шт";

                Console.Write("Количество: ");
                if (!int.TryParse(Console.ReadLine(), out int quantity)) throw new FormatException("Неверное количество.");

                Console.Write("Цена: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal price)) throw new FormatException("Неверная цена.");

                Console.Write("Минимальный остаток (по умолчанию 5): ");
                string minStockInput = Console.ReadLine() ?? "5";
                if (!int.TryParse(minStockInput, out int minStock)) minStock = 5;

                var product = _productService.Add(name, article, unit, quantity, price, minStock);
                Console.WriteLine($"Товар '{product.Name}' успешно добавлен (ID: {product.Id}).");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void EditProduct()
        {
            Console.Clear();
            Console.WriteLine("=== РЕДАКТИРОВАНИЕ ТОВАРА ===");
            Console.Write("Введите ID товара: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Неверный ID."); Console.ReadKey(); return; }

            var product = _productService.GetById(id);
            if (product == null) { Console.WriteLine("Товар не найден."); Console.ReadKey(); return; }

            Console.WriteLine($"Текущее название: {product.Name}. Новое (Enter - оставить): ");
            string? newName = Console.ReadLine();

            Console.WriteLine($"Текущая цена: {product.Price}. Новая (Enter - оставить): ");
            string? priceInput = Console.ReadLine();
            decimal newPrice = product.Price;
            if (!string.IsNullOrWhiteSpace(priceInput) && decimal.TryParse(priceInput, out decimal p)) newPrice = p;

            Console.WriteLine($"Текущий мин. остаток: {product.MinStock}. Новый (Enter - оставить): ");
            string? minStockInput = Console.ReadLine();
            int newMinStock = product.MinStock;
            if (!string.IsNullOrWhiteSpace(minStockInput) && int.TryParse(minStockInput, out int m)) newMinStock = m;

            try
            {
                _productService.Update(id, string.IsNullOrWhiteSpace(newName) ? product.Name : newName, newPrice, newMinStock);
                Console.WriteLine("Товар обновлён.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }

        static void DeleteProduct()
        {
            Console.Clear();
            Console.WriteLine("=== УДАЛЕНИЕ ТОВАРА ===");
            Console.Write("Введите ID товара: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Неверный ID."); Console.ReadKey(); return; }

            try
            {
                _productService.Delete(id);
                Console.WriteLine("Товар удалён.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }

        static void OperationsMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== СКЛАДСКИЕ ОПЕРАЦИИ ===");
                Console.WriteLine("1. Оформить поступление");
                Console.WriteLine("2. Оформить списание");
                Console.WriteLine("3. История операций");
                Console.WriteLine("0. Назад");
                Console.Write("\nВыберите действие: ");

                switch (Console.ReadLine())
                {
                    case "1": RegisterOperation(OperationType.Income); break;
                    case "2": RegisterOperation(OperationType.Expense); break;
                    case "3": ShowHistory(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор."); Console.ReadKey(); break;
                }
            }
        }

        static void RegisterOperation(OperationType type)
        {
            Console.Clear();
            Console.WriteLine(type == OperationType.Income ? "=== ПОСТУПЛЕНИЕ ===" : "=== СПИСАНИЕ ===");
            Console.Write("Введите ID товара: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("Неверный ID."); Console.ReadKey(); return; }

            var product = _productService.GetById(id);
            if (product == null) { Console.WriteLine("Товар не найден."); Console.ReadKey(); return; }

            Console.Write("Количество: ");
            if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0) { Console.WriteLine("Неверное количество."); Console.ReadKey(); return; }

            Console.Write("Причина/Комментарий: ");
            string reason = Console.ReadLine() ?? "";

            try
            {
                if (type == OperationType.Expense && product.Quantity < qty)
                    throw new InvalidOperationException("Недостаточно товара на складе для списания.");

                _productService.ChangeQuantity(id, type == OperationType.Income ? qty : -qty);
                _operationService.RegisterOperation(product, type, qty, reason);
                Console.WriteLine("Операция зарегистрирована.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            Console.ReadKey();
        }

        static void ShowHistory()
        {
            Console.Clear();
            Console.WriteLine("=== ИСТОРИЯ ОПЕРАЦИЙ ===");
            var ops = _operationService.Operations;
            if (!ops.Any())
            {
                Console.WriteLine("Операций пока нет.");
            }
            else
            {
                foreach (var op in ops)
                {
                    Console.WriteLine(op);
                }
            }
            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }

        static void ReportsMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ОТЧЁТЫ И КОНТРОЛЬ ОСТАТКОВ ===");
                Console.WriteLine("1. Товары с низким остатком");
                Console.WriteLine("2. Общая стоимость склада");
                Console.WriteLine("3. Полный отчёт о состоянии склада");
                Console.WriteLine("4. История операций");
                Console.WriteLine("0. Назад");
                Console.Write("\nВыберите действие: ");

                switch (Console.ReadLine())
                {
                    case "1": _reportService.ShowLowStockReport(); Console.ReadKey(); break;
                    case "2": _reportService.ShowTotalWarehouseValue(); Console.ReadKey(); break;
                    case "3": _reportService.ShowFullWarehouseReport(); Console.ReadKey(); break;
                    case "4": _reportService.ShowOperationHistory(); Console.ReadKey(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный выбор."); Console.ReadKey(); break;
                }
            }
        }

        static void SearchMenu()
        {
            Console.Clear();
            Console.WriteLine("=== ПОИСК ТОВАРОВ ===");
            Console.Write("Введите название или артикул: ");
            string query = Console.ReadLine() ?? "";

            var results = _productService.Search(query);
            if (!results.Any()) Console.WriteLine("Ничего не найдено.");
            else foreach (var p in results) Console.WriteLine(p.ToString());

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }




    }




}