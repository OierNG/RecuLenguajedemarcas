using proyectoRecu.Controlador;
using proyectoRecu.Modelo;
using System;
using System.Windows.Forms;

namespace proyectoRecu.Visual.Modales
{
    public partial class modalLibro : Form
    {
        private readonly controlador ctrl;
        private int libroId = -1;

        public modalLibro(controlador ctrl)
        {
            InitializeComponent();
            this.ctrl = ctrl;
            nudAnoedicion.Minimum = 1;
            nudAnoedicion.Maximum = 9999;
        }

        public modalLibro(controlador ctrl, int id)
        {
            InitializeComponent();
            this.ctrl = ctrl;
            nudAnoedicion.Minimum = 1;
            nudAnoedicion.Maximum = 9999;
            libroId = id;
            CargarDatos(id);
        }

        private void CargarDatos(int id)
        {
            var libro = ctrl.GetLibroPorId(id);
            if (libro == null) return;
            tbTitulo.Text = libro.Titulo;
            tbAutor.Text = libro.Escritor;
            nudAnoedicion.Value = libro.Ano_Edicion;
            tbSinopsis.Text = libro.Sinopsis;
            nudDisponible.Value = libro.Disponible;
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(tbTitulo.Text))
            {
                MessageBox.Show("El título es obligatorio.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbTitulo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbAutor.Text))
            {
                MessageBox.Show("El autor es obligatorio.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbAutor.Focus();
                return false;
            }

            if (nudAnoedicion.Value < 1)
            {
                MessageBox.Show("El año de edición debe ser mayor que 0.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudAnoedicion.Focus();
                return false;
            }

            if (nudDisponible.Value != 0 && nudDisponible.Value != 1)
            {
                MessageBox.Show("Disponible solo puede ser 0 (No disponible) o 1 (Disponible).", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudDisponible.Focus();
                return false;
            }

            return true;
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            var libro = new Libro
            {
                ID = libroId,
                Titulo = tbTitulo.Text.Trim(),
                Escritor = tbAutor.Text.Trim(),
                Ano_Edicion = (int)nudAnoedicion.Value,
                Sinopsis = tbSinopsis.Text.Trim(),
                Disponible = (int)nudDisponible.Value
            };

            if (libroId == -1)
                ctrl.InsertarLibro(libro);
            else
                ctrl.ActualizarLibro(libro);

            MessageBox.Show(libroId == -1 ? "Libro añadido correctamente." : "Libro editado correctamente.",
                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (libroId == -1) return;

            if (MessageBox.Show("¿Estás seguro de que quieres eliminar este libro?", "Confirmar eliminación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ctrl.EliminarLibro(libroId);
                MessageBox.Show("Libro eliminado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e) { this.Close(); }
        private void modalLibro_Load(object sender, EventArgs e) { }
        private void labelPrestamos_Click(object sender, EventArgs e) { }
        private void tlpMid_Paint(object sender, PaintEventArgs e) { }
        private void tbTitulo_TextChanged(object sender, EventArgs e) { }
        private void nudAnoedicion_ValueChanged(object sender, EventArgs e) { }
        private void tbSinopsis_TextChanged(object sender, EventArgs e) { }
        private void nudDisponible_ValueChanged(object sender, EventArgs e) { }
        private void tbAutor_TextChanged(object sender, EventArgs e) { }
    }
}