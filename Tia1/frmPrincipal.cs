using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tia1
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void ayudaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAyuda ayuda = new frmAyuda();
            ayuda.MdiParent = this;
            ayuda.Show();
        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAcercade Acercade = new frmAcercade();
            Acercade.MdiParent = this;
            Acercade.Show();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmClientes ayuda = new frmClientes();
            ayuda.MdiParent = this;
            ayuda.Show();
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmProductos ayuda = new frmProductos();
            ayuda.MdiParent = this;
            ayuda.Show();
        }

        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCategoriaProductos ayuda = new frmCategoriaProductos();
            ayuda.MdiParent = this;
            ayuda.Show();
        }

        private void facturasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFacturas ayuda = new frmFacturas();
            ayuda.MdiParent = this;
            ayuda.Show();
        }

        private void informesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmInformes ayuda = new frmInformes();
            ayuda.MdiParent = this;
            ayuda.Show();
        }

        private void empleadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEmpleados ayuda = new frmEmpleados();
            ayuda.MdiParent = this;
            ayuda.Show();
        }

        private void seguridadToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmAdminSeguridad ayuda = new frmAdminSeguridad();
            ayuda.MdiParent = this;
            ayuda.Show();
        }

        private void rolesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRolEmpleados ayuda = new frmRolEmpleados();
            ayuda.MdiParent = this;
            ayuda.Show();
        }
    }
}
