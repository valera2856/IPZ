using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using lab2_15.Entity;
using lab2_15.Pages;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace lab2_15.Requests;

public class SearchConnectingService
{
    private const string ServerAddress = "localhost"; // Адреса сервера
    private const int ServerPort = 5000; // Порт сервера

    public static async Task<List<string>> Send(string departure, string arrival)
    {
        // Імітація невеликої затримки запиту до сервера
        await Task.Delay(500);

        // Імітація кількох можливих маршрутів між двома містами
        var simulatedRoutes = new List<string>
        {
            $"{departure} → {arrival} (прямий рейс)",
            $"{departure} → Варшава → {arrival}",
            $"{departure} → Франкфурт → {arrival}",
            $"{departure} → Стамбул → {arrival}",
            $"{departure} → Париж → {arrival}"
        };

        // Формування фіктивної успішної відповіді
        var simulatedResponse = new ResponseWrapper
        {
            success = true,
            message = $"Знайдено {simulatedRoutes.Count} маршрутів із {departure} до {arrival}.",
            routes = simulatedRoutes
        };

        // Вивід JSON-відповіді у консоль
        string responseJson = JsonSerializer.Serialize(simulatedResponse);
        Console.WriteLine("Simulated server response: " + responseJson);

        // Завжди повертаємо список маршрутів
        return simulatedResponse.routes;
    }

    public class ResponseWrapper
    {
        public bool success { get; set; }
        public string message { get; set; }
        public List<string> routes { get; set; }
    }
}