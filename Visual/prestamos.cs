using proyectoRecu.Controlador;
using proyectoRecu.Visual.Modales;
using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace proyectoRecu.Visual
{
    public partial class prestamos : Form
    {
        private static prestamos instancia;
        private readonly controlador ctrl = new controlador();

        public static prestamos GetInstance()
        {
            if (instancia == null || instancia.IsDisposed)
                instancia = new prestamos();
            return instancia;
        }

        public prestamos()
        {
            InitializeComponent();
        }

        private void prestamos_Load(object sender, EventArgs e)
        {
            ConfigurarColumnas();
            CargarPrestamos();
            dgvPrestamos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrestamos.MultiSelect = false;
            dgvPrestamos.ReadOnly = true;
        }

        private void ConfigurarColumnas()
        {
            dgvPrestamos.Columns.Clear();
            dgvPrestamos.AutoGenerateColumns = false;
            dgvPrestamos.Columns.Add(new DataGridViewTextBoxColumn { Name = "ID", HeaderText = "ID", DataPropertyName = "ID", Width = 40 });
            dgvPrestamos.Columns.Add(new DataGridViewTextBoxColumn { Name = "ID_Libro", HeaderText = "ID Libro", DataPropertyName = "ID_Libro", Width = 80 });
            dgvPrestamos.Columns.Add(new DataGridViewTextBoxColumn { Name = "ID_Usuario", HeaderText = "ID Usuario", DataPropertyName = "ID_Usuario", Width = 80 });
            dgvPrestamos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Fecha_Inicio", HeaderText = "Fecha Inicio", DataPropertyName = "Fecha_Inicio", Width = 120 });
            dgvPrestamos.Columns.Add(new DataGridViewTextBoxColumn { Name = "Fecha_Fin", HeaderText = "Fecha Fin", DataPropertyName = "Fecha_Fin", Width = 120 });
        }

        private void CargarPrestamos()
        {
            dgvPrestamos.DataSource = null;
            SQLiteConnection.ClearAllPools();
            dgvPrestamos.DataSource = ctrl.GetPrestamos();
        }

        private void btnAñadirprestamo_Click(object sender, EventArgs e)
        {
            SQLiteConnection.ClearAllPools();
            var modal = new modalPrestamo(ctrl);
            modal.ShowDialog();
            CargarPrestamos();
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un préstamo para devolver.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvPrestamos.SelectedRows[0].Cells["ID"].Value);

            if (MessageBox.Show("¿Confirmar devolución del libro?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    ctrl.DevolverLibro(id);
                    CargarPrestamos();
                    MessageBox.Show("Libro devuelto correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al devolver el libro: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un préstamo primero.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvPrestamos.SelectedRows[0].Cells["ID"].Value);
            if (MessageBox.Show("¿Eliminar este préstamo?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ctrl.EliminarPrestamo(id);
                CargarPrestamos();
                MessageBox.Show("Préstamo eliminado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un préstamo primero.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvPrestamos.SelectedRows[0].Cells["ID"].Value);
            SQLiteConnection.ClearAllPools();
            var modal = new modalPrestamo(ctrl, id);
            modal.ShowDialog();
            CargarPrestamos();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void dgvPrestamos_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}