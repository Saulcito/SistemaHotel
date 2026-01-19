using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaHotel.Models;
using SistemaHotel.Services;

namespace SistemaHotel.Forms
{
    public partial class FormReservas : Form
    {
        private readonly ReservationService _reservationService;
        private readonly ClientService _clientService;
        private readonly RoomService _roomService;

        public FormReservas(ReservationService reservationService, ClientService clientService, RoomService roomService)
        {
            InitializeComponent();

            _reservationService = reservationService;
            _clientService = clientService;
            _roomService = roomService;

            dgvReservas.SelectionChanged += DgvReservas_SelectionChanged;

            CargarCombos();
            RefreshGrid();
        }

        private void CargarCombos()
        {
            cmbCliente.DataSource = null;
            cmbCliente.DataSource = _clientService.GetAllClients();
            cmbCliente.DisplayMember = "Name";
            cmbCliente.ValueMember = "Id";

            // Solo habitaciones disponibles para rentar
            cmbHabitacion.DataSource = null;
            cmbHabitacion.DataSource = _roomService.GetAllRooms().Where(r => r.IsAvailable).ToList();
            cmbHabitacion.DisplayMember = "Number";
            cmbHabitacion.ValueMember = "Number";

            // Inicializar fechas con valores válidos
            dtpCheckIn.Value = DateTime.Today;
            dtpCheckOut.Value = DateTime.Today.AddDays(1);
        }

        private void RefreshGrid()
        {
            dgvReservas.Rows.Clear();

            foreach (var res in _reservationService.GetAllReservations())
            {
                dgvReservas.Rows.Add(res.Id, res.Client.Name, res.Room.Number,
                                     res.CheckIn.ToShortDateString(), res.CheckOut.ToShortDateString(),
                                     res.Status);
            }
        }

        private void btnCrearReserva_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCliente.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar un cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (cmbHabitacion.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar una habitación.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DateTime checkIn = dtpCheckIn.Value.Date;
                DateTime checkOut = dtpCheckOut.Value.Date;

                if (checkOut <= checkIn)
                {
                    MessageBox.Show("La fecha de check-out debe ser posterior a la de check-in.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var cliente = (Client)cmbCliente.SelectedItem;
                var habitacion = (Room)cmbHabitacion.SelectedItem;

                // Validar disponibilidad en las fechas dadas
                bool solapada = _reservationService.GetAllReservations()
                                 .Any(r => r.Room.Number == habitacion.Number && r.Status == "Activa" &&
                                           !(checkOut <= r.CheckIn || checkIn >= r.CheckOut));

                if (solapada)
                {
                    MessageBox.Show("La habitación ya está reservada en ese período.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _reservationService.CreateReservation(cliente, habitacion, checkIn, checkOut);

                MessageBox.Show("Reserva creada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarCombos();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear la reserva: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelarReserva_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReservas.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione una reserva para cancelar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int idReserva = Convert.ToInt32(dgvReservas.SelectedRows[0].Cells[0].Value);

                _reservationService.CancelReservation(idReserva);

                MessageBox.Show("Reserva cancelada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarCombos();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cancelar la reserva: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DgvReservas_SelectionChanged(object sender, EventArgs e)
        {
            // Aquí puedes agregar lógica si quieres cargar datos de la reserva seleccionada en los controles
        }
    }
}