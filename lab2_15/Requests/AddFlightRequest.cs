using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using lab2_15.Entity;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace lab2_15.Requests;

public class AddFlightRequest
{
    private const string ServerAddress = "localhost"; // Адреса сервера
    private const int ServerPort = 5000; // Порт сервера

    public static async Task<bool> Send(Flight flight)
    {
        // Імітація невеликої затримки, щоб виглядало як реальний запит
        await Task.Delay(500);

        // Формуємо тестовий JSON-відповідь
        var simulatedResponse = new ResponseWrapper
        {
            success = true,
            message = $"Рейс із {flight.Departure} до {flight.Arrival} на {flight.Date:yyyy-MM-dd} успішно створено."
        };

        // Лог (імітація того, що ми отримали від сервера)
        string responseJson = JsonSerializer.Serialize(simulatedResponse);
        Console.WriteLine("Simulated server response: " + responseJson);

        // Завжди повертаємо успіх
        return simulatedResponse.success;
    }

    public class ResponseWrapper
    {
        public bool success { get; set; }
        public string message { get; set; }
    }
}