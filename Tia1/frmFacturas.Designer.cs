namespace Tia1
{
    partial class frmFacturas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.EstadoFactura = new System.Windows.Forms.TextBox();
            this.FechaRegístro = new System.Windows.Forms.TextBox();
            this.frmEstadoFactura = new System.Windows.Forms.Label();
            this.frmFechaRegístro = new System.Windows.Forms.Label();
            this.Empleado = new System.Windows.Forms.TextBox();
            this.Cliente = new System.Windows.Forms.TextBox();
            this.NroFactura = new System.Windows.Forms.TextBox();
            this.frmActualizar = new System.Windows.Forms.Button();
            this.frmTotalIva = new System.Windows.Forms.Label();
            this.frmDescuento = new System.Windows.Forms.Label();
            this.frmEmpleado = new System.Windows.Forms.Label();
            this.frmCliente = new System.Windows.Forms.Label();
            this.frmNroFactura = new System.Windows.Forms.Label();
            this.frmSalir = new System.Windows.Forms.Button();
            this.frmTotalFactura = new System.Windows.Forms.Label();
            this.frmDetalleFactura = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // EstadoFactura
            // 
            this.EstadoFactura.Location = new System.Drawing.Point(422, 112);
            this.EstadoFactura.Name = "EstadoFactura";
            this.EstadoFactura.Size = new System.Drawing.Size(100, 20);
            this.EstadoFactura.TabIndex = 55;
            this.EstadoFactura.TextChanged += new System.EventHandler(this.EstadoFactura_TextChanged);
            // 
            // FechaRegístro
            // 
            this.FechaRegístro.Location = new System.Drawing.Point(422, 53);
            this.FechaRegístro.Name = "FechaRegístro";
            this.FechaRegístro.Size = new System.Drawing.Size(100, 20);
            this.FechaRegístro.TabIndex = 54;
            this.FechaRegístro.TextChanged += new System.EventHandler(this.FechaRegístro_TextChanged);
            // 
            // frmEstadoFactura
            // 
            this.frmEstadoFactura.AutoSize = true;
            this.frmEstadoFactura.Location = new System.Drawing.Point(431, 90);
            this.frmEstadoFactura.Name = "frmEstadoFactura";
            this.frmEstadoFactura.Size = new System.Drawing.Size(79, 13);
            this.frmEstadoFactura.TabIndex = 53;
            this.frmEstadoFactura.Text = "Estado Factura";
            this.frmEstadoFactura.Click += new System.EventHandler(this.frmEstadoFactura_Click);
            // 
            // frmFechaRegístro
            // 
            this.frmFechaRegístro.AutoSize = true;
            this.frmFechaRegístro.Location = new System.Drawing.Point(431, 25);
            this.frmFechaRegístro.Name = "frmFechaRegístro";
            this.frmFechaRegístro.Size = new System.Drawing.Size(81, 13);
            this.frmFechaRegístro.TabIndex = 51;
            this.frmFechaRegístro.Text = "Fecha Regístro";
            this.frmFechaRegístro.Click += new System.EventHandler(this.frmFechaRegístro_Click);
            // 
            // Empleado
            // 
            this.Empleado.Location = new System.Drawing.Point(213, 107);
            this.Empleado.Name = "Empleado";
            this.Empleado.Size = new System.Drawing.Size(100, 20);
            this.Empleado.TabIndex = 48;
            this.Empleado.TextChanged += new System.EventHandler(this.Empleado_TextChanged);
            // 
            // Cliente
            // 
            this.Cliente.Location = new System.Drawing.Point(213, 69);
            this.Cliente.Name = "Cliente";
            this.Cliente.Size = new System.Drawing.Size(100, 20);
            this.Cliente.TabIndex = 47;
            this.Cliente.TextChanged += new System.EventHandler(this.Cliente_TextChanged);
            // 
            // NroFactura
            // 
            this.NroFactura.Location = new System.Drawing.Point(213, 25);
            this.NroFactura.Name = "NroFactura";
            this.NroFactura.Size = new System.Drawing.Size(100, 20);
            this.NroFactura.TabIndex = 46;
            this.NroFactura.TextChanged += new System.EventHandler(this.NroFactura_TextChanged);
            // 
            // frmActualizar
            // 
            this.frmActualizar.Location = new System.Drawing.Point(697, 97);
            this.frmActualizar.Name = "frmActualizar";
            this.frmActualizar.Size = new System.Drawing.Size(75, 23);
            this.frmActualizar.TabIndex = 45;
            this.frmActualizar.Text = "Actualizar";
            this.frmActualizar.UseVisualStyleBackColor = true;
            this.frmActualizar.Click += new System.EventHandler(this.frmActualizar_Click);
            // 
            // frmTotalIva
            // 
            this.frmTotalIva.AutoSize = true;
            this.frmTotalIva.Location = new System.Drawing.Point(111, 178);
            this.frmTotalIva.Name = "frmTotalIva";
            this.frmTotalIva.Size = new System.Drawing.Size(49, 13);
            this.frmTotalIva.TabIndex = 44;
            this.frmTotalIva.Text = "Total Iva";
            this.frmTotalIva.Click += new System.EventHandler(this.frmTotalIva_Click);
            // 
            // frmDescuento
            // 
            this.frmDescuento.AutoSize = true;
            this.frmDescuento.Location = new System.Drawing.Point(111, 141);
            this.frmDescuento.Name = "frmDescuento";
            this.frmDescuento.Size = new System.Drawing.Size(59, 13);
            this.frmDescuento.TabIndex = 43;
            this.frmDescuento.Text = "Descuento";
            this.frmDescuento.Click += new System.EventHandler(this.frmDescuento_Click);
            // 
            // frmEmpleado
            // 
            this.frmEmpleado.AutoSize = true;
            this.frmEmpleado.Location = new System.Drawing.Point(111, 107);
            this.frmEmpleado.Name = "frmEmpleado";
            this.frmEmpleado.Size = new System.Drawing.Size(54, 13);
            this.frmEmpleado.TabIndex = 42;
            this.frmEmpleado.Text = "Empleado";
            this.frmEmpleado.Click += new System.EventHandler(this.frmEmpleado_Click);
            // 
            // frmCliente
            // 
            this.frmCliente.AutoSize = true;
            this.frmCliente.Location = new System.Drawing.Point(111, 72);
            this.frmCliente.Name = "frmCliente";
            this.frmCliente.Size = new System.Drawing.Size(39, 13);
            this.frmCliente.TabIndex = 41;
            this.frmCliente.Text = "Cliente";
            this.frmCliente.Click += new System.EventHandler(this.frmCliente_Click);
            // 
            // frmNroFactura
            // 
            this.frmNroFactura.AutoSize = true;
            this.frmNroFactura.Location = new System.Drawing.Point(111, 32);
            this.frmNroFactura.Name = "frmNroFactura";
            this.frmNroFactura.Size = new System.Drawing.Size(60, 13);
            this.frmNroFactura.TabIndex = 40;
            this.frmNroFactura.Text = "NroFactura";
            this.frmNroFactura.Click += new System.EventHandler(this.frmNroFactura_Click);
            // 
            // frmSalir
            // 
            this.frmSalir.Location = new System.Drawing.Point(697, 197);
            this.frmSalir.Name = "frmSalir";
            this.frmSalir.Size = new System.Drawing.Size(75, 23);
            this.frmSalir.TabIndex = 39;
            this.frmSalir.Text = "Salir";
            this.frmSalir.UseVisualStyleBackColor = true;
            this.frmSalir.Click += new System.EventHandler(this.frmSalir_Click);
            // 
            // frmTotalFactura
            // 
            this.frmTotalFactura.AutoSize = true;
            this.frmTotalFactura.Location = new System.Drawing.Point(111, 215);
            this.frmTotalFactura.Name = "frmTotalFactura";
            this.frmTotalFactura.Size = new System.Drawing.Size(70, 13);
            this.frmTotalFactura.TabIndex = 56;
            this.frmTotalFactura.Text = "Total Factura";
            this.frmTotalFactura.Click += new System.EventHandler(this.frmTotalFactura_Click);
            // 
            // frmDetalleFactura
            // 
            this.frmDetalleFactura.AutoSize = true;
            this.frmDetalleFactura.Location = new System.Drawing.Point(234, 253);
            this.frmDetalleFactura.Name = "frmDetalleFactura";
            this.frmDetalleFactura.Size = new System.Drawing.Size(79, 13);
            this.frmDetalleFactura.TabIndex = 57;
            this.frmDetalleFactura.Text = "Detalle Factura";
            this.frmDetalleFactura.Click += new System.EventHandler(this.frmDetalleFactura_Click);
            // 
            // frmFacturas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.frmDetalleFactura);
            this.Controls.Add(this.frmTotalFactura);
            this.Controls.Add(this.EstadoFactura);
            this.Controls.Add(this.FechaRegístro);
            this.Controls.Add(this.frmEstadoFactura);
            this.Controls.Add(this.frmFechaRegístro);
            this.Controls.Add(this.Empleado);
            this.Controls.Add(this.Cliente);
            this.Controls.Add(this.NroFactura);
            this.Controls.Add(this.frmActualizar);
            this.Controls.Add(this.frmTotalIva);
            this.Controls.Add(this.frmDescuento);
            this.Controls.Add(this.frmEmpleado);
            this.Controls.Add(this.frmCliente);
            this.Controls.Add(this.frmNroFactura);
            this.Controls.Add(this.frmSalir);
            this.Name = "frmFacturas";
            this.Text = "frmFacturas";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox EstadoFactura;
        private System.Windows.Forms.TextBox FechaRegístro;
        private System.Windows.Forms.Label frmEstadoFactura;
        private System.Windows.Forms.Label frmFechaRegístro;
        private System.Windows.Forms.TextBox Empleado;
        private System.Windows.Forms.TextBox Cliente;
        private System.Windows.Forms.TextBox NroFactura;
        private System.Windows.Forms.Button frmActualizar;
        private System.Windows.Forms.Label frmTotalIva;
        private System.Windows.Forms.Label frmDescuento;
        private System.Windows.Forms.Label frmEmpleado;
        private System.Windows.Forms.Label frmCliente;
        private System.Windows.Forms.Label frmNroFactura;
        private System.Windows.Forms.Button frmSalir;
        private System.Windows.Forms.Label frmTotalFactura;
        private System.Windows.Forms.Label frmDetalleFactura;
    }
}