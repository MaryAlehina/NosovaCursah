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
        private string currentCaptcha = "";

        public AuthWindow()
        {
            InitializeComponent();
            GenerateCaptcha();
        }

        private void GenerateCaptcha()
        {
            Random random = new Random();
            int num1 = random.Next(10, 99);
            int num2 = random.Next(10, 99);
            currentCaptcha = (num1 + num2).ToString();
            CaptchaText.Text = $"{num1} + {num2} = ?";
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(LoginEmailTextBox.Text) ||
        string.IsNullOrEmpty(LoginPasswordBox.Password) ||
        string.IsNullOrEmpty(CaptchaTextBox.Text))
            {
                MessageBox.Show("Заполните все поля, включая капчу!", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            // Проверка капчи
            if (CaptchaTextBox.Text != currentCaptcha)
            {
                MessageBox.Show("Неверная капча! Попробуйте снова.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                GenerateCaptcha();
                CaptchaTextBox.Clear();
                return;
            }

            App.CurrentUser = App.context.Users
                .FirstOrDefault(u => u.Email == LoginEmailTextBox.Text &&
                                     u.Password == LoginPasswordBox.Password &&
                                     u.IsActive == true);

            if (App.CurrentUser != null)
            {
                // ПРОВЕРКА РОЛИ: если админ - открываем админку, иначе - обычное главное окно
                if (App.CurrentUser.Role == "Admin")
                {
                    AdminWindow adminWindow = new AdminWindow();
                    adminWindow.Show();
                }
                else
                {
                    MainWindow mainWindow = new MainWindow();
                    mainWindow.Show();
                }
                Close();
            }
            else
            {
                var user = App.context.Users.FirstOrDefault(u => u.Email == LoginEmailTextBox.Text);
                if (user == null)
                {
                    MessageBox.Show("Пользователь с таким email не найден.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else if (!user.IsActive)
                {
                    MessageBox.Show("Ваш аккаунт заблокирован. Обратитесь к администратору.", "Доступ запрещен",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    failedEntryCount++;
                    MessageBox.Show($"Неверный пароль. Осталось попыток: {3 - failedEntryCount} из 3",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);

                    if (failedEntryCount >= 3)
                    {
                        user.IsActive = false;
                        App.context.SaveChanges();
                        MessageBox.Show("Пользователь заблокирован!", "Информация",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        failedEntryCount = 0;
                    }
                }
                GenerateCaptcha();
                CaptchaTextBox.Clear();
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

        private void RefreshCaptcha_Click(object sender, RoutedEventArgs e)
        {
            GenerateCaptcha();
            CaptchaTextBox.Clear();
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            DragMove();
        }
    }
}