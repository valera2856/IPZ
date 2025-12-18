using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using lab2_15.Entity;
using lab2_15.Pages;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace lab2_15.Requests;

public class GetTickets
{
    private const string ServerAddress = "localhost"; // Адреса сервера
    private const int ServerPort = 5000; // Порт сервера

    public static async Task<List<Ticket>> Send(Flight flight)
    {
        // Імітація затримки — ніби запит надсилається на сервер
        await Task.Delay(500);

        // Статичні (тестові) дані — імітація відповіді від сервера
        var availableTickets = new List<Ticket>
        {
            new Ticket { Id = 1, FlightId = flight.Id, SeatNumber = 1,  Price = 2500m, IsOccupied = false },
            new Ticket { Id = 2, FlightId = flight.Id, SeatNumber = 2,  Price = 2500m, IsOccupied = false },
            new Ticket { Id = 3, FlightId = flight.Id, SeatNumber = 3,  Price = 2700m, IsOccupied = false },
            new Ticket { Id = 4, FlightId = flight.Id, SeatNumber = 4,  Price = 3000m, IsOccupied = false },
            new Ticket { Id = 5, FlightId = flight.Id, SeatNumber = 5,  Price = 3200m, IsOccupied = false }
        };

        // Імітація відповіді від сервера
        var simulatedResponse = new ResponseWrapper
        {
            success = true,
            message = $"Знайдено {availableTickets.Count} вільних місць для рейсу {flight.Departure} → {flight.Arrival}.",
            seats = availableTickets
        };

        // Виводимо JSON-відповідь у консоль (для наочності)
        string responseJson = JsonSerializer.Serialize(simulatedResponse);
        Console.WriteLine("Simulated server response: " + responseJson);

        // Завжди повертаємо список квитків
        return simulatedResponse.seats;
    }

    public class ResponseWrapper
    {
        public bool success { get; set; }
        public string message { get; set; }
        public List<Ticket> seats { get; set; } // Змінено з flights на seats
    }
}