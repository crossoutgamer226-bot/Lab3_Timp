using AuthLib.Models;

namespace AuthLib
{
    public class AuthService
    {
        private readonly string _filePath;
        private readonly List<UserPermissions> _users = new();

        public AuthService(string filePath = "USERS.txt")
        {
            _filePath = filePath;
            LoadUsers();
        }

        private void LoadUsers()
        {
            if (!File.Exists(_filePath))
                throw new FileNotFoundException("Файл USERS не найден", _filePath);

            var lines = File.ReadAllLines(_filePath);
            UserPermissions? current = null;

            foreach (var raw in lines)
            {
                // Убираем BOM, пробелы и пустые строки
                var line = raw.Trim().Trim('\uFEFF');
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // Новый пользователь
                if (line.StartsWith("#"))
                {
                    var parts = line.Substring(1)
                                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                    if (parts.Length < 2)
                        continue;

                    current = new UserPermissions
                    {
                        UserName = parts[0],
                        Password = parts[1]
                    };

                    _users.Add(current);
                }
                else if (current != null)
                {
                    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length < 2)
                        continue;

                    string menuItem = parts[0];

                    // Безопасный разбор статуса
                    if (!int.TryParse(parts[1], out int status))
                        status = 0;

                    current.MenuStatuses[menuItem] = status;
                }
            }
        }

        public UserPermissions? Authorize(string username, string password)
        {
            return _users.FirstOrDefault(u =>
                u.UserName == username && u.Password == password);
        }
    }
}
