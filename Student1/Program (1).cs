// Program.cs — Консольне меню (головна точка входу)

namespace AirlineBooking
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Завантажуємо дані з файлу при старті
            AppData data = DataStorage.Load();

            // Якщо база порожня — додаємо тестові рейси і тестового агента
            if (data.Users.Count == 0)
                SeedTestData(data);

            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Система бронювання авіаквитків ===\n");

            // Головне меню авторизації
            User? currentUser = null;

            while (currentUser == null)
            {
                currentUser = ShowAuthMenu(data);
            }

            // Маршрутизація за роллю
            if (currentUser.Role == UserRole.Agent)
                ShowAgentMenu(data, currentUser);
            else
                ShowClientMenu(data, currentUser);

            Console.WriteLine("\nДо побачення!");
        }

        // ──────────────────────────────────────────────────────
        // Меню авторизації
        // ──────────────────────────────────────────────────────
        static User? ShowAuthMenu(AppData data)
        {
            Console.WriteLine("1 — Увійти");
            Console.WriteLine("2 — Зареєструватися");
            Console.WriteLine("0 — Вийти з програми");
            Console.Write("\nВаш вибір: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    return HandleLogin(data);

                case "2":
                    return HandleRegister(data);

                case "0":
                    Environment.Exit(0);
                    return null;

                default:
                    Console.WriteLine("Невірний вибір. Спробуйте ще раз.\n");
                    return null;
            }
        }

        // ──────────────────────────────────────────────────────
        // Обробка входу
        // ──────────────────────────────────────────────────────
        static User? HandleLogin(AppData data)
        {
            Console.Write("Логін: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Пароль: ");
            string password = ReadPassword();

            User? user = AuthService.Login(data, username, password);

            if (user == null)
            {
                Console.WriteLine("Невірний логін або пароль.\n");
                return null;
            }

            Console.WriteLine($"\nВітаємо, {user.FullName}! Ваша роль: {RoleLabel(user.Role)}\n");
            return user;
        }

        // ──────────────────────────────────────────────────────
        // Обробка реєстрації
        // ──────────────────────────────────────────────────────
        static User? HandleRegister(AppData data)
        {
            Console.Write("Повне ім'я: ");
            string fullName = Console.ReadLine() ?? "";

            Console.Write("Логін: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Пароль: ");
            string password = ReadPassword();

            Console.WriteLine("Оберіть роль:");
            Console.WriteLine("  1 — Клієнт");
            Console.WriteLine("  2 — Турагент");
            Console.Write("Ваш вибір: ");
            string roleChoice = Console.ReadLine() ?? "";

            UserRole role = roleChoice == "2" ? UserRole.Agent : UserRole.Client;

            User? newUser = AuthService.Register(data, username, password, fullName, role);

            if (newUser == null)
            {
                Console.WriteLine("Цей логін вже зайнятий. Спробуйте інший.\n");
                return null;
            }

            Console.WriteLine($"\nРеєстрацію успішно завершено! Роль: {RoleLabel(newUser.Role)}\n");
            return newUser;
        }

        // ──────────────────────────────────────────────────────
        // Меню клієнта
        // ──────────────────────────────────────────────────────
        static void ShowClientMenu(AppData data, User user)
        {
            while (true)
            {
                Console.WriteLine("\n=== Меню клієнта ===");
                Console.WriteLine("1 — Переглянути доступні рейси");
                Console.WriteLine("2 — Забронювати рейс");
                Console.WriteLine("3 — Мої бронювання");
                Console.WriteLine("0 — Вийти");
                Console.Write("Вибір: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        ListFlights(data);
                        break;

                    case "2":
                        BookFlight(data, user);
                        break;

                    case "3":
                        ListMyBookings(data, user);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }
            }
        }

        // ──────────────────────────────────────────────────────
        // Меню турагента
        // ──────────────────────────────────────────────────────
        static void ShowAgentMenu(AppData data, User user)
        {
            while (true)
            {
                Console.WriteLine("\n=== Меню турагента ===");
                Console.WriteLine("1 — Переглянути всі рейси");
                Console.WriteLine("2 — Додати рейс");
                Console.WriteLine("3 — Всі бронювання");
                Console.WriteLine("0 — Вийти");
                Console.Write("Вибір: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        ListFlights(data);
                        break;

                    case "2":
                        AddFlight(data);
                        break;

                    case "3":
                        ListAllBookings(data);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }
            }
        }

        // ──────────────────────────────────────────────────────
        // Допоміжні методи
        // ──────────────────────────────────────────────────────

        static void ListFlights(AppData data)
        {
            Console.WriteLine("\n--- Доступні рейси ---");

            if (data.Flights.Count == 0)
            {
                Console.WriteLine("Рейсів немає.");
                return;
            }

            foreach (Flight f in data.Flights)
            {
                Console.WriteLine($"[{f.Id}] {f.FlightNumber}: {f.Origin} → {f.Destination} | " +
                                  $"Виліт: {f.DepartureTime:dd.MM.yyyy HH:mm} | " +
                                  $"Ціна: {f.Price} грн | Місць: {f.AvailableSeats}/{f.TotalSeats}");
            }
        }

        static void BookFlight(AppData data, User user)
        {
            ListFlights(data);

            Console.Write("\nВведіть ID рейсу для бронювання: ");
            if (!int.TryParse(Console.ReadLine(), out int flightId))
            {
                Console.WriteLine("Невірний ID.");
                return;
            }

            Flight? flight = data.Flights.FirstOrDefault(f => f.Id == flightId);

            if (flight == null)
            {
                Console.WriteLine("Рейс не знайдено.");
                return;
            }

            if (flight.AvailableSeats <= 0)
            {
                Console.WriteLine("На цей рейс немає вільних місць.");
                return;
            }

            int newId = data.Bookings.Count > 0 ? data.Bookings.Max(b => b.Id) + 1 : 1;

            Booking booking = new()
            {
                Id = newId,
                UserId = user.Id,
                FlightId = flight.Id,
                BookingDate = DateTime.Now,
                Status = "Confirmed"
            };

            flight.AvailableSeats--;
            data.Bookings.Add(booking);
            DataStorage.Save(data);

            Console.WriteLine($"Бронювання #{booking.Id} успішно створено!");
        }

        static void ListMyBookings(AppData data, User user)
        {
            Console.WriteLine("\n--- Мої бронювання ---");

            var myBookings = data.Bookings.Where(b => b.UserId == user.Id).ToList();

            if (myBookings.Count == 0)
            {
                Console.WriteLine("У вас немає бронювань.");
                return;
            }

            foreach (Booking b in myBookings)
            {
                Flight? flight = data.Flights.FirstOrDefault(f => f.Id == b.FlightId);
                string flightInfo = flight != null
                    ? $"{flight.FlightNumber}: {flight.Origin} → {flight.Destination}"
                    : "Невідомий рейс";

                Console.WriteLine($"Бронювання #{b.Id} | {flightInfo} | " +
                                  $"Дата: {b.BookingDate:dd.MM.yyyy} | Статус: {b.Status}");
            }
        }

        static void ListAllBookings(AppData data)
        {
            Console.WriteLine("\n--- Всі бронювання ---");

            if (data.Bookings.Count == 0)
            {
                Console.WriteLine("Бронювань немає.");
                return;
            }

            foreach (Booking b in data.Bookings)
            {
                User? u = data.Users.FirstOrDefault(x => x.Id == b.UserId);
                Flight? f = data.Flights.FirstOrDefault(x => x.Id == b.FlightId);

                Console.WriteLine($"#{b.Id} | Клієнт: {u?.FullName ?? "?"} | " +
                                  $"Рейс: {f?.FlightNumber ?? "?"} | " +
                                  $"Статус: {b.Status}");
            }
        }

        static void AddFlight(AppData data)
        {
            Console.WriteLine("\n--- Додати новий рейс ---");

            Console.Write("Номер рейсу (напр. PS101): ");
            string flightNumber = Console.ReadLine() ?? "";

            Console.Write("Місто відправлення: ");
            string origin = Console.ReadLine() ?? "";

            Console.Write("Місто призначення: ");
            string destination = Console.ReadLine() ?? "";

            Console.Write("Дата та час відправлення (dd.MM.yyyy HH:mm): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy HH:mm",
                    null, System.Globalization.DateTimeStyles.None, out DateTime departure))
            {
                Console.WriteLine("Невірний формат дати.");
                return;
            }

            Console.Write("Дата та час прибуття (dd.MM.yyyy HH:mm): ");
            if (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy HH:mm",
                    null, System.Globalization.DateTimeStyles.None, out DateTime arrival))
            {
                Console.WriteLine("Невірний формат дати.");
                return;
            }

            Console.Write("Ціна (грн): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                Console.WriteLine("Невірна ціна.");
                return;
            }

            Console.Write("Кількість місць: ");
            if (!int.TryParse(Console.ReadLine(), out int seats))
            {
                Console.WriteLine("Невірна кількість місць.");
                return;
            }

            int newId = data.Flights.Count > 0 ? data.Flights.Max(f => f.Id) + 1 : 1;

            Flight newFlight = new()
            {
                Id = newId,
                FlightNumber = flightNumber,
                Origin = origin,
                Destination = destination,
                DepartureTime = departure,
                ArrivalTime = arrival,
                Price = price,
                TotalSeats = seats,
                AvailableSeats = seats
            };

            data.Flights.Add(newFlight);
            DataStorage.Save(data);

            Console.WriteLine($"Рейс {flightNumber} успішно додано!");
        }

        // Зчитування пароля без відображення символів
        static string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(intercept: true);

                if (key.Key != ConsoleKey.Enter && key.Key != ConsoleKey.Backspace)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password[..^1];
                    Console.Write("\b \b");
                }
            }
            while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password;
        }

        // Текстовий ярлик для ролі
        static string RoleLabel(UserRole role) =>
            role == UserRole.Agent ? "Турагент" : "Клієнт";

        // Заповнення тестовими даними при першому запуску
        static void SeedTestData(AppData data)
        {
            // Тестовий агент (пароль: agent123)
            AuthService.Register(data, "agent", "agent123", "Іван Агентів", UserRole.Agent);

            // Тестовий клієнт (пароль: client123)
            AuthService.Register(data, "client", "client123", "Марія Клієнтова", UserRole.Client);

            // Тестові рейси
            data.Flights.Add(new Flight
            {
                Id = 1,
                FlightNumber = "PS101",
                Origin = "Київ",
                Destination = "Варшава",
                DepartureTime = new DateTime(2026, 6, 15, 10, 0, 0),
                ArrivalTime = new DateTime(2026, 6, 15, 11, 30, 0),
                Price = 3500,
                TotalSeats = 150,
                AvailableSeats = 150
            });

            data.Flights.Add(new Flight
            {
                Id = 2,
                FlightNumber = "PS202",
                Origin = "Львів",
                Destination = "Берлін",
                DepartureTime = new DateTime(2026, 6, 20, 14, 0, 0),
                ArrivalTime = new DateTime(2026, 6, 20, 16, 45, 0),
                Price = 4200,
                TotalSeats = 120,
                AvailableSeats = 120
            });

            DataStorage.Save(data);
        }
    }
}
