using NosovaCursah.Model;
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
        private ObservableCollection<Favorites> favoritesItems;

        public FavoritesWindow()
        {
            InitializeComponent();
            LoadFavorites();
        }

        private void LoadFavorites()
        {
            favoritesItems = new ObservableCollection<Favorites>(App.context.Favorites
                .Where(f => f.UserId == App.CurrentUser.Id)
                .ToList());

            FavoritesItemsControl.ItemsSource = favoritesItems.Select(f => f.Bags).ToList();

            if (!favoritesItems.Any())
            {
                MessageBox.Show("У вас пока нет избранных товаров.\nДобавьте понравившиеся сумки в избранное!",
                              "Избранное пусто", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RemoveFromFavorites_Click(object sender, RoutedEventArgs e)
        {

        }

        private void AddToCartFromFavorites_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}