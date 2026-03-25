namespace proyectoRecu.Visual.Modales
{
    partial class modalUsuario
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
            this.components = new System.ComponentModel.Container();
            this.tlpTop = new System.Windows.Forms.TableLayoutPanel();
            this.añadirUsuario = new System.Windows.Forms.Label();
            this.tlpBot = new System.Windows.Forms.TableLayoutPanel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAñadir = new System.Windows.Forms.Button();
            this.tlpMid = new System.Windows.Forms.TableLayoutPanel();
            this.labelNombre = new System.Windows.Forms.Label();
            this.labelPrimerapellido = new System.Windows.Forms.Label();
            this.labelSegundoapellido = new System.Windows.Forms.Label();
            this.labelTelefono = new System.Windows.Forms.Label();
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.tbPriemrapellido = new System.Windows.Forms.TextBox();
            this.tbSegundoapellido = new System.Windows.Forms.TextBox();
            this.tbTelefono = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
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
            this.tlpTop.Controls.Add(this.añadirUsuario, 0, 0);
            this.tlpTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpTop.Location = new System.Drawing.Point(0, 0);
            this.tlpTop.Name = "tlpTop";
            this.tlpTop.RowCount = 1;
            this.tlpTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpTop.Size = new System.Drawing.Size(348, 100);
            this.tlpTop.TabIndex = 1;
            // 
            // añadirUsuario
            // 
            this.añadirUsuario.AutoSize = true;
            this.añadirUsuario.Dock = System.Windows.Forms.DockStyle.Fill;
            this.añadirUsuario.Font = new System.Drawing.Font("Lucida Bright", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.añadirUsuario.Location = new System.Drawing.Point(3, 0);
            this.añadirUsuario.Name = "añadirUsuario";
            this.añadirUsuario.Size = new System.Drawing.Size(342, 100);
            this.añadirUsuario.TabIndex = 2;
            this.añadirUsuario.Text = "Añadir Usuario";
            this.añadirUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlpBot
            // 
            this.tlpBot.ColumnCount = 2;
            this.tlpBot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBot.Controls.Add(this.btnCancelar, 1, 0);
            this.tlpBot.Controls.Add(this.btnAñadir, 0, 0);
            this.tlpBot.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpBot.Location = new System.Drawing.Point(0, 343);
            this.tlpBot.Name = "tlpBot";
            this.tlpBot.RowCount = 2;
            this.tlpBot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBot.Size = new System.Drawing.Size(348, 100);
            this.tlpBot.TabIndex = 2;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.Red;
            this.btnCancelar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancelar.Location = new System.Drawing.Point(177, 3);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(168, 44);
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
            this.btnAñadir.Size = new System.Drawing.Size(168, 44);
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
            this.tlpMid.Controls.Add(this.labelNombre, 0, 1);
            this.tlpMid.Controls.Add(this.labelPrimerapellido, 0, 2);
            this.tlpMid.Controls.Add(this.labelSegundoapellido, 0, 3);
            this.tlpMid.Controls.Add(this.labelTelefono, 0, 4);
            this.tlpMid.Controls.Add(this.tbNombre, 1, 1);
            this.tlpMid.Controls.Add(this.tbPriemrapellido, 1, 2);
            this.tlpMid.Controls.Add(this.tbSegundoapellido, 1, 3);
            this.tlpMid.Controls.Add(this.tbTelefono, 1, 4);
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
            this.tlpMid.Size = new System.Drawing.Size(348, 243);
            this.tlpMid.TabIndex = 3;
            // 
            // labelNombre
            // 
            this.labelNombre.AutoSize = true;
            this.labelNombre.Location = new System.Drawing.Point(3, 40);
            this.labelNombre.Name = "labelNombre";
            this.labelNombre.Size = new System.Drawing.Size(56, 16);
            this.labelNombre.TabIndex = 0;
            this.labelNombre.Text = "Nombre";
            // 
            // labelPrimerapellido
            // 
            this.labelPrimerapellido.AutoSize = true;
            this.labelPrimerapellido.Location = new System.Drawing.Point(3, 80);
            this.labelPrimerapellido.Name = "labelPrimerapellido";
            this.labelPrimerapellido.Size = new System.Drawing.Size(98, 16);
            this.labelPrimerapellido.TabIndex = 1;
            this.labelPrimerapellido.Text = "Primer apellido";
            // 
            // labelSegundoapellido
            // 
            this.labelSegundoapellido.AutoSize = true;
            this.labelSegundoapellido.Location = new System.Drawing.Point(3, 120);
            this.labelSegundoapellido.Name = "labelSegundoapellido";
            this.labelSegundoapellido.Size = new System.Drawing.Size(114, 16);
            this.labelSegundoapellido.TabIndex = 2;
            this.labelSegundoapellido.Text = "Segundo apellido";
            // 
            // labelTelefono
            // 
            this.labelTelefono.AutoSize = true;
            this.labelTelefono.Location = new System.Drawing.Point(3, 160);
            this.labelTelefono.Name = "labelTelefono";
            this.labelTelefono.Size = new System.Drawing.Size(61, 16);
            this.labelTelefono.TabIndex = 3;
            this.labelTelefono.Text = "Telefono";
            // 
            // tbNombre
            // 
            this.tbNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbNombre.Location = new System.Drawing.Point(123, 43);
            this.tbNombre.Name = "tbNombre";
            this.tbNombre.Size = new System.Drawing.Size(222, 22);
            this.tbNombre.TabIndex = 4;
            this.tbNombre.TextChanged += new System.EventHandler(this.tbNombre_TextChanged);
            // 
            // tbPriemrapellido
            // 
            this.tbPriemrapellido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbPriemrapellido.Location = new System.Drawing.Point(123, 83);
            this.tbPriemrapellido.Name = "tbPriemrapellido";
            this.tbPriemrapellido.Size = new System.Drawing.Size(222, 22);
            this.tbPriemrapellido.TabIndex = 5;
            this.tbPriemrapellido.TextChanged += new System.EventHandler(this.tbPriemrapellido_TextChanged);
            // 
            // tbSegundoapellido
            // 
            this.tbSegundoapellido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbSegundoapellido.Location = new System.Drawing.Point(123, 123);
            this.tbSegundoapellido.Name = "tbSegundoapellido";
            this.tbSegundoapellido.Size = new System.Drawing.Size(222, 22);
            this.tbSegundoapellido.TabIndex = 6;
            this.tbSegundoapellido.TextChanged += new System.EventHandler(this.tbSegundoapellido_TextChanged);
            // 
            // tbTelefono
            // 
            this.tbTelefono.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbTelefono.Location = new System.Drawing.Point(123, 163);
            this.tbTelefono.Name = "tbTelefono";
            this.tbTelefono.Size = new System.Drawing.Size(222, 22);
            this.tbTelefono.TabIndex = 7;
            this.tbTelefono.TextChanged += new System.EventHandler(this.tbTelefono_TextChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // modalUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(348, 443);
            this.Controls.Add(this.tlpMid);
            this.Controls.Add(this.tlpBot);
            this.Controls.Add(this.tlpTop);
            this.MaximumSize = new System.Drawing.Size(366, 490);
            this.MinimumSize = new System.Drawing.Size(366, 490);
            this.Name = "modalUsuario";
            this.Text = "modalUsuario";
            this.tlpTop.ResumeLayout(false);
            this.tlpTop.PerformLayout();
            this.tlpBot.ResumeLayout(false);
            this.tlpMid.ResumeLayout(false);
            this.tlpMid.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpTop;
        private System.Windows.Forms.Label añadirUsuario;
        private System.Windows.Forms.TableLayoutPanel tlpBot;
        private System.Windows.Forms.Button btnAñadir;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.TableLayoutPanel tlpMid;
        private System.Windows.Forms.Label labelNombre;
        private System.Windows.Forms.Label labelPrimerapellido;
        private System.Windows.Forms.Label labelSegundoapellido;
        private System.Windows.Forms.Label labelTelefono;
        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.TextBox tbPriemrapellido;
        private System.Windows.Forms.TextBox tbSegundoapellido;
        private System.Windows.Forms.TextBox tbTelefono;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
    }
}