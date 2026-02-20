using System;
using GoodOrderSystem.Domain;
using GoodOrderSystem.Repositories;
using GoodOrderSystem.Exceptions;

namespace GoodOrderSystem.Services
{
    public class OrderProcessor
    {
        private readonly DiscountCalculator _discountCalculator;
        private readonly OrderFileRepository _repository;

        public OrderProcessor(DiscountCalculator discountCalculator, OrderFileRepository repository)
        {
            _discountCalculator = discountCalculator ?? throw new ArgumentNullException(nameof(discountCalculator));
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public void ProcessOrder(CustomerName customer, ProductName product, int quantity, double price)
        {
            try
            {
                var order = new Order(customer, product, quantity, price);
                double discount = _discountCalculator.CalculateDiscount(quantity);
                order.ApplyDiscount(discount);

                Console.WriteLine($"Заказ оформлен: {order.Customer.Value}, сумма: {order.Total}");

                _repository.Save(order.Customer.Value, order.Product.Value, order.Total);
            }
            catch (Exception ex)
            {
                throw new OrderProcessingException("Ошибка при обработке заказа", ex);
            }
        }
    }
}