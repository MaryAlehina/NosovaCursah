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
        public AuthWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginEmailTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите email", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                LoginEmailTextBox.Focus();
                return;
            }

            if (string.IsNullOrEmpty(LoginPasswordBox.Password))
            {
                MessageBox.Show("Пожалуйста, введите пароль", "Внимание",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                LoginPasswordBox.Focus();
                return;
            }

            if (DataService.Login(LoginEmailTextBox.Text, LoginPasswordBox.Password))
            {
                var mainWindow = new MainWindow();
                mainWindow.Show();
                Close();
            }
            else
            {
                MessageBox.Show("Неверный email или пароль.\nПопробуйте: anna@example.com / 123456",
                              "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                LoginPasswordBox.Clear();
                LoginPasswordBox.Focus();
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

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            this.DragMove();
        }
    }
}