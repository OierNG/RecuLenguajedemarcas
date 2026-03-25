using proyectoRecu.Controlador;
using proyectoRecu.Visual.Modales;
using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace proyectoRecu.Visual
{
    public partial class libros : Form
    {
        private static libros instancia;
        private readonly controlador ctrl = new controlador();

        public static libros GetInstance()
        {
            if (instancia == null || instancia.IsDisposed)
                instancia = new libros();
            return instancia;
        }

        public libros()
        {
            InitializeComponent();
        }

        private void libros_Load(object sender, EventArgs e)
        {
            CargarTarjetas();
        }

        private void CargarTarjetas()
        {
            panelLibros.Controls.Clear();
            SQLiteConnection.ClearAllPools();

            var listaLibros = ctrl.GetLibros();

            int columnas = Math.Max(1, panelLibros.Width / 240);
            int cardW = 220;
            int cardH = 140;
            int espacioX = 20;
            int espacioY = 20;

            for (int i = 0; i < listaLibros.Count; i++)
            {
                int col = i % columnas;
                int fila = i / columnas;

                var tarjeta = new tarjetaLibro(listaLibros[i], ctrl);
                tarjeta.Size = new Size(cardW, cardH);
                tarjeta.Location = new Point(
                    espacioX + col * (cardW + espacioX),
                    espacioY + fila * (cardH + espacioY)
                );
                tarjeta.LibroModificado += (s, ev) => CargarTarjetas();

                panelLibros.Controls.Add(tarjeta);
            }
        }

        private void btnAñadirlibro_Click(object sender, EventArgs e)
        {
            SQLiteConnection.ClearAllPools();
            var modal = new modalLibro(ctrl);
            modal.ShowDialog();
            CargarTarjetas();
        }

        private void btnQuitar_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Para eliminar un libro usa el botón Ver detalles en su tarjeta.",
                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEditar_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Para editar un libro usa el botón Ver detalles en su tarjeta.",
                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tlpTop_Paint(object sender, PaintEventArgs e) { }
    }
}