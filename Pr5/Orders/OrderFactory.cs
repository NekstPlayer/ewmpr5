using System;
using System.Collections.Generic;

namespace Pr5
{
    public class OrderFactory
    {
        public Orders CreateOrder(int orderId, DateTime openData, DateTime exprData,
            bool orderStatus, List<Orders> ordersRepos)
        {
            var order = new Orders(orderId, openData, exprData, orderStatus);

            if (ordersRepos != null && !ordersRepos.Contains(order))
            {
                ordersRepos.Add(order);
            }

            return order;
        }

        public Orders CreateNewOrder(string customerEmail, List<OrderItem> items = null)
        {
            Random rnd = new Random();
            int orderId = rnd.Next(1000, 9999);

            var order = new Orders(
                orderId,
                DateTime.Now,
                DateTime.Now.AddDays(7),
                true
            );

            order.CustomerEmail = customerEmail;

            if (items != null)
            {
                order.Items = items;
            }

            return order;
        }
    }
}
