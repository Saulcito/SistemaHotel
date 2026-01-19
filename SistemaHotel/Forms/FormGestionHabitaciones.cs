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
    public partial class FormGestionHabitaciones : Form
    {
        private readonly RoomService _roomService;

        public FormGestionHabitaciones(RoomService roomService)
        {
            InitializeComponent();
            _roomService = roomService;

            // Asociar evento para que se carguen datos al cambiar la selección del DataGridView
            dgvHabitaciones.SelectionChanged += dgvHabitaciones_SelectionChanged;

            RefreshGrid();
        }

        // Actualiza la tabla con las habitaciones del servicio
        private void RefreshGrid()
        {
            dgvHabitaciones.Rows.Clear();

            foreach (var room in _roomService.GetAllRooms())
            {
                string tipo = room is StandardRoom ? "Estándar" :
                              room is DeluxeRoom ? "Deluxe" :
                              "Suite";

                decimal precio = 0;
                if (room is StandardRoom sr)
                    precio = sr.BasePrice;
                else if (room is DeluxeRoom dr)
                    precio = dr.BasePrice + dr.ExtraFee;
                else if (room is SuiteRoom su)
                    precio = su.BasePrice + su.ExtraFee;

                string estado = room.IsAvailable ? "Disponible" : "Ocupada";

                dgvHabitaciones.Rows.Add(room.Number, tipo, precio, estado);
            }
        }

        // Botón Agregar: agrega nueva habitación validando datos
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtNumero.Text.Trim(), out int numero))
                {
                    MessageBox.Show("Número de habitación inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (cmbTipo.SelectedIndex == -1)
                {
                    MessageBox.Show("Selecciona un tipo de habitación.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!decimal.TryParse(txtPrecio.Text.Trim(), out decimal precio) || precio <= 0)
                {
                    MessageBox.Show("Precio inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Crear habitación según tipo
                Room room;

                switch (cmbTipo.Text)
                {
                    case "Estándar":
                        room = new StandardRoom { Number = numero, BasePrice = precio, IsAvailable = true };
                        break;
                    case "Deluxe":
                        room = new DeluxeRoom { Number = numero, BasePrice = precio, ExtraFee = 20, IsAvailable = true };
                        break;
                    case "Suite":
                        room = new SuiteRoom { Number = numero, BasePrice = precio, ExtraFee = 50, IsAvailable = true };
                        break;
                    default:
                        throw new Exception("Tipo de habitación no válido.");
                }

                _roomService.AddRoom(room);
                MessageBox.Show("Habitación agregada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshGrid();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón Editar: edita habitación seleccionada validando datos
        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvHabitaciones.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecciona una habitación para editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int numeroOriginal = Convert.ToInt32(dgvHabitaciones.SelectedRows[0].Cells[0].Value);

                if (!int.TryParse(txtNumero.Text.Trim(), out int numeroNuevo))
                {
                    MessageBox.Show("Número de habitación inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (cmbTipo.SelectedIndex == -1)
                {
                    MessageBox.Show("Selecciona un tipo de habitación.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!decimal.TryParse(txtPrecio.Text.Trim(), out decimal precio) || precio <= 0)
                {
                    MessageBox.Show("Precio inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Room updatedRoom;

                switch (cmbTipo.Text)
                {
                    case "Estándar":
                        updatedRoom = new StandardRoom
                        {
                            Number = numeroNuevo,
                            BasePrice = precio,
                            IsAvailable = true
                        };
                        break;

                    case "Deluxe":
                        updatedRoom = new DeluxeRoom
                        {
                            Number = numeroNuevo,
                            BasePrice = precio,
                            ExtraFee = 20,
                            IsAvailable = true
                        };
                        break;

                    case "Suite":
                        updatedRoom = new SuiteRoom
                        {
                            Number = numeroNuevo,
                            BasePrice = precio,
                            ExtraFee = 50,
                            IsAvailable = true
                        };
                        break;

                    default:
                        throw new Exception("Tipo de habitación no válido.");
                }

                _roomService.RemoveRoom(numeroOriginal);
                _roomService.AddRoom(updatedRoom);

                MessageBox.Show("Habitación actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshGrid();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al editar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón Eliminar: elimina habitación seleccionada después de confirmar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvHabitaciones.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecciona una habitación para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int numero = Convert.ToInt32(dgvHabitaciones.SelectedRows[0].Cells[0].Value);

                var res = MessageBox.Show("¿Está seguro que desea eliminar esta habitación?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (res == DialogResult.Yes)
                {
                    _roomService.RemoveRoom(numero);
                    MessageBox.Show("Habitación eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón Cerrar: cierra el formulario
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Al cambiar la selección en DataGridView, carga los datos seleccionados en los campos para editar
        private void dgvHabitaciones_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHabitaciones.SelectedRows.Count > 0)
            {
                var row = dgvHabitaciones.SelectedRows[0];
                txtNumero.Text = row.Cells[0].Value.ToString();
                cmbTipo.Text = row.Cells[1].Value.ToString();
                txtPrecio.Text = row.Cells[2].Value.ToString();
            }
        }

        // Método para limpiar campos de entrada
        private void LimpiarCampos()
        {
            txtNumero.Clear();
            txtPrecio.Clear();
            cmbTipo.SelectedIndex = -1;
        }

    }
}