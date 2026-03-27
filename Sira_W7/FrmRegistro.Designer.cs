using System.Drawing;
using System.Windows.Forms;

namespace Sira_W7
{
    partial class FrmRegistro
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

        // === NUEVOS CONTROLES LAYOUT EMPRESARIAL ===
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TableLayoutPanel pnlRoot;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlSelector;
        private System.Windows.Forms.TableLayoutPanel tblSelector;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.FlowLayoutPanel pnlButtons;

        // === CONTROLES YA EXISTENTES (los que tu lógica usa) ===
        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Label StatusLine;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.PictureBox Picture;
        private System.Windows.Forms.Label lblNumDocumento;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblCodigoArea;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTrabajador;
        private System.Windows.Forms.ComboBox comboBoxPersonas;

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pnlRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlSelector = new System.Windows.Forms.Panel();
            this.tblSelector = new System.Windows.Forms.TableLayoutPanel();
            this.lblTrabajador = new System.Windows.Forms.Label();
            this.comboBoxPersonas = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCodigoArea = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblNumDocumento = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.Picture = new System.Windows.Forms.PictureBox();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRegresar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.StatusLine = new System.Windows.Forms.Label();
            this.pnlRoot.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlSelector.SuspendLayout();
            this.tblSelector.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Picture)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Interval = 2000;
            // 
            // pnlRoot
            // 
            this.pnlRoot.BackColor = System.Drawing.Color.White;
            this.pnlRoot.ColumnCount = 1;
            this.pnlRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlRoot.Controls.Add(this.pnlTop, 0, 0);
            this.pnlRoot.Controls.Add(this.pnlSelector, 0, 1);
            this.pnlRoot.Controls.Add(this.groupBox2, 0, 2);
            this.pnlRoot.Controls.Add(this.pnlBottom, 0, 3);
            this.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoot.Location = new System.Drawing.Point(0, 0);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(10);
            this.pnlRoot.RowCount = 4;
            this.pnlRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.pnlRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.pnlRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.pnlRoot.Size = new System.Drawing.Size(480, 537);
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
            this.pnlTop.Size = new System.Drawing.Size(454, 39);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(430, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "REGISTRO DE HUELLA";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSelector
            // 
            this.pnlSelector.BackColor = System.Drawing.Color.White;
            this.pnlSelector.Controls.Add(this.tblSelector);
            this.pnlSelector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSelector.Location = new System.Drawing.Point(13, 58);
            this.pnlSelector.Name = "pnlSelector";
            this.pnlSelector.Padding = new System.Windows.Forms.Padding(9);
            this.pnlSelector.Size = new System.Drawing.Size(454, 98);
            this.pnlSelector.TabIndex = 1;
            // 
            // tblSelector
            // 
            this.tblSelector.ColumnCount = 2;
            this.tblSelector.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 129F));
            this.tblSelector.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSelector.Controls.Add(this.lblTrabajador, 0, 0);
            this.tblSelector.Controls.Add(this.comboBoxPersonas, 1, 0);
            this.tblSelector.Controls.Add(this.label1, 0, 1);
            this.tblSelector.Controls.Add(this.lblCodigoArea, 1, 1);
            this.tblSelector.Controls.Add(this.label2, 0, 2);
            this.tblSelector.Controls.Add(this.lblNumDocumento, 1, 2);
            this.tblSelector.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblSelector.Location = new System.Drawing.Point(9, 9);
            this.tblSelector.Name = "tblSelector";
            this.tblSelector.RowCount = 3;
            this.tblSelector.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tblSelector.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tblSelector.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tblSelector.Size = new System.Drawing.Size(436, 80);
            this.tblSelector.TabIndex = 0;
            // 
            // lblTrabajador
            // 
            this.lblTrabajador.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTrabajador.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTrabajador.Location = new System.Drawing.Point(3, 0);
            this.lblTrabajador.Name = "lblTrabajador";
            this.lblTrabajador.Size = new System.Drawing.Size(123, 28);
            this.lblTrabajador.TabIndex = 0;
            this.lblTrabajador.Text = "Trabajador:";
            this.lblTrabajador.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxPersonas
            // 
            this.comboBoxPersonas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxPersonas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxPersonas.FormattingEnabled = true;
            this.comboBoxPersonas.Location = new System.Drawing.Point(132, 3);
            this.comboBoxPersonas.Name = "comboBoxPersonas";
            this.comboBoxPersonas.Size = new System.Drawing.Size(301, 23);
            this.comboBoxPersonas.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(3, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 28);
            this.label1.TabIndex = 2;
            this.label1.Text = "Código de área:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCodigoArea
            // 
            this.lblCodigoArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCodigoArea.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCodigoArea.Location = new System.Drawing.Point(132, 28);
            this.lblCodigoArea.Name = "lblCodigoArea";
            this.lblCodigoArea.Size = new System.Drawing.Size(301, 28);
            this.lblCodigoArea.TabIndex = 3;
            this.lblCodigoArea.Text = "0";
            this.lblCodigoArea.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(3, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 28);
            this.label2.TabIndex = 4;
            this.label2.Text = "Núm. documento:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNumDocumento
            // 
            this.lblNumDocumento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNumDocumento.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNumDocumento.Location = new System.Drawing.Point(132, 56);
            this.lblNumDocumento.Name = "lblNumDocumento";
            this.lblNumDocumento.Size = new System.Drawing.Size(301, 28);
            this.lblNumDocumento.TabIndex = 5;
            this.lblNumDocumento.Text = "0";
            this.lblNumDocumento.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.Picture);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(13, 162);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(9);
            this.groupBox2.Size = new System.Drawing.Size(454, 307);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Huella Digital";
            // 
            // Picture
            // 
            this.Picture.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.Picture.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Picture.Location = new System.Drawing.Point(9, 25);
            this.Picture.Name = "Picture";
            this.Picture.Size = new System.Drawing.Size(436, 273);
            this.Picture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Picture.TabIndex = 0;
            this.Picture.TabStop = false;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.White;
            this.pnlBottom.Controls.Add(this.pnlButtons);
            this.pnlBottom.Controls.Add(this.StatusLine);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBottom.Location = new System.Drawing.Point(13, 475);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Padding = new System.Windows.Forms.Padding(9);
            this.pnlBottom.Size = new System.Drawing.Size(454, 49);
            this.pnlBottom.TabIndex = 3;
            // 
            // pnlButtons
            // 
            this.pnlButtons.AutoSize = true;
            this.pnlButtons.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnlButtons.Controls.Add(this.btnRegresar);
            this.pnlButtons.Controls.Add(this.btnGuardar);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlButtons.Location = new System.Drawing.Point(248, 9);
            this.pnlButtons.Margin = new System.Windows.Forms.Padding(0);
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
            // StatusLine
            // 
            this.StatusLine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.StatusLine.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.StatusLine.Location = new System.Drawing.Point(9, 9);
            this.StatusLine.Name = "StatusLine";
            this.StatusLine.Size = new System.Drawing.Size(436, 31);
            this.StatusLine.TabIndex = 1;
            this.StatusLine.Text = "Listo.";
            this.StatusLine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmRegistro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 537);
            this.Controls.Add(this.pnlRoot);
            this.Name = "FrmRegistro";
            this.Text = "Registro de Huella";
            this.pnlRoot.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlSelector.ResumeLayout(false);
            this.tblSelector.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Picture)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.pnlButtons.ResumeLayout(false);

            // Eventos del formulario
            this.Load += new System.EventHandler(this.FrmRegistro_Load);
            // this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmRegistro_FormClosed);

            // Eventos
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            this.comboBoxPersonas.SelectedValueChanged += new System.EventHandler(this.comboBoxPersonas_SelectedValueChanged);

            this.pnlRoot.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlSelector.ResumeLayout(false);
            this.tblSelector.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Picture)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.pnlButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}