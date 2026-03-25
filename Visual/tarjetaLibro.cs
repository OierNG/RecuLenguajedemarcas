using proyectoRecu.Controlador;
using proyectoRecu.Modelo;
using proyectoRecu.Visual.Modales;
using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace proyectoRecu.Visual
{
    public partial class tarjetaLibro : UserControl
    {
        private readonly controlador ctrl;
        private readonly Libro libro;

        public event EventHandler LibroModificado;

        public tarjetaLibro(Libro libro, controlador ctrl)
        {
            InitializeComponent();
            this.libro = libro;
            this.ctrl = ctrl;

            lblTitulo.Text = libro.Titulo;
            lblAutor.Text = "✍ " + libro.Escritor;

            if (libro.Disponible == 1)
            {
                lblDisponible.Text = "✔ Disponible";
                lblDisponible.ForeColor = Color.Green;
            }
            else
            {
                lblDisponible.Text = "✘ No disponible";
                lblDisponible.ForeColor = Color.Red;
            }
        }

        private void btnVerDetalles_Click(object sender, EventArgs e)
        {
            SQLiteConnection.ClearAllPools();
            var modal = new modalLibro(ctrl, libro.ID);
            modal.ShowDialog();
            SQLiteConnection.ClearAllPools();
            LibroModificado?.Invoke(this, EventArgs.Empty);
        }
    }
}