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
            // Валидация полей
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
            {
                MessageBox.Show("Введите ФИО!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                FullNameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                MessageBox.Show("Введите номер телефона!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                PhoneTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Введите Email!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                EmailTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(AddressTextBox.Text))
            {
                MessageBox.Show("Введите адрес доставки!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                AddressTextBox.Focus();
                return;
            }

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
                    Status = "Ожидает обработки" // Заявка ожидает подтверждения админа
                };

                App.context.Orders.Add(order);
                App.context.SaveChanges();

                foreach (var item in cartItems)
                {
                    App.context.OrderItems.Add(new OrderItems
                    {
                        OrderId = order.Id,
                        BagId = item.BagId,
                        Quantity = item.Quantity,
                        PriceAtOrder = item.Bags.Price
                    });
                }

                // Очищаем корзину пользователя после оформления заявки
                foreach (var item in cartItems.ToList())
                {
                    App.context.Cart.Remove(item);
                }

                App.context.SaveChanges();

                MessageBox.Show($"✅ ЗАЯВКА НА ПОКУПКУ УСПЕШНО ОФОРМЛЕНА!\n\n" +
                               $"Номер заявки: {order.OrderNumber}\n" +
                               $"Сумма: {order.TotalAmount:N0} ₽\n\n" +
                               $"Статус: Ожидает обработки администратором\n" +
                               $"Вы получите уведомление на email после рассмотрения заявки.",
                               "Заявка оформлена", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заявки: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click_2(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}