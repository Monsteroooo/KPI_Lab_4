// Models.cs — Моделі даних

namespace AirlineBooking
{
    // Роль користувача
    public enum UserRole
    {
        Client,    // Клієнт
        Agent      // Турагент
    }

    // Модель користувача
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string FullName { get; set; } = "";
        public UserRole Role { get; set; }
    }

    // Модель рейсу
    public class Flight
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; } = "";
        public string Origin { get; set; } = "";
        public string Destination { get; set; } = "";
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public decimal Price { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
    }

    // Модель бронювання
    public class Booking
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int FlightId { get; set; }
        public DateTime BookingDate { get; set; }
        public string Status { get; set; } = "Confirmed"; // Confirmed / Cancelled
    }
}
