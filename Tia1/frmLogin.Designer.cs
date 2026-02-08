namespace Tia1
{
    partial class frmLogin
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
            this.Ingresar = new System.Windows.Forms.Button();
            this.frmNombre = new System.Windows.Forms.Label();
            this.Usuario = new System.Windows.Forms.TextBox();
            this.frmContraseña = new System.Windows.Forms.Label();
            this.Contraseña = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Ingresar
            // 
            this.Ingresar.Location = new System.Drawing.Point(221, 256);
            this.Ingresar.Name = "Ingresar";
            this.Ingresar.Size = new System.Drawing.Size(75, 23);
            this.Ingresar.TabIndex = 0;
            this.Ingresar.Text = "Ingresar";
            this.Ingresar.UseVisualStyleBackColor = true;
            this.Ingresar.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmNombre
            // 
            this.frmNombre.AutoSize = true;
            this.frmNombre.Location = new System.Drawing.Point(138, 83);
            this.frmNombre.Name = "frmNombre";
            this.frmNombre.Size = new System.Drawing.Size(43, 13);
            this.frmNombre.TabIndex = 1;
            this.frmNombre.Text = "Usuario";
            // 
            // Usuario
            // 
            this.Usuario.Location = new System.Drawing.Point(208, 80);
            this.Usuario.Name = "Usuario";
            this.Usuario.Size = new System.Drawing.Size(100, 20);
            this.Usuario.TabIndex = 2;
            // 
            // frmContraseña
            // 
            this.frmContraseña.AutoSize = true;
            this.frmContraseña.Location = new System.Drawing.Point(138, 132);
            this.frmContraseña.Name = "frmContraseña";
            this.frmContraseña.Size = new System.Drawing.Size(61, 13);
            this.frmContraseña.TabIndex = 3;
            this.frmContraseña.Text = "Contraseña";
            // 
            // Contraseña
            // 
            this.Contraseña.Location = new System.Drawing.Point(208, 129);
            this.Contraseña.Name = "Contraseña";
            this.Contraseña.Size = new System.Drawing.Size(100, 20);
            this.Contraseña.TabIndex = 4;
            // 
            // frmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(608, 418);
            this.Controls.Add(this.Contraseña);
            this.Controls.Add(this.frmContraseña);
            this.Controls.Add(this.Usuario);
            this.Controls.Add(this.frmNombre);
            this.Controls.Add(this.Ingresar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmLogin";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Ingresar;
        private System.Windows.Forms.Label frmNombre;
        private System.Windows.Forms.TextBox Usuario;
        private System.Windows.Forms.Label frmContraseña;
        private System.Windows.Forms.TextBox Contraseña;
    }
}