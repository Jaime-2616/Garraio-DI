using Ariketa1.Models;
using Ariketa1.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Ariketa1.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IReservationRepository _reservationRepository;
        private TransportType _selectedTransport;
        private Seat _selectedSeat;
        private DateTime _selectedDate = DateTime.Today.AddDays(1);

        public MainViewModel()
        {
            _reservationRepository = new ReservationRepository();
            Seats = new ObservableCollection<SeatViewModel>();
            Reservations = new ObservableCollection<Reservation>();

            LoadSeats();
            LoadReservations();

            SelectSeatCommand = new RelayCommand<SeatViewModel>(OnSelectSeat);
            MakeReservationCommand = new RelayCommand(OnMakeReservation, CanMakeReservation);
            DeleteReservationCommand = new RelayCommand<Reservation>(OnDeleteReservation);
            CancelAllReservationsCommand = new RelayCommand(OnCancelAllReservations);
        }

        public ObservableCollection<SeatViewModel> Seats { get; }
        public ObservableCollection<Reservation> Reservations { get; }

        public TransportType SelectedTransport
        {
            get => _selectedTransport;
            set
            {
                _selectedTransport = value;
                OnPropertyChanged();
                LoadSeats();
            }
        }

        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged();
                LoadSeats();
            }
        }

        public Seat SelectedSeat
        {
            get => _selectedSeat;
            set
            {
                _selectedSeat = value;
                OnPropertyChanged();
                ((RelayCommand)MakeReservationCommand).RaiseCanExecuteChanged();
            }
        }

        public ICommand SelectSeatCommand { get; }
        public ICommand MakeReservationCommand { get; }
        public ICommand DeleteReservationCommand { get; }
        public ICommand CancelAllReservationsCommand { get; }

        public Array TransportTypes => Enum.GetValues(typeof(TransportType));

        private void LoadSeats()
        {
            Seats.Clear();
            var seats = _reservationRepository.GetSeats()
                .Where(s => s.TransportType == SelectedTransport)
                .OrderBy(s => s.Row)
                .ThenBy(s => s.Column);

            foreach (var seat in seats)
            {
                Seats.Add(new SeatViewModel(seat, SelectSeatCommand));
            }
        }

        private void LoadReservations()
        {
            Reservations.Clear();
            foreach (var r in _reservationRepository.GetReservations().OrderBy(r => r.TravelDate))
                Reservations.Add(r);
        }

        private void OnSelectSeat(SeatViewModel seatVM)
        {
            foreach (var seat in Seats)
            {
                seat.IsSelected = false;
            }

            seatVM.IsSelected = true;
            SelectedSeat = seatVM.Seat;
        }

        private bool CanMakeReservation()
        {
            return SelectedSeat != null &&
                   SelectedDate > DateTime.Today &&
                   SelectedSeat.Status == SeatStatus.Available;
        }

        private void OnMakeReservation()
        {
            if (SelectedSeat != null)
            {
                var reservation = new Reservation
                {
                    SeatId = SelectedSeat.Id,
                    TravelDate = SelectedDate,
                    ReservationDate = DateTime.Now
                };
                _reservationRepository.AddReservation(reservation);
                LoadSeats();
                LoadReservations();
            }
        }

        private void OnDeleteReservation(Reservation reservation)
        {
            if (reservation == null) return;
            _reservationRepository.DeleteReservation(reservation.Id);
            LoadSeats();
            LoadReservations();
        }

        private void OnCancelAllReservations()
        {
            _reservationRepository.DeleteAllReservations();
            LoadSeats();
            LoadReservations();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object parameter) => _execute();

        public event EventHandler CanExecuteChanged;

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Func<T, bool> _canExecute;

        public RelayCommand(Action<T> execute, Func<T, bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke((T)parameter) ?? true;

        public void Execute(object parameter) => _execute((T)parameter);

        public event EventHandler CanExecuteChanged;

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}