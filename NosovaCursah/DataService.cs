using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NosovaCursah
{
    public static class DataService
    {
        // Статичные данные пользователей
        private static List<User> _users = new List<User>();
        private static User _currentUser;

        // Статичные данные корзины и избранного
        private static ObservableCollection<Bag> _cart = new ObservableCollection<Bag>();
        private static ObservableCollection<Bag> _favorites = new ObservableCollection<Bag>();

        // Статичные данные заказов
        private static List<Order> _orders = new List<Order>();

        // Статичный список сумок
        private static List<Bag> _bags = new List<Bag>();

        static DataService()
        {
            InitializeBags();
            InitializeUsers();
        }

        #region Инициализация данных

        private static void InitializeBags()
        {
            _bags = new List<Bag>
            {
                new Bag
                {
                    Id = 1,
                    Brand = "Gucci",
                    Model = "GG Marmont",
                    Price = 1890.00m,
                    ImagePath = "/Image/gucci_marmont.jpg",
                    Description = "Сумка на плечо из стеганой кожи с цепочкой. Культовая модель Gucci в классическом дизайне.",
                    Rating = 4.8,
                    Reviews = 124,
                    IsInFavorites = false
                },
                new Bag
                {
                    Id = 2,
                    Brand = "Louis Vuitton",
                    Model = "Neverfull MM",
                    Price = 1560.00m,
                    ImagePath = "/Image/lv_neverfull.jpg",
                    Description = "Классическая сумка-тоут с боковыми завязками. Идеальный выбор для повседневного использования.",
                    Rating = 4.9,
                    Reviews = 342,
                    IsInFavorites = false
                },
                new Bag
                {
                    Id = 3,
                    Brand = "Chanel",
                    Model = "Classic Flap",
                    Price = 6800.00m,
                    ImagePath = "/Image/chanel_flap.jpg",
                    Description = "Легендарная сумка Chanel из стеганой кожи с цепочкой. Воплощение элегантности.",
                    Rating = 5.0,
                    Reviews = 89,
                    IsInFavorites = false
                },
                new Bag
                {
                    Id = 4,
                    Brand = "Hermès",
                    Model = "Birkin 30",
                    Price = 10500.00m,
                    ImagePath = "/Image/hermes_birkin.jpg",
                    Description = "Икона стиля. Ручная работа из кожи Togo. Статусная сумка с мировым именем.",
                    Rating = 5.0,
                    Reviews = 56,
                    IsInFavorites = false
                },
                new Bag
                {
                    Id = 5,
                    Brand = "Prada",
                    Model = "Re-Edition 2005",
                    Price = 1250.00m,
                    ImagePath = "/Image/prada_re.jpg",
                    Description = "Мини-сумка из нейлона с деталями из кожи Saffiano. Современная классика.",
                    Rating = 4.7,
                    Reviews = 203,
                    IsInFavorites = false
                },
                new Bag
                {
                    Id = 6,
                    Brand = "Dior",
                    Model = "Lady Dior",
                    Price = 4500.00m,
                    ImagePath = "/Image/dior_lady.jpg",
                    Description = "Сумка с каннажной стежкой и подвесками 'D.I.O.R.'. Изящный женственный аксессуар.",
                    Rating = 4.9,
                    Reviews = 167,
                    IsInFavorites = false
                },
                new Bag
                {
                    Id = 7,
                    Brand = "Saint Laurent",
                    Model = "Loulou",
                    Price = 2150.00m,
                    ImagePath = "/Image/ysl_loulou.jpg",
                    Description = "Сумка на плечо из стеганой кожи с шевроном. Сочетание рок-стиля и элегантности.",
                    Rating = 4.8,
                    Reviews = 145,
                    IsInFavorites = false
                },
                new Bag
                {
                    Id = 8,
                    Brand = "Bottega Veneta",
                    Model = "Cassette",
                    Price = 2600.00m,
                    ImagePath = "/Image/bottega_cassette.jpg",
                    Description = "Сумка-кассета из кожи с фирменным плетением Intrecciato. Минимализм высшего уровня.",
                    Rating = 4.8,
                    Reviews = 98,
                    IsInFavorites = false
                }
            };
        }

        private static void InitializeUsers()
        {
            _users = new List<User>
            {
                new User
                {
                    Id = 1,
                    FirstName = "Анна",
                    LastName = "Иванова",
                    Email = "anna@example.com",
                    Phone = "+7 (999) 123-45-67",
                    Password = "123456",
                    RegistrationDate = DateTime.Now.AddMonths(-3),
                    OrdersCount = 5,
                    TotalSpent = 12500
                },
                new User
                {
                    Id = 2,
                    FirstName = "Петр",
                    LastName = "Петров",
                    Email = "petr@example.com",
                    Phone = "+7 (999) 765-43-21",
                    Password = "123456",
                    RegistrationDate = DateTime.Now.AddMonths(-1),
                    OrdersCount = 2,
                    TotalSpent = 3400
                }
            };
        }

        #endregion

        #region Работа с сумками

        public static List<Bag> GetAllBags()
        {
            return _bags.ToList();
        }

        public static Bag GetBagById(int id)
        {
            return _bags.FirstOrDefault(b => b.Id == id);
        }

        #endregion

        #region Работа с пользователями

        public static bool Login(string email, string password)
        {
            var user = _users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                _currentUser = user;
                return true;
            }
            return false;
        }

        public static bool Register(string firstName, string lastName, string email, string phone, string password)
        {
            if (_users.Any(u => u.Email == email))
                return false;

            var newUser = new User
            {
                Id = _users.Max(u => u.Id) + 1,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Phone = phone,
                Password = password,
                RegistrationDate = DateTime.Now,
                OrdersCount = 0,
                TotalSpent = 0
            };

            _users.Add(newUser);
            return true;
        }

        public static User GetCurrentUser()
        {
            return _currentUser;
        }

        public static void Logout()
        {
            _currentUser = null;
            _cart.Clear();
        }

        public static void UpdateCurrentUser(string firstName, string lastName, string phone)
        {
            if (_currentUser != null)
            {
                _currentUser.FirstName = firstName;
                _currentUser.LastName = lastName;
                _currentUser.Phone = phone;
            }
        }

        public static void UpdateUserStats(decimal amount, int itemsCount)
        {
            if (_currentUser != null)
            {
                _currentUser.TotalSpent += amount;
                _currentUser.OrdersCount += 1;
            }
        }

        #endregion

        #region Работа с корзиной

        public static ObservableCollection<Bag> GetCart()
        {
            return _cart;
        }

        public static void AddToCart(Bag bag)
        {
            if (!_cart.Any(c => c.Id == bag.Id))
            {
                _cart.Add(bag);
            }
        }

        public static void RemoveFromCart(Bag bag)
        {
            var item = _cart.FirstOrDefault(c => c.Id == bag.Id);
            if (item != null)
            {
                _cart.Remove(item);
            }
        }

        public static void ClearCart()
        {
            _cart.Clear();
        }

        public static decimal GetCartTotal()
        {
            return _cart.Sum(c => c.Price);
        }

        public static int GetCartCount()
        {
            return _cart.Count;
        }

        #endregion

        #region Работа с избранным

        public static ObservableCollection<Bag> GetFavorites()
        {
            return _favorites;
        }

        public static void AddToFavorites(Bag bag)
        {
            if (!_favorites.Any(f => f.Id == bag.Id))
            {
                _favorites.Add(bag);
                bag.IsInFavorites = true;
            }
        }

        public static void RemoveFromFavorites(Bag bag)
        {
            var item = _favorites.FirstOrDefault(f => f.Id == bag.Id);
            if (item != null)
            {
                _favorites.Remove(item);
                bag.IsInFavorites = false;
            }
        }

        public static bool IsInFavorites(int bagId)
        {
            return _favorites.Any(f => f.Id == bagId);
        }

        public static int GetFavoritesCount()
        {
            return _favorites.Count;
        }

        #endregion

        #region Работа с заказами

        public static void SaveOrder(Order order)
        {
            _orders.Add(order);
        }

        public static List<Order> GetUserOrders()
        {
            if (_currentUser != null)
            {
                return _orders.Where(o => o.Email == _currentUser.Email).OrderByDescending(o => o.OrderDate).ToList();
            }
            return new List<Order>();
        }

        #endregion
    }
}