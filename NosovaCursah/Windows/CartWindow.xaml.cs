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
    /// Логика взаимодействия для CartWindow.xaml
    /// </summary>
    public partial class CartWindow : Window
    {
        private ObservableCollection<Cart> cartItems;

        public CartWindow()
        {
            InitializeComponent();
            LoadCart();
        }

        private void LoadCart()
        {
            cartItems = new ObservableCollection<Cart>(App.context.Cart
                .Where(c => c.UserId == App.CurrentUser.Id)
                .ToList());

            CartListView.ItemsSource = cartItems;
            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            decimal total = cartItems.Sum(ci => ci.Bags.Price * ci.Quantity);
            TotalPriceText.Text = $"Итого: {total:N0} ₽";
        }

        private void RemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var cartItem = button?.Tag as Cart;

            if (cartItem != null)
            {
                var result = MessageBox.Show($"Удалить {cartItem.Bags.Brand} {cartItem.Bags.Model} из корзины?",
                                            "Подтверждение удаления",
                                            MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    App.context.Cart.Remove(cartItem);
                    App.context.SaveChanges();
                    LoadCart();

                    if (cartItems.Count == 0)
                    {
                        MessageBox.Show("Ваша корзина пуста", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
        }

        private void CheckoutButton_Click(object sender, RoutedEventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Ваша корзина пуста. Добавьте товары для оформления заказа.",
                              "Оформление заказа", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var checkoutWindow = new CheckoutWindow();
            checkoutWindow.Owner = this;

            if (checkoutWindow.ShowDialog() == true)
            {
                LoadCart();
            }
        }
    }
}