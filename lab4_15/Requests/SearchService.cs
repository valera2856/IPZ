using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using lab4_15.Entity;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace lab4_15.Requests
{
    public class SearchService
    {
        private const string ServerAddress = "localhost";
        private const int ServerPort = 5000;
        private const int TimeoutMilliseconds = 5000;

        public static async Task<List<Flight>> Send()
        {
            try
            {
                using (var client = new TcpClient())
                {
                    // Перевірка з'єднання з сервером
                    var connectionResult = client.BeginConnect(ServerAddress, ServerPort, null, null);
                    var success = connectionResult.AsyncWaitHandle.WaitOne(TimeoutMilliseconds);
                    
                    if (!success)
                    {
                        MessageBox.Show("Сервер не відповідає. Перевірте, чи запущено сервер та спробуйте знову.");
                        return new List<Flight>();
                    }
                    
                    client.EndConnect(connectionResult);

                    // Підготовка та відправка запиту
                    var registerModel = new { command = "get_all_flights" };
                    var request = JsonSerializer.Serialize(registerModel);
                    var bytesToSend = Encoding.UTF8.GetBytes(request);

                    using (var stream = client.GetStream())
                    {
                        await stream.WriteAsync(bytesToSend, 0, bytesToSend.Length);

                        // Отримання відповіді
                        using (var memoryStream = new MemoryStream())
                        {
                            var buffer = new byte[1024];
                            int bytesRead;

                            while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                            {
                                await memoryStream.WriteAsync(buffer, 0, bytesRead);
                            }

                            string response = Encoding.UTF8.GetString(memoryStream.ToArray());
                            
                            dynamic decodedResponse = JsonConvert.DeserializeObject(response);
                            Console.WriteLine(decodedResponse);

                            var responseObject = JsonSerializer.Deserialize<ResponseWrapper>(response);
                            if (responseObject.success)
                            {
                                return responseObject.flights;
                            }

                            MessageBox.Show(responseObject.message);
                            return new List<Flight>();
                        }
                    }
                }
            }
            catch (SocketException)
            {
                MessageBox.Show("Не вдалося підключитися до сервера. Перевірте, чи запущено сервер та спробуйте знову.");
                return new List<Flight>();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при роботі з сервером: {ex.Message}");
                return new List<Flight>();
            }
        }

        public class ResponseWrapper
        {
            public bool success { get; set; }
            public string message { get; set; }
            public List<Flight> flights { get; set; }
        }
    }
}