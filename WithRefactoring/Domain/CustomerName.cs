using System;

namespace GoodOrderSystem.Domain
{
    public class CustomerName
    {
        public string Value { get; }
        public CustomerName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Имя клиента не может быть пустым", nameof(value));
            Value = value;
        }
    }
}