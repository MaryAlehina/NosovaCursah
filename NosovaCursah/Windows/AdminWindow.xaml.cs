using NosovaCursah.Model;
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
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace NosovaCursah.Windows
{
    /// <summary>
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        private List<Orders> allOrders;
        private List<Orders> filteredOrders;
        private Orders selectedOrder;
        private List<Users> allUsers;
        private List<Users> filteredUsers;

        public AdminWindow()
        {
            InitializeComponent();
            LoadOrders();
            LoadUsers();
        }

        private void LoadOrders()
        {
            allOrders = App.context.Orders.ToList();
            filteredOrders = new List<Orders>(allOrders);
            OrdersListView.ItemsSource = filteredOrders;
        }

        private void LoadUsers()
        {
            allUsers = App.context.Users.ToList();
            filteredUsers = new List<Users>(allUsers);
            UsersListView.ItemsSource = filteredUsers;
        }

        private void StatusFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //var selectedItem = StatusFilterComboBox.SelectedItem as ComboBoxItem;
            //if (selectedItem != null)
            //{
            //    string filter = selectedItem.Content.ToString();
            //    if (filter == "Все заказы")
            //    {
            //        //filteredOrders = new List<Orders>(allOrders);
            //    }
            //    else
            //    {
            //        filteredOrders = allOrders.Where(o => o.Status == filter).ToList();
            //    }
            //   // OrdersListView.ItemsSource = filteredOrders;
            //}
        }

        private void OrdersListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (OrdersListView.SelectedItem != null)
            {
                selectedOrder = OrdersListView.SelectedItem as Orders;
                LoadOrderDetails(selectedOrder);
            }
        }

        private void LoadOrderDetails(Orders order)
        {
            OrderNumberText.Text = order.OrderNumber;
            OrderDateText.Text = order.OrderDate.ToString("dd.MM.yyyy HH:mm");
            CustomerNameText.Text = order.CustomerName;
            PhoneText.Text = order.Phone;
            EmailText.Text = order.Email;
            AddressText.Text = order.Address;
            PaymentText.Text = order.PaymentMethod;
            TotalAmountDetailsText.Text = $"{order.TotalAmount:N0} ₽";
            CommentText.Text = order.Comment ?? "—";

            // Устанавливаем текущий статус в комбобоксе
            foreach (ComboBoxItem item in StatusComboBox.Items)
            {
                if (item.Content.ToString() == order.Status)
                {
                    StatusComboBox.SelectedItem = item;
                    break;
                }
            }

            AdminCommentTextBox.Text = order.AdminComment ?? "";

            // Загружаем товары в заказе
            var orderItems = App.context.OrderItems
                .Where(oi => oi.OrderId == order.Id)
                .Select(oi => new
                {
                    BagName = App.context.Bags.FirstOrDefault(b => b.Id == oi.BagId).Brand + " " +
                              App.context.Bags.FirstOrDefault(b => b.Id == oi.BagId).Model,
                    oi.Quantity,
                    Price = oi.PriceAtOrder,
                    Total = oi.PriceAtOrder * oi.Quantity
                }).ToList();

            OrderItemsListView.ItemsSource = orderItems;
        }

        private void UpdateStatusButton_Click(object sender, RoutedEventArgs e)
        {
            if (selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ для обновления статуса.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedStatus = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            if (selectedStatus != null)
            {
                selectedOrder.Status = selectedStatus;
                selectedOrder.AdminComment = AdminCommentTextBox.Text;
                App.context.SaveChanges();

                MessageBox.Show($"Статус заказа #{selectedOrder.OrderNumber} обновлен на '{selectedStatus}'",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                LoadOrders();
                LoadOrderDetails(selectedOrder);
            }
        }

        private void UserSearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            //////string searchText = UserSearchTextBox.Text.ToLower();
            //////if (string.IsNullOrWhiteSpace(searchText))
            //////{
            //////    filteredUsers = new List<Users>(allUsers);
            //////}
            //////else
            //////{
            //////    filteredUsers = allUsers.Where(u =>
            //////        u.FirstName.ToLower().Contains(searchText) ||
            //////        u.LastName.ToLower().Contains(searchText) ||
            //////        u.Email.ToLower().Contains(searchText) ||
            //////        u.Phone.Contains(searchText)).ToList();
            //////}
            //////UsersListView.ItemsSource = filteredUsers;
        }

        private void BlockUserButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedUser = UsersListView.SelectedItem as Users;
            if (selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя для блокировки.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selectedUser.Role == "Admin")
            {
                MessageBox.Show("Нельзя заблокировать администратора.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            selectedUser.IsActive = false;
            App.context.SaveChanges();
            MessageBox.Show($"Пользователь {selectedUser.FirstName} {selectedUser.LastName} заблокирован.",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadUsers();
        }

        private void UnblockUserButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedUser = UsersListView.SelectedItem as Users;
            if (selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя для разблокировки.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            selectedUser.IsActive = true;
            App.context.SaveChanges();
            MessageBox.Show($"Пользователь {selectedUser.FirstName} {selectedUser.LastName} разблокирован.",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadUsers();
        }

        private void MakeAdminButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedUser = UsersListView.SelectedItem as Users;
            if (selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selectedUser.Role == "Admin")
            {
                MessageBox.Show("Пользователь уже является администратором.", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            selectedUser.Role = "Admin";
            App.context.SaveChanges();
            MessageBox.Show($"Пользователь {selectedUser.FirstName} {selectedUser.LastName} назначен администратором.",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadUsers();
        }
    }
}
