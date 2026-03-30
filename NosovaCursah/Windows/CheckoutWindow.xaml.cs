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
        private ObservableCollection<Bag> cart;
        private decimal totalAmount;

        public CheckoutWindow()
        {
            InitializeComponent();
            LoadCart();
            LoadUserData();
        }

        private void LoadCart()
        {
            cart = DataService.GetCart();
            OrderItemsListView.ItemsSource = cart.ToList();
            totalAmount = DataService.GetCartTotal();
            TotalAmountText.Text = $"{totalAmount:N0} ₽";
        }

        private void LoadUserData()
        {
            var user = DataService.GetCurrentUser();
            if (user != null)
            {
                FullNameTextBox.Text = $"{user.LastName} {user.FirstName}";
                PhoneTextBox.Text = user.Phone;
                EmailTextBox.Text = user.Email;
            }
        }

        private void PlaceOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите ФИО", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                FullNameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите телефон", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                PhoneTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите email", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                EmailTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(AddressTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите адрес доставки", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                AddressTextBox.Focus();
                return;
            }

            var order = new Order
            {
                OrderNumber = $"LUX-{DateTime.Now:yyyyMMddHHmmss}",
                OrderDate = DateTime.Now,
                CustomerName = FullNameTextBox.Text.Trim(),
                Phone = PhoneTextBox.Text.Trim(),
                Email = EmailTextBox.Text.Trim(),
                Address = AddressTextBox.Text.Trim(),
                PaymentMethod = (PaymentMethodComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                Comment = CommentTextBox.Text.Trim(),
                TotalAmount = totalAmount,
                Items = cart.ToList(),
                Status = "Ожидает обработки"
            };

            DataService.SaveOrder(order);
            DataService.UpdateUserStats(totalAmount, cart.Count);
            DataService.ClearCart();

            MessageBox.Show($"✅ ЗАКАЗ УСПЕШНО ОФОРМЛЕН!\n\n" +
                           $"Номер заказа: {order.OrderNumber}\n" +
                           $"Сумма: {order.TotalAmount:N0} ₽\n\n" +
                           $"Детали заказа отправлены на {order.Email}",
                           "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите отменить оформление заказа?",
                                        "Отмена", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                DialogResult = false;
                Close();
            }
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
    }
}