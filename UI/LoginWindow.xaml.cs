using System.Windows;
using System.Windows.Input;
using DigitalAssetManager.Logic;

namespace DigitalAssetManager.UI
{
    public partial class LoginWindow : Window
    {
        private bool _isRegisterMode;

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void ToggleModeBtn_Click(object sender, RoutedEventArgs e)
        {
            _isRegisterMode = !_isRegisterMode;
            ErrorText.Visibility = Visibility.Collapsed;

            if (_isRegisterMode)
            {
                ModeTitle.Text = "Реєстрація нового користувача";
                ActionBtn.Content = "Зареєструватись";
                ToggleModeBtn.Content = "Вже є обліковка? Увійти";
                RegisterPanel.Visibility = Visibility.Visible;
            }
            else
            {
                ModeTitle.Text = "Авторизація";
                ActionBtn.Content = "Увійти";
                ToggleModeBtn.Content = "Немає обліковки? Зареєструватись";
                RegisterPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void ActionBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_isRegisterMode)
                TryRegister();
            else
                TryLogin();
        }

        private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                ActionBtn_Click(this, new RoutedEventArgs());
        }

        private void TryLogin()
        {
            var username = UsernameBox.Text.Trim();
            var password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Будь ласка, введіть логін та пароль.");
                return;
            }

            if (AuthService.Login(username, password))
            {
                LogService.LogAction(username, "Успішний вхід до системи");
                OpenMainWindow();
            }
            else
            {
                ShowError("Невірний логін або пароль.");
                LogService.LogAction(username, "Помилка входу: невірні облікові дані");
            }
        }

        private void TryRegister()
        {
            var username = UsernameBox.Text.Trim();
            var password = PasswordBox.Password;
            var confirm = ConfirmPasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Будь ласка, заповніть всі поля.");
                return;
            }

            if (password != confirm)
            {
                ShowError("Паролі не співпадають.");
                return;
            }

            var result = AuthService.Register(username, password);
            if (result.Success)
            {
                LogService.LogAction(username, "Новий користувач зареєструвався");
                OpenMainWindow();
            }
            else
            {
                ShowError(result.Error);
            }
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }

        private void OpenMainWindow()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
    }
}
