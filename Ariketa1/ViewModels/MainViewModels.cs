using Ariketa1.Models;
using Ariketa1.Services;
using Ariketa1.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace Ariketa1.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IReservationRepository _reservationRepository;
        private TransportType _selectedTransport;
        private Seat _selectedSeat;
        private DateTime _selectedDate = DateTime.Today.AddDays(1);
        private Reservation _selectedReservation;

        public MainViewModel()
        {
            _reservationRepository = new ReservationRepository();
            Seats = new ObservableCollection<SeatViewModel>();
            Reservations = new ObservableCollection<Reservation>();

            LoadSeats();
            LoadReservations();

            SelectSeatCommand = new RelayCommand<SeatViewModel>(OnSelectSeat);
            MakeReservationCommand = new RelayCommand(OnMakeReservation, CanMakeReservation);
            CancelReservationCommand = new RelayCommand(OnCancelReservation, CanCancelReservation);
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
                LoadReservations();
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

        public Reservation SelectedReservation
        {
            get => _selectedReservation;
            set
            {
                _selectedReservation = value;
                OnPropertyChanged();
                ((RelayCommand)CancelReservationCommand).RaiseCanExecuteChanged();
            }
        }

        public ICommand SelectSeatCommand { get; }
        public ICommand MakeReservationCommand { get; }
        public ICommand CancelReservationCommand { get; }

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
                bool isAvailableForDate = _reservationRepository.IsSeatAvailable(seat.Id, SelectedDate);

                var seatVM = new SeatViewModel(seat, SelectSeatCommand, isAvailableForDate);
                Seats.Add(seatVM);
            }
        }

        private void LoadReservations()
        {
            Reservations.Clear();
            foreach (var r in _reservationRepository.GetActiveReservations())
                Reservations.Add(r);
        }

        private void OnSelectSeat(SeatViewModel seatVM)
        {
            if (!seatVM.IsAvailableForDate)
                return;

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
                   _reservationRepository.IsSeatAvailable(SelectedSeat.Id, SelectedDate);
        }

        private void OnMakeReservation()
        {
            if (SelectedSeat != null)
            {
                if (!_reservationRepository.IsSeatAvailable(SelectedSeat.Id, SelectedDate))
                {
                    MessageBox.Show("Este asiento ya no está disponible para la fecha seleccionada.",
                                  "Asiento No Disponible",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                    LoadSeats(); 
                    return;
                }

                var dialog = new ReservedDialog(SelectedSeat, SelectedDate);
                if (dialog.ShowDialog() == true)
                {
                    var reservation = dialog.Reservation;
                    reservation.TransportType = SelectedTransport;
                    reservation.TravelDate = SelectedDate; 

                    _reservationRepository.AddReservation(reservation);
                    LoadSeats(); 
                    LoadReservations(); 

                    MessageBox.Show($"Reserva confirmada para {reservation.PassengerName}\n" +
                                  $"Asiento: {SelectedSeat.SeatNumber}\n" +
                                  $"Fecha: {SelectedDate:dd/MM/yyyy}",
                                  "Reserva Exitosa",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);

                    SelectedSeat = null;
                    foreach (var seat in Seats)
                    {
                        seat.IsSelected = false;
                    }
                }
            }
        }

        private bool CanCancelReservation()
        {
            return SelectedReservation != null;
        }

        private void OnCancelReservation()
        {
            if (SelectedReservation != null)
            {
                var seatNumber = GetSeatNumber(SelectedReservation.SeatId);

                var result = MessageBox.Show(
                    $"¿Está seguro de que desea cancelar la reserva de {SelectedReservation.PassengerName}?\n" +
                    $"Asiento: {seatNumber}\n" +
                    $"Fecha: {SelectedReservation.TravelDate:dd/MM/yyyy}",
                    "Confirmar Cancelación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _reservationRepository.CancelReservation(SelectedReservation.Id);
                    LoadSeats(); 
                    LoadReservations();

                    MessageBox.Show("Reserva cancelada exitosamente",
                                  "Cancelación Exitosa",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Information);
                }
            }
        }

        private string GetSeatNumber(int seatId)
        {
            var seat = _reservationRepository.GetSeats().FirstOrDefault(s => s.Id == seatId);
            return seat?.SeatNumber ?? seatId.ToString();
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