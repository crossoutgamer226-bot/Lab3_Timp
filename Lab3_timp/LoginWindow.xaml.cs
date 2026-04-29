using System.Windows;
using AuthLib;
using AuthLib.Models;

namespace Lab3_timp
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService _auth;

        // ← сюда App.xaml.cs сможет получить авторизованного пользователя
        public UserPermissions? AuthorizedUser { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();
            _auth = new AuthService("USERS.txt");
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            var user = _auth.Authorize(login, password);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            // сохраняем пользователя
            AuthorizedUser = user;

            // закрываем окно и возвращаем управление App.xaml.cs
            DialogResult = true;
            Close();
        }
    }
}
