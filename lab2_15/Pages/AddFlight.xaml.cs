using System.Windows;
using lab2_15.Entity;
using lab2_15.Requests;

namespace lab2_15.Pages;

public partial class AddFlight : Window
{
    public Flight NewFlight { get; set; }

    public AddFlight()
    {
        InitializeComponent();
        NewFlight = new Flight();
        NewFlight.Date = DateTime.Now;
        DataContext = NewFlight;
    }

    private async void AddFlight_Click(object sender, RoutedEventArgs e)
    {
        if (await AddFlightRequest.Send(NewFlight))
        {
            StatusMessage.Text = "Рейс успішно додано!";
        }
    }
}