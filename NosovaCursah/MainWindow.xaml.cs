using NosovaCursah.Model;
using NosovaCursah.Windows;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace NosovaCursah
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Bags> allBags;
        private ObservableCollection<Bags> filteredBags;

        public MainWindow()
        {
            InitializeComponent();
            LoadBags();
            UpdateWelcomeMessage();

            // Показываем кнопку админа если у пользователя роль Admin
            if (App.CurrentUser?.Role == "Admin")
            {
                AdminButton.Visibility = Visibility.Visible;
            }
        }

        private void LoadBags()
        {
            allBags = new ObservableCollection<Bags>(App.context.Bags.ToList());
            filteredBags = new ObservableCollection<Bags>(allBags);

            var userFavorites = App.context.Favorites
                .Where(f => f.UserId == App.CurrentUser.Id)
                .Select(f => f.BagId)
                .ToList();

            foreach (var bag in filteredBags)
            {
                bag.IsInFavorites = userFavorites.Contains(bag.Id);
            }

            BagsItemsControl.ItemsSource = filteredBags;
        }

        private void UpdateWelcomeMessage()
        {
            if (App.CurrentUser != null)
            {
                WelcomeTextBlock.Text = $"Добро пожаловать, {App.CurrentUser.FirstName}!";
            }
        }

        private void SearchBags(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                filteredBags = new ObservableCollection<Bags>(allBags);
            }
            else
            {
                var searchLower = searchText.ToLower();
                var results = allBags.Where(b =>
                    b.Brand.ToLower().Contains(searchLower) ||
                    b.Model.ToLower().Contains(searchLower)).ToList();
                filteredBags = new ObservableCollection<Bags>(results);
            }

            // Обновляем статус избранного для отфильтрованных товаров
            var userFavorites = App.context.Favorites
                .Where(f => f.UserId == App.CurrentUser.Id)
                .Select(f => f.BagId)
                .ToList();

            foreach (var bag in filteredBags)
            {
                bag.IsInFavorites = userFavorites.Contains(bag.Id);
            }

            BagsItemsControl.ItemsSource = filteredBags;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            SearchBags(SearchTextBox.Text);
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchBags(SearchTextBox.Text);
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var bag = button?.Tag as Bags;

            if (bag != null)
            {
                var existingItem = App.context.Cart.FirstOrDefault(c =>
                    c.UserId == App.CurrentUser.Id && c.BagId == bag.Id);

                if (existingItem == null)
                {
                    App.context.Cart.Add(new Cart
                    {
                        UserId = App.CurrentUser.Id,
                        BagId = bag.Id,
                        Quantity = 1,
                        AddedDate = DateTime.Now
                    });
                    MessageBox.Show($"✓ {bag.Brand} {bag.Model} добавлена в корзину",
                        "Добавлено", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    existingItem.Quantity++;
                    MessageBox.Show($"Количество {bag.Brand} {bag.Model} увеличено в корзине.",
                        "Корзина", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                App.context.SaveChanges();
            }
        }

        private void AddToFavorites_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var bag = button?.Tag as Bags;

            if (bag != null)
            {
                var favItem = App.context.Favorites.FirstOrDefault(f =>
                    f.UserId == App.CurrentUser.Id && f.BagId == bag.Id);

                if (favItem == null)
                {
                    App.context.Favorites.Add(new Favorites
                    {
                        UserId = App.CurrentUser.Id,
                        BagId = bag.Id,
                        AddedDate = DateTime.Now
                    });
                    bag.IsInFavorites = true;
                    MessageBox.Show($"❤ {bag.Brand} {bag.Model} добавлена в избранное",
                        "Добавлено", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    App.context.Favorites.Remove(favItem);
                    bag.IsInFavorites = false;
                    MessageBox.Show($"♡ {bag.Brand} {bag.Model} удалена из избранного",
                        "Удалено", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                App.context.SaveChanges();
                BagsItemsControl.ItemsSource = null;
                BagsItemsControl.ItemsSource = filteredBags;
            }
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            LoadBags();
        }

        private void CatalogButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            LoadBags();
        }

        private void FavoritesButton_Click(object sender, RoutedEventArgs e)
        {
            var favoritesWindow = new FavoritesWindow();
            favoritesWindow.Owner = this;
            favoritesWindow.ShowDialog();
            LoadBags();
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            var cartWindow = new CartWindow();
            cartWindow.Owner = this;
            cartWindow.ShowDialog();
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            var profileWindow = new ProfileWindow();
            profileWindow.ShowDialog();
        }

        private void AdminButton_Click(object sender, RoutedEventArgs e)
        {
            if (App.CurrentUser?.Role == "Admin")
            {
                var adminWindow = new AdminWindow();
                adminWindow.ShowDialog();
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                App.CurrentUser = null;
                var authWindow = new AuthWindow();
                authWindow.Show();
                Close();
            }
        }
    }
}