using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NosovaCursah
{
    public static class AuthService
    {
        private static List<User> _users = new List<User>();
        public static User CurrentUser { get; private set; }

        static AuthService()
        {
            // Тестовый пользователь
            _users.Add(new User
            {
                Id = 1,
                FirstName = "Анна",
                LastName = "Иванова",
                Email = "anna@example.com",
                Phone = "+7 (999) 123-45-67",
                Password = "123456",
                RegistrationDate = System.DateTime.Now.AddMonths(-3),
                OrdersCount = 5,
                TotalSpent = 12500
            });
        }

        public static bool Register(string firstName, string lastName, string email, string phone, string password)
        {
            if (_users.Any(u => u.Email == email))
                return false;

            _users.Add(new User
            {
                Id = _users.Count + 1,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Phone = phone,
                Password = password,
                RegistrationDate = System.DateTime.Now,
                OrdersCount = 0,
                TotalSpent = 0
            });
            return true;
        }

        public static bool Login(string email, string password)
        {
            var user = _users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                CurrentUser = user;
                return true;
            }
            return false;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}