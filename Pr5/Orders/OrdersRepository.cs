using System;
using System.Collections.Generic;
using System.Linq;

namespace Pr5
{
    public class OrdersRepository
    {
        private readonly List<Orders> _ordersRepos = new List<Orders>();

        public bool AddToOrdersRepository(Orders order)
        {
            if (!_ordersRepos.Contains(order))
            {
                _ordersRepos.Add(order);
                Console.WriteLine("Заказ #" + order.GetOrderId() + " добавлен в репозиторий");
                return true;
            }

            Console.WriteLine("Заказ #" + order.GetOrderId() + " уже существует в репозитории");
            return false;
        }

        public bool RemoveFromOrdersRepository(int index)
        {
            if (index >= _ordersRepos.Count)
            {
                Console.WriteLine("Индекс " + index + " вне диапазона");
                return false;
            }
            else if (_ordersRepos.ElementAt(index) != null)
            {
                var order = _ordersRepos[index];
                _ordersRepos.RemoveAt(index);
                Console.WriteLine("Заказ #" + order.GetOrderId() + " удален из репозитория");
                return true;
            }
            return false;
        }

        public bool SaveOrder(Orders order)
        {
            return AddToOrdersRepository(order);
        }

        public Orders GetOrderById(int orderId)
        {
            return _ordersRepos.FirstOrDefault(o => o.GetOrderId() == orderId);
        }

        public List<Orders> GetAllOrders()
        {
            return _ordersRepos;
        }

        public void DisplayAllOrders()
        {
            Console.WriteLine("Все заказы в репозитории:");
            foreach (var order in _ordersRepos)
            {
                Console.WriteLine("Заказ #" + order.GetOrderId() +
                                ", Клиент: " + (order.CustomerEmail ?? "N/A") +
                                ", Статус: " + (order.GetOrderStatus() ? "Активен" : "Неактивен") +
                                ", Товаров: " + order.Items.Count);
            }
        }
    }
}
