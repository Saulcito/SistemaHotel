using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaHotel.Storage;

namespace SistemaHotel.Forms
{
    public partial class FormCargarGuardar : Form
    {
        private readonly StorageService _storageService;

        public FormCargarGuardar(StorageService storageService)
        {
            InitializeComponent();

            _storageService = storageService;

            // Configuraciones para txtEstado: multiline, sólo lectura y con scroll vertical
            txtEstado.Multiline = true;
            txtEstado.ReadOnly = true;
            txtEstado.ScrollBars = ScrollBars.Vertical;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                _storageService.Save();
                txtEstado.Text = "Datos guardados correctamente.";
            }
            catch (Exception ex)
            {
                txtEstado.Text = $"Error al guardar los datos: {ex.Message}";
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            try
            {
                _storageService.Load();
                txtEstado.Text = "Datos cargados correctamente.";
            }
            catch (Exception ex)
            {
                txtEstado.Text = $"Error al cargar los datos: {ex.Message}";
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}