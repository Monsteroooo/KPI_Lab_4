// AuthService.cs — Авторизація (реєстрація і вхід)

using System.Security.Cryptography;
using System.Text;

namespace AirlineBooking
{
    public static class AuthService
    {
        // Хешування пароля через SHA-256 (не зберігаємо пароль у відкритому вигляді)
        private static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }

        // Реєстрація нового користувача
        // Повертає нового User або null, якщо логін вже зайнятий
        public static User? Register(AppData data, string username, string password,
                                     string fullName, UserRole role)
        {
            // Перевірка: чи існує вже такий логін
            bool alreadyExists = data.Users.Any(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            if (alreadyExists)
                return null;

            // Генерація нового Id
            int newId = data.Users.Count > 0 ? data.Users.Max(u => u.Id) + 1 : 1;

            User newUser = new()
            {
                Id = newId,
                Username = username,
                PasswordHash = HashPassword(password),
                FullName = fullName,
                Role = role
            };

            data.Users.Add(newUser);
            DataStorage.Save(data);

            return newUser;
        }

        // Вхід у систему
        // Повертає User або null, якщо логін/пароль неправильні
        public static User? Login(AppData data, string username, string password)
        {
            string hash = HashPassword(password);

            return data.Users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.PasswordHash == hash);
        }
    }
}
