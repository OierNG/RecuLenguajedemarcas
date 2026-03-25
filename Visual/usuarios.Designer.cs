namespace proyectoRecu.Visual
{
    partial class usuarios
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tlpTop = new System.Windows.Forms.TableLayoutPanel();
            this.labelUsuarios = new System.Windows.Forms.Label();
            this.tlpBot = new System.Windows.Forms.TableLayoutPanel();
            this.btnAñadirprestamos = new System.Windows.Forms.Button();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.tlpMid = new System.Windows.Forms.TableLayoutPanel();
            this.dgvUsuarios = new System.Windows.Forms.DataGridView();
            this.tlpTop.SuspendLayout();
            this.tlpBot.SuspendLayout();
            this.tlpMid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpTop
            // 
            this.tlpTop.ColumnCount = 1;
            this.tlpTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTop.Controls.Add(this.labelUsuarios, 0, 1);
            this.tlpTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpTop.Location = new System.Drawing.Point(0, 0);
            this.tlpTop.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tlpTop.Name = "tlpTop";
            this.tlpTop.RowCount = 3;
            this.tlpTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpTop.Size = new System.Drawing.Size(800, 100);
            this.tlpTop.TabIndex = 1;
            // 
            // labelUsuarios
            // 
            this.labelUsuarios.AutoSize = true;
            this.labelUsuarios.Dock = System.Windows.Forms.DockStyle.Left;
            this.labelUsuarios.Font = new System.Drawing.Font("Lucida Bright", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUsuarios.Location = new System.Drawing.Point(3, 20);
            this.labelUsuarios.Name = "labelUsuarios";
            this.labelUsuarios.Size = new System.Drawing.Size(298, 60);
            this.labelUsuarios.TabIndex = 0;
            this.labelUsuarios.Text = "Lista de usuarios";
            // 
            // tlpBot
            // 
            this.tlpBot.ColumnCount = 4;
            this.tlpBot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60.06005F));
            this.tlpBot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13.31331F));
            this.tlpBot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13.31331F));
            this.tlpBot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13.31331F));
            this.tlpBot.Controls.Add(this.btnAñadirprestamos, 1, 1);
            this.tlpBot.Controls.Add(this.btnQuitar, 2, 1);
            this.tlpBot.Controls.Add(this.btnEditar, 3, 1);
            this.tlpBot.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpBot.Location = new System.Drawing.Point(0, 350);
            this.tlpBot.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tlpBot.Name = "tlpBot";
            this.tlpBot.RowCount = 3;
            this.tlpBot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpBot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpBot.Size = new System.Drawing.Size(800, 100);
            this.tlpBot.TabIndex = 2;
            // 
            // btnAñadirprestamos
            // 
            this.btnAñadirprestamos.BackColor = System.Drawing.Color.DarkGray;
            this.btnAñadirprestamos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAñadirprestamos.Location = new System.Drawing.Point(483, 22);
            this.btnAñadirprestamos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAñadirprestamos.Name = "btnAñadirprestamos";
            this.btnAñadirprestamos.Size = new System.Drawing.Size(100, 56);
            this.btnAñadirprestamos.TabIndex = 0;
            this.btnAñadirprestamos.Text = "Añadir usuario";
            this.btnAñadirprestamos.UseVisualStyleBackColor = false;
            this.btnAñadirprestamos.Click += new System.EventHandler(this.btnAñadirprestamo_Click);
            // 
            // btnQuitar
            // 
            this.btnQuitar.BackColor = System.Drawing.Color.DarkGray;
            this.btnQuitar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnQuitar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnQuitar.Location = new System.Drawing.Point(589, 22);
            this.btnQuitar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(100, 56);
            this.btnQuitar.TabIndex = 1;
            this.btnQuitar.Text = "Quitar";
            this.btnQuitar.UseVisualStyleBackColor = false;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.DarkGray;
            this.btnEditar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEditar.Location = new System.Drawing.Point(695, 22);
            this.btnEditar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(102, 56);
            this.btnEditar.TabIndex = 2;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // tlpMid
            // 
            this.tlpMid.ColumnCount = 3;
            this.tlpMid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpMid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpMid.Controls.Add(this.dgvUsuarios, 1, 0);
            this.tlpMid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMid.Location = new System.Drawing.Point(0, 100);
            this.tlpMid.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tlpMid.Name = "tlpMid";
            this.tlpMid.RowCount = 1;
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpMid.Size = new System.Drawing.Size(800, 250);
            this.tlpMid.TabIndex = 3;
            // 
            // dgvUsuarios
            // 
            this.dgvUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsuarios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsuarios.Location = new System.Drawing.Point(23, 3);
            this.dgvUsuarios.Name = "dgvUsuarios";
            this.dgvUsuarios.RowHeadersWidth = 51;
            this.dgvUsuarios.RowTemplate.Height = 24;
            this.dgvUsuarios.Size = new System.Drawing.Size(754, 244);
            this.dgvUsuarios.TabIndex = 0;
            this.dgvUsuarios.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsuarios_CellContentClick);
            // 
            // usuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tlpMid);
            this.Controls.Add(this.tlpBot);
            this.Controls.Add(this.tlpTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "usuarios";
            this.Text = "usuarios";
            this.tlpTop.ResumeLayout(false);
            this.tlpTop.PerformLayout();
            this.tlpBot.ResumeLayout(false);
            this.tlpMid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TableLayoutPanel tlpTop;
        private System.Windows.Forms.Label labelUsuarios;
        private System.Windows.Forms.TableLayoutPanel tlpBot;
        private System.Windows.Forms.Button btnAñadirprestamos;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.TableLayoutPanel tlpMid;
        private System.Windows.Forms.DataGridView dgvUsuarios;
    }
}