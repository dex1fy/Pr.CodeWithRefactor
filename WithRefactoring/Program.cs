using System;
using GoodOrderSystem.Domain;
using GoodOrderSystem.Services;
using GoodOrderSystem.Repositories;
using GoodOrderSystem.Exceptions;

namespace GoodOrderSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Создаём доменные объекты
                var customer = new CustomerName("Иван Иванов");
                var product = new ProductName("Ноутбук");

                // Создаём зависимости
                var discountCalc = new DiscountCalculator();
                var repository = new OrderFileRepository("order.txt");
                var processor = new OrderProcessor(discountCalc, repository);

                // Обрабатываем заказ
                processor.ProcessOrder(customer, product, 20, 50000);

                Console.WriteLine("Заказ успешно обработан.");
            }
            catch (OrderProcessingException ex)
            {
                Console.WriteLine($"Ошибка обработки заказа: {ex.Message}");
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка: {ex.Message}");
            }
        }
    }
}