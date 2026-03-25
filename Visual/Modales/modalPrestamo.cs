using proyectoRecu.Controlador;
using proyectoRecu.Modelo;
using System;
using System.Windows.Forms;

namespace proyectoRecu.Visual.Modales
{
    public partial class modalPrestamo : Form
    {
        private readonly controlador ctrl;
        private int prestamoId = -1;

        public modalPrestamo(controlador ctrl)
        {
            InitializeComponent();
            this.ctrl = ctrl;
        }

        public modalPrestamo(controlador ctrl, int id)
        {
            InitializeComponent();
            this.ctrl = ctrl;
            prestamoId = id;
            CargarDatos(id);
        }

        private void CargarDatos(int id)
        {
            var p = ctrl.GetPrestamoPorId(id);
            if (p == null) return;
            tbLibro.Text = p.ID_Libro.ToString();
            tbUsuario.Text = p.ID_Usuario.ToString();
            if (DateTime.TryParse(p.Fecha_Inicio, out DateTime fi)) dtpPrestamo.Value = fi;
            if (DateTime.TryParse(p.Fecha_Fin, out DateTime ff)) dtpDevolucion.Value = ff;
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(tbLibro.Text))
            {
                MessageBox.Show("El ID del libro es obligatorio.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbLibro.Focus();
                return false;
            }

            if (!int.TryParse(tbLibro.Text, out int idLibro) || idLibro < 0)
            {
                MessageBox.Show("El ID del libro debe ser un número válido.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbLibro.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbUsuario.Text))
            {
                MessageBox.Show("El ID del usuario es obligatorio.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbUsuario.Focus();
                return false;
            }

            if (!int.TryParse(tbUsuario.Text, out int idUsuario) || idUsuario < 0)
            {
                MessageBox.Show("El ID del usuario debe ser un número válido.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbUsuario.Focus();
                return false;
            }

            if (dtpDevolucion.Value <= dtpPrestamo.Value)
            {
                MessageBox.Show("La fecha de devolución debe ser posterior a la fecha de préstamo.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDevolucion.Focus();
                return false;
            }

            // Comprobar que el libro existe y está disponible
            var libro = ctrl.GetLibroPorId(idLibro);
            if (libro == null)
            {
                MessageBox.Show("No existe ningún libro con ese ID.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbLibro.Focus();
                return false;
            }

            if (prestamoId == -1 && libro.Disponible == 0)
            {
                MessageBox.Show("Este libro no está disponible para préstamo.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbLibro.Focus();
                return false;
            }

            // Comprobar que el usuario existe
            var usuario = ctrl.GetUsuarioPorId(idUsuario);
            if (usuario == null)
            {
                MessageBox.Show("No existe ningún usuario con ese ID.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbUsuario.Focus();
                return false;
            }

            return true;
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            int idLibro = int.Parse(tbLibro.Text);
            int idUsuario = int.Parse(tbUsuario.Text);

            var p = new Prestamo
            {
                ID = prestamoId,
                ID_Libro = idLibro,
                ID_Usuario = idUsuario,
                Fecha_Inicio = dtpPrestamo.Value.ToString("yyyy-MM-dd"),
                Fecha_Fin = dtpDevolucion.Value.ToString("yyyy-MM-dd")
            };

            if (prestamoId == -1)
            {
                ctrl.InsertarPrestamo(p);
                // Marcar libro como no disponible
                var libro = ctrl.GetLibroPorId(idLibro);
                libro.Disponible = 0;
                ctrl.ActualizarLibro(libro);
            }
            else
            {
                ctrl.ActualizarPrestamo(p);
            }

            MessageBox.Show(prestamoId == -1 ? "Préstamo añadido correctamente." : "Préstamo editado correctamente.",
                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e) { this.Close(); }
        private void tlpMid_Paint(object sender, PaintEventArgs e) { }
        private void dtpDevolucion_ValueChanged(object sender, EventArgs e) { }
        private void dtpPrestamo_ValueChanged(object sender, EventArgs e) { }
        private void tbLibro_TextChanged(object sender, EventArgs e) { }
        private void tbUsuario_TextChanged(object sender, EventArgs e) { }
    }
}