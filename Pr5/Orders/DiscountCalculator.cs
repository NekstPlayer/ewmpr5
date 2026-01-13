using System;

namespace Pr5
{
    public class DiscountCalculator
    {
        public decimal ApplyDiscounts(decimal price, CustomerType customerType)
        {
            decimal discount = customerType switch
            {
                CustomerType.VIP => 0.15m,
                CustomerType.Premium => 0.20m,
                _ => 0.05m
            };

            decimal finalPrice = price * (1 - discount);
            Console.WriteLine("Применена скидка " + (discount * 100) + "%. Итоговая цена: " + finalPrice.ToString("C"));
            return finalPrice;
        }
    }
}
