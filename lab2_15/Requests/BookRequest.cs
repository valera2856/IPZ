using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using lab2_15.Entity;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace lab2_15.Requests;

public class BookRequest
{
    private const string ServerAddress = "localhost"; // Адреса сервера
    private const int ServerPort = 5000; // Порт сервера

    public static async Task<bool> Send(Flight flight, Ticket ticket)
    {
        // Імітація затримки, ніби йде запит до сервера
        await Task.Delay(500);

        // Імітація відповіді від сервера
        var simulatedResponse = new ResponseWrapper
        {
            success = true,
            message = $"Місце №{ticket.SeatNumber} на рейс {flight.Departure} → {flight.Arrival} успішно заброньовано."
        };

        // Лог симульованої відповіді
        string responseJson = JsonSerializer.Serialize(simulatedResponse);
        Console.WriteLine("Simulated server response: " + responseJson);

        // Завжди повертаємо успішний результат
        return simulatedResponse.success;
    }

    public class ResponseWrapper
    {
        public bool success { get; set; }
        public string message { get; set; }
    }
}