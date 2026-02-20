using System;
using System.IO;

namespace GoodOrderSystem.Repositories
{
    public class OrderFileRepository
    {
        private readonly string _filePath;

        public OrderFileRepository(string filePath)
        {
            _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        }

        public void Save(string customerName, string product, double total)
        {
            try
            {
                string line = $"{customerName}|{product}|{total}";
                File.WriteAllText(_filePath, line);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Не удалось сохранить заказ в файл", ex);
            }
        }
    }
}