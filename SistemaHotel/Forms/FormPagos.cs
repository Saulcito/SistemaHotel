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
    public partial class FormPagos : Form
    {
        private readonly PaymentService _paymentService;
        private readonly ReservationService _reservationService;

        public FormPagos(PaymentService paymentService, ReservationService reservationService)
        {
            InitializeComponent();

            _paymentService = paymentService;
            _reservationService = reservationService;

            dgvPagos.SelectionChanged += DgvPagos_SelectionChanged;

            // ¡AÑADE ESTA LÍNEA PARA EVITAR EL ERROR!
            cmbReserva.SelectedIndexChanged += CmbReserva_SelectedIndexChanged;

            CargarCombos();
            RefreshGrid();
        }

        private void CargarCombos()
        {
            var reservasActivas = _reservationService.GetAllReservations()
                .Where(r => r.Status == "Activa")
                .ToList();

            cmbReserva.DataSource = reservasActivas;
            cmbReserva.DisplayMember = "Id";
            cmbReserva.ValueMember = "Id";
        }

        private void RefreshGrid()
        {
            dgvPagos.Rows.Clear();

            foreach (var pago in _paymentService.GetAllPayments())
            {
                dgvPagos.Rows.Add(pago.Id, pago.Reservation.Id, pago.Amount, pago.Date.ToShortDateString());
            }
        }

        // Este método actualizará el monto a pagar automáticamente al cambiar la reserva seleccionada
        private void CmbReserva_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbReserva.SelectedItem is Reservation reserva)
            {
                int noches = reserva.GetTotalNights();
                decimal montoTotal = reserva.Room.CalculatePrice(noches);
                decimal pagosRealizados = _paymentService.GetAllPayments()
                    .Where(p => p.Reservation.Id == reserva.Id)
                    .Sum(p => p.Amount);
                decimal saldoPendiente = montoTotal - pagosRealizados;

                txtMonto.Text = saldoPendiente > 0 ? saldoPendiente.ToString("F2") : "0.00";
            }
            else
            {
                txtMonto.Text = "";
            }
        }

        private void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbReserva.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione una reserva para registrar el pago.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!decimal.TryParse(txtMonto.Text.Trim(), out decimal monto) || monto <= 0)
                {
                    MessageBox.Show("Ingrese un monto válido mayor que cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var reserva = (Reservation)cmbReserva.SelectedItem;

                int noches = reserva.GetTotalNights();
                decimal montoTotal = reserva.Room.CalculatePrice(noches);
                decimal pagosRealizados = _paymentService.GetAllPayments()
                    .Where(p => p.Reservation.Id == reserva.Id)
                    .Sum(p => p.Amount);
                decimal saldoPendiente = montoTotal - pagosRealizados;

                if (monto > saldoPendiente)
                {
                    MessageBox.Show($"El monto supera el saldo pendiente: {saldoPendiente:C}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _paymentService.RegisterPayment(reserva, monto);

                MessageBox.Show("Pago registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefreshGrid();
                CargarCombos();
                txtMonto.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar pago: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DgvPagos_SelectionChanged(object sender, EventArgs e)
        {
            // Puedes implementar funcionalidad al seleccionar un pago, si deseas.
        }
    }
}