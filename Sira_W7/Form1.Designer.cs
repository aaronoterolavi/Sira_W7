
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
 

namespace Sira_W7
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.timer3 = new System.Windows.Forms.Timer(this.components);
            this.panelTop = new System.Windows.Forms.Panel();
            this.logo = new System.Windows.Forms.PictureBox();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.lblHora = new System.Windows.Forms.Label();
            this.lblSegundos = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbIA = new System.Windows.Forms.RadioButton();
            this.rbAA = new System.Windows.Forms.RadioButton();
            this.rbAB = new System.Windows.Forms.RadioButton();
            this.rbIB = new System.Windows.Forms.RadioButton();
            this.picture2 = new System.Windows.Forms.PictureBox();
            this.lblhuella = new System.Windows.Forms.Label();
            this.panelCenter = new System.Windows.Forms.Panel();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lblRegistrosPendientes = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnRespaldo = new System.Windows.Forms.Button();
            this.btnPapeleta = new System.Windows.Forms.Button();
            this.btnEliminarHuella = new System.Windows.Forms.Button();
            this.lblPapeleta = new System.Windows.Forms.Label();
            this.txtPapeleta = new System.Windows.Forms.TextBox();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblDNI = new System.Windows.Forms.Label();
            this.txtDNI = new System.Windows.Forms.TextBox();
            this.lblFiltroFecha = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.gvAsistencias = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.panelLeft.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picture2)).BeginInit();
            this.panelCenter.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.panelBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAsistencias)).BeginInit();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            // 
            // timer2
            // 
            this.timer2.Enabled = true;
            this.timer2.Interval = 60000;
            // 
            // timer3
            // 
            this.timer3.Enabled = true;
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.logo);
            this.panelTop.Controls.Add(this.lblAppTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(16);
            this.panelTop.Size = new System.Drawing.Size(1338, 110);
            this.panelTop.TabIndex = 4;
            // 
            // logo
            // 
            this.logo.BackColor = System.Drawing.Color.White;
            this.logo.Image = ((System.Drawing.Image)(resources.GetObject("logo.Image")));
            this.logo.Location = new System.Drawing.Point(16, 16);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(180, 78);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 0;
            this.logo.TabStop = false;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.Location = new System.Drawing.Point(210, 24);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(264, 32);
            this.lblAppTitle.TabIndex = 1;
            this.lblAppTitle.Text = "Sistema de Marcación";
            // 
            // lblHora
            // 
            this.lblHora.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHora.AutoSize = true;
            this.lblHora.Font = new System.Drawing.Font("Segoe UI", 44F, System.Drawing.FontStyle.Bold);
            this.lblHora.Location = new System.Drawing.Point(420, 16);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(185, 78);
            this.lblHora.TabIndex = 0;
            this.lblHora.Text = "22:22";
            // 
            // lblSegundos
            // 
            this.lblSegundos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSegundos.AutoSize = true;
            this.lblSegundos.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblSegundos.Location = new System.Drawing.Point(620, 40);
            this.lblSegundos.Name = "lblSegundos";
            this.lblSegundos.Size = new System.Drawing.Size(39, 30);
            this.lblSegundos.TabIndex = 1;
            this.lblSegundos.Text = "55";
            // 
            // lblFecha
            // 
            this.lblFecha.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblFecha.Location = new System.Drawing.Point(420, 95);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(188, 21);
            this.lblFecha.TabIndex = 2;
            this.lblFecha.Text = "jueves, 05 de marzo 2026";
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.Transparent;
            this.panelLeft.Controls.Add(this.groupBox1);
            this.panelLeft.Controls.Add(this.picture2);
            this.panelLeft.Controls.Add(this.lblhuella);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 110);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Padding = new System.Windows.Forms.Padding(16);
            this.panelLeft.Size = new System.Drawing.Size(340, 673);
            this.panelLeft.TabIndex = 3;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.rbIA);
            this.groupBox1.Controls.Add(this.rbAA);
            this.groupBox1.Controls.Add(this.rbAB);
            this.groupBox1.Controls.Add(this.rbIB);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(16, 16);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(308, 190);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tipo de Marcación";
            // 
            // rbIA
            // 
            this.rbIA.AutoSize = true;
            this.rbIA.Checked = true;
            this.rbIA.Location = new System.Drawing.Point(20, 35);
            this.rbIA.Name = "rbIA";
            this.rbIA.Size = new System.Drawing.Size(92, 23);
            this.rbIA.TabIndex = 0;
            this.rbIA.TabStop = true;
            this.rbIA.Text = "ENTRADA";
            // 
            // rbAA
            // 
            this.rbAA.AutoSize = true;
            this.rbAA.Location = new System.Drawing.Point(20, 70);
            this.rbAA.Name = "rbAA";
            this.rbAA.Size = new System.Drawing.Size(177, 23);
            this.rbAA.TabIndex = 1;
            this.rbAA.Text = "SALIDA DE ALMUERZO";
            // 
            // rbAB
            // 
            this.rbAB.AutoSize = true;
            this.rbAB.Location = new System.Drawing.Point(20, 105);
            this.rbAB.Name = "rbAB";
            this.rbAB.Size = new System.Drawing.Size(172, 23);
            this.rbAB.TabIndex = 2;
            this.rbAB.Text = "RETORNO ALMUERZO";
            // 
            // rbIB
            // 
            this.rbIB.AutoSize = true;
            this.rbIB.Location = new System.Drawing.Point(20, 140);
            this.rbIB.Name = "rbIB";
            this.rbIB.Size = new System.Drawing.Size(76, 23);
            this.rbIB.TabIndex = 3;
            this.rbIB.Text = "SALIDA";
            // 
            // picture2
            // 
            this.picture2.BackColor = System.Drawing.Color.White;
            this.picture2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picture2.Location = new System.Drawing.Point(16, 230);
            this.picture2.Name = "picture2";
            this.picture2.Size = new System.Drawing.Size(305, 276);
            this.picture2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picture2.TabIndex = 1;
            this.picture2.TabStop = false;
            // 
            // lblhuella
            // 
            this.lblhuella.AutoSize = true;
            this.lblhuella.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblhuella.Location = new System.Drawing.Point(16, 520);
            this.lblhuella.Name = "lblhuella";
            this.lblhuella.Size = new System.Drawing.Size(129, 20);
            this.lblhuella.TabIndex = 2;
            this.lblhuella.Text = "HUELLA DIGITAL";
            // 
            // panelCenter
            // 
            this.panelCenter.Controls.Add(this.lblHora);
            this.panelCenter.Controls.Add(this.lblSegundos);
            this.panelCenter.Controls.Add(this.lblFecha);
            this.panelCenter.Controls.Add(this.lblDescripcion);
            this.panelCenter.Controls.Add(this.lblRegistrosPendientes);
            this.panelCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCenter.Location = new System.Drawing.Point(340, 110);
            this.panelCenter.Name = "panelCenter";
            this.panelCenter.Padding = new System.Windows.Forms.Padding(16);
            this.panelCenter.Size = new System.Drawing.Size(678, 373);
            this.panelCenter.TabIndex = 0;
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.lblDescripcion.Location = new System.Drawing.Point(16, 16);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(203, 25);
            this.lblDescripcion.TabIndex = 0;
            this.lblDescripcion.Text = "Esperando marcación";
            // 
            // lblRegistrosPendientes
            // 
            this.lblRegistrosPendientes.AutoSize = true;
            this.lblRegistrosPendientes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRegistrosPendientes.Location = new System.Drawing.Point(16, 52);
            this.lblRegistrosPendientes.Name = "lblRegistrosPendientes";
            this.lblRegistrosPendientes.Size = new System.Drawing.Size(90, 19);
            this.lblRegistrosPendientes.TabIndex = 1;
            this.lblRegistrosPendientes.Text = "Pendientes: 0";
            // 
            // panelRight
            // 
            this.panelRight.BackColor = System.Drawing.Color.Transparent;
            this.panelRight.Controls.Add(this.button1);
            this.panelRight.Controls.Add(this.btnRegistrar);
            this.panelRight.Controls.Add(this.btnRespaldo);
            this.panelRight.Controls.Add(this.btnPapeleta);
            this.panelRight.Controls.Add(this.btnEliminarHuella);
            this.panelRight.Controls.Add(this.lblPapeleta);
            this.panelRight.Controls.Add(this.txtPapeleta);
            this.panelRight.Controls.Add(this.btnCerrar);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.Location = new System.Drawing.Point(1018, 110);
            this.panelRight.Name = "panelRight";
            this.panelRight.Padding = new System.Windows.Forms.Padding(16);
            this.panelRight.Size = new System.Drawing.Size(320, 673);
            this.panelRight.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(16, 16);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(288, 40);
            this.button1.TabIndex = 0;
            this.button1.Text = "AGREGAR PERSONAL";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(16, 66);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(288, 44);
            this.btnRegistrar.TabIndex = 1;
            this.btnRegistrar.Text = "REGISTRAR HUELLA";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            // 
            // btnRespaldo
            // 
            this.btnRespaldo.BackColor = System.Drawing.Color.White;
            this.btnRespaldo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRespaldo.Location = new System.Drawing.Point(16, 174);
            this.btnRespaldo.Name = "btnRespaldo";
            this.btnRespaldo.Size = new System.Drawing.Size(288, 40);
            this.btnRespaldo.TabIndex = 3;
            this.btnRespaldo.Text = "GENERAR RESPALDO";
            this.btnRespaldo.UseVisualStyleBackColor = false;
            // 
            // btnPapeleta
            // 
            this.btnPapeleta.BackColor = System.Drawing.Color.White;
            this.btnPapeleta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPapeleta.Location = new System.Drawing.Point(16, 224);
            this.btnPapeleta.Name = "btnPapeleta";
            this.btnPapeleta.Size = new System.Drawing.Size(288, 40);
            this.btnPapeleta.TabIndex = 4;
            this.btnPapeleta.Text = "PAPELETA";
            this.btnPapeleta.UseVisualStyleBackColor = false;
            // 
            // btnEliminarHuella
            // 
            this.btnEliminarHuella.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnEliminarHuella.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminarHuella.ForeColor = System.Drawing.Color.White;
            this.btnEliminarHuella.Location = new System.Drawing.Point(16, 120);
            this.btnEliminarHuella.Name = "btnEliminarHuella";
            this.btnEliminarHuella.Size = new System.Drawing.Size(288, 44);
            this.btnEliminarHuella.TabIndex = 2;
            this.btnEliminarHuella.Text = "ELIMINAR HUELLA";
            this.btnEliminarHuella.UseVisualStyleBackColor = false;
            // 
            // lblPapeleta
            // 
            this.lblPapeleta.AutoSize = true;
            this.lblPapeleta.Location = new System.Drawing.Point(16, 279);
            this.lblPapeleta.Name = "lblPapeleta";
            this.lblPapeleta.Size = new System.Drawing.Size(91, 19);
            this.lblPapeleta.TabIndex = 5;
            this.lblPapeleta.Text = "Nro. Papeleta";
            // 
            // txtPapeleta
            // 
            this.txtPapeleta.Enabled = false;
            this.txtPapeleta.Location = new System.Drawing.Point(16, 302);
            this.txtPapeleta.Name = "txtPapeleta";
            this.txtPapeleta.Size = new System.Drawing.Size(288, 25);
            this.txtPapeleta.TabIndex = 6;
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.ForeColor = System.Drawing.Color.White;
            this.btnCerrar.Location = new System.Drawing.Point(16, 354);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(288, 40);
            this.btnCerrar.TabIndex = 7;
            this.btnCerrar.Text = "CERRAR";
            this.btnCerrar.UseVisualStyleBackColor = false;
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.White;
            this.panelBottom.Controls.Add(this.lblDNI);
            this.panelBottom.Controls.Add(this.txtDNI);
            this.panelBottom.Controls.Add(this.lblFiltroFecha);
            this.panelBottom.Controls.Add(this.dateTimePicker1);
            this.panelBottom.Controls.Add(this.gvAsistencias);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(340, 483);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Padding = new System.Windows.Forms.Padding(16);
            this.panelBottom.Size = new System.Drawing.Size(678, 300);
            this.panelBottom.TabIndex = 1;
            // 
            // lblDNI
            // 
            this.lblDNI.AutoSize = true;
            this.lblDNI.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDNI.Location = new System.Drawing.Point(16, 16);
            this.lblDNI.Name = "lblDNI";
            this.lblDNI.Size = new System.Drawing.Size(29, 15);
            this.lblDNI.TabIndex = 0;
            this.lblDNI.Text = "DNI";
            // 
            // txtDNI
            // 
            this.txtDNI.Location = new System.Drawing.Point(16, 38);
            this.txtDNI.Name = "txtDNI";
            this.txtDNI.Size = new System.Drawing.Size(180, 25);
            this.txtDNI.TabIndex = 1;
            // 
            // lblFiltroFecha
            // 
            this.lblFiltroFecha.AutoSize = true;
            this.lblFiltroFecha.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFiltroFecha.Location = new System.Drawing.Point(220, 16);
            this.lblFiltroFecha.Name = "lblFiltroFecha";
            this.lblFiltroFecha.Size = new System.Drawing.Size(43, 15);
            this.lblFiltroFecha.TabIndex = 2;
            this.lblFiltroFecha.Text = "FECHA";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(220, 38);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(260, 25);
            this.dateTimePicker1.TabIndex = 3;
            // 
            // gvAsistencias
            // 
            this.gvAsistencias.AllowUserToAddRows = false;
            this.gvAsistencias.AllowUserToDeleteRows = false;
            this.gvAsistencias.AllowUserToResizeColumns = false;
            this.gvAsistencias.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(252)))));
            this.gvAsistencias.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.gvAsistencias.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gvAsistencias.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gvAsistencias.BackgroundColor = System.Drawing.Color.White;
            this.gvAsistencias.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gvAsistencias.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.gvAsistencias.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.gvAsistencias.ColumnHeadersHeight = 36;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvAsistencias.DefaultCellStyle = dataGridViewCellStyle3;
            this.gvAsistencias.EnableHeadersVisualStyles = false;
            this.gvAsistencias.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(215)))), ((int)(((byte)(222)))));
            this.gvAsistencias.Location = new System.Drawing.Point(16, 83);
            this.gvAsistencias.MultiSelect = false;
            this.gvAsistencias.Name = "gvAsistencias";
            this.gvAsistencias.ReadOnly = true;
            this.gvAsistencias.RowHeadersVisible = false;
            this.gvAsistencias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvAsistencias.Size = new System.Drawing.Size(646, 201);
            this.gvAsistencias.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1338, 783);
            this.Controls.Add(this.panelCenter);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.Name = "Form1";
            this.Text = "SIRA | Marcación de Asistencia";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picture2)).EndInit();
            this.panelCenter.ResumeLayout(false);
            this.panelCenter.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAsistencias)).EndInit();

            // Eventos del formulario
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed_1);
            this.Shown += new System.EventHandler(this.Form1_Shown_1);

            // Eventos de timers
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick_1);
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            this.timer3.Tick += new System.EventHandler(this.timer3_Tick);

            // Eventos de botones
            this.button1.Click += new System.EventHandler(this.button1_Click);
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            this.btnEliminarHuella.Click += new System.EventHandler(this.btnEliminarHuella_Click);
            this.btnRespaldo.Click += new System.EventHandler(this.btnRespaldo_Click);
            this.btnPapeleta.Click += new System.EventHandler(this.btnPapeleta_Click);
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);

            // Eventos de filtros
            this.txtDNI.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            this.dateTimePicker1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dateTimePicker1_KeyPress);

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picture2)).EndInit();
            this.panelCenter.ResumeLayout(false);
            this.panelCenter.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAsistencias)).EndInit();
            this.ResumeLayout(false);
            this.ResumeLayout(false);

        }


        #endregion

        // ====== Nuevos Controles (declaraciones) ======
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelCenter;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelBottom;

        private System.Windows.Forms.PictureBox logo;
        private System.Windows.Forms.Label lblAppTitle;

        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnRespaldo;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnPapeleta;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnEliminarHuella;

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer3;

        public System.Windows.Forms.Label lblDescripcion;
        public System.Windows.Forms.Label lblRegistrosPendientes;

        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Label lblSegundos;
        private System.Windows.Forms.Label lblFecha;

        private System.Windows.Forms.DataGridView gvAsistencias;
        private System.Windows.Forms.TextBox txtDNI;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label lblDNI;
        private System.Windows.Forms.Label lblFiltroFecha;

        public System.Windows.Forms.TextBox txtPapeleta;
        private System.Windows.Forms.Label lblPapeleta;

        private System.Windows.Forms.PictureBox picture2;
        private System.Windows.Forms.Label lblhuella;

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbIA;
        private System.Windows.Forms.RadioButton rbAA;
        private System.Windows.Forms.RadioButton rbAB;
        private System.Windows.Forms.RadioButton rbIB;

        // ====== Helpers de borde (te los dejo como stubs para que compilen)
        // Pégalos en tu Form1.cs (NO en Designer) o elimina los eventos Paint.
        // private void PanelBorder_Paint(object sender, PaintEventArgs e) { ... }
        // private void GroupBoxBorder_Paint(object sender, PaintEventArgs e) { ... }
    }
}