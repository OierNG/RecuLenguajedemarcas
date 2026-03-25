namespace proyectoRecu.Visual.Modales
{
    partial class modalPrestamo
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
            this.tlpTop = new System.Windows.Forms.TableLayoutPanel();
            this.añadirPrestamo = new System.Windows.Forms.Label();
            this.tlpBot = new System.Windows.Forms.TableLayoutPanel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAñadir = new System.Windows.Forms.Button();
            this.tlpMid = new System.Windows.Forms.TableLayoutPanel();
            this.labelUsuario = new System.Windows.Forms.Label();
            this.labelLibro = new System.Windows.Forms.Label();
            this.dtpPrestamo = new System.Windows.Forms.DateTimePicker();
            this.dtpDevolucion = new System.Windows.Forms.DateTimePicker();
            this.labelFechaprestamo = new System.Windows.Forms.Label();
            this.labelFechadevolucion = new System.Windows.Forms.Label();
            this.tbUsuario = new System.Windows.Forms.TextBox();
            this.tbLibro = new System.Windows.Forms.TextBox();
            this.tlpTop.SuspendLayout();
            this.tlpBot.SuspendLayout();
            this.tlpMid.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpTop
            // 
            this.tlpTop.BackColor = System.Drawing.Color.DarkGray;
            this.tlpTop.ColumnCount = 1;
            this.tlpTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpTop.Controls.Add(this.añadirPrestamo, 0, 0);
            this.tlpTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpTop.Location = new System.Drawing.Point(0, 0);
            this.tlpTop.Name = "tlpTop";
            this.tlpTop.RowCount = 1;
            this.tlpTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpTop.Size = new System.Drawing.Size(397, 100);
            this.tlpTop.TabIndex = 0;
            // 
            // añadirPrestamo
            // 
            this.añadirPrestamo.AutoSize = true;
            this.añadirPrestamo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.añadirPrestamo.Font = new System.Drawing.Font("Lucida Bright", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.añadirPrestamo.Location = new System.Drawing.Point(3, 0);
            this.añadirPrestamo.Name = "añadirPrestamo";
            this.añadirPrestamo.Size = new System.Drawing.Size(391, 100);
            this.añadirPrestamo.TabIndex = 2;
            this.añadirPrestamo.Text = "Añadir Prestamo";
            this.añadirPrestamo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlpBot
            // 
            this.tlpBot.ColumnCount = 2;
            this.tlpBot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBot.Controls.Add(this.btnCancelar, 1, 0);
            this.tlpBot.Controls.Add(this.btnAñadir, 0, 0);
            this.tlpBot.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpBot.Location = new System.Drawing.Point(0, 361);
            this.tlpBot.Name = "tlpBot";
            this.tlpBot.RowCount = 2;
            this.tlpBot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBot.Size = new System.Drawing.Size(397, 100);
            this.tlpBot.TabIndex = 1;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.Red;
            this.btnCancelar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancelar.Location = new System.Drawing.Point(201, 3);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(193, 44);
            this.btnCancelar.TabIndex = 3;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAñadir
            // 
            this.btnAñadir.BackColor = System.Drawing.Color.DarkGray;
            this.btnAñadir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAñadir.Location = new System.Drawing.Point(3, 3);
            this.btnAñadir.Name = "btnAñadir";
            this.btnAñadir.Size = new System.Drawing.Size(192, 44);
            this.btnAñadir.TabIndex = 2;
            this.btnAñadir.Text = "Añadir";
            this.btnAñadir.UseVisualStyleBackColor = false;
            this.btnAñadir.Click += new System.EventHandler(this.btnAñadir_Click);
            // 
            // tlpMid
            // 
            this.tlpMid.ColumnCount = 2;
            this.tlpMid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpMid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMid.Controls.Add(this.labelUsuario, 0, 1);
            this.tlpMid.Controls.Add(this.labelLibro, 0, 2);
            this.tlpMid.Controls.Add(this.dtpPrestamo, 1, 3);
            this.tlpMid.Controls.Add(this.dtpDevolucion, 1, 4);
            this.tlpMid.Controls.Add(this.labelFechaprestamo, 0, 3);
            this.tlpMid.Controls.Add(this.labelFechadevolucion, 0, 4);
            this.tlpMid.Controls.Add(this.tbUsuario, 1, 1);
            this.tlpMid.Controls.Add(this.tbLibro, 1, 2);
            this.tlpMid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMid.Location = new System.Drawing.Point(0, 100);
            this.tlpMid.Name = "tlpMid";
            this.tlpMid.RowCount = 6;
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpMid.Size = new System.Drawing.Size(397, 261);
            this.tlpMid.TabIndex = 2;
            this.tlpMid.Paint += new System.Windows.Forms.PaintEventHandler(this.tlpMid_Paint);
            // 
            // labelUsuario
            // 
            this.labelUsuario.AutoSize = true;
            this.labelUsuario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelUsuario.Location = new System.Drawing.Point(3, 43);
            this.labelUsuario.Name = "labelUsuario";
            this.labelUsuario.Size = new System.Drawing.Size(114, 43);
            this.labelUsuario.TabIndex = 0;
            this.labelUsuario.Text = "Usuario";
            // 
            // labelLibro
            // 
            this.labelLibro.AutoSize = true;
            this.labelLibro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelLibro.Location = new System.Drawing.Point(3, 86);
            this.labelLibro.Name = "labelLibro";
            this.labelLibro.Size = new System.Drawing.Size(114, 43);
            this.labelLibro.TabIndex = 1;
            this.labelLibro.Text = "Libro";
            // 
            // dtpPrestamo
            // 
            this.dtpPrestamo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpPrestamo.Location = new System.Drawing.Point(123, 132);
            this.dtpPrestamo.Name = "dtpPrestamo";
            this.dtpPrestamo.Size = new System.Drawing.Size(271, 22);
            this.dtpPrestamo.TabIndex = 2;
            this.dtpPrestamo.ValueChanged += new System.EventHandler(this.dtpPrestamo_ValueChanged);
            // 
            // dtpDevolucion
            // 
            this.dtpDevolucion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpDevolucion.Location = new System.Drawing.Point(123, 175);
            this.dtpDevolucion.Name = "dtpDevolucion";
            this.dtpDevolucion.Size = new System.Drawing.Size(271, 22);
            this.dtpDevolucion.TabIndex = 3;
            this.dtpDevolucion.ValueChanged += new System.EventHandler(this.dtpDevolucion_ValueChanged);
            // 
            // labelFechaprestamo
            // 
            this.labelFechaprestamo.AutoSize = true;
            this.labelFechaprestamo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelFechaprestamo.Location = new System.Drawing.Point(3, 129);
            this.labelFechaprestamo.Name = "labelFechaprestamo";
            this.labelFechaprestamo.Size = new System.Drawing.Size(114, 43);
            this.labelFechaprestamo.TabIndex = 4;
            this.labelFechaprestamo.Text = "Fecha prestamo";
            // 
            // labelFechadevolucion
            // 
            this.labelFechadevolucion.AutoSize = true;
            this.labelFechadevolucion.Location = new System.Drawing.Point(3, 172);
            this.labelFechadevolucion.Name = "labelFechadevolucion";
            this.labelFechadevolucion.Size = new System.Drawing.Size(114, 16);
            this.labelFechadevolucion.TabIndex = 5;
            this.labelFechadevolucion.Text = "Fecha devolucion";
            // 
            // tbUsuario
            // 
            this.tbUsuario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbUsuario.Location = new System.Drawing.Point(123, 46);
            this.tbUsuario.Name = "tbUsuario";
            this.tbUsuario.Size = new System.Drawing.Size(271, 22);
            this.tbUsuario.TabIndex = 6;
            this.tbUsuario.TextChanged += new System.EventHandler(this.tbUsuario_TextChanged);
            // 
            // tbLibro
            // 
            this.tbLibro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbLibro.Location = new System.Drawing.Point(123, 89);
            this.tbLibro.Name = "tbLibro";
            this.tbLibro.Size = new System.Drawing.Size(271, 22);
            this.tbLibro.TabIndex = 7;
            this.tbLibro.TextChanged += new System.EventHandler(this.tbLibro_TextChanged);
            // 
            // modalPrestamo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(397, 461);
            this.Controls.Add(this.tlpMid);
            this.Controls.Add(this.tlpBot);
            this.Controls.Add(this.tlpTop);
            this.MaximumSize = new System.Drawing.Size(415, 508);
            this.MinimumSize = new System.Drawing.Size(415, 508);
            this.Name = "modalPrestamo";
            this.Text = "modalPrestamo";
            this.tlpTop.ResumeLayout(false);
            this.tlpTop.PerformLayout();
            this.tlpBot.ResumeLayout(false);
            this.tlpMid.ResumeLayout(false);
            this.tlpMid.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpTop;
        private System.Windows.Forms.Label añadirPrestamo;
        private System.Windows.Forms.TableLayoutPanel tlpBot;
        private System.Windows.Forms.Button btnAñadir;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.TableLayoutPanel tlpMid;
        private System.Windows.Forms.Label labelUsuario;
        private System.Windows.Forms.Label labelLibro;
        private System.Windows.Forms.DateTimePicker dtpPrestamo;
        private System.Windows.Forms.DateTimePicker dtpDevolucion;
        private System.Windows.Forms.Label labelFechaprestamo;
        private System.Windows.Forms.Label labelFechadevolucion;
        private System.Windows.Forms.TextBox tbUsuario;
        private System.Windows.Forms.TextBox tbLibro;
    }
}