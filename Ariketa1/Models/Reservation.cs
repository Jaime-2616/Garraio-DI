using System;

namespace Ariketa1.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public string PassengerName { get; set; }
        public string Email { get; set; }
        public int SeatId { get; set; }
        public DateTime ReservationDate { get; set; }
        public DateTime TravelDate { get; set; }
        public TransportType TransportType { get; set; }
        public bool IsConfirmed { get; set; }
        public bool IsCancelled { get; set; } 
    }

    public enum TransportType
    {
        Bus,
        Train,
        Airplane
    }
}