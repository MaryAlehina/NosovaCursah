using NosovaCursah;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NosovaCursah
{
    public static class StorageService
    {
        private static readonly string AppDataFolder;
        private static readonly string FavoritesFile;
        private static readonly string CartFile;
        private static readonly string UserSettingsFile;
        private static readonly string OrdersFile;
        private static readonly string UserDataFile;

        static StorageService()
        {
            // Создаем папку приложения в AppData
            AppDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "LuxuryBags");

            // Создаем папку, если её нет
            if (!Directory.Exists(AppDataFolder))
            {
                Directory.CreateDirectory(AppDataFolder);
            }

            // Определяем пути к файлам
            FavoritesFile = Path.Combine(AppDataFolder, "favorites.json");
            CartFile = Path.Combine(AppDataFolder, "cart.json");
            UserSettingsFile = Path.Combine(AppDataFolder, "user_settings.json");
            OrdersFile = Path.Combine(AppDataFolder, "orders.json");
            UserDataFile = Path.Combine(AppDataFolder, "user_data.json");
        }

        #region Избранное (Favorites)

        /// <summary>
        /// Сохранить избранные товары
        /// </summary>
        public static void SaveFavorites(ObservableCollection<Bag> favorites)
        {
            try
            {
                var favoritesData = favorites.Select(b => new StoredBag
                {
                    Id = b.Id,
                    Brand = b.Brand,
                    Model = b.Model,
                    Price = b.Price,
                    ImagePath = b.ImagePath,
                    Description = b.Description,
                    Rating = b.Rating,
                    Reviews = b.Reviews,
                    AddedDate = DateTime.Now
                }).ToList();

                
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения избранного: {ex.Message}");
            }
        }

        /// <summary>
        /// Загрузить избранные товары
        /// </summary>
        public static List<StoredBag> LoadFavorites()
        {
            try
            {
                if (File.Exists(FavoritesFile))
                {
                    var json = File.ReadAllText(FavoritesFile);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки избранного: {ex.Message}");
            }
            return new List<StoredBag>();
        }

        /// <summary>
        /// Получить количество избранных товаров
        /// </summary>
        public static int GetFavoritesCount()
        {
            var favorites = LoadFavorites();
            return favorites.Count;
        }

        /// <summary>
        /// Проверить, находится ли товар в избранном
        /// </summary>
        public static bool IsInFavorites(int bagId)
        {
            var favorites = LoadFavorites();
            return favorites.Any(f => f.Id == bagId);
        }

        /// <summary>
        /// Добавить в избранное
        /// </summary>
        public static void AddToFavorites(Bag bag)
        {
            var favorites = LoadFavorites();
            if (!favorites.Any(f => f.Id == bag.Id))
            {
                favorites.Add(new StoredBag
                {
                    Id = bag.Id,
                    Brand = bag.Brand,
                    Model = bag.Model,
                    Price = bag.Price,
                    ImagePath = bag.ImagePath,
                    Description = bag.Description,
                    Rating = bag.Rating,
                    Reviews = bag.Reviews,
                    AddedDate = DateTime.Now
                });

                
            }
        }

        /// <summary>
        /// Удалить из избранного
        /// </summary>
        public static void RemoveFromFavorites(int bagId)
        {
            var favorites = LoadFavorites();
            var item = favorites.FirstOrDefault(f => f.Id == bagId);
            if (item != null)
            {
                favorites.Remove(item);
            }
        }

        #endregion

        #region Корзина (Cart)

        /// <summary>
        /// Сохранить корзину
        /// </summary>
        public static void SaveCart(ObservableCollection<Bag> cart)
        {
            try
            {
                var cartData = cart.Select(b => new StoredBag
                {
                    Id = b.Id,
                    Brand = b.Brand,
                    Model = b.Model,
                    Price = b.Price,
                    ImagePath = b.ImagePath,
                    Description = b.Description,
                    Rating = b.Rating,
                    Reviews = b.Reviews,
                    AddedDate = DateTime.Now
                }).ToList();

                
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения корзины: {ex.Message}");
            }
        }

        /// <summary>
        /// Загрузить корзину
        /// </summary>
        public static List<StoredBag> LoadCart()
        {
            try
            {
                if (File.Exists(CartFile))
                {
                    var json = File.ReadAllText(CartFile);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки корзины: {ex.Message}");
            }
            return new List<StoredBag>();
        }

        /// <summary>
        /// Получить общую сумму корзины
        /// </summary>
        public static decimal GetCartTotal()
        {
            var cart = LoadCart();
            return cart.Sum(c => c.Price * (c.Quantity > 0 ? c.Quantity : 1));
        }

        /// <summary>
        /// Получить количество товаров в корзине
        /// </summary>
        public static int GetCartCount()
        {
            var cart = LoadCart();
            return cart.Sum(c => c.Quantity > 0 ? c.Quantity : 1);
        }

        #endregion

        #region Настройки пользователя (User Settings)

        /// <summary>
        /// Сохранить настройки пользователя
        /// </summary>
        public static void SaveUserSettings(UserSettings settings)
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения настроек: {ex.Message}");
            }
        }

        /// <summary>
        /// Загрузить настройки пользователя
        /// </summary>
        public static UserSettings LoadUserSettings()
        {
            try
            {
                if (File.Exists(UserSettingsFile))
                {
                    var json = File.ReadAllText(UserSettingsFile);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки настроек: {ex.Message}");
            }
            return new UserSettings();
        }

        #endregion

        #region Заказы (Orders)

        /// <summary>
        /// Сохранить заказ
        /// </summary>
        public static void SaveOrder(Order order)
        {
            try
            {
                var orders = LoadAllOrders();
                orders.Add(order);

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения заказа: {ex.Message}");
            }
        }

        /// <summary>
        /// Загрузить все заказы
        /// </summary>
        public static List<Order> LoadAllOrders()
        {
            try
            {
                if (File.Exists(OrdersFile))
                {
                    var json = File.ReadAllText(OrdersFile);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки заказов: {ex.Message}");
            }
            return new List<Order>();
        }

        /// <summary>
        /// Загрузить заказы пользователя по email
        /// </summary>
        public static List<Order> LoadUserOrders(string email)
        {
            var allOrders = LoadAllOrders();
            return allOrders.Where(o => o.Email == email).OrderByDescending(o => o.OrderDate).ToList();
        }

        #endregion

        #region Данные пользователя (User Data)

        /// <summary>
        /// Сохранить данные пользователя
        /// </summary>
        public static void SaveUserData(User user)
        {
            try
            {
                var usersData = LoadAllUsers();
                var existingUser = usersData.FirstOrDefault(u => u.Email == user.Email);

                if (existingUser != null)
                {
                    existingUser.FirstName = user.FirstName;
                    existingUser.LastName = user.LastName;
                    existingUser.Phone = user.Phone;
                    existingUser.Password = user.Password;
                }
                else
                {
                    usersData.Add(user);
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения данных пользователя: {ex.Message}");
            }
        }

        /// <summary>
        /// Загрузить всех пользователей
        /// </summary>
        public static List<User> LoadAllUsers()
        {
            try
            {
                if (File.Exists(UserDataFile))
                {
                    var json = File.ReadAllText(UserDataFile);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки пользователей: {ex.Message}");
            }
            return new List<User>();
        }

        /// <summary>
        /// Найти пользователя по email
        /// </summary>
        public static User FindUserByEmail(string email)
        {
            var users = LoadAllUsers();
            return users.FirstOrDefault(u => u.Email == email);
        }

        /// <summary>
        /// Проверить существование пользователя
        /// </summary>
        public static bool UserExists(string email)
        {
            return FindUserByEmail(email) != null;
        }

        /// <summary>
        /// Обновить статистику пользователя
        /// </summary>
        public static void UpdateUserStats(string email, decimal amount, int itemsCount)
        {
            var users = LoadAllUsers();
            var user = users.FirstOrDefault(u => u.Email == email);

            if (user != null)
            {
                user.TotalSpent += amount;
                user.OrdersCount += 1;
                SaveUserData(user);
            }
        }

        #endregion

        #region Очистка данных

        /// <summary>
        /// Очистить все данные пользователя
        /// </summary>
        public static void ClearAllUserData()
        {
            try
            {
                if (File.Exists(FavoritesFile))
                    File.Delete(FavoritesFile);

                if (File.Exists(CartFile))
                    File.Delete(CartFile);

                if (File.Exists(UserSettingsFile))
                    File.Delete(UserSettingsFile);

                // Очищаем данные текущего пользователя из памяти
                System.Diagnostics.Debug.WriteLine("Все данные пользователя очищены");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка очистки данных: {ex.Message}");
            }
        }

        /// <summary>
        /// Получить размер хранилища в байтах
        /// </summary>
        public static long GetStorageSize()
        {
            long totalSize = 0;

            try
            {
                if (File.Exists(FavoritesFile))
                    totalSize += new FileInfo(FavoritesFile).Length;

                if (File.Exists(CartFile))
                    totalSize += new FileInfo(CartFile).Length;

                if (File.Exists(UserSettingsFile))
                    totalSize += new FileInfo(UserSettingsFile).Length;

                if (File.Exists(OrdersFile))
                    totalSize += new FileInfo(OrdersFile).Length;

                if (File.Exists(UserDataFile))
                    totalSize += new FileInfo(UserDataFile).Length;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка получения размера: {ex.Message}");
            }

            return totalSize;
        }

        /// <summary>
        /// Получить путь к папке с данными
        /// </summary>
        public static string GetDataFolderPath()
        {
            return AppDataFolder;
        }

        #endregion

        #region Бэкап и восстановление

        /// <summary>
        /// Создать бэкап всех данных
        /// </summary>
        public static async Task<bool> CreateBackupAsync()
        {
            try
            {
                var backupFolder = Path.Combine(AppDataFolder, "Backups",
                    $"backup_{DateTime.Now:yyyyMMdd_HHmmss}");

                if (!Directory.Exists(backupFolder))
                    Directory.CreateDirectory(backupFolder);

                // Копируем все файлы
                foreach (var file in Directory.GetFiles(AppDataFolder, "*.json"))
                {
                    var fileName = Path.GetFileName(file);
                    var destFile = Path.Combine(backupFolder, fileName);
                    File.Copy(file, destFile, true);
                }

                // Удаляем старые бэкапы (оставляем последние 5)
                var backupsDir = Path.Combine(AppDataFolder, "Backups");
                if (Directory.Exists(backupsDir))
                {
                    var backups = Directory.GetDirectories(backupsDir)
                        .OrderByDescending(d => d)
                        .Skip(5);

                    foreach (var backup in backups)
                    {
                        Directory.Delete(backup, true);
                    }
                }

                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка создания бэкапа: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Восстановить данные из последнего бэкапа
        /// </summary>
        public static async Task<bool> RestoreFromBackupAsync()
        {
            try
            {
                var backupsDir = Path.Combine(AppDataFolder, "Backups");
                if (!Directory.Exists(backupsDir))
                    return false;

                var latestBackup = Directory.GetDirectories(backupsDir)
                    .OrderByDescending(d => d)
                    .FirstOrDefault();

                if (latestBackup == null)
                    return false;

                // Копируем файлы из бэкапа
                foreach (var file in Directory.GetFiles(latestBackup, "*.json"))
                {
                    var fileName = Path.GetFileName(file);
                    var destFile = Path.Combine(AppDataFolder, fileName);
                    File.Copy(file, destFile, true);
                }

                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка восстановления из бэкапа: {ex.Message}");
                return false;
            }
        }

        #endregion
    }

    #region Модели для хранения

    /// <summary>
    /// Модель для хранения информации о сумке
    /// </summary>
    public class StoredBag
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; }
        public string Description { get; set; }
        public double Rating { get; set; }
        public int Reviews { get; set; }
        public DateTime AddedDate { get; set; }
        public int Quantity { get; set; } = 1;
    }

    /// <summary>
    /// Настройки пользователя
    /// </summary>
    public class UserSettings
    {
        public bool DarkMode { get; set; } = false;
        public bool NotificationsEnabled { get; set; } = true;
        public string Language { get; set; } = "ru-RU";
        public string Currency { get; set; } = "RUB";
        public bool SavePaymentInfo { get; set; } = false;
        public bool AutoSaveCart { get; set; } = true;
        public DateTime LastLoginDate { get; set; }
        public List<string> SearchHistory { get; set; } = new List<string>();
        public Dictionary<string, string> Preferences { get; set; } = new Dictionary<string, string>();

        public UserSettings()
        {
            Preferences = new Dictionary<string, string>
            {
                { "sortBy", "popular" },
                { "viewMode", "grid" },
                { "itemsPerPage", "12" }
            };
        }
    }

    #endregion
}