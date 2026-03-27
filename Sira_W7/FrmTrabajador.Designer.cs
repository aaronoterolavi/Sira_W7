using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Sira_W7
{
    partial class FrmTrabajador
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

        #region Windows Form Designer generated code

        private System.Windows.Forms.TableLayoutPanel pnlRoot;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.TableLayoutPanel tblForm;

        private System.Windows.Forms.Label lblNombres;
        private System.Windows.Forms.TextBox txtNombres;

        private System.Windows.Forms.Label lblApepat;
        private System.Windows.Forms.TextBox txtApepat;

        private System.Windows.Forms.Label lblApemat;
        private System.Windows.Forms.TextBox txtApemat;

        private System.Windows.Forms.Label lblDni;
        private System.Windows.Forms.TextBox txtDni;

        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;
        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.Button btnGuardar;

        private void InitializeComponent()
        {
            this.pnlRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.tblForm = new System.Windows.Forms.TableLayoutPanel();
            this.lblNombres = new System.Windows.Forms.Label();
            this.txtNombres = new System.Windows.Forms.TextBox();
            this.lblApepat = new System.Windows.Forms.Label();
            this.txtApepat = new System.Windows.Forms.TextBox();
            this.lblApemat = new System.Windows.Forms.Label();
            this.txtApemat = new System.Windows.Forms.TextBox();
            this.lblDni = new System.Windows.Forms.Label();
            this.txtDni = new System.Windows.Forms.TextBox();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlRoot.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlForm.SuspendLayout();
            this.tblForm.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRoot
            // 
            this.pnlRoot.BackColor = System.Drawing.Color.White;
            this.pnlRoot.ColumnCount = 1;
            this.pnlRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlRoot.Controls.Add(this.pnlTop, 0, 0);
            this.pnlRoot.Controls.Add(this.pnlForm, 0, 1);
            this.pnlRoot.Controls.Add(this.pnlBottom, 0, 2);
            this.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoot.Location = new System.Drawing.Point(0, 0);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(10, 10, 10, 10);
            this.pnlRoot.RowCount = 3;
            this.pnlRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.pnlRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.pnlRoot.Size = new System.Drawing.Size(446, 312);
            this.pnlRoot.TabIndex = 0;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(24)))), ((int)(((byte)(33)))));
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTop.Location = new System.Drawing.Point(13, 13);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(12, 9, 12, 9);
            this.pnlTop.Size = new System.Drawing.Size(420, 39);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(396, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "REGISTRO DE TRABAJADOR";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlForm
            // 
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Controls.Add(this.tblForm);
            this.pnlForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlForm.Location = new System.Drawing.Point(13, 58);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Padding = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.pnlForm.Size = new System.Drawing.Size(420, 186);
            this.pnlForm.TabIndex = 1;
            // 
            // tblForm
            // 
            this.tblForm.AutoSize = true;
            this.tblForm.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tblForm.ColumnCount = 2;
            this.tblForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 129F));
            this.tblForm.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblForm.Controls.Add(this.lblNombres, 0, 0);
            this.tblForm.Controls.Add(this.txtNombres, 1, 0);
            this.tblForm.Controls.Add(this.lblApepat, 0, 1);
            this.tblForm.Controls.Add(this.txtApepat, 1, 1);
            this.tblForm.Controls.Add(this.lblApemat, 0, 2);
            this.tblForm.Controls.Add(this.txtApemat, 1, 2);
            this.tblForm.Controls.Add(this.lblDni, 0, 3);
            this.tblForm.Controls.Add(this.txtDni, 1, 3);
            this.tblForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblForm.Location = new System.Drawing.Point(9, 9);
            this.tblForm.Name = "tblForm";
            this.tblForm.RowCount = 4;
            this.tblForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tblForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tblForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tblForm.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.tblForm.Size = new System.Drawing.Size(402, 124);
            this.tblForm.TabIndex = 0;
            // 
            // lblNombres
            // 
            this.lblNombres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNombres.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNombres.Location = new System.Drawing.Point(3, 0);
            this.lblNombres.Name = "lblNombres";
            this.lblNombres.Size = new System.Drawing.Size(123, 31);
            this.lblNombres.TabIndex = 0;
            this.lblNombres.Text = "Nombres:";
            this.lblNombres.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNombres
            // 
            this.txtNombres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNombres.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNombres.Location = new System.Drawing.Point(132, 3);
            this.txtNombres.Name = "txtNombres";
            this.txtNombres.Size = new System.Drawing.Size(267, 23);
            this.txtNombres.TabIndex = 1;
            // 
            // lblApepat
            // 
            this.lblApepat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApepat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblApepat.Location = new System.Drawing.Point(3, 31);
            this.lblApepat.Name = "lblApepat";
            this.lblApepat.Size = new System.Drawing.Size(123, 31);
            this.lblApepat.TabIndex = 2;
            this.lblApepat.Text = "Apellido Paterno:";
            this.lblApepat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtApepat
            // 
            this.txtApepat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtApepat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtApepat.Location = new System.Drawing.Point(132, 34);
            this.txtApepat.Name = "txtApepat";
            this.txtApepat.Size = new System.Drawing.Size(267, 23);
            this.txtApepat.TabIndex = 3;
            // 
            // lblApemat
            // 
            this.lblApemat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApemat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblApemat.Location = new System.Drawing.Point(3, 62);
            this.lblApemat.Name = "lblApemat";
            this.lblApemat.Size = new System.Drawing.Size(123, 31);
            this.lblApemat.TabIndex = 4;
            this.lblApemat.Text = "Apellido Materno:";
            this.lblApemat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtApemat
            // 
            this.txtApemat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtApemat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtApemat.Location = new System.Drawing.Point(132, 65);
            this.txtApemat.Name = "txtApemat";
            this.txtApemat.Size = new System.Drawing.Size(267, 23);
            this.txtApemat.TabIndex = 5;
            // 
            // lblDni
            // 
            this.lblDni.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDni.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDni.Location = new System.Drawing.Point(3, 93);
            this.lblDni.Name = "lblDni";
            this.lblDni.Size = new System.Drawing.Size(123, 31);
            this.lblDni.TabIndex = 6;
            this.lblDni.Text = "DNI:";
            this.lblDni.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDni
            // 
            this.txtDni.Dock = System.Windows.Forms.DockStyle.Left;
            this.txtDni.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDni.Location = new System.Drawing.Point(132, 96);
            this.txtDni.Name = "txtDni";
            this.txtDni.Size = new System.Drawing.Size(172, 23);
            this.txtDni.TabIndex = 7;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.White;
            this.pnlBottom.Controls.Add(this.pnlButtons);
            this.pnlBottom.Controls.Add(this.lblStatus);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBottom.Location = new System.Drawing.Point(13, 250);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Padding = new System.Windows.Forms.Padding(9, 9, 9, 9);
            this.pnlBottom.Size = new System.Drawing.Size(420, 49);
            this.pnlBottom.TabIndex = 2;
            // 
            // pnlButtons
            // 
            this.pnlButtons.AutoSize = true;
            this.pnlButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlButtons.Controls.Add(this.btnRegresar);
            this.pnlButtons.Controls.Add(this.btnGuardar);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlButtons.Location = new System.Drawing.Point(214, 9);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(197, 31);
            this.pnlButtons.TabIndex = 0;
            this.pnlButtons.WrapContents = false;
            // 
            // btnRegresar
            // 
            this.btnRegresar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnRegresar.FlatAppearance.BorderSize = 0;
            this.btnRegresar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegresar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRegresar.ForeColor = System.Drawing.Color.White;
            this.btnRegresar.Location = new System.Drawing.Point(0, 0);
            this.btnRegresar.Margin = new System.Windows.Forms.Padding(0, 0, 9, 0);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(94, 29);
            this.btnRegresar.TabIndex = 0;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(103, 0);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(0);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(94, 29);
            this.btnGuardar.TabIndex = 1;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.Location = new System.Drawing.Point(9, 9);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(402, 31);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Listo.";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmTrabajador
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(446, 312);
            this.Controls.Add(this.pnlRoot);
            this.Name = "FrmTrabajador";
            this.Text = "Registro de Trabajador";
            this.pnlRoot.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.tblForm.ResumeLayout(false);
            this.tblForm.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.pnlButtons.ResumeLayout(false);

            this.Load += new System.EventHandler(this.FrmTrabajador_Load);

            // Eventos de botones
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.ResumeLayout(false);

        }

        #endregion
    }
}