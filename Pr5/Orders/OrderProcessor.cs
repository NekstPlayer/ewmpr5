using System;
using System.Collections.Generic;
using System.Linq;

namespace Pr5
{
    public class OrderProcessor
    {
        private readonly StockValidator _stockValidator;
        private readonly DiscountCalculator _discountCalculator;
        private readonly OrdersRepository _ordersRepository;
        private readonly OrderFactory _orderFactory;

        public OrderProcessor()
        {
            _stockValidator = new StockValidator();
            _discountCalculator = new DiscountCalculator();
            _ordersRepository = new OrdersRepository();
            _orderFactory = new OrderFactory();
        }

        public Orders ProcessOrder(string customerEmail, CustomerType customerType, List<OrderItem> items)
        {
            Console.WriteLine();
            Console.WriteLine("Обработка заказа:");

            foreach (var item in items)
            {
                if (!_stockValidator.CheckStockAvailability(item.ProductId, item.Quantity))
                {
                    Console.WriteLine("Отмена заказа: недостаточно товаров");
                    return null;
                }
            }

            decimal total = items.Sum(i => i.Price * i.Quantity);
            decimal finalPrice = _discountCalculator.ApplyDiscounts(total, customerType);

            Orders order = _orderFactory.CreateNewOrder(customerEmail, items);
            Console.WriteLine("Создан заказ #" + order.GetOrderId());

            _ordersRepository.SaveOrder(order);

            foreach (var item in items)
            {
                _stockValidator.UpdateStock(item.ProductId, item.Quantity);
            }

            OrderNotificator.SendOrder(
                customerEmail,
                "Заказ #" + order.GetOrderId() + " оформлен",
                "Сумма заказа: " + finalPrice.ToString("C") +
                "\nДата оформления: " + order.OpenData.ToString("dd.MM.yyyy") +
                "\nСрок действия: до " + order.ExprData.ToString("dd.MM.yyyy")
            );

            OrderNotificator.SendOrder(customerEmail, order);

            Console.WriteLine("Заказ успешно обработан");

            return order;
        }
    }
}
