namespace proyectoRecu.Visual
{
    partial class tarjetaLibro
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblAutor = new System.Windows.Forms.Label();
            this.lblDisponible = new System.Windows.Forms.Label();
            this.btnVerDetalles = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // tarjeta fondo
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Size = new System.Drawing.Size(220, 140);

            // lblTitulo
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(10, 10);
            this.lblTitulo.Size = new System.Drawing.Size(200, 35);
            this.lblTitulo.Name = "lblTitulo";

            // lblAutor
            this.lblAutor.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAutor.ForeColor = System.Drawing.Color.Gray;
            this.lblAutor.Location = new System.Drawing.Point(10, 50);
            this.lblAutor.Size = new System.Drawing.Size(200, 20);
            this.lblAutor.Name = "lblAutor";

            // lblDisponible
            this.lblDisponible.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDisponible.Location = new System.Drawing.Point(10, 75);
            this.lblDisponible.Size = new System.Drawing.Size(200, 20);
            this.lblDisponible.Name = "lblDisponible";

            // btnVerDetalles
            this.btnVerDetalles.Text = "Ver detalles";
            this.btnVerDetalles.Location = new System.Drawing.Point(10, 103);
            this.btnVerDetalles.Size = new System.Drawing.Size(200, 28);
            this.btnVerDetalles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerDetalles.BackColor = System.Drawing.Color.Black;
            this.btnVerDetalles.ForeColor = System.Drawing.Color.White;
            this.btnVerDetalles.Name = "btnVerDetalles";
            this.btnVerDetalles.Click += new System.EventHandler(this.btnVerDetalles_Click);

            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblAutor);
            this.Controls.Add(this.lblDisponible);
            this.Controls.Add(this.btnVerDetalles);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.Label lblDisponible;
        private System.Windows.Forms.Button btnVerDetalles;
    }
}