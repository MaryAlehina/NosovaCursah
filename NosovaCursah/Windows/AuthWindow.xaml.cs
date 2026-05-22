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
    /// Логика взаимодействия для AuthWindow.xaml
    /// </summary>
    public partial class AuthWindow : Window
    {
        private int failedEntryCount = 0;

        public AuthWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(LoginEmailTextBox.Text) || string.IsNullOrEmpty(LoginPasswordBox.Password))
            {
                MessageBox.Show("Заполните все поля!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            App.CurrentUser = App.context.Users
                .FirstOrDefault(u => u.Email == LoginEmailTextBox.Text && u.Password == LoginPasswordBox.Password);

            if (App.CurrentUser != null)
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                Close();
            }
            else
            {
                var user = App.context.Users.FirstOrDefault(u => u.Email == LoginEmailTextBox.Text);
                if (user == null)
                {
                    MessageBox.Show("Пользователь с таким email не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    failedEntryCount++;
                    MessageBox.Show($"Неверный пароль. Осталось попыток: {3 - failedEntryCount} из 3", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    if (failedEntryCount >= 3)
                    {
                        user.IsActive = false;
                        App.context.SaveChanges();
                        MessageBox.Show("Пользователь заблокирован!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                        failedEntryCount = 0;
                    }
                }
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Show();
            Close();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        protected override void OnMouseLeftButtonDown(System.Windows.Input.MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            DragMove();
        }
    }
}