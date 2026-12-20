using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseApp.Models;

namespace WarehouseApp.Services
{
    public class ProductService
    {
        private readonly List<Product> _products = new();
        private int _nextId = 1;

        public IReadOnlyList<Product> Products => _products;

        public Product Add(string name, string article, string unit, int quantity, decimal price, int minStock)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Название не может быть пустым.");
            if (quantity < 0) throw new ArgumentException("Количество не может быть отрицательным.");
            if (price < 0) throw new ArgumentException("Цена не может быть отрицательной.");
            if (_products.Any(p => p.Article.Equals(article, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Товар с артикулом {article} уже существует.");

            var product = new Product
            {
                Id = _nextId++,
                Name = name.Trim(),
                Article = article.Trim(),
                Unit = string.IsNullOrWhiteSpace(unit) ? "шт" : unit.Trim(),
                Quantity = quantity,
                Price = price,
                MinStock = minStock,
                LastUpdated = DateTime.Now
            };
            _products.Add(product);
            return product;
        }

        public Product GetById(int id) => _products.FirstOrDefault(p => p.Id == id);
        public Product GetByArticle(string article) => _products.FirstOrDefault(p => p.Article.Equals(article, StringComparison.OrdinalIgnoreCase));

        public List<Product> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return _products.ToList();
            query = query.ToLower();
            return _products.Where(p => p.Name.ToLower().Contains(query) || p.Article.ToLower().Contains(query)).ToList();
        }

        public void Update(int id, string name, decimal price, int minStock)
        {
            var product = GetById(id) ?? throw new InvalidOperationException("Товар не найден.");
            if (!string.IsNullOrWhiteSpace(name)) product.Name = name.Trim();
            if (price >= 0) product.Price = price;
            if (minStock >= 0) product.MinStock = minStock;
            product.LastUpdated = DateTime.Now;
        }

        public void Delete(int id)
        {
            var product = GetById(id);
            if (product == null) throw new InvalidOperationException("Товар не найден.");
            _products.Remove(product);
        }

        public List<Product> GetLowStockProducts() => _products.Where(p => p.Quantity <= p.MinStock).ToList();
        public void ChangeQuantity(int id, int delta)
        {
            var product = GetById(id) ?? throw new InvalidOperationException("Товар не найден.");
            if (product.Quantity + delta < 0) throw new InvalidOperationException("Недостаточно товара на складе.");
            product.Quantity += delta;
            product.LastUpdated = DateTime.Now;
        }
        
                public void LoadProducts(List<Product> products)
        {
            _products.Clear();
            _products.AddRange(products);
            _nextId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
        }

        public void SetProducts(List<Product> products)
        {
            _products.Clear();
            _products.AddRange(products);
            _nextId = _products.Any() ? _products.Max(p => p.Id) + 1 : 1;
        }


    }




}