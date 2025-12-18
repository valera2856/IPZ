using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using lab2_15.Entity;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace lab2_15.Requests
{
    public class SearchService
    {
        private const string ServerAddress = "localhost";
        private const int ServerPort = 5000;
        private const int TimeoutMilliseconds = 5000;

        public static async Task<List<Flight>> Send()
        {
            // Імітація очікування відповіді сервера
            await Task.Delay(500);

            // Формуємо фіктивний список рейсів
            var simulatedFlights = new List<Flight>
            {
                new Flight { Id = 1, Departure = "Київ", Arrival = "Варшава", Date = DateTime.Now.AddDays(1), FlightTime = 95 },
                new Flight { Id = 2, Departure = "Львів", Arrival = "Берлін", Date = DateTime.Now.AddDays(2), FlightTime = 120 },
                new Flight { Id = 3, Departure = "Одеса", Arrival = "Прага", Date = DateTime.Now.AddDays(3), FlightTime = 110 },
                new Flight { Id = 4, Departure = "Харків", Arrival = "Стамбул", Date = DateTime.Now.AddDays(1), FlightTime = 85 },
                new Flight { Id = 5, Departure = "Київ", Arrival = "Париж", Date = DateTime.Now.AddDays(4), FlightTime = 160 }
            };

            // Імітація відповіді від сервера
            var simulatedResponse = new ResponseWrapper
            {
                success = true,
                message = $"Знайдено {simulatedFlights.Count} рейсів.",
                flights = simulatedFlights
            };

            // Вивід відповіді в консоль
            string responseJson = JsonSerializer.Serialize(simulatedResponse);
            Console.WriteLine("Simulated server response: " + responseJson);

            // Завжди повертаємо список рейсів
            return simulatedResponse.flights;
        }

        public class ResponseWrapper
        {
            public bool success { get; set; }
            public string message { get; set; }
            public List<Flight> flights { get; set; }
        }
    }
}