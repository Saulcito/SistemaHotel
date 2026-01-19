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
    public partial class FormGestionClientes : Form
    {
        private readonly ClientService _clientService;

        public FormGestionClientes(ClientService clientService)
        {
            InitializeComponent();

            _clientService = clientService;

            // Asociar evento para que al seleccionar fila se carguen datos en controles
            dgvClientes.SelectionChanged += DgvClientes_SelectionChanged;

            RefreshGrid();
        }

        // Método para refrescar la tabla con la lista actual de clientes
        private void RefreshGrid()
        {
            dgvClientes.Rows.Clear();

            foreach (var client in _clientService.GetAllClients())
            {
                dgvClientes.Rows.Add(client.Id, client.Name, client.Email, client.Phone);
            }
        }

        // Agregar nuevo cliente con validaciones
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text.Trim();
                string email = txtEmail.Text.Trim();
                string telefono = txtTelefono.Text.Trim();

                if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(email))
                {
                    MessageBox.Show("El nombre y correo electrónico son obligatorios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!email.Contains("@") || !email.Contains("."))
                {
                    MessageBox.Show("Por favor, ingrese un correo electrónico válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(telefono) || !long.TryParse(telefono, out _))
                {
                    MessageBox.Show("Por favor, ingrese un teléfono válido (solo números).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var client = new Client
                {
                    Name = nombre,
                    Email = email,
                    Phone = telefono
                };

                _clientService.AddClient(client);

                MessageBox.Show("Cliente agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefreshGrid();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar cliente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Editar cliente seleccionado
        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvClientes.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, seleccione un cliente para editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int idOriginal = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells[0].Value);

                string nombre = txtNombre.Text.Trim();
                string email = txtEmail.Text.Trim();
                string telefono = txtTelefono.Text.Trim();

                if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(email))
                {
                    MessageBox.Show("El nombre y correo electrónico son obligatorios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!email.Contains("@") || !email.Contains("."))
                {
                    MessageBox.Show("Por favor, ingrese un correo electrónico válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(telefono) || !long.TryParse(telefono, out _))
                {
                    MessageBox.Show("Por favor, ingrese un teléfono válido (solo números).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var updatedClient = new Client
                {
                    Id = idOriginal,
                    Name = nombre,
                    Email = email,
                    Phone = telefono
                };

                _clientService.UpdateClient(idOriginal, updatedClient);

                MessageBox.Show("Cliente actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                RefreshGrid();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al editar cliente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Eliminar cliente seleccionado
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvClientes.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Por favor, seleccione un cliente para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int id = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells[0].Value);

                var respuesta = MessageBox.Show("¿Está seguro que desea eliminar este cliente?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (respuesta == DialogResult.Yes)
                {
                    _clientService.RemoveClient(id);
                    MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefreshGrid();
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar cliente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Cerrar formulario
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Al seleccionar fila en la tabla, cargar datos en controles para editar
        private void DgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count > 0)
            {
                var fila = dgvClientes.SelectedRows[0];
                txtNombre.Text = fila.Cells[1].Value?.ToString() ?? "";
                txtEmail.Text = fila.Cells[2].Value?.ToString() ?? "";
                txtTelefono.Text = fila.Cells[3].Value?.ToString() ?? "";
            }
        }

        // Limpia controles de entrada
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtEmail.Clear();
            txtTelefono.Clear();
        }
    }
}