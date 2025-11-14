namespace Ariketa1.Models
{
    public class Seat
    {
        public int Id { get; set; }
        public string SeatNumber { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public SeatStatus Status { get; set; }
        public ZoneType Zone { get; set; }
        public TransportType TransportType { get; set; }
        public double Price { get; set; }
        public string Class { get; set; } 
    }

    public enum SeatStatus
    {
        Available,
        Reserved,
        Occupied
    }
}