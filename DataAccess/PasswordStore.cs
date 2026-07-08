using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DigitalAssetManager.Models;

namespace DigitalAssetManager.DataAccess
{
    public static class PasswordStore
    {
        private static readonly string _filePath = "users.json";
        private static Dictionary<string, UserData> _users = new();

        public struct UserData
        {
            public string PasswordHash;
            public UserRole Role;
        }

        static PasswordStore()
        {
            Load();
        }

        public static bool TryAuthenticate(string username, string password, out UserRole role)
        {
            role = UserRole.User;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return false;

            var hash = HashPassword(password);
            if (_users.TryGetValue(username.ToLower(), out var userData) && userData.PasswordHash == hash)
            {
                role = userData.Role;
                return true;
            }
            return false;
        }

        public static (bool Success, string Error) RegisterUser(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                return (false, "Логін не може бути порожнім.");
            if (username.Length < 3)
                return (false, "Логін має містити щонайменше 3 символи.");
            if (string.IsNullOrWhiteSpace(password))
                return (false, "Пароль не може бути порожнім.");
            if (password.Length < 4)
                return (false, "Пароль має містити щонайменше 4 символи.");

            var key = username.ToLower();
            if (_users.ContainsKey(key))
                return (false, "Користувач з таким логіном вже існує.");

            _users[key] = new UserData
            {
                PasswordHash = HashPassword(password),
                Role = UserRole.User
            };
            Save();
            JsonDataService.CreateEmptyForUser(key);
            return (true, string.Empty);
        }

        public static bool UserExists(string username)
        {
            return _users.ContainsKey(username.ToLower());
        }

        private static void SeedDefaults()
        {
            if (_users.Count > 0) return;
            _users["admin"] = new UserData { PasswordHash = HashPassword("admin123"), Role = UserRole.Admin };
            _users["user"] = new UserData { PasswordHash = HashPassword("user123"), Role = UserRole.User };
            Save();
        }

        private static string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }

        public static void Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    SeedDefaults();
                    return;
                }
                var json = File.ReadAllText(_filePath);
                var list = JsonSerializer.Deserialize<List<User>>(json);
                _users.Clear();
                if (list != null)
                {
                    foreach (var u in list)
                        _users[u.Username.ToLower()] = new UserData { PasswordHash = u.PasswordHash, Role = u.Role };
                }
            }
            catch
            {
                _users.Clear();
                SeedDefaults();
            }
        }

        public static void Save()
        {
            try
            {
                var list = _users.Select(kv => new User
                {
                    Username = kv.Key,
                    PasswordHash = kv.Value.PasswordHash,
                    Role = kv.Value.Role
                }).ToList();
                var json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch { }
        }
    }
}
