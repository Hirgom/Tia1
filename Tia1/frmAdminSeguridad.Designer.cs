namespace Tia1
{
    partial class frmAdminSeguridad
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
            this.Contraseña = new System.Windows.Forms.TextBox();
            this.frmContraseña = new System.Windows.Forms.Label();
            this.Usuario = new System.Windows.Forms.TextBox();
            this.frmNombre = new System.Windows.Forms.Label();
            this.frmSalir = new System.Windows.Forms.Button();
            this.frmActualizar = new System.Windows.Forms.Label();
            this.Empleado = new System.Windows.Forms.TextBox();
            this.frmEmpleado = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Contraseña
            // 
            this.Contraseña.Location = new System.Drawing.Point(176, 177);
            this.Contraseña.Name = "Contraseña";
            this.Contraseña.Size = new System.Drawing.Size(100, 20);
            this.Contraseña.TabIndex = 9;
            // 
            // frmContraseña
            // 
            this.frmContraseña.AutoSize = true;
            this.frmContraseña.Location = new System.Drawing.Point(106, 180);
            this.frmContraseña.Name = "frmContraseña";
            this.frmContraseña.Size = new System.Drawing.Size(61, 13);
            this.frmContraseña.TabIndex = 8;
            this.frmContraseña.Text = "Contraseña";
            // 
            // Usuario
            // 
            this.Usuario.Location = new System.Drawing.Point(176, 128);
            this.Usuario.Name = "Usuario";
            this.Usuario.Size = new System.Drawing.Size(100, 20);
            this.Usuario.TabIndex = 7;
            // 
            // frmNombre
            // 
            this.frmNombre.AutoSize = true;
            this.frmNombre.Location = new System.Drawing.Point(106, 131);
            this.frmNombre.Name = "frmNombre";
            this.frmNombre.Size = new System.Drawing.Size(43, 13);
            this.frmNombre.TabIndex = 6;
            this.frmNombre.Text = "Usuario";
            // 
            // frmSalir
            // 
            this.frmSalir.Location = new System.Drawing.Point(506, 295);
            this.frmSalir.Name = "frmSalir";
            this.frmSalir.Size = new System.Drawing.Size(75, 23);
            this.frmSalir.TabIndex = 5;
            this.frmSalir.Text = "Salir";
            this.frmSalir.UseVisualStyleBackColor = true;
            this.frmSalir.Click += new System.EventHandler(this.Ingresar_Click);
            // 
            // frmActualizar
            // 
            this.frmActualizar.AutoSize = true;
            this.frmActualizar.Location = new System.Drawing.Point(239, 305);
            this.frmActualizar.Name = "frmActualizar";
            this.frmActualizar.Size = new System.Drawing.Size(53, 13);
            this.frmActualizar.TabIndex = 10;
            this.frmActualizar.Text = "Actualizar";
            // 
            // Empleado
            // 
            this.Empleado.Location = new System.Drawing.Point(176, 86);
            this.Empleado.Name = "Empleado";
            this.Empleado.Size = new System.Drawing.Size(100, 20);
            this.Empleado.TabIndex = 12;
            // 
            // frmEmpleado
            // 
            this.frmEmpleado.AutoSize = true;
            this.frmEmpleado.Location = new System.Drawing.Point(106, 89);
            this.frmEmpleado.Name = "frmEmpleado";
            this.frmEmpleado.Size = new System.Drawing.Size(54, 13);
            this.frmEmpleado.TabIndex = 11;
            this.frmEmpleado.Text = "Empleado";
            // 
            // frmAdminSeguridad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Empleado);
            this.Controls.Add(this.frmEmpleado);
            this.Controls.Add(this.frmActualizar);
            this.Controls.Add(this.Contraseña);
            this.Controls.Add(this.frmContraseña);
            this.Controls.Add(this.Usuario);
            this.Controls.Add(this.frmNombre);
            this.Controls.Add(this.frmSalir);
            this.Name = "frmAdminSeguridad";
            this.Text = "frmAdminSeguridad";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox Contraseña;
        private System.Windows.Forms.Label frmContraseña;
        private System.Windows.Forms.TextBox Usuario;
        private System.Windows.Forms.Label frmNombre;
        private System.Windows.Forms.Button frmSalir;
        private System.Windows.Forms.Label frmActualizar;
        private System.Windows.Forms.TextBox Empleado;
        private System.Windows.Forms.Label frmEmpleado;
    }
}