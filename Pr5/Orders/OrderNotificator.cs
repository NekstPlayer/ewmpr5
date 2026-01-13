using System;

namespace Pr5
{
    public static class OrderNotificator
    {
        public static bool SendOrder(string email, Orders order)
        {
            var currentDate = DateTime.Now;

            if (order.OpenData < currentDate && order.ExprData > currentDate)
            {
                Console.WriteLine();
                Console.WriteLine("Уведомление отправлено на " + email);
                Console.WriteLine("Заказ #" + order.GetOrderId());
                Console.WriteLine("Статус: " + (order.GetOrderStatus() ? "Активен" : "Неактивен"));
                Console.WriteLine("Срок действия: до " + order.ExprData.ToString("dd.MM.yyyy"));
                return true;
            }

            Console.WriteLine("Заказ #" + order.GetOrderId() + " не может быть отправлен (проверьте даты)");
            return false;
        }

        public static bool SendOrder(string email, string subject, string message)
        {
            Console.WriteLine();
            Console.WriteLine("Email отправлен на " + email);
            Console.WriteLine("Тема: " + subject);
            Console.WriteLine("Сообщение: " + message);
            return true;
        }
    }
}
