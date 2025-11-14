using Ariketa1.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;

namespace Ariketa1.ViewModels
{
    public class SeatViewModel : INotifyPropertyChanged
    {
        private readonly Seat _seat;
        private readonly ICommand _selectCommand;
        private bool _isSelected;
        private bool _isHovered;
        private bool _isAvailableForDate;

        public SeatViewModel(Seat seat, ICommand selectCommand, bool isAvailableForDate = true)
        {
            _seat = seat;
            _selectCommand = selectCommand;
            _isAvailableForDate = isAvailableForDate;
        }

        public Seat Seat => _seat;

        public string SeatNumber => _seat.SeatNumber;
        public string DisplayText => $"{_seat.SeatNumber}\n{_seat.Price:C}";

        public bool IsAvailableForDate
        {
            get => _isAvailableForDate;
            set
            {
                _isAvailableForDate = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(BackgroundColor));
                OnPropertyChanged(nameof(TextColor));
                OnPropertyChanged(nameof(ToolTipText));
            }
        }

        public string ToolTipText
        {
            get
            {
                if (!_isAvailableForDate)
                    return $"Asiento reservado\nPrecio: {_seat.Price:C}\nZona: {_seat.Zone}";

                return _seat.Status switch
                {
                    SeatStatus.Available => $"Disponible\nPrecio: {_seat.Price:C}\nZona: {_seat.Zone}",
                    SeatStatus.Reserved => $"Reservado\nPrecio: {_seat.Price:C}\nZona: {_seat.Zone}",
                    SeatStatus.Occupied => $"Ocupado\nPrecio: {_seat.Price:C}\nZona: {_seat.Zone}",
                    _ => $"Precio: {_seat.Price:C}\nZona: {_seat.Zone}"
                };
            }
        }

        public Brush BackgroundColor
        {
            get
            {
                if (_isSelected) return Brushes.LightBlue;
                if (_isHovered) return Brushes.LightYellow;

                if (!_isAvailableForDate) return Brushes.Orange;

                return _seat.Status switch
                {
                    SeatStatus.Available => Brushes.LightGreen,
                    SeatStatus.Reserved => Brushes.Orange,
                    SeatStatus.Occupied => Brushes.LightCoral,
                    _ => Brushes.LightGray
                };
            }
        }

        public Brush TextColor
        {
            get
            {
                if (!_isAvailableForDate) return Brushes.White;
                return _seat.Status == SeatStatus.Available ? Brushes.Black : Brushes.White;
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (value && !_isAvailableForDate)
                    return;

                _isSelected = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(BackgroundColor));
            }
        }

        public bool IsHovered
        {
            get => _isHovered;
            set
            {
                _isHovered = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(BackgroundColor));
            }
        }

        public ICommand SelectCommand => _selectCommand;

        public void UpdateAvailability(bool isAvailable)
        {
            IsAvailableForDate = isAvailable;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}