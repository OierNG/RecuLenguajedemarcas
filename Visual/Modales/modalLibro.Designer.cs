namespace proyectoRecu.Visual.Modales
{
    partial class modalLibro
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
            this.tlpModeloLibros = new System.Windows.Forms.TableLayoutPanel();
            this.añadirLibro = new System.Windows.Forms.Label();
            this.tlpBot = new System.Windows.Forms.TableLayoutPanel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAñadir = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.tlpMid = new System.Windows.Forms.TableLayoutPanel();
            this.labelAnoEdicion = new System.Windows.Forms.Label();
            this.labelDisponible = new System.Windows.Forms.Label();
            this.labelSinopsis = new System.Windows.Forms.Label();
            this.labelAutor = new System.Windows.Forms.Label();
            this.labelTitulo = new System.Windows.Forms.Label();
            this.tbTitulo = new System.Windows.Forms.TextBox();
            this.tbAutor = new System.Windows.Forms.TextBox();
            this.nudAnoedicion = new System.Windows.Forms.NumericUpDown();
            this.tbSinopsis = new System.Windows.Forms.TextBox();
            this.nudDisponible = new System.Windows.Forms.NumericUpDown();
            this.tlpModeloLibros.SuspendLayout();
            this.tlpBot.SuspendLayout();
            this.tlpMid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAnoedicion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDisponible)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpModeloLibros
            // 
            this.tlpModeloLibros.BackColor = System.Drawing.Color.DarkGray;
            this.tlpModeloLibros.ColumnCount = 1;
            this.tlpModeloLibros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpModeloLibros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpModeloLibros.Controls.Add(this.añadirLibro, 0, 0);
            this.tlpModeloLibros.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpModeloLibros.Location = new System.Drawing.Point(0, 0);
            this.tlpModeloLibros.Name = "tlpModeloLibros";
            this.tlpModeloLibros.RowCount = 1;
            this.tlpModeloLibros.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpModeloLibros.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpModeloLibros.Size = new System.Drawing.Size(345, 100);
            this.tlpModeloLibros.TabIndex = 0;
            // 
            // añadirLibro
            // 
            this.añadirLibro.AutoSize = true;
            this.añadirLibro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.añadirLibro.Font = new System.Drawing.Font("Lucida Bright", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.añadirLibro.Location = new System.Drawing.Point(3, 0);
            this.añadirLibro.Name = "añadirLibro";
            this.añadirLibro.Size = new System.Drawing.Size(339, 100);
            this.añadirLibro.TabIndex = 1;
            this.añadirLibro.Text = "Añadir libro";
            this.añadirLibro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.añadirLibro.Click += new System.EventHandler(this.labelPrestamos_Click);
            // 
            // tlpBot
            // 
            this.tlpBot.ColumnCount = 2;
            this.tlpBot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBot.Controls.Add(this.btnCancelar, 1, 0);
            this.tlpBot.Controls.Add(this.btnAñadir, 0, 0);
            this.tlpBot.Controls.Add(this.btnEliminar, 1, 1);
            this.tlpBot.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpBot.Location = new System.Drawing.Point(0, 385);
            this.tlpBot.Name = "tlpBot";
            this.tlpBot.RowCount = 2;
            this.tlpBot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBot.Size = new System.Drawing.Size(345, 100);
            this.tlpBot.TabIndex = 1;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.Red;
            this.btnCancelar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancelar.Location = new System.Drawing.Point(175, 3);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(167, 44);
            this.btnCancelar.TabIndex = 0;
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
            this.btnAñadir.Size = new System.Drawing.Size(166, 44);
            this.btnAñadir.TabIndex = 1;
            this.btnAñadir.Text = "Añadir";
            this.btnAñadir.UseVisualStyleBackColor = false;
            this.btnAñadir.Click += new System.EventHandler(this.btnAñadir_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.Red;
            this.btnEliminar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEliminar.Location = new System.Drawing.Point(175, 53);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(167, 44);
            this.btnEliminar.TabIndex = 2;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // tlpMid
            // 
            this.tlpMid.ColumnCount = 2;
            this.tlpMid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpMid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMid.Controls.Add(this.labelAnoEdicion, 0, 3);
            this.tlpMid.Controls.Add(this.labelDisponible, 0, 5);
            this.tlpMid.Controls.Add(this.labelSinopsis, 0, 4);
            this.tlpMid.Controls.Add(this.labelAutor, 0, 2);
            this.tlpMid.Controls.Add(this.labelTitulo, 0, 1);
            this.tlpMid.Controls.Add(this.tbTitulo, 1, 1);
            this.tlpMid.Controls.Add(this.tbAutor, 1, 2);
            this.tlpMid.Controls.Add(this.nudAnoedicion, 1, 3);
            this.tlpMid.Controls.Add(this.tbSinopsis, 1, 4);
            this.tlpMid.Controls.Add(this.nudDisponible, 1, 5);
            this.tlpMid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMid.Location = new System.Drawing.Point(0, 100);
            this.tlpMid.Name = "tlpMid";
            this.tlpMid.RowCount = 7;
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpMid.Size = new System.Drawing.Size(345, 285);
            this.tlpMid.TabIndex = 2;
            this.tlpMid.Paint += new System.Windows.Forms.PaintEventHandler(this.tlpMid_Paint);
            // 
            // labelAnoEdicion
            // 
            this.labelAnoEdicion.AutoSize = true;
            this.labelAnoEdicion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelAnoEdicion.Location = new System.Drawing.Point(3, 120);
            this.labelAnoEdicion.Name = "labelAnoEdicion";
            this.labelAnoEdicion.Size = new System.Drawing.Size(79, 40);
            this.labelAnoEdicion.TabIndex = 2;
            this.labelAnoEdicion.Text = "Año Edicion";
            // 
            // labelDisponible
            // 
            this.labelDisponible.AutoSize = true;
            this.labelDisponible.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelDisponible.Location = new System.Drawing.Point(3, 200);
            this.labelDisponible.Name = "labelDisponible";
            this.labelDisponible.Size = new System.Drawing.Size(79, 40);
            this.labelDisponible.TabIndex = 4;
            this.labelDisponible.Text = "Disponible";
            // 
            // labelSinopsis
            // 
            this.labelSinopsis.AutoSize = true;
            this.labelSinopsis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelSinopsis.Location = new System.Drawing.Point(3, 160);
            this.labelSinopsis.Name = "labelSinopsis";
            this.labelSinopsis.Size = new System.Drawing.Size(79, 40);
            this.labelSinopsis.TabIndex = 3;
            this.labelSinopsis.Text = "Sinopsis";
            // 
            // labelAutor
            // 
            this.labelAutor.AutoSize = true;
            this.labelAutor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelAutor.Location = new System.Drawing.Point(3, 80);
            this.labelAutor.Name = "labelAutor";
            this.labelAutor.Size = new System.Drawing.Size(79, 40);
            this.labelAutor.TabIndex = 1;
            this.labelAutor.Text = "Autor";
            // 
            // labelTitulo
            // 
            this.labelTitulo.AutoSize = true;
            this.labelTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelTitulo.Location = new System.Drawing.Point(3, 40);
            this.labelTitulo.Name = "labelTitulo";
            this.labelTitulo.Size = new System.Drawing.Size(79, 40);
            this.labelTitulo.TabIndex = 0;
            this.labelTitulo.Text = "Titulo";
            // 
            // tbTitulo
            // 
            this.tbTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbTitulo.Location = new System.Drawing.Point(88, 43);
            this.tbTitulo.Name = "tbTitulo";
            this.tbTitulo.Size = new System.Drawing.Size(254, 22);
            this.tbTitulo.TabIndex = 5;
            this.tbTitulo.TextChanged += new System.EventHandler(this.tbTitulo_TextChanged);
            // 
            // tbAutor
            // 
            this.tbAutor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbAutor.Location = new System.Drawing.Point(88, 83);
            this.tbAutor.Name = "tbAutor";
            this.tbAutor.Size = new System.Drawing.Size(254, 22);
            this.tbAutor.TabIndex = 6;
            this.tbAutor.TextChanged += new System.EventHandler(this.tbAutor_TextChanged);
            // 
            // nudAnoedicion
            // 
            this.nudAnoedicion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudAnoedicion.Location = new System.Drawing.Point(88, 123);
            this.nudAnoedicion.Name = "nudAnoedicion";
            this.nudAnoedicion.Size = new System.Drawing.Size(254, 22);
            this.nudAnoedicion.TabIndex = 7;
            this.nudAnoedicion.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudAnoedicion.ValueChanged += new System.EventHandler(this.nudAnoedicion_ValueChanged);
            // 
            // tbSinopsis
            // 
            this.tbSinopsis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbSinopsis.Location = new System.Drawing.Point(88, 163);
            this.tbSinopsis.Name = "tbSinopsis";
            this.tbSinopsis.Size = new System.Drawing.Size(254, 22);
            this.tbSinopsis.TabIndex = 8;
            this.tbSinopsis.TextChanged += new System.EventHandler(this.tbSinopsis_TextChanged);
            // 
            // nudDisponible
            // 
            this.nudDisponible.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudDisponible.Location = new System.Drawing.Point(88, 203);
            this.nudDisponible.Name = "nudDisponible";
            this.nudDisponible.Size = new System.Drawing.Size(254, 22);
            this.nudDisponible.TabIndex = 9;
            this.nudDisponible.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudDisponible.ValueChanged += new System.EventHandler(this.nudDisponible_ValueChanged);
            // 
            // modalLibro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(345, 485);
            this.Controls.Add(this.tlpMid);
            this.Controls.Add(this.tlpBot);
            this.Controls.Add(this.tlpModeloLibros);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximumSize = new System.Drawing.Size(363, 532);
            this.MinimumSize = new System.Drawing.Size(363, 532);
            this.Name = "modalLibro";
            this.Text = "modalLibro";
            this.Load += new System.EventHandler(this.modalLibro_Load);
            this.tlpModeloLibros.ResumeLayout(false);
            this.tlpModeloLibros.PerformLayout();
            this.tlpBot.ResumeLayout(false);
            this.tlpMid.ResumeLayout(false);
            this.tlpMid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAnoedicion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDisponible)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpModeloLibros;
        private System.Windows.Forms.Label añadirLibro;
        private System.Windows.Forms.TableLayoutPanel tlpBot;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAñadir;
        private System.Windows.Forms.TableLayoutPanel tlpMid;
        private System.Windows.Forms.Label labelAnoEdicion;
        private System.Windows.Forms.Label labelDisponible;
        private System.Windows.Forms.Label labelSinopsis;
        private System.Windows.Forms.Label labelAutor;
        private System.Windows.Forms.Label labelTitulo;
        private System.Windows.Forms.TextBox tbTitulo;
        private System.Windows.Forms.TextBox tbAutor;
        private System.Windows.Forms.NumericUpDown nudAnoedicion;
        private System.Windows.Forms.TextBox tbSinopsis;
        private System.Windows.Forms.NumericUpDown nudDisponible;
        private System.Windows.Forms.Button btnEliminar;
    }
}