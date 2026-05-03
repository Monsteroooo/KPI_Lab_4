// DataStorage.cs — Файлова система (серіалізація / десеріалізація)

using System.Text.Json;

namespace AirlineBooking
{
    // Контейнер для всіх даних, що зберігаються у файлі
    public class AppData
    {
        public List<User> Users { get; set; } = new();
        public List<Flight> Flights { get; set; } = new();
        public List<Booking> Bookings { get; set; } = new();
    }

    public static class DataStorage
    {
        private const string FilePath = "data.json";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,           // Зручне читання файлу
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        };

        // Завантажити дані з файлу (або створити порожній AppData, якщо файл не існує)
        public static AppData Load()
        {
            if (!File.Exists(FilePath))
                return new AppData();

            string json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<AppData>(json, JsonOptions) ?? new AppData();
        }

        // Зберегти дані у файл
        public static void Save(AppData data)
        {
            string json = JsonSerializer.Serialize(data, JsonOptions);
            File.WriteAllText(FilePath, json);
        }
    }
}
