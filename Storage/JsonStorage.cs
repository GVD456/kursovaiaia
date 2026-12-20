using System;
using System.IO;
using System.Text.Json;

namespace WarehouseApp.Storage
{
    public static class JsonStorage
    {
        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

        public static void Save<T>(T data, string filePath)
        {
            try
            {
                string? dir = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                string json = JsonSerializer.Serialize(data, Options);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения: {ex.Message}");
            }
        }

        public static T? Load<T>(string filePath)
        {
            if (!File.Exists(filePath)) return default;
            try
            {
                string json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<T>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки: {ex.Message}");
                return default;
            }
        }


    }


}