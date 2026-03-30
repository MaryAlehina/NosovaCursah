using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для ProfileWindow.xaml
    /// </summary>
    public partial class ProfileWindow : Window
    {
        public ProfileWindow()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            var user = DataService.GetCurrentUser();
            if (user != null)
            {
                UserNameTextBlock.Text = $"{user.FirstName} {user.LastName}";
                FirstNameValue.Text = user.FirstName;
                LastNameValue.Text = user.LastName;
                EmailValue.Text = user.Email;
                PhoneValue.Text = user.Phone;
                RegistrationDateValue.Text = user.RegistrationDate.ToString("dd MMMM yyyy");

                OrdersCountText.Text = user.OrdersCount.ToString();
                FavoritesCountText.Text = DataService.GetFavoritesCount().ToString();
                TotalSpentText.Text = $"{user.TotalSpent:N0} ₽";
            }
            else
            {
                MessageBox.Show("Пользователь не авторизован", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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