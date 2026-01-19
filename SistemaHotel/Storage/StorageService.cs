using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaHotel.Models;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace SistemaHotel.Storage
{
    public class StorageService
    {
        private readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel_data.json");
        private readonly Hotel _hotel;

        public StorageService(Hotel hotel) => _hotel = hotel;

        public void Save()
        {
            try
            {
                string json = JsonSerializer.Serialize(_hotel, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
                MessageBox.Show("Datos guardados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    MessageBox.Show("Archivo no encontrado, iniciando con datos vacíos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string json = File.ReadAllText(_filePath);
                var loadedHotel = JsonSerializer.Deserialize<Hotel>(json);
                if (loadedHotel != null)
                {
                    _hotel.Name = loadedHotel.Name;
                    _hotel.Rooms = loadedHotel.Rooms ?? new List<Room>();
                    _hotel.Clients = loadedHotel.Clients ?? new List<Client>();
                    _hotel.Reservations = loadedHotel.Reservations ?? new List<Reservation>();
                    _hotel.Payments = loadedHotel.Payments ?? new List<Payment>();
                    MessageBox.Show("Datos cargados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (JsonException)
            {
                MessageBox.Show("Archivo corrupto, datos no cargados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
