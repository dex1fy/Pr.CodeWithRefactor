using System;

namespace GoodOrderSystem.Domain
{
    public class ProductName
    {
        public string Value { get; }
        public ProductName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название товара не может быть пустым", nameof(value));
            Value = value;
        }
    }
}