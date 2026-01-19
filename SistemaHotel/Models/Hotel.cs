using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaHotel.Models
{
    public class Hotel
    {
        public string Name { get; set; } = "Hotel Ejemplo";
        public List<Room> Rooms { get; set; } = new List<Room>();
        public List<Client> Clients { get; set; } = new List<Client>();
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();
        public List<Payment> Payments { get; set; } = new List<Payment>();
    }
    public abstract class Room
    {
        public int Number { get; set; }
        public bool IsAvailable { get; set; } = true;
        public abstract decimal CalculatePrice(int nights);
    }

    public class StandardRoom : Room
    {
        public decimal BasePrice { get; set; }
        public override decimal CalculatePrice(int nights) => BasePrice * nights;
    }

    public class DeluxeRoom : Room
    {
        public decimal BasePrice { get; set; }
        public decimal ExtraFee { get; set; }
        public override decimal CalculatePrice(int nights) => (BasePrice + ExtraFee) * nights;
    }

    public class SuiteRoom : Room
    {
        public decimal BasePrice { get; set; }
        public decimal ExtraFee { get; set; }
        public override decimal CalculatePrice(int nights) => (BasePrice + ExtraFee) * nights;
    }

    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public override string ToString() => $"{Id} - {Name}";
    }

    public class Reservation : IReportable
    {
        public int Id { get; set; }
        public Client Client { get; set; }
        public Room Room { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public string Status { get; set; } = "Activa";
        public int GetTotalNights() => (CheckOut - CheckIn).Days;
        public bool IsOverlapping(Reservation other) => !(CheckOut <= other.CheckIn || CheckIn >= other.CheckOut);
        public string GenerateReport() => $"Reserva {Id}: {Client.Name} en habitación {Room.Number}, {CheckIn.ToShortDateString()} - {CheckOut.ToShortDateString()}";
    }

    public class Payment : IReportable
    {
        public int Id { get; set; }
        public Reservation Reservation { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string GenerateReport() => $"Pago {Id}: {Amount:C} para reserva {Reservation.Id}";
    }

    public interface IReportable
    {
        string GenerateReport();
    }
}
