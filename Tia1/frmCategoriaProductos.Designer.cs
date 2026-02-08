namespace Tia1
{
    partial class frmCategoriaProductos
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
            this.frmActualizar = new System.Windows.Forms.Button();
            this.frmNombreCategoria = new System.Windows.Forms.Label();
            this.frmSalir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // frmActualizar
            // 
            this.frmActualizar.Location = new System.Drawing.Point(259, 301);
            this.frmActualizar.Name = "frmActualizar";
            this.frmActualizar.Size = new System.Drawing.Size(75, 23);
            this.frmActualizar.TabIndex = 35;
            this.frmActualizar.Text = "Actualizar";
            this.frmActualizar.UseVisualStyleBackColor = true;
            this.frmActualizar.Click += new System.EventHandler(this.frmActualizar_Click);
            // 
            // frmNombreCategoria
            // 
            this.frmNombreCategoria.AutoSize = true;
            this.frmNombreCategoria.Location = new System.Drawing.Point(133, 164);
            this.frmNombreCategoria.Name = "frmNombreCategoria";
            this.frmNombreCategoria.Size = new System.Drawing.Size(92, 13);
            this.frmNombreCategoria.TabIndex = 34;
            this.frmNombreCategoria.Text = "Nombre Categoria";
            // 
            // frmSalir
            // 
            this.frmSalir.Location = new System.Drawing.Point(461, 301);
            this.frmSalir.Name = "frmSalir";
            this.frmSalir.Size = new System.Drawing.Size(75, 23);
            this.frmSalir.TabIndex = 33;
            this.frmSalir.Text = "Salir";
            this.frmSalir.UseVisualStyleBackColor = true;
            this.frmSalir.Click += new System.EventHandler(this.frmSalir_Click);
            // 
            // frmCategoriaProductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.frmActualizar);
            this.Controls.Add(this.frmNombreCategoria);
            this.Controls.Add(this.frmSalir);
            this.Name = "frmCategoriaProductos";
            this.Text = "frmCategoriaProductos";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button frmActualizar;
        private System.Windows.Forms.Label frmNombreCategoria;
        private System.Windows.Forms.Button frmSalir;
    }
}