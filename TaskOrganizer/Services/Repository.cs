using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace Services
{
    // Generic repository for saving/loading a collection of T where T implements IStorable
    public class Repository<T> where T : class
    {
        private readonly string _filePath;
        private readonly Action<string> _logger;

        public Repository(string filePath, Action<string> logger = null)
        {
            _filePath = filePath;
            _logger = logger ?? (_ => { });
        }

        public void SaveAll(IEnumerable<T> items)
        {
            try
            {
                var dir = Path.GetDirectoryName(_filePath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                var json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
                _logger($"Saved {items.Count()} items to {_filePath}");
            }
            catch (Exception ex)
            {
                _logger($"Error saving: {ex.Message}");
                throw;
            }
        }

        public IEnumerable<T> LoadAll()
        {
            try
            {
                if (!File.Exists(_filePath)) return Enumerable.Empty<T>();
                var json = File.ReadAllText(_filePath);
                var data = JsonSerializer.Deserialize<IEnumerable<T>>(json);
                return data ?? Enumerable.Empty<T>();
            }
            catch (Exception ex)
            {
                _logger($"Error loading: {ex.Message}");
                throw;
            }
        }
    }
}
