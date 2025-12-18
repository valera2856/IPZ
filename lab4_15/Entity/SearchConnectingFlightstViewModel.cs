using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using lab4_15.Requests;

namespace lab4_15.Entity
{
    public class SearchConnectingFlightstViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<string> _flightsList;
        private string _departure;
        private string _arrival;
        private string _statusMessage;

        public ICommand SearchFlightsCommand { get; }
        public ICommand ShowFlightNameCommand { get; }

        public SearchConnectingFlightstViewModel()
        {
            FlightsList = new ObservableCollection<string>();
            SearchFlightsCommand = new RelayCommand(SearchFlights);
            ShowFlightNameCommand = new RelayCommand<string>(ShowFlightName);
        }

        private void ShowFlightName(string flight)
        {
            if (!string.IsNullOrEmpty(flight))
            {
                StatusMessage = $"Заброньовано: {flight}";
            }
        }

        public string Departure
        {
            get { return _departure; }
            set
            {
                _departure = value;
                OnPropertyChanged(nameof(Departure));
            }
        }

        public string Arrival
        {
            get { return _arrival; }
            set
            {
                _arrival = value;
                OnPropertyChanged(nameof(Arrival));
            }
        }

        public ObservableCollection<string> FlightsList
        {
            get { return _flightsList; }
            set
            {
                _flightsList = value;
                OnPropertyChanged(nameof(FlightsList));
            }
        }

        public string StatusMessage
        {
            get { return _statusMessage; }
            set
            {
                _statusMessage = value;
                OnPropertyChanged(nameof(StatusMessage));
            }
        }

        private async void SearchFlights()
        {
            try
            {
                // Симуляція пошуку рейсів
                var response = await SearchConnectingService.Send(_departure, Arrival);
                FlightsList.Clear();
                foreach (var flight in response)
                {
                    FlightsList.Add(flight);
                }

                StatusMessage = "Пошук завершено.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Помилка: {ex.Message}";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
