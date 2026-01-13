using System;
using System.Collections.Generic;

namespace Pr5
{
    public class StockValidator
    {
        private Dictionary<int, int> _stock = new Dictionary<int, int>
        {
            { 1, 100 },
            { 2, 50 },
            { 3, 200 }
        };

        public bool CheckStockAvailability(int productId, int quantity)
        {
            if (_stock.ContainsKey(productId) && _stock[productId] >= quantity)
            {
                Console.WriteLine("Товар ID=" + productId + " есть в наличии: " + _stock[productId] + " шт.");
                return true;
            }
            Console.WriteLine("Товар ID=" + productId + " отсутствует или недостаточно на складе");
            return false;
        }

        public void UpdateStock(int productId, int quantity)
        {
            if (_stock.ContainsKey(productId))
            {
                _stock[productId] -= quantity;
                Console.WriteLine("Обновлен склад. Товар ID=" + productId + ": осталось " + _stock[productId] + " шт.");
            }
        }
    }
}
