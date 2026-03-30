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
        private ObservableCollection<Bag> bags;

        public MainWindow()
        {
            InitializeComponent();
            LoadBags();
            UpdateWelcomeMessage();
        }

        private void LoadBags()
        {
            bags = new ObservableCollection<Bag>(DataService.GetAllBags());

            // Обновляем статус избранного
            var favorites = DataService.GetFavorites();
            foreach (var bag in bags)
            {
                bag.IsInFavorites = favorites.Any(f => f.Id == bag.Id);
            }

            BagsItemsControl.ItemsSource = bags;
        }

        private void UpdateWelcomeMessage()
        {
            var user = DataService.GetCurrentUser();
            if (user != null)
            {
                WelcomeTextBlock.Text = $"Добро пожаловать, {user.FirstName}!";
            }
        }

        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var bag = button?.Tag as Bag;

            if (bag != null)
            {
                DataService.AddToCart(bag);
                MessageBox.Show($"✓ {bag.Brand} {bag.Model} добавлена в корзину",
                              "Добавлено", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void AddToFavorites_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var bag = button?.Tag as Bag;

            if (bag != null)
            {
                if (!DataService.IsInFavorites(bag.Id))
                {
                    DataService.AddToFavorites(bag);
                    MessageBox.Show($"❤ {bag.Brand} {bag.Model} добавлена в избранное",
                                  "Добавлено", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    DataService.RemoveFromFavorites(bag);
                    MessageBox.Show($"♡ {bag.Brand} {bag.Model} удалена из избранного",
                                  "Удалено", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            LoadBags();
        }

        private void CatalogButton_Click(object sender, RoutedEventArgs e)
        {
            LoadBags();
        }

        private void FavoritesButton_Click(object sender, RoutedEventArgs e)
        {
            var favoritesWindow = new FavoritesWindow();
            favoritesWindow.ShowDialog();
            LoadBags(); // Обновляем статус избранного
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            var cartWindow = new CartWindow();
            cartWindow.ShowDialog();
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            var profileWindow = new ProfileWindow();
            profileWindow.ShowDialog();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти из аккаунта?",
                                        "Выход", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                DataService.Logout();
                var authWindow = new AuthWindow();
                authWindow.Show();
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