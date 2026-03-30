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
using System.Windows.Shapes;

namespace NosovaCursah.Windows
{
    /// <summary>
    /// Логика взаимодействия для FavoritesWindow.xaml
    /// </summary>
    public partial class FavoritesWindow : Window
    {
        private ObservableCollection<Bag> favorites;

        public FavoritesWindow()
        {
            InitializeComponent();
            LoadFavorites();
        }

        private void LoadFavorites()
        {
            favorites = DataService.GetFavorites();
            FavoritesItemsControl.ItemsSource = favorites.ToList();

            if (favorites.Count == 0)
            {
                MessageBox.Show("У вас пока нет избранных товаров.\nДобавьте понравившиеся сумки в избранное!",
                              "Избранное пусто", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void AddToCartFromFavorites_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var bag = button?.Tag as Bag;

            if (bag != null)
            {
                DataService.AddToCart(bag);
                MessageBox.Show($"{bag.Brand} {bag.Model} добавлена в корзину!",
                              "Добавлено", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void RemoveFromFavorites_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var bag = button?.Tag as Bag;

            if (bag != null)
            {
                var result = MessageBox.Show($"Удалить {bag.Brand} {bag.Model} из избранного?",
                                            "Подтверждение удаления",
                                            MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    DataService.RemoveFromFavorites(bag);
                    LoadFavorites();
                }
            }
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
    }
}