using proyectoRecu.Visual;
using System;
using System.Windows.Forms;

namespace proyectoRecu
{
    public partial class principal : Form
    {
        public principal()
        {
            InitializeComponent();
        }

        private void principal_Load(object sender, EventArgs e)
        {
        }

        private void InsertarFormulario(Form formulario)
        {
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Hide();
            }
            formulario.MdiParent = this;
            formulario.Dock = DockStyle.Fill;
            formulario.Show();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            if (this.ActiveMdiChild != null)
            {
                this.ActiveMdiChild.Hide();
            }
        }

        private void btnPrestamos_Click(object sender, EventArgs e)
        {
            var form = prestamos.GetInstance();
            InsertarFormulario(form);
        }

        private void btnLibros_Click(object sender, EventArgs e)
        {
            var form = libros.GetInstance();
            InsertarFormulario(form);
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            var form = usuarios.GetInstance();
            InsertarFormulario(form);
        }
    }
}