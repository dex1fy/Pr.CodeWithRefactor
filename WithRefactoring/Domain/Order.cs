using System;

namespace GoodOrderSystem.Domain
{
    public class Order
    {
        public CustomerName Customer { get; }
        public ProductName Product { get; }
        public int Quantity { get; }
        public double Price { get; }
        public double Total { get; private set; }

        public Order(CustomerName customer, ProductName product, int quantity, double price)
        {
            Customer = customer ?? throw new ArgumentNullException(nameof(customer));
            Product = product ?? throw new ArgumentNullException(nameof(product));
            if (quantity <= 0)
                throw new ArgumentException("Количество должно быть положительным", nameof(quantity));
            if (price <= 0)
                throw new ArgumentException("Цена должна быть положительной", nameof(price));

            Quantity = quantity;
            Price = price;
        }

        public void ApplyDiscount(double discount)
        {
            Total = Quantity * Price * (1 - discount);
        }
    }
}