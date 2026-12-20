using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseApp.Models;

namespace WarehouseApp.Services
{
    public class OperationService
    {
        private readonly List<WarehouseOperation> _operations = new();
        private int _nextId = 1;

        public IReadOnlyList<WarehouseOperation> Operations => _operations;

        public WarehouseOperation RegisterOperation(Product product, OperationType type, int quantity, string reason)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));
            if (quantity <= 0) throw new ArgumentException("Количество должно быть положительным.");
            if (string.IsNullOrWhiteSpace(reason)) reason = type == OperationType.Income ? "Поступление" : "Списание";

            var op = new WarehouseOperation
            {
                Id = _nextId++,
                Date = DateTime.Now,
                Type = type,
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = quantity,
                Reason = reason.Trim()
            };
            _operations.Add(op);
            return op;
        }

        public List<WarehouseOperation> GetHistory(int? productId = null, OperationType? type = null, DateTime? from = null, DateTime? to = null)
        {
            var q = _operations.AsEnumerable();
            if (productId.HasValue) q = q.Where(o => o.ProductId == productId.Value);
            if (type.HasValue) q = q.Where(o => o.Type == type.Value);
            if (from.HasValue) q = q.Where(o => o.Date >= from.Value);
            if (to.HasValue) q = q.Where(o => o.Date <= to.Value);
            return q.OrderByDescending(o => o.Date).ToList();
        }

        public void SetOperations(List<WarehouseOperation> operations)
        {
            _operations.Clear();
            _operations.AddRange(operations);
            _nextId = _operations.Any() ? _operations.Max(o => o.Id) + 1 : 1;
        }

        public void LoadOperations(List<WarehouseOperation> operations)
        {
            _operations.Clear();
            _operations.AddRange(operations);
            _nextId = _operations.Any() ? _operations.Max(o => o.Id) + 1 : 1;
        }

        
    }




}