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
using SistemaHotel.Storage;
using SistemaHotel.Forms;
using SistemaHotel;

namespace SistemaHotel
{
    public partial class FormPrincipal : Form
    {
        // Variables para manejar servicios del sistema
        private readonly Hotel _hotel;
        private readonly RoomService _roomService;
        private readonly ClientService _clientService;
        private readonly ReservationService _reservationService;
        private readonly PaymentService _paymentService;
        private readonly ReportService _reportService;
        private readonly StorageService _storageService;

        public FormPrincipal()
        {
            InitializeComponent();

            // Instanciamos el objeto Hotel que contiene todas las listas
            _hotel = new Hotel();

            // Creamos servicios para manejar la lógica de cada módulo, vinculados al Hotel
            _roomService = new RoomService(_hotel);
            _clientService = new ClientService(_hotel);
            _reservationService = new ReservationService(_hotel);
            _paymentService = new PaymentService(_hotel);
            _reportService = new ReportService(_hotel);
            _storageService = new StorageService(_hotel);
        }

        private void btnGestionarHabitaciones_Click(object sender, EventArgs e)
        {
            using (var form = new FormGestionHabitaciones(_roomService))
            {
                form.ShowDialog();
            }
        }

        private void btnGestionarClientes_Click(object sender, EventArgs e)
        {
            using (var form = new FormGestionClientes(_clientService))
            {
                form.ShowDialog();
            }
        }

        private void btnHacerReservas_Click(object sender, EventArgs e)
        {
            using (var form = new FormReservas(_reservationService, _clientService, _roomService))
            {
                form.ShowDialog();
            }
        }

        private void btnRegistrarPagos_Click(object sender, EventArgs e)
        {
            using (var form = new FormPagos(_paymentService, _reservationService))
            {
                form.ShowDialog();
            }
        }

        private void btnGenerarReportes_Click(object sender, EventArgs e)
        {
            using (var form = new FormReportes(_reportService))
            {
                form.ShowDialog();
            }
        }

        private void btnCargarGuardarDatos_Click(object sender, EventArgs e)
        {
            using (var form = new FormCargarGuardar(_storageService))
            {
                form.ShowDialog();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btnGestionHabitaciones_Click(object sender, EventArgs e)
        {
            var form = new FormGestionHabitaciones(_roomService);
            form.ShowDialog();
        }
        private void btnGestionClientes_Click(object sender, EventArgs e)
        {
            // Llama al formulario de Gestión de Clientes
            var form = new FormGestionClientes(_clientService);
            form.ShowDialog();
        }

        private void btnReservas_Click(object sender, EventArgs e)
        {
            var form = new FormReservas(_reservationService, _clientService, _roomService);
            form.ShowDialog();
        }

        private void btnPagos_Click(object sender, EventArgs e)
        {
            var form = new FormPagos(_paymentService, _reservationService);
            form.ShowDialog();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            var form = new FormReportes(_reportService);
            form.ShowDialog();
        }

        private void btnCargarGuardar_Click(object sender, EventArgs e)
        {
            var form = new FormCargarGuardar(_storageService);
            form.ShowDialog();
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            // Puedes dejar este método vacío si no necesitas inicializar nada específico
            // cuando se carga el formulario principal.
        }
    }
}