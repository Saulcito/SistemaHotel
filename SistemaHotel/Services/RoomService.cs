using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaHotel.Models;

namespace SistemaHotel.Services
{

      public class RoomService
      {
            private readonly Hotel _hotel;
            public RoomService(Hotel hotel) => _hotel = hotel;
            public List<Room> GetAllRooms() => _hotel.Rooms;
            public void AddRoom(Room room)
            {
                if (_hotel.Rooms.Any(r => r.Number == room.Number)) throw new System.Exception("Número de habitación ya existe.");
                _hotel.Rooms.Add(room);
            }
            public void UpdateRoom(int number, Room updatedRoom)
            {
                var room = _hotel.Rooms.FirstOrDefault(r => r.Number == number);
                if (room == null) throw new System.Exception("Habitación no encontrada.");
                room = updatedRoom; // Simplificado; en producción, copia propiedades
            }
            public void RemoveRoom(int number) => _hotel.Rooms.RemoveAll(r => r.Number == number);
      }

     public class ClientService
     {
            private readonly Hotel _hotel;
            public ClientService(Hotel hotel) => _hotel = hotel;
            public List<Client> GetAllClients() => _hotel.Clients;
            public void AddClient(Client client)
            {
                if (_hotel.Clients.Any(c => c.Email == client.Email)) throw new System.Exception("Email ya registrado.");
                client.Id = _hotel.Clients.Count + 1;
                _hotel.Clients.Add(client);
            }
            public void UpdateClient(int id, Client updatedClient)
            {
                var client = _hotel.Clients.FirstOrDefault(c => c.Id == id);
                if (client == null) throw new System.Exception("Cliente no encontrado.");
                client = updatedClient;
            }
            public void RemoveClient(int id) => _hotel.Clients.RemoveAll(c => c.Id == id);
     }

     public class ReservationService
     {
            private readonly Hotel _hotel;
            public ReservationService(Hotel hotel) => _hotel = hotel;
            public List<Reservation> GetAllReservations() => _hotel.Reservations;
            public void CreateReservation(Client client, Room room, System.DateTime checkIn, System.DateTime checkOut)
            {
                if (checkOut <= checkIn) throw new System.Exception("Fecha de check-out debe ser posterior a check-in.");
                if (_hotel.Reservations.Any(r => r.Room.Number == room.Number && r.Status == "Activa" && r.IsOverlapping(new Reservation { CheckIn = checkIn, CheckOut = checkOut })))
                    throw new System.Exception("Habitación ocupada en ese período.");
                var reservation = new Reservation { Id = _hotel.Reservations.Count + 1, Client = client, Room = room, CheckIn = checkIn, CheckOut = checkOut };
                _hotel.Reservations.Add(reservation);
                room.IsAvailable = false; // Marca como ocupada
            }
            public void CancelReservation(int id)
            {
                var reservation = _hotel.Reservations.FirstOrDefault(r => r.Id == id);
                if (reservation != null) reservation.Status = "Cancelada";
            }
     }
    public class PaymentService
    {
        private readonly Hotel _hotel;
        public PaymentService(Hotel hotel) => _hotel = hotel;
        public List<Payment> GetAllPayments() => _hotel.Payments;
        public void RegisterPayment(Reservation reservation, decimal amount)
        {
            if (amount <= 0) throw new System.Exception("Monto inválido.");
            var payment = new Payment { Id = _hotel.Payments.Count + 1, Reservation = reservation, Amount = amount, Date = System.DateTime.Now };
            _hotel.Payments.Add(payment);
        }
    }

    public class ReportService
    {
        private readonly Hotel _hotel;
        public ReportService(Hotel hotel) => _hotel = hotel;
        public List<string> GenerateReservationsReport(System.DateTime start, System.DateTime end)
        {
            return _hotel.Reservations.Where(r => r.CheckIn >= start && r.CheckOut <= end).Select(r => r.GenerateReport()).ToList();
        }
        public decimal GenerateIncomeReport() => _hotel.Payments.Sum(p => p.Amount);
    }
}
