namespace Tia1
{
    partial class frmInformes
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
            this.FechaRetiro = new System.Windows.Forms.TextBox();
            this.frmFechaRetiro = new System.Windows.Forms.Label();
            this.FechaIngreso = new System.Windows.Forms.TextBox();
            this.frmFechaIngreso = new System.Windows.Forms.Label();
            this.frmOrdenarpor = new System.Windows.Forms.Label();
            this.frmGenerarInforme = new System.Windows.Forms.Button();
            this.frmSeleccioneInforme = new System.Windows.Forms.Label();
            this.frmSalir = new System.Windows.Forms.Button();
            this.frmEnpantalla = new System.Windows.Forms.Label();
            this.frmPdf = new System.Windows.Forms.Label();
            this.frmExcel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // FechaRetiro
            // 
            this.FechaRetiro.Location = new System.Drawing.Point(435, 150);
            this.FechaRetiro.Name = "FechaRetiro";
            this.FechaRetiro.Size = new System.Drawing.Size(100, 20);
            this.FechaRetiro.TabIndex = 96;
            // 
            // frmFechaRetiro
            // 
            this.frmFechaRetiro.AutoSize = true;
            this.frmFechaRetiro.Location = new System.Drawing.Point(340, 153);
            this.frmFechaRetiro.Name = "frmFechaRetiro";
            this.frmFechaRetiro.Size = new System.Drawing.Size(68, 13);
            this.frmFechaRetiro.TabIndex = 95;
            this.frmFechaRetiro.Text = "Fecha Retiro";
            // 
            // FechaIngreso
            // 
            this.FechaIngreso.Location = new System.Drawing.Point(134, 146);
            this.FechaIngreso.Name = "FechaIngreso";
            this.FechaIngreso.Size = new System.Drawing.Size(100, 20);
            this.FechaIngreso.TabIndex = 91;
            // 
            // frmFechaIngreso
            // 
            this.frmFechaIngreso.AutoSize = true;
            this.frmFechaIngreso.Location = new System.Drawing.Point(38, 146);
            this.frmFechaIngreso.Name = "frmFechaIngreso";
            this.frmFechaIngreso.Size = new System.Drawing.Size(75, 13);
            this.frmFechaIngreso.TabIndex = 89;
            this.frmFechaIngreso.Text = "Fecha Ingreso";
            // 
            // frmOrdenarpor
            // 
            this.frmOrdenarpor.AutoSize = true;
            this.frmOrdenarpor.Location = new System.Drawing.Point(483, 57);
            this.frmOrdenarpor.Name = "frmOrdenarpor";
            this.frmOrdenarpor.Size = new System.Drawing.Size(63, 13);
            this.frmOrdenarpor.TabIndex = 88;
            this.frmOrdenarpor.Text = "Ordenar por";
            // 
            // frmGenerarInforme
            // 
            this.frmGenerarInforme.Location = new System.Drawing.Point(218, 326);
            this.frmGenerarInforme.Name = "frmGenerarInforme";
            this.frmGenerarInforme.Size = new System.Drawing.Size(126, 23);
            this.frmGenerarInforme.TabIndex = 84;
            this.frmGenerarInforme.Text = "Generar Informe";
            this.frmGenerarInforme.UseVisualStyleBackColor = true;
            // 
            // frmSeleccioneInforme
            // 
            this.frmSeleccioneInforme.AutoSize = true;
            this.frmSeleccioneInforme.Location = new System.Drawing.Point(84, 57);
            this.frmSeleccioneInforme.Name = "frmSeleccioneInforme";
            this.frmSeleccioneInforme.Size = new System.Drawing.Size(98, 13);
            this.frmSeleccioneInforme.TabIndex = 79;
            this.frmSeleccioneInforme.Text = "Seleccione Informe";
            // 
            // frmSalir
            // 
            this.frmSalir.Location = new System.Drawing.Point(486, 326);
            this.frmSalir.Name = "frmSalir";
            this.frmSalir.Size = new System.Drawing.Size(75, 23);
            this.frmSalir.TabIndex = 78;
            this.frmSalir.Text = "Salir";
            this.frmSalir.UseVisualStyleBackColor = true;
            this.frmSalir.Click += new System.EventHandler(this.frmSalir_Click);
            // 
            // frmEnpantalla
            // 
            this.frmEnpantalla.AutoSize = true;
            this.frmEnpantalla.Location = new System.Drawing.Point(215, 234);
            this.frmEnpantalla.Name = "frmEnpantalla";
            this.frmEnpantalla.Size = new System.Drawing.Size(60, 13);
            this.frmEnpantalla.TabIndex = 97;
            this.frmEnpantalla.Text = "En pantalla";
            // 
            // frmPdf
            // 
            this.frmPdf.AutoSize = true;
            this.frmPdf.Location = new System.Drawing.Point(340, 234);
            this.frmPdf.Name = "frmPdf";
            this.frmPdf.Size = new System.Drawing.Size(23, 13);
            this.frmPdf.TabIndex = 98;
            this.frmPdf.Text = "Pdf";
            // 
            // frmExcel
            // 
            this.frmExcel.AutoSize = true;
            this.frmExcel.Location = new System.Drawing.Point(455, 234);
            this.frmExcel.Name = "frmExcel";
            this.frmExcel.Size = new System.Drawing.Size(33, 13);
            this.frmExcel.TabIndex = 99;
            this.frmExcel.Text = "Excel";
            // 
            // frmInformes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.frmExcel);
            this.Controls.Add(this.frmPdf);
            this.Controls.Add(this.frmEnpantalla);
            this.Controls.Add(this.FechaRetiro);
            this.Controls.Add(this.frmFechaRetiro);
            this.Controls.Add(this.FechaIngreso);
            this.Controls.Add(this.frmFechaIngreso);
            this.Controls.Add(this.frmOrdenarpor);
            this.Controls.Add(this.frmGenerarInforme);
            this.Controls.Add(this.frmSeleccioneInforme);
            this.Controls.Add(this.frmSalir);
            this.Name = "frmInformes";
            this.Text = "frmInformes";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox FechaRetiro;
        private System.Windows.Forms.Label frmFechaRetiro;
        private System.Windows.Forms.TextBox FechaIngreso;
        private System.Windows.Forms.Label frmFechaIngreso;
        private System.Windows.Forms.Label frmOrdenarpor;
        private System.Windows.Forms.Button frmGenerarInforme;
        private System.Windows.Forms.Label frmSeleccioneInforme;
        private System.Windows.Forms.Button frmSalir;
        private System.Windows.Forms.Label frmEnpantalla;
        private System.Windows.Forms.Label frmPdf;
        private System.Windows.Forms.Label frmExcel;
    }
}