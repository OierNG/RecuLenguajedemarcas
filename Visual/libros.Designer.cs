namespace proyectoRecu.Visual
{
    partial class libros
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tlpTop = new System.Windows.Forms.TableLayoutPanel();
            this.labelLibros = new System.Windows.Forms.Label();
            this.tlpBot = new System.Windows.Forms.TableLayoutPanel();
            this.btnAñadirlibro = new System.Windows.Forms.Button();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.tlpMid = new System.Windows.Forms.TableLayoutPanel();
            this.panelLibros = new System.Windows.Forms.Panel();
            this.tlpTop.SuspendLayout();
            this.tlpBot.SuspendLayout();
            this.tlpMid.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpTop
            // 
            this.tlpTop.ColumnCount = 1;
            this.tlpTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTop.Controls.Add(this.labelLibros, 0, 1);
            this.tlpTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpTop.Location = new System.Drawing.Point(0, 0);
            this.tlpTop.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tlpTop.Name = "tlpTop";
            this.tlpTop.RowCount = 3;
            this.tlpTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpTop.Size = new System.Drawing.Size(1067, 100);
            this.tlpTop.TabIndex = 1;
            this.tlpTop.Paint += new System.Windows.Forms.PaintEventHandler(this.tlpTop_Paint);
            // 
            // labelLibros
            // 
            this.labelLibros.AutoSize = true;
            this.labelLibros.Dock = System.Windows.Forms.DockStyle.Left;
            this.labelLibros.Font = new System.Drawing.Font("Lucida Bright", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLibros.Location = new System.Drawing.Point(3, 20);
            this.labelLibros.Name = "labelLibros";
            this.labelLibros.Size = new System.Drawing.Size(121, 60);
            this.labelLibros.TabIndex = 0;
            this.labelLibros.Text = "Libros";
            // 
            // tlpBot
            // 
            this.tlpBot.ColumnCount = 4;
            this.tlpBot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60.06005F));
            this.tlpBot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13.31331F));
            this.tlpBot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13.31331F));
            this.tlpBot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13.31331F));
            this.tlpBot.Controls.Add(this.btnAñadirlibro, 1, 1);
            this.tlpBot.Controls.Add(this.btnQuitar, 2, 1);
            this.tlpBot.Controls.Add(this.btnEditar, 3, 1);
            this.tlpBot.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpBot.Location = new System.Drawing.Point(0, 454);
            this.tlpBot.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tlpBot.Name = "tlpBot";
            this.tlpBot.RowCount = 3;
            this.tlpBot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpBot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpBot.Size = new System.Drawing.Size(1067, 100);
            this.tlpBot.TabIndex = 2;
            // 
            // btnAñadirlibro
            // 
            this.btnAñadirlibro.BackColor = System.Drawing.Color.DarkGray;
            this.btnAñadirlibro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAñadirlibro.Location = new System.Drawing.Point(643, 22);
            this.btnAñadirlibro.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAñadirlibro.Name = "btnAñadirlibro";
            this.btnAñadirlibro.Size = new System.Drawing.Size(136, 56);
            this.btnAñadirlibro.TabIndex = 0;
            this.btnAñadirlibro.Text = "Añadir libro";
            this.btnAñadirlibro.UseVisualStyleBackColor = false;
            this.btnAñadirlibro.Click += new System.EventHandler(this.btnAñadirlibro_Click);
            // 
            // btnQuitar
            // 
            this.btnQuitar.BackColor = System.Drawing.Color.DarkGray;
            this.btnQuitar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnQuitar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnQuitar.Location = new System.Drawing.Point(785, 22);
            this.btnQuitar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(136, 56);
            this.btnQuitar.TabIndex = 1;
            this.btnQuitar.Text = "Quitar";
            this.btnQuitar.UseVisualStyleBackColor = false;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click_1);
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.DarkGray;
            this.btnEditar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnEditar.Location = new System.Drawing.Point(927, 22);
            this.btnEditar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(137, 56);
            this.btnEditar.TabIndex = 2;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click_1);
            // 
            // tlpMid
            // 
            this.tlpMid.ColumnCount = 3;
            this.tlpMid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpMid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpMid.Controls.Add(this.panelLibros, 1, 0);
            this.tlpMid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMid.Location = new System.Drawing.Point(0, 100);
            this.tlpMid.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tlpMid.Name = "tlpMid";
            this.tlpMid.RowCount = 1;
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpMid.Size = new System.Drawing.Size(1067, 354);
            this.tlpMid.TabIndex = 4;
            // 
            // panelLibros
            // 
            this.panelLibros.AutoScroll = true;
            this.panelLibros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLibros.Location = new System.Drawing.Point(23, 3);
            this.panelLibros.Name = "panelLibros";
            this.panelLibros.Size = new System.Drawing.Size(1021, 348);
            this.panelLibros.TabIndex = 0;
            // 
            // libros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.tlpMid);
            this.Controls.Add(this.tlpBot);
            this.Controls.Add(this.tlpTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "libros";
            this.Text = "libros";
            this.Load += new System.EventHandler(this.libros_Load);
            this.tlpTop.ResumeLayout(false);
            this.tlpTop.PerformLayout();
            this.tlpBot.ResumeLayout(false);
            this.tlpMid.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TableLayoutPanel tlpTop;
        private System.Windows.Forms.Label labelLibros;
        private System.Windows.Forms.TableLayoutPanel tlpBot;
        private System.Windows.Forms.Button btnAñadirlibro;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.TableLayoutPanel tlpMid;
        private System.Windows.Forms.Panel panelLibros;
    }
}