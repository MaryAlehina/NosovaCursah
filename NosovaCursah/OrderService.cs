using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NosovaCursah
{
    public static class OrderService
    {
        private static List<Order> _orders = new List<Order>();
        private static readonly string OrdersFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "LuxuryBags", "orders.json");

        static OrderService()
        {
            LoadOrders();
        }

        public static void SaveOrder(Order order)
        {
            _orders.Add(order);
            SaveOrdersToFile();
        }

        public static List<Order> GetUserOrders(string email)
        {
            return _orders.Where(o => o.Email == email).OrderByDescending(o => o.OrderDate).ToList();
        }

        public static List<Order> GetAllOrders()
        {
            return _orders.OrderByDescending(o => o.OrderDate).ToList();
        }

        private static void SaveOrdersToFile()
        {
            try
            {
                var directory = Path.GetDirectoryName(OrdersFilePath);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения заказов: {ex.Message}");
            }
        }

        private static void LoadOrders()
        {
            try
            {
                if (File.Exists(OrdersFilePath))
                {
                    var json = File.ReadAllText(OrdersFilePath);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки заказов: {ex.Message}");
                _orders = new List<Order>();
            }
        }
    }
}