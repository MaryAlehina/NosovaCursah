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
        private ObservableCollection<Bags> bags;

        public MainWindow()
        {
            InitializeComponent();
            LoadBags();
            UpdateWelcomeMessage();
        }

        private void LoadBags()
        {
            // Загружаем все товары из БД
            bags = new ObservableCollection<Bags>(App.context.Bags.ToList());

            // Получаем список избранных товаров текущего пользователя из БД
            var userFavorites = App.context.Favorites
                .Where(f => f.UserId == App.CurrentUser.Id)
                .Select(f => f.BagId)
                .ToList();

            // Обновляем свойство IsInFavorites для каждого товара в коллекции
            foreach (var bag in bags)
            {
                bag.IsInFavorites = userFavorites.Contains(bag.Id);
            }

            BagsItemsControl.ItemsSource = bags;
        }

        private void UpdateWelcomeMessage()
        {
            if (App.CurrentUser != null)
            {
                WelcomeTextBlock.Text = $"Добро пожаловать, {App.CurrentUser.FirstName}!";
            }
        }

        // --- Кнопка "В КОРЗИНУ"
        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var bag = button?.Tag as Bags;

            if (bag != null)
            {
                // Проверяем, нет ли уже этого товара в корзине пользователя
                var existingItem = App.context.Cart.FirstOrDefault(c =>
                    c.UserId == App.CurrentUser.Id && c.BagId == bag.Id);

                if (existingItem == null)
                {
                    // Если нет - добавляем новый товар в корзину с количеством 1
                    App.context.Cart.Add(new Cart
                    {
                        UserId = App.CurrentUser.Id,
                        BagId = bag.Id,
                        Quantity = 1,
                        AddedDate = DateTime.Now
                    });
                    App.context.SaveChanges();

                    MessageBox.Show($"✓ {bag.Brand} {bag.Model} добавлена в корзину", "Добавлено", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Если есть - увеличиваем количество на 1
                    existingItem.Quantity++;
                    App.context.SaveChanges();

                    MessageBox.Show($"Количество {bag.Brand} {bag.Model} увеличено в корзине.", "Корзина", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                // Обновляем текст кнопки (если нужно)
                button.Content = "+ В КОРЗИНУ +";
            }
        }

        // --- Кнопка "В ИЗБРАННОЕ"
        private void AddToFavorites_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var bag = button?.Tag as Bags;

            if (bag != null)
            {
                // Ищем запись в избранном для этого пользователя и товара
                var favItem = App.context.Favorites.FirstOrDefault(f =>
                    f.UserId == App.CurrentUser.Id && f.BagId == bag.Id);

                if (favItem == null)
                {
                    // Если не найдено - добавляем в избранное
                    App.context.Favorites.Add(new Favorites
                    {
                        UserId = App.CurrentUser.Id,
                        BagId = bag.Id,
                        AddedDate = DateTime.Now
                    });

                    bag.IsInFavorites = true; // Меняем свойство для мгновенного обновления UI (сердечко станет красным)

                    MessageBox.Show($"❤ {bag.Brand} {bag.Model} добавлена в избранное", "Добавлено", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Если найдено - удаляем из избранного
                    App.context.Favorites.Remove(favItem);
                    bag.IsInFavorites = false; // Меняем свойство для мгновенного обновления UI (сердечко станет серым)

                    MessageBox.Show($"♡ {bag.Brand} {bag.Model} удалена из избранного", "Удалено", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                App.context.SaveChanges();
            }
        }

        // --- Навигация по кнопкам меню (можно оставить пустыми или реализовать логику)
        private void HomeButton_Click(object sender, RoutedEventArgs e) { LoadBags(); }
        private void FavoritesButton_Click(object sender, RoutedEventArgs e)
        {
            var favoritesWindow = new FavoritesWindow();
            favoritesWindow.Owner = this;
            favoritesWindow.ShowDialog();
            LoadBags(); // Перезагружаем товары, чтобы обновить статус избранного после закрытия окна.
        }
        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            var cartWindow = new CartWindow();
            cartWindow.Owner = this;
            cartWindow.ShowDialog();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var ProfileWindow = new ProfileWindow();
            ProfileWindow.ShowDialog();
        }
    }
}


