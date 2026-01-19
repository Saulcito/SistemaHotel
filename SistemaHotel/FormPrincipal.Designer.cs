namespace SistemaHotel
{
    partial class FormPrincipal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnGestionHabitaciones = new System.Windows.Forms.Button();
            this.btnGestionClientes = new System.Windows.Forms.Button();
            this.btnReservas = new System.Windows.Forms.Button();
            this.btnPagos = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.btnCargarGuardar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(223, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(314, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Sistema de Reserva de Hoteles";
            // 
            // btnGestionHabitaciones
            // 
            this.btnGestionHabitaciones.Location = new System.Drawing.Point(200, 80);
            this.btnGestionHabitaciones.Name = "btnGestionHabitaciones";
            this.btnGestionHabitaciones.Size = new System.Drawing.Size(200, 40);
            this.btnGestionHabitaciones.TabIndex = 1;
            this.btnGestionHabitaciones.Text = "Gestionar Habitaciones";
            this.btnGestionHabitaciones.UseVisualStyleBackColor = true;
            this.btnGestionHabitaciones.Click += new System.EventHandler(this.btnGestionHabitaciones_Click);
            // 
            // btnGestionClientes
            // 
            this.btnGestionClientes.Location = new System.Drawing.Point(200, 130);
            this.btnGestionClientes.Name = "btnGestionClientes";
            this.btnGestionClientes.Size = new System.Drawing.Size(200, 40);
            this.btnGestionClientes.TabIndex = 2;
            this.btnGestionClientes.Text = "Gestionar Clientes";
            this.btnGestionClientes.UseVisualStyleBackColor = true;
            this.btnGestionClientes.Click += new System.EventHandler(this.btnGestionClientes_Click);
            // 
            // btnReservas
            // 
            this.btnReservas.Location = new System.Drawing.Point(200, 180);
            this.btnReservas.Name = "btnReservas";
            this.btnReservas.Size = new System.Drawing.Size(200, 40);
            this.btnReservas.TabIndex = 3;
            this.btnReservas.Text = "Hacer Reservas";
            this.btnReservas.UseVisualStyleBackColor = true;
            this.btnReservas.Click += new System.EventHandler(this.btnReservas_Click);
            // 
            // btnPagos
            // 
            this.btnPagos.Location = new System.Drawing.Point(200, 230);
            this.btnPagos.Name = "btnPagos";
            this.btnPagos.Size = new System.Drawing.Size(200, 40);
            this.btnPagos.TabIndex = 4;
            this.btnPagos.Text = "Registrar Pagos";
            this.btnPagos.UseVisualStyleBackColor = true;
            this.btnPagos.Click += new System.EventHandler(this.btnPagos_Click);
            // 
            // btnReportes
            // 
            this.btnReportes.Location = new System.Drawing.Point(200, 280);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(200, 40);
            this.btnReportes.TabIndex = 5;
            this.btnReportes.Text = "Generar Reportes";
            this.btnReportes.UseVisualStyleBackColor = true;
            this.btnReportes.Click += new System.EventHandler(this.btnReportes_Click);
            // 
            // btnCargarGuardar
            // 
            this.btnCargarGuardar.Location = new System.Drawing.Point(200, 330);
            this.btnCargarGuardar.Name = "btnCargarGuardar";
            this.btnCargarGuardar.Size = new System.Drawing.Size(200, 40);
            this.btnCargarGuardar.TabIndex = 6;
            this.btnCargarGuardar.Text = "Cargar/Guardar Datos";
            this.btnCargarGuardar.UseVisualStyleBackColor = true;
            this.btnCargarGuardar.Click += new System.EventHandler(this.btnCargarGuardar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(200, 380);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(200, 40);
            this.btnSalir.TabIndex = 7;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 498);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnCargarGuardar);
            this.Controls.Add(this.btnReportes);
            this.Controls.Add(this.btnPagos);
            this.Controls.Add(this.btnReservas);
            this.Controls.Add(this.btnGestionClientes);
            this.Controls.Add(this.btnGestionHabitaciones);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FormPrincipal";
            this.Text = "Sistema de Reserva de Hoteles";
            this.Load += new System.EventHandler(this.FormPrincipal_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnGestionHabitaciones;
        private System.Windows.Forms.Button btnGestionClientes;
        private System.Windows.Forms.Button btnReservas;
        private System.Windows.Forms.Button btnPagos;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Button btnCargarGuardar;
        private System.Windows.Forms.Button btnSalir;
    }
}

