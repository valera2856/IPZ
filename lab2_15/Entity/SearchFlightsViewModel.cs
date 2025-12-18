using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using lab2_15.Pages;
using lab2_15.Requests;

namespace lab2_15.Entity
{
    public class FlightSearchViewModel : INotifyPropertyChanged
    {
        private string? _departure;
        private string? _arrival;
        private DateTime? _date;
        private string? _flightTime;
        private string? _statusMessage;

        public ICommand SearchFlightsCommand { get; }
        public ICommand ShowFlightNameCommand { get; }

        public string? Departure
        {
            get => _departure;
            set
            {
                _departure = value;
                OnPropertyChanged(nameof(Departure));
            }
        }

        public string? Arrival
        {
            get => _arrival;
            set
            {
                _arrival = value;
                OnPropertyChanged(nameof(Arrival));
            }
        }

        public DateTime? Date
        {
            get => _date;
            set
            {
                _date = value;
                OnPropertyChanged(nameof(Date));
            }
        }

        public string? FlightTime
        {
            get => _flightTime;
            set
            {
                _flightTime = value;
                OnPropertyChanged(nameof(FlightTime));
            }
        }

        public string? StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged(nameof(StatusMessage));
            }
        }

        public ObservableCollection<Flight> FlightsList { get; set; } = new ObservableCollection<Flight>();

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private (bool isValid, string message) ValidateSearchCriteria()
        {
            // Перевірка на заповненість і мінімальну довжину даних
            if (!string.IsNullOrWhiteSpace(Departure))
            {
                if (Departure.Length < 3)
                    return (false, "Місце відправлення має містити щонайменше 3 символи.");
            }

            if (!string.IsNullOrWhiteSpace(Arrival))
            {
                if (Arrival.Length < 3)
                    return (false, "Місце прибуття має містити щонайменше 3 символи.");
            }

            if (!string.IsNullOrWhiteSpace(Departure) && !string.IsNullOrWhiteSpace(Arrival))
            {
                if (Departure.Equals(Arrival, StringComparison.OrdinalIgnoreCase))
                    return (false, "Місця відправлення та прибуття не можуть бути однаковими.");
            }

            // Перевірка на дату рейсу
            if (Date.HasValue)
            {
                if (Date.Value <= DateTime.UtcNow)
                    return (false, "Дата рейсу має бути в майбутньому.");
                if (Date.Value.Date > DateTime.UtcNow.AddYears(1).Date)
                    return (false, "Дата рейсу не може бути більше ніж через рік.");
            }

            // Перевірка на тривалість рейсу
            if (!string.IsNullOrWhiteSpace(FlightTime))
            {
                if (int.TryParse(FlightTime, out int flightTimeValue))
                {
                    if (flightTimeValue <= 0)
                        return (false, "Тривалість рейсу має бути додатнім числом.");
                    if (flightTimeValue > 1440)
                        return (false, "Тривалість рейсу не може перевищувати 1440 хвилин (24 години).");
                }
                else
                {
                    return (false, "Некоректний формат тривалості рейсу.");
                }
            }

            return (true, string.Empty);
        }

        public async void SearchFlights()
        {
            FlightsList.Clear();

            try
            {
                // Спочатку валідуємо критерії пошуку
                var validation = ValidateSearchCriteria();
                if (!validation.isValid)
                {
                    StatusMessage = validation.message;
                    MessageBox.Show(StatusMessage);
                    return;
                }

                var response = await SearchService.Send();
            
                var filteredFlights = response.Where(flight =>
                {
                    bool matches = true;

                    if (!string.IsNullOrWhiteSpace(Departure))
                    {
                        matches &= flight.Departure.Contains(Departure, StringComparison.OrdinalIgnoreCase);
                    }

                    if (!string.IsNullOrWhiteSpace(Arrival))
                    {
                        matches &= flight.Arrival.Contains(Arrival, StringComparison.OrdinalIgnoreCase);
                    }

                    if (Date.HasValue)
                    {
                        matches &= flight.Date.Date == Date.Value.Date;
                    }

                    if (!string.IsNullOrWhiteSpace(FlightTime))
                    {
                        if (int.TryParse(FlightTime, out int searchFlightTime))
                        {
                            matches &= flight.FlightTime == searchFlightTime;
                        }
                    }

                    return matches;
                });

                foreach (var flight in filteredFlights)
                {
                    FlightsList.Add(flight);
                }

                StatusMessage = FlightsList.Any() 
                    ? "Знайдено рейси." 
                    : "Рейси за вказаними критеріями не знайдені.";
                MessageBox.Show(StatusMessage);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Помилка при пошуку: {ex.Message}";
                MessageBox.Show(StatusMessage);
            }
        }

        public void ShowFlightName(object flight)
        {
            if (flight is Flight selectedFlight && selectedFlight.Departure != null)
            {
                var flightPage = new FlightDetails(selectedFlight);
                flightPage.Show();
            }
        }

        public FlightSearchViewModel()
        {
            SearchFlightsCommand = new RelayCommand(SearchFlights);
            ShowFlightNameCommand = new RelayCommand<object>(ShowFlightName);
        }
    }
}