using System;

namespace GoodOrderSystem.Services
{
    public class DiscountCalculator
    {
        public double CalculateDiscount(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity), "Количество должно быть положительным");

            if (quantity > 100) return 0.15;
            if (quantity > 50) return 0.10;
            if (quantity > 10) return 0.05;
            return 0;
        }
    }
}