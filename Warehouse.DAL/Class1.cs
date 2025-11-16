using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Warehouse.DAL.Interfaces;

namespace Warehouse.DAL
{
    public class FileRepository<T> : IRepository<T> where T : class, IEntity
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _jsonOptions;

        public FileRepository(string filePath)
        {
            _filePath = filePath;

            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true
            };
        }

        private List<T> ReadData()
        {
            if (!File.Exists(_filePath))
            {
                return new List<T>();
            }

            try
            {
                string json = File.ReadAllText(_filePath);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<T>();
                }
                return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
            }
            catch (Exception)
            {
                return new List<T>();
            }
        }

        private void WriteData(List<T> data)
        {
            string json = JsonSerializer.Serialize(data, _jsonOptions);
            File.WriteAllText(_filePath, json);
        }

        public IEnumerable<T> GetAll()
        {
            return ReadData();
        }

        public T? GetById(int id)
        {
            return ReadData().FirstOrDefault(item => item.Id == id);
        }

        public void Create(T item)
        {
            List<T> items = ReadData();

            int newId = items.Any() ? items.Max(i => i.Id) + 1 : 1;
            item.Id = newId;

            items.Add(item);

            WriteData(items);
        }

        public void Update(T itemToUpdate)
        {
            List<T> items = ReadData();

            int index = items.FindIndex(i => i.Id == itemToUpdate.Id);

            if (index != -1)
            {
                items[index] = itemToUpdate;
                WriteData(items);
            }
        }

        public void Delete(int id)
        {
            List<T> items = ReadData();

            int itemsRemoved = items.RemoveAll(i => i.Id == id);

            if (itemsRemoved > 0)
            {
                WriteData(items);
            }
        }
    }
}