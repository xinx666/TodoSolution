using System;
using System.Collections.Generic;
using System.IO;          // <--- ДОБАВИТЬ для работы с файлами
using System.Linq;
using System.Text.Json;   // <--- ДОБАВИТЬ для JSON

namespace Todo.Core
{
    public class TodoList
    {
        private readonly List<TodoItem> _items = new();
        public IReadOnlyList<TodoItem> Items => _items.AsReadOnly();

        public TodoItem Add(string title)
        {
            var item = new TodoItem(title);
            _items.Add(item);
            return item;
        }

        public bool Remove(Guid id) => _items.RemoveAll(i => i.Id == id) > 0;

        public IEnumerable<TodoItem> Find(string substring) =>
            _items.Where(i => i.Title.Contains(substring ?? string.Empty, StringComparison.OrdinalIgnoreCase));

        public int Count => _items.Count;

       

        public void Save(string path)
        {
            
            var options = new JsonSerializerOptions { WriteIndented = true };

         
            string jsonString = JsonSerializer.Serialize(_items, options);

         
            File.WriteAllText(path, jsonString);
        }

        public void Load(string path)
        {
            if (!File.Exists(path))
            {
             
                return;
            }

          
            string jsonString = File.ReadAllText(path);

            
            var loadedItems = JsonSerializer.Deserialize<List<TodoItem>>(jsonString);

            if (loadedItems != null)
            {
                _items.Clear(); 
                _items.AddRange(loadedItems); 
            }
        }
    }
}