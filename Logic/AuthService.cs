using DigitalAssetManager.DataAccess;
using DigitalAssetManager.Models;

namespace DigitalAssetManager.Logic
{
    public static class AuthService
    {
        public static User? CurrentUser { get; private set; }
        public static bool IsAuthenticated => CurrentUser != null;
        public static bool IsAdmin => CurrentUser?.Role == UserRole.Admin;

        public static event EventHandler? AuthChanged;

        public static bool Login(string username, string password)
        {
            if (PasswordStore.TryAuthenticate(username, password, out var role))
            {
                CurrentUser = new User
                {
                    Username = username.ToLower(),
                    Role = role
                };
                DataStore.InitializeForUser(CurrentUser.Username);
                AuthChanged?.Invoke(null, EventArgs.Empty);
                return true;
            }
            return false;
        }

        public static (bool Success, string Error) Register(string username, string password)
        {
            var result = PasswordStore.RegisterUser(username, password);
            if (result.Success)
            {
                CurrentUser = new User
                {
                    Username = username.ToLower(),
                    Role = Models.UserRole.User
                };
                DataStore.InitializeForUser(CurrentUser.Username);
                AuthChanged?.Invoke(null, EventArgs.Empty);
            }
            return result;
        }

        public static void Logout()
        {
            CurrentUser = null;
            AuthChanged?.Invoke(null, EventArgs.Empty);
        }
    }
}
