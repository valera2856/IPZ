using System.Windows;
using System.Windows.Input;
using lab4_15.Entity;

namespace lab4_15.Pages
{
    public partial class SearchFlights : Window
    {
        public FlightSearchViewModel ViewModel { get; set; }

        public SearchFlights()
        {
            InitializeComponent();
            ViewModel = new FlightSearchViewModel();
            DataContext = ViewModel;
        }
        
        private void AddFlightButton_Click(object sender, RoutedEventArgs e)
        {
            AddFlight addFlight = new AddFlight();
            addFlight.ShowDialog();
        }

        private void OpenUpdateFlight_Click(object sender, RoutedEventArgs e)
        {
            UpdateFlight updateFlightWindow = new UpdateFlight();
            updateFlightWindow.Show();
        }

        private void OpenSearchConnectingFlights_Click(object sender, RoutedEventArgs e)
        {
            SearchConnectingFlights searchFlightsWindow = new SearchConnectingFlights();
            searchFlightsWindow.Show();
        }
    }
}