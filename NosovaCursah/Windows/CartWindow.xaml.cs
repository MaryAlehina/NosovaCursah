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
        private ObservableCollection<Bag> cart;

        public CartWindow()
        {
            InitializeComponent();
            LoadCart();
        }

        private void LoadCart()
        {
            cart = DataService.GetCart();
            CartListView.ItemsSource = cart.ToList();
            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            decimal total = DataService.GetCartTotal();
            TotalPriceText.Text = $"Итого: {total:N0} ₽";
        }

        private void RemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var bag = button?.Tag as Bag;

            if (bag != null)
            {
                var result = MessageBox.Show($"Удалить {bag.Brand} {bag.Model} из корзины?",
                                            "Подтверждение удаления",
                                            MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    DataService.RemoveFromCart(bag);
                    LoadCart();

                    if (cart.Count == 0)
                    {
                        MessageBox.Show("Ваша корзина пуста", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
        }

        private void CheckoutButton_Click(object sender, RoutedEventArgs e)
        {
            if (cart.Count == 0)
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

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
    }
}