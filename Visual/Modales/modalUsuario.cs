using proyectoRecu.Controlador;
using proyectoRecu.Modelo;
using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace proyectoRecu.Visual.Modales
{
    public partial class modalUsuario : Form
    {
        private readonly controlador ctrl;
        private int usuarioId = -1;

        public modalUsuario(controlador ctrl)
        {
            InitializeComponent();
            this.ctrl = ctrl;
        }

        public modalUsuario(controlador ctrl, int id)
        {
            InitializeComponent();
            this.ctrl = ctrl;
            usuarioId = id;
            CargarDatos(id);
        }

        private void CargarDatos(int id)
        {
            var u = ctrl.GetUsuarioPorId(id);
            if (u == null) return;
            tbNombre.Text = u.Nombre;
            tbPriemrapellido.Text = u.Apellido_1;
            tbSegundoapellido.Text = u.Apellido_2;
            tbTelefono.Text = u.Telefono;
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(tbNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbPriemrapellido.Text))
            {
                MessageBox.Show("El primer apellido es obligatorio.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbPriemrapellido.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(tbTelefono.Text) && !Regex.IsMatch(tbTelefono.Text, @"^\d{9}$"))
            {
                MessageBox.Show("El teléfono debe tener exactamente 9 dígitos numéricos.", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbTelefono.Focus();
                return false;
            }

            return true;
        }

        private void btnAñadir_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            var u = new Usuario
            {
                ID = usuarioId,
                Nombre = tbNombre.Text.Trim(),
                Apellido_1 = tbPriemrapellido.Text.Trim(),
                Apellido_2 = tbSegundoapellido.Text.Trim(),
                Telefono = tbTelefono.Text.Trim()
            };

            if (usuarioId == -1)
                ctrl.InsertarUsuario(u);
            else
                ctrl.ActualizarUsuario(u);

            MessageBox.Show(usuarioId == -1 ? "Usuario añadido correctamente." : "Usuario editado correctamente.",
                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e) { this.Close(); }
        private void tbTelefono_TextChanged(object sender, EventArgs e) { }
        private void tbSegundoapellido_TextChanged(object sender, EventArgs e) { }
        private void tbPriemrapellido_TextChanged(object sender, EventArgs e) { }
        private void tbNombre_TextChanged(object sender, EventArgs e) { }
    }
}