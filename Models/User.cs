namespace DigitalAssetManager.Models
{
    public enum UserRole
    {
        Admin,
        User
    }

    public class User
    {
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;
    }
}
