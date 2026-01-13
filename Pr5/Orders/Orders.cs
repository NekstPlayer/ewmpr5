using System;
using System.Collections.Generic;

namespace Pr5
{
    // Тип клиента для скидок
    public enum CustomerType { Regular, VIP, Premium }

    // Класс заказа
    public class Orders
    {
        private int _orderID;
        public DateTime OpenData { get; }
        public DateTime ExprData { get; }
        private bool _orderStatus;
        public string CustomerEmail { get; set; }
        public List<OrderItem> Items { get; set; }

        public Orders(int orderId, DateTime openData, DateTime exprData, bool orderStatus)
        {
            _orderID = orderId;
            OpenData = openData;
            ExprData = exprData;
            _orderStatus = orderStatus;
            Items = new List<OrderItem>();
        }

        public int GetOrderId() => _orderID;
        public bool GetOrderStatus() => _orderStatus;
        public void SetOrderStatus(bool status) => _orderStatus = status;
    }

    // Элемент заказа
    public class OrderItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
