namespace Tia1
{
    partial class frmClientes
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
            this.frmDocumento = new System.Windows.Forms.Label();
            this.frmNombreCliente = new System.Windows.Forms.Label();
            this.frmSalir = new System.Windows.Forms.Button();
            this.frmDirección = new System.Windows.Forms.Label();
            this.frmTeléfono = new System.Windows.Forms.Label();
            this.frmEmail = new System.Windows.Forms.Label();
            this.frmActualizar = new System.Windows.Forms.Button();
            this.Documento = new System.Windows.Forms.TextBox();
            this.NombreCliente = new System.Windows.Forms.TextBox();
            this.Dirección = new System.Windows.Forms.TextBox();
            this.Teléfono = new System.Windows.Forms.TextBox();
            this.Email = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // frmDocumento
            // 
            this.frmDocumento.AutoSize = true;
            this.frmDocumento.Location = new System.Drawing.Point(165, 116);
            this.frmDocumento.Name = "frmDocumento";
            this.frmDocumento.Size = new System.Drawing.Size(62, 13);
            this.frmDocumento.TabIndex = 8;
            this.frmDocumento.Text = "Documento";
            this.frmDocumento.Click += new System.EventHandler(this.label2_Click);
            // 
            // frmNombreCliente
            // 
            this.frmNombreCliente.AutoSize = true;
            this.frmNombreCliente.Location = new System.Drawing.Point(165, 76);
            this.frmNombreCliente.Name = "frmNombreCliente";
            this.frmNombreCliente.Size = new System.Drawing.Size(79, 13);
            this.frmNombreCliente.TabIndex = 6;
            this.frmNombreCliente.Text = "Nombre Cliente";
            this.frmNombreCliente.Click += new System.EventHandler(this.label1_Click);
            // 
            // frmSalir
            // 
            this.frmSalir.Location = new System.Drawing.Point(469, 302);
            this.frmSalir.Name = "frmSalir";
            this.frmSalir.Size = new System.Drawing.Size(75, 23);
            this.frmSalir.TabIndex = 5;
            this.frmSalir.Text = "Salir";
            this.frmSalir.UseVisualStyleBackColor = true;
            this.frmSalir.Click += new System.EventHandler(this.frmSalir_Click);
            // 
            // frmDirección
            // 
            this.frmDirección.AutoSize = true;
            this.frmDirección.Location = new System.Drawing.Point(165, 151);
            this.frmDirección.Name = "frmDirección";
            this.frmDirección.Size = new System.Drawing.Size(52, 13);
            this.frmDirección.TabIndex = 9;
            this.frmDirección.Text = "Dirección";
            this.frmDirección.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // frmTeléfono
            // 
            this.frmTeléfono.AutoSize = true;
            this.frmTeléfono.Location = new System.Drawing.Point(165, 185);
            this.frmTeléfono.Name = "frmTeléfono";
            this.frmTeléfono.Size = new System.Drawing.Size(49, 13);
            this.frmTeléfono.TabIndex = 10;
            this.frmTeléfono.Text = "Teléfono";
            // 
            // frmEmail
            // 
            this.frmEmail.AutoSize = true;
            this.frmEmail.Location = new System.Drawing.Point(165, 224);
            this.frmEmail.Name = "frmEmail";
            this.frmEmail.Size = new System.Drawing.Size(32, 13);
            this.frmEmail.TabIndex = 11;
            this.frmEmail.Text = "Email";
            // 
            // frmActualizar
            // 
            this.frmActualizar.Location = new System.Drawing.Point(267, 302);
            this.frmActualizar.Name = "frmActualizar";
            this.frmActualizar.Size = new System.Drawing.Size(75, 23);
            this.frmActualizar.TabIndex = 12;
            this.frmActualizar.Text = "Actualizar";
            this.frmActualizar.UseVisualStyleBackColor = true;
            // 
            // Documento
            // 
            this.Documento.Location = new System.Drawing.Point(267, 113);
            this.Documento.Name = "Documento";
            this.Documento.Size = new System.Drawing.Size(100, 20);
            this.Documento.TabIndex = 17;
            // 
            // NombreCliente
            // 
            this.NombreCliente.Location = new System.Drawing.Point(267, 69);
            this.NombreCliente.Name = "NombreCliente";
            this.NombreCliente.Size = new System.Drawing.Size(100, 20);
            this.NombreCliente.TabIndex = 15;
            // 
            // Dirección
            // 
            this.Dirección.Location = new System.Drawing.Point(267, 151);
            this.Dirección.Name = "Dirección";
            this.Dirección.Size = new System.Drawing.Size(100, 20);
            this.Dirección.TabIndex = 18;
            // 
            // Teléfono
            // 
            this.Teléfono.Location = new System.Drawing.Point(267, 185);
            this.Teléfono.Name = "Teléfono";
            this.Teléfono.Size = new System.Drawing.Size(100, 20);
            this.Teléfono.TabIndex = 19;
            // 
            // Email
            // 
            this.Email.Location = new System.Drawing.Point(267, 221);
            this.Email.Name = "Email";
            this.Email.Size = new System.Drawing.Size(100, 20);
            this.Email.TabIndex = 20;
            // 
            // frmClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Email);
            this.Controls.Add(this.Teléfono);
            this.Controls.Add(this.Dirección);
            this.Controls.Add(this.Documento);
            this.Controls.Add(this.NombreCliente);
            this.Controls.Add(this.frmActualizar);
            this.Controls.Add(this.frmEmail);
            this.Controls.Add(this.frmTeléfono);
            this.Controls.Add(this.frmDirección);
            this.Controls.Add(this.frmDocumento);
            this.Controls.Add(this.frmNombreCliente);
            this.Controls.Add(this.frmSalir);
            this.Name = "frmClientes";
            this.Text = "frmClientes";
            this.Load += new System.EventHandler(this.frmClientes_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label frmDocumento;
        private System.Windows.Forms.Label frmNombreCliente;
        private System.Windows.Forms.Button frmSalir;
        private System.Windows.Forms.Label frmDirección;
        private System.Windows.Forms.Label frmTeléfono;
        private System.Windows.Forms.Label frmEmail;
        private System.Windows.Forms.Button frmActualizar;
        private System.Windows.Forms.TextBox Documento;
        private System.Windows.Forms.TextBox NombreCliente;
        private System.Windows.Forms.TextBox Dirección;
        private System.Windows.Forms.TextBox Teléfono;
        private System.Windows.Forms.TextBox Email;
    }
}