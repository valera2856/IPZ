using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using lab4_15.Entity;
using lab4_15.Pages;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace lab4_15.Requests;

public class SearchConnectingService
{
    private const string ServerAddress = "localhost"; // Адреса сервера
    private const int ServerPort = 5000; // Порт сервера

    public static async Task<List<string>> Send(string departure, string arrival)
    {
        var registerModel = new
        {
            command = "find_routes",
            departure = departure,
            arrival = arrival
        };

        var request = JsonSerializer.Serialize(registerModel);
        var bytesToSend = Encoding.UTF8.GetBytes(request);

        using (var client = new TcpClient(ServerAddress, ServerPort))
        {
            using (var stream = client.GetStream())
            {
                try
                {
                    await stream.WriteAsync(bytesToSend, 0, bytesToSend.Length);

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
                            return responseObject.routes;
                        }

                        MessageBox.Show(responseObject.message);
                        return new List<string>();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return new List<string>();
                }
            }
        }
    }

    public class ResponseWrapper
    {
        public bool success { get; set; }
        public string message { get; set; }
        public List<string> routes { get; set; } // Змінено з flights на seats
    }
}