using System.Windows;
using lab4_15.Entity;
using lab4_15.Requests;

namespace lab4_15.Pages;

public partial class UpdateFlight : Window
{
    public Flight NewFlight { get; set; }

    public UpdateFlight()
    {
        InitializeComponent();
        NewFlight = new Flight();
        NewFlight.Date = DateTime.Now;
        DataContext = NewFlight;
    }

    private async void AddFlight_Click(object sender, RoutedEventArgs e)
    {
        // Додаємо рейс (логіка збереження може бути тут)
        if (await UpdateFlightRequest.Send(NewFlight))
        {
            StatusMessage.Text = "Рейс успішно оновлено!";
        }
    }
}