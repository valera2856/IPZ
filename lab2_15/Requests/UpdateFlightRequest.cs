using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using lab2_15.Entity;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace lab2_15.Requests;

public class UpdateFlightRequest
{
    private const string ServerAddress = "localhost"; // Адреса сервера
    private const int ServerPort = 5000; // Порт сервера

    public static async Task<bool> Send(Flight flight)
    {
        // Імітація короткої затримки запиту до сервера
        await Task.Delay(500);

        // Імітація успішної відповіді
        var simulatedResponse = new ResponseWrapper
        {
            success = true,
            message = $"Рейс №{flight.Id} успішно оновлено: {flight.Departure} → {flight.Arrival}, " +
                      $"дата {flight.Date:yyyy-MM-dd}, час у польоті {flight.FlightTime} хв."
        };

        // Вивід JSON-відповіді у консоль
        string responseJson = JsonSerializer.Serialize(simulatedResponse);
        Console.WriteLine("Simulated server response: " + responseJson);

        // Завжди повертаємо true (успішно)
        return simulatedResponse.success;
    }

    public class ResponseWrapper
    {
        public bool success { get; set; }
        public string message { get; set; }
    }
}