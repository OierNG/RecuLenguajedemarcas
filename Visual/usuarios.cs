using proyectoRecu.Controlador;
using proyectoRecu.Visual.Modales;
using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace proyectoRecu.Visual
{
    public partial class usuarios : Form
    {
        private static usuarios instancia;
        private readonly controlador ctrl = new controlador();

        public static usuarios GetInstance()
        {
            if (instancia == null || instancia.IsDisposed)
                instancia = new usuarios();
            return instancia;
        }

        public usuarios()
        {
            InitializeComponent();
        }

        private void usuarios_Load(object sender, EventArgs e)
        {
            ConfigurarColumnas();
            CargarUsuarios();
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.ReadOnly = true;
        }

        private void ConfigurarColumnas()
        {
            dgvUsuarios.Columns.Clear();
            dgvUsuarios.AutoGenerateColumns = false;
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "ID", HeaderText = "ID", DataPropertyName = "ID", Width = 40 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Nombre", HeaderText = "Nombre", DataPropertyName = "Nombre", Width = 150 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Apellido_1", HeaderText = "Primer Apellido", DataPropertyName = "Apellido_1", Width = 150 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Apellido_2", HeaderText = "Segundo Apellido", DataPropertyName = "Apellido_2", Width = 150 });
            dgvUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Telefono", HeaderText = "Teléfono", DataPropertyName = "Telefono", Width = 120 });
        }

        private void CargarUsuarios()
        {
            dgvUsuarios.DataSource = null;
            SQLiteConnection.ClearAllPools();
            dgvUsuarios.DataSource = ctrl.GetUsuarios();
        }

        private void btnAñadirprestamo_Click(object sender, EventArgs e)
        {
            var modal = new modalUsuario(ctrl);
            modal.ShowDialog();
            CargarUsuarios();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un usuario primero", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["ID"].Value);
            if (MessageBox.Show("¿Eliminar este usuario?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ctrl.EliminarUsuario(id);
                CargarUsuarios();
                MessageBox.Show("Usuario eliminado correctamente");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un usuario primero", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["ID"].Value);
            var modal = new modalUsuario(ctrl, id);
            modal.ShowDialog();
            CargarUsuarios();
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}