namespace Tia1
{
    partial class frmRolEmpleados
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
            this.DescripciondetalladaRol = new System.Windows.Forms.TextBox();
            this.NombreRol = new System.Windows.Forms.TextBox();
            this.frmActualizar = new System.Windows.Forms.Button();
            this.frmDescripciondetalladaRol = new System.Windows.Forms.Label();
            this.frmNombreRol = new System.Windows.Forms.Label();
            this.frmSalir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // DescripciondetalladaRol
            // 
            this.DescripciondetalladaRol.Location = new System.Drawing.Point(252, 213);
            this.DescripciondetalladaRol.Name = "DescripciondetalladaRol";
            this.DescripciondetalladaRol.Size = new System.Drawing.Size(100, 20);
            this.DescripciondetalladaRol.TabIndex = 32;
            // 
            // NombreRol
            // 
            this.NombreRol.Location = new System.Drawing.Point(252, 61);
            this.NombreRol.Name = "NombreRol";
            this.NombreRol.Size = new System.Drawing.Size(100, 20);
            this.NombreRol.TabIndex = 28;
            // 
            // frmActualizar
            // 
            this.frmActualizar.Location = new System.Drawing.Point(252, 294);
            this.frmActualizar.Name = "frmActualizar";
            this.frmActualizar.Size = new System.Drawing.Size(75, 23);
            this.frmActualizar.TabIndex = 27;
            this.frmActualizar.Text = "Actualizar";
            this.frmActualizar.UseVisualStyleBackColor = true;
            // 
            // frmDescripciondetalladaRol
            // 
            this.frmDescripciondetalladaRol.AutoSize = true;
            this.frmDescripciondetalladaRol.Location = new System.Drawing.Point(102, 220);
            this.frmDescripciondetalladaRol.Name = "frmDescripciondetalladaRol";
            this.frmDescripciondetalladaRol.Size = new System.Drawing.Size(128, 13);
            this.frmDescripciondetalladaRol.TabIndex = 26;
            this.frmDescripciondetalladaRol.Text = "Descripcion detallada Rol";
            // 
            // frmNombreRol
            // 
            this.frmNombreRol.AutoSize = true;
            this.frmNombreRol.Location = new System.Drawing.Point(150, 68);
            this.frmNombreRol.Name = "frmNombreRol";
            this.frmNombreRol.Size = new System.Drawing.Size(63, 13);
            this.frmNombreRol.TabIndex = 22;
            this.frmNombreRol.Text = "Nombre Rol";
            // 
            // frmSalir
            // 
            this.frmSalir.Location = new System.Drawing.Point(454, 294);
            this.frmSalir.Name = "frmSalir";
            this.frmSalir.Size = new System.Drawing.Size(75, 23);
            this.frmSalir.TabIndex = 21;
            this.frmSalir.Text = "Salir";
            this.frmSalir.UseVisualStyleBackColor = true;
            this.frmSalir.Click += new System.EventHandler(this.frmSalir_Click);
            // 
            // frmRolEmpleados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.DescripciondetalladaRol);
            this.Controls.Add(this.NombreRol);
            this.Controls.Add(this.frmActualizar);
            this.Controls.Add(this.frmDescripciondetalladaRol);
            this.Controls.Add(this.frmNombreRol);
            this.Controls.Add(this.frmSalir);
            this.Name = "frmRolEmpleados";
            this.Text = "frmRolEmpleados";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox DescripciondetalladaRol;
        private System.Windows.Forms.TextBox NombreRol;
        private System.Windows.Forms.Button frmActualizar;
        private System.Windows.Forms.Label frmDescripciondetalladaRol;
        private System.Windows.Forms.Label frmNombreRol;
        private System.Windows.Forms.Button frmSalir;
    }
}