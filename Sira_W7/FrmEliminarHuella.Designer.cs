using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Sira_W7
{
    partial class FrmEliminarHuella
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Label lblBuscarDni;
        private System.Windows.Forms.TextBox txtBuscarDni;
        private System.Windows.Forms.Label lblBuscarNombre;
        private System.Windows.Forms.TextBox txtBuscarNombre;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.DataGridView dgvHuellas;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnRegresar;

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            lblTitle = new Label();
            pnlFiltros = new Panel();
            lblBuscarDni = new Label();
            txtBuscarDni = new TextBox();
            lblBuscarNombre = new Label();
            txtBuscarNombre = new TextBox();
            btnBuscar = new Button();
            btnLimpiar = new Button();
            dgvHuellas = new DataGridView();
            pnlBottom = new Panel();
            lblStatus = new Label();
            btnEliminar = new Button();
            btnRegresar = new Button();
            pnlTop.SuspendLayout();
            pnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHuellas).BeginInit();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = System.Drawing.Color.FromArgb(20, 24, 33);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTop.Location = new System.Drawing.Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new System.Windows.Forms.Padding(12);
            pnlTop.Size = new System.Drawing.Size(900, 60);
            pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(12, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(876, 36);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ELIMINAR HUELLAS DE TRABAJADORES";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlFiltros
            // 
            pnlFiltros.BackColor = System.Drawing.Color.WhiteSmoke;
            pnlFiltros.Controls.Add(lblBuscarDni);
            pnlFiltros.Controls.Add(txtBuscarDni);
            pnlFiltros.Controls.Add(lblBuscarNombre);
            pnlFiltros.Controls.Add(txtBuscarNombre);
            pnlFiltros.Controls.Add(btnBuscar);
            pnlFiltros.Controls.Add(btnLimpiar);
            pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            pnlFiltros.Location = new System.Drawing.Point(0, 60);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new System.Drawing.Size(900, 80);
            pnlFiltros.TabIndex = 1;
            // 
            // lblBuscarDni
            // 
            lblBuscarDni.AutoSize = true;
            lblBuscarDni.Location = new System.Drawing.Point(20, 15);
            lblBuscarDni.Name = "lblBuscarDni";
            lblBuscarDni.Size = new System.Drawing.Size(30, 15);
            lblBuscarDni.TabIndex = 0;
            lblBuscarDni.Text = "DNI:";
            // 
            // txtBuscarDni
            // 
            txtBuscarDni.Location = new System.Drawing.Point(20, 35);
            txtBuscarDni.Name = "txtBuscarDni";
            txtBuscarDni.Size = new System.Drawing.Size(150, 23);
            txtBuscarDni.TabIndex = 1;
            txtBuscarDni.KeyUp += txtBuscarDni_KeyUp;
            // 
            // lblBuscarNombre
            // 
            lblBuscarNombre.AutoSize = true;
            lblBuscarNombre.Location = new System.Drawing.Point(190, 15);
            lblBuscarNombre.Name = "lblBuscarNombre";
            lblBuscarNombre.Size = new System.Drawing.Size(54, 15);
            lblBuscarNombre.TabIndex = 2;
            lblBuscarNombre.Text = "Nombre:";
            // 
            // txtBuscarNombre
            // 
            txtBuscarNombre.Location = new System.Drawing.Point(190, 35);
            txtBuscarNombre.Name = "txtBuscarNombre";
            txtBuscarNombre.Size = new System.Drawing.Size(300, 23);
            txtBuscarNombre.TabIndex = 3;
            txtBuscarNombre.KeyUp += txtBuscarNombre_KeyUp;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            btnBuscar.ForeColor = System.Drawing.Color.White;
            btnBuscar.Location = new System.Drawing.Point(520, 30);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new System.Drawing.Size(100, 32);
            btnBuscar.TabIndex = 4;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = System.Drawing.Color.Gray;
            btnLimpiar.ForeColor = System.Drawing.Color.White;
            btnLimpiar.Location = new System.Drawing.Point(630, 30);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new System.Drawing.Size(100, 32);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dgvHuellas
            // 
            dgvHuellas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHuellas.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvHuellas.Location = new System.Drawing.Point(0, 140);
            dgvHuellas.Name = "dgvHuellas";
            dgvHuellas.Size = new System.Drawing.Size(900, 330);
            dgvHuellas.TabIndex = 2;
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = System.Drawing.Color.White;
            pnlBottom.Controls.Add(lblStatus);
            pnlBottom.Controls.Add(btnEliminar);
            pnlBottom.Controls.Add(btnRegresar);
            pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            pnlBottom.Location = new System.Drawing.Point(0, 470);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new System.Drawing.Size(900, 70);
            pnlBottom.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.Dock = System.Windows.Forms.DockStyle.Left;
            lblStatus.Location = new System.Drawing.Point(0, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            lblStatus.Size = new System.Drawing.Size(400, 70);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Listo.";
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnEliminar
            // 
            btnEliminar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnEliminar.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnEliminar.ForeColor = System.Drawing.Color.White;
            btnEliminar.Location = new System.Drawing.Point(640, 18);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new System.Drawing.Size(120, 34);
            btnEliminar.TabIndex = 1;
            btnEliminar.Text = "Eliminar Huella";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnRegresar.BackColor = System.Drawing.Color.FromArgb(55, 65, 81);
            btnRegresar.ForeColor = System.Drawing.Color.White;
            btnRegresar.Location = new System.Drawing.Point(770, 18);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new System.Drawing.Size(100, 34);
            btnRegresar.TabIndex = 2;
            btnRegresar.Text = "Cerrar";
            btnRegresar.UseVisualStyleBackColor = false;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // FrmEliminarHuella
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(900, 540);
            Controls.Add(dgvHuellas);
            Controls.Add(pnlBottom);
            Controls.Add(pnlFiltros);
            Controls.Add(pnlTop);
            Name = "FrmEliminarHuella";
            Text = "Eliminar Huellas";
            Load += FrmEliminarHuella_Load;
            pnlTop.ResumeLayout(false);
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHuellas).EndInit();
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}