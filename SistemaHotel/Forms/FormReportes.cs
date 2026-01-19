using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaHotel.Services;

namespace SistemaHotel.Forms
{
    public partial class FormReportes : Form
    {
        private readonly ReportService _reportService;

        public FormReportes(ReportService reportService)
        {
            InitializeComponent();
            _reportService = reportService;
            cmbTipoReporte.Items.Add("Reservas por Período");
            cmbTipoReporte.Items.Add("Ingresos Totales");
            cmbTipoReporte.SelectedIndex = 0;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            lstResultados.Items.Clear();
            try
            {
                if (cmbTipoReporte.SelectedItem == null) return;

                string tipo = cmbTipoReporte.SelectedItem.ToString();

                if (tipo == "Reservas por Período")
                {
                    DateTime inicio = dtpFechaInicio.Value.Date;
                    DateTime fin = dtpFechaFin.Value.Date;
                    if (fin < inicio)
                    {
                        MessageBox.Show("La fecha final debe ser mayor o igual a la inicial", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var reportes = _reportService.GenerateReservationsReport(inicio, fin);
                    if (reportes.Count == 0)
                        lstResultados.Items.Add("No hay reservas en este período.");
                    else
                        foreach (var r in reportes)
                            lstResultados.Items.Add(r);
                }
                else if (tipo == "Ingresos Totales")
                {
                    decimal ingresos = _reportService.GenerateIncomeReport();
                    lstResultados.Items.Add($"Ingresos Totales: {ingresos:C}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}