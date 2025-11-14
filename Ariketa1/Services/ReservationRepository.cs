using Ariketa1.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Ariketa1.Services
{
    public interface IReservationRepository
    {
        List<Reservation> GetReservations();
        List<Reservation> GetActiveReservations();
        List<Seat> GetSeats();
        void AddReservation(Reservation reservation);
        void UpdateSeatStatus(int seatId, SeatStatus status);
        void DeleteReservation(int reservationId);
        void CancelReservation(int reservationId);
        void DeleteAllReservations();
        void SaveData();
        void LoadData();

        bool IsSeatAvailable(int seatId, DateTime date);
    }

    public class ReservationRepository : IReservationRepository
    {
        private List<Reservation> _reservations;
        private List<Seat> _seats;
        private readonly string _dataFilePath = "reservations.json";

        public ReservationRepository()
        {
            _reservations = new List<Reservation>();
            _seats = new List<Seat>();
            InitializeSeats();
            LoadData();
        }

        private void InitializeSeats()
        {
            for (int i = 1; i <= 10; i++)
            {
                for (int j = 1; j <= 4; j++)
                {
                    _seats.Add(new Seat
                    {
                        Id = (i * 10) + j,
                        SeatNumber = $"{i}-{j}",
                        Row = i,
                        Column = j,
                        Status = SeatStatus.Available,
                        TransportType = TransportType.Bus,
                        Zone = j <= 2 ? ZoneType.Window : ZoneType.Aisle,
                        Price = 25.0,
                        Class = "Standard"
                    });
                }
            }

            for (int i = 1; i <= 8; i++)
            {
                for (int j = 1; j <= 6; j++)
                {
                    _seats.Add(new Seat
                    {
                        Id = 100 + (i * 10) + j,
                        SeatNumber = $"{i}-{j}",
                        Row = i,
                        Column = j,
                        Status = SeatStatus.Available,
                        TransportType = TransportType.Train,
                        Zone = j <= 2 ? ZoneType.Window : (j <= 4 ? ZoneType.Standard : ZoneType.Aisle),
                        Price = 45.0,
                        Class = i <= 2 ? "Business" : "Economy"
                    });
                }
            }

            for (int i = 1; i <= 12; i++)
            {
                for (int j = 1; j <= 8; j++)
                {
                    var zone = i <= 3 ? ZoneType.FirstClass :
                              (i <= 6 ? ZoneType.Business : ZoneType.Standard);

                    _seats.Add(new Seat
                    {
                        Id = 200 + (i * 10) + j,
                        SeatNumber = $"{i}{(char)('A' + j - 1)}",
                        Row = i,
                        Column = j,
                        Status = SeatStatus.Available,
                        TransportType = TransportType.Airplane,
                        Zone = zone,
                        Price = zone == ZoneType.FirstClass ? 300.0 :
                               (zone == ZoneType.Business ? 150.0 : 75.0),
                        Class = zone.ToString()
                    });
                }
            }
        }

        public List<Reservation> GetReservations() => _reservations;

        public List<Reservation> GetActiveReservations()
        {
            return _reservations
                .Where(r => !r.IsCancelled && r.TravelDate >= DateTime.Today)
                .OrderBy(r => r.TravelDate)
                .ThenBy(r => r.SeatId)
                .ToList();
        }

        public List<Seat> GetSeats() => _seats;

        public bool IsSeatAvailable(int seatId, DateTime date)
        {
            var activeReservation = _reservations.FirstOrDefault(r =>
                r.SeatId == seatId &&
                !r.IsCancelled &&
                r.TravelDate.Date == date.Date); 
            return activeReservation == null; 
        }

        public void AddReservation(Reservation reservation)
        {
            reservation.Id = _reservations.Count + 1;
            reservation.IsCancelled = false;
            _reservations.Add(reservation);


            SaveData();
        }

        public void UpdateSeatStatus(int seatId, SeatStatus status)
        {

            var seat = _seats.FirstOrDefault(s => s.Id == seatId);
            if (seat != null)
            {
                seat.Status = status;
                SaveData();
            }
        }

        public void DeleteReservation(int reservationId)
        {
            var reservation = _reservations.FirstOrDefault(r => r.Id == reservationId);
            if (reservation == null) return;

            _reservations.Remove(reservation);


            SaveData();
        }

        public void CancelReservation(int reservationId)
        {
            var reservation = _reservations.FirstOrDefault(r => r.Id == reservationId);
            if (reservation != null)
            {
                reservation.IsCancelled = true;


                SaveData();
            }
        }

        public void DeleteAllReservations()
        {
            _reservations.Clear();

            SaveData();
        }

        public void SaveData()
        {
            var data = new
            {
                Reservations = _reservations,
                Seats = _seats
            };

            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(_dataFilePath, json);
        }

        public void LoadData()
        {
            if (File.Exists(_dataFilePath))
            {
                try
                {
                    var json = File.ReadAllText(_dataFilePath);
                    var data = JsonSerializer.Deserialize<DataContainer>(json);

                    if (data != null)
                    {
                        _reservations = data.Reservations ?? new List<Reservation>();


                    }
                }
                catch (Exception)
                {
                }
            }
        }

        private class DataContainer
        {
            public List<Reservation> Reservations { get; set; }
            public List<Seat> Seats { get; set; }
        }
    }
}