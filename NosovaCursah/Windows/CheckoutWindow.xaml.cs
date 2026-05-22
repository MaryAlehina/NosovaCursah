using NosovaCursah.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace NosovaCursah.Windows
{
    /// <summary>
    /// Логика взаимодействия для CheckoutWindow.xaml
    /// </summary>
    public partial class CheckoutWindow : Window
    {
        private ObservableCollection<Cart> cartItems;
        private decimal totalAmount;

        public CheckoutWindow()
        {
            InitializeComponent();
            LoadCart();
        }

        private void LoadCart()
        {
            cartItems = new ObservableCollection<Cart>(App.context.Cart
                .Where(c => c.UserId == App.CurrentUser.Id)
                .ToList());

            OrderItemsListView.ItemsSource = cartItems.Select(ci => ci.Bags).ToList();
            totalAmount = cartItems.Sum(ci => ci.Bags.Price * ci.Quantity);
            TotalAmountText.Text = $"{totalAmount:N0} ₽";
        }

        private void PlaceOrderButton_Click(object sender, RoutedEventArgs e)
        {
            // Валидация полей...
            // ... (аналогично RegisterWindow)

            try
            {
                var order = new Orders
                {
                    OrderNumber = $"LUX-{DateTime.Now:yyyyMMddHHmmss}",
                    OrderDate = DateTime.Now,
                    UserId = App.CurrentUser.Id,
                    CustomerName = FullNameTextBox.Text.Trim(),
                    Phone = PhoneTextBox.Text.Trim(),
                    Email = EmailTextBox.Text.Trim(),
                    Address = AddressTextBox.Text.Trim(),
                    PaymentMethod = (PaymentMethodComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                    Comment = CommentTextBox.Text.Trim(),
                    TotalAmount = totalAmount,
                    Status = "Ожидает обработки"
                };

                App.context.Orders.Add(order);
                App.context.SaveChanges(); // Сохраняем заказ, чтобы получить ID

                foreach (var item in cartItems)
                {
                    App.context.OrderItems.Add(new OrderItems
                    {
                        OrderId = order.Id,
                        BagId = item.BagId,
                        Quantity = item.Quantity,
                        PriceAtOrder = item.Bags.Price // Цена на момент заказа
                    });
                }

                // Очищаем корзину пользователя после оформления заказа
                foreach (var item in cartItems.ToList()) // Используем .ToList(), чтобы избежать ошибки модификации коллекции во время цикла
                {
                    App.context.Cart.Remove(item);
                }

                // Обновляем статистику пользователя (опционально)
                var user = App.CurrentUser;
                user.OrdersCount++;
                user.TotalSpent += totalAmount;

                App.context.SaveChanges();

                MessageBox.Show($"✅ ЗАКАЗ УСПЕШНО ОФОРМЛЕН!\n\nНомер заказа: {order.OrderNumber}\nСумма: {order.TotalAmount:N0} ₽",
                               "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true; // Вернуть true в родительское окно (CartWindow)
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        

        

        private void CancelButton_Click_2(object sender, RoutedEventArgs e)
        {

        }
    }
}