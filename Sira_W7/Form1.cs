using System.Data.SQLite;
using Sira_W7.Clases;
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace Sira_W7
{
    public partial class Form1 : Form, DPFP.Capture.EventHandler
    {
        [DllImport("gdi32.dll")]
        private static extern IntPtr AddFontMemResourceEx(IntPtr pbfont, uint cbfont, IntPtr pdv, [In] ref uint pcFonts);

        private readonly SpeechSynthesizer synthesizer = new SpeechSynthesizer();

        private string tipoAsistencia = ""; // IA = Ingreso AA = Almuerzo Salida  AB = Retorno Almuerzo IB = Salida
        private bool verificado = false;

        private readonly IniFile MyIni = new IniFile(Path.Combine(Application.StartupPath, "config.ini"));
        private string RutaSQLLite = "";
        private string RutaBackup = "";

        public string desc = "";
        private DPFP.Sample SampleVerificar;

        private DPFP.Capture.Capture Capturer;

        // Cache para no consultar SQLite en cada tecla
        private DataTable _asistenciasCache;

        private delegate void Function();

        // ===== UI Enterprise (Centro) =====
        private TableLayoutPanel _centerRoot;
        private Panel _statusCard;

        private Label _title;     // usa lblDescripcion internamente
        private Label _subTitle;
        private Label _hint;

        private Panel _clockPanel;

        private PictureBox _iconCenter;
        private Panel _footer;
        private Label _lblTipoActual;
        private Label _lblUltimo;
        private Label _lblEstadoLector;

        private enum EstadoMarcacion
        {
            Esperando,
            Exitoso,
            Fallo,
            Alerta
        }



        #region EventHandler Members
        public void OnComplete(object Capture, string ReaderSerialNumber, DPFP.Sample Sample)
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;

            try
            {
                Process(Sample);
            }
            catch
            {
                // Evita que el SDK tumbe la aplicación
            }
        }

        private void SafeUI(Action action)
        {
            if (action == null) return;
            if (IsDisposed || Disposing) return;
            if (!IsHandleCreated) return;

            try
            {
                if (InvokeRequired)
                    BeginInvoke(action);
                else
                    action();
            }
            catch
            {
                // ignorar si el formulario ya no está disponible
            }
        }

        public void OnFingerGone(object Capture, string ReaderSerialNumber) { }
        public void OnFingerTouch(object Capture, string ReaderSerialNumber) { }
        public void OnReaderConnect(object Capture, string ReaderSerialNumber) { }
        public void OnReaderDisconnect(object Capture, string ReaderSerialNumber) { }
        public void OnSampleQuality(object Capture, string ReaderSerialNumber, DPFP.Capture.CaptureFeedback CaptureFeedback) { }
        #endregion

        public Form1()
        {
            InitializeComponent();

            // IMPORTANTÍSIMO: evita Tick antes de armar UI (causaba NullReference)
            if (timer1 != null) timer1.Enabled = false;
        }

        private string ConnStr => $"Data Source={RutaSQLLite}";

        protected virtual void Init()
        {
            try
            {
                Capturer = new DPFP.Capture.Capture();
                if (Capturer == null)
                {
                    MessageBox.Show("DPFP Capture = null. Revisa driver/SDK del lector.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Capturer.EventHandler = this;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo iniciar el capturador:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected void Start()
        {
            try { Capturer?.StartCapture(); }
            catch { /* opcional log */ }
        }

        protected void Stop()
        {
            try { Capturer?.StopCapture(); }
            catch { /* opcional log */ }
        }

        protected DPFP.FeatureSet ExtractFeatures(DPFP.Sample Sample, DPFP.Processing.DataPurpose Purpose)
        {
            var extractor = new DPFP.Processing.FeatureExtraction();
            var feedback = DPFP.Capture.CaptureFeedback.None;
            var features = new DPFP.FeatureSet();
            extractor.CreateFeatureSet(Sample, Purpose, ref feedback, ref features);
            return feedback == DPFP.Capture.CaptureFeedback.Good ? features : null;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CheckForIllegalCrossThreadCalls = false;

       
            RutaSQLLite = MyIni.Read("RutaSQLLite", "Sira_W7");
            RutaBackup = MyIni.Read("RutaSQLLiteBackup", "Sira_W7");
            // rutaApi = MyIni.Read("RutaApi", "Sira_W7");

            if (string.IsNullOrWhiteSpace(RutaSQLLite))
            {
                MessageBox.Show("No se pudo leer RutaSQLLite desde config.ini.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!File.Exists(RutaSQLLite))
            {
                MessageBox.Show("No existe la base SQLite en la ruta configurada:\n" + RutaSQLLite, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(RutaBackup))
            {
                MessageBox.Show("No se pudo leer RutaSQLLiteBackup desde config.ini.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            synthesizer.Volume = 100;
            synthesizer.Rate = 0;

            FormBorderStyle = FormBorderStyle.None;

            // Tema general
            UiTheme.ApplyForm(this);

            // Forzar estilo del botón eliminar huella
            btnEliminarHuella.BackColor = Color.FromArgb(220, 38, 38);
            btnEliminarHuella.ForeColor = Color.White;
            btnEliminarHuella.FlatStyle = FlatStyle.Flat;
            btnEliminarHuella.FlatAppearance.BorderSize = 0;
            btnEliminarHuella.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnEliminarHuella.FlatAppearance.MouseDownBackColor = Color.FromArgb(153, 27, 27);
            btnEliminarHuella.UseVisualStyleBackColor = false;

            // IMPORTANTE: que el DataGrid cree las columnas automáticamente
            gvAsistencias.AutoGenerateColumns = true;

            // opcional pero recomendable para evitar popup de error
            gvAsistencias.DataError += (s, e2) =>
            {
                e2.ThrowException = false;
            };

            // Ocultar contador SIEMPRE
            if (lblRegistrosPendientes != null)
                lblRegistrosPendientes.Visible = false;

            // Construir panelCenter estilo reloj biométrico empresarial
            SetupPanelCenterEnterprise();

            // Cargar grid una sola vez y cachear
            RecargarAsistencias();

            // Estado inicial
            SetEstadoUI(EstadoMarcacion.Esperando);

            // Prender reloj recién al final
            if (timer1 != null)
                timer1.Enabled = true;

            // Iniciar capturador
            Init();
            Start();

            // Ajustar DataGrid al resize del panelBottom
            if (panelBottom != null)
            {
                panelBottom.Resize += (_, __) => LayoutBottomGrid();
                LayoutBottomGrid();
            }
        }

        // =========================
        //  UI Enterprise ZKTeco style
        // =========================
        private void SetupPanelCenterEnterprise()
        {
            if (panelCenter == null) return;

            // fondo tipo “corporate”
            panelCenter.BackColor = Color.FromArgb(245, 247, 250);
            panelCenter.Padding = new Padding(16);

            // 1) root layout: fila superior (status + reloj) y fila inferior (hint grande)
            _centerRoot = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(0)
            };
            _centerRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68f));
            _centerRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));
            _centerRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 140f));
            _centerRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // 2) Card principal (blanca) que LLENA el centro (sin espacios)
            _statusCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(18)
            };
            _statusCard.Paint += PanelBorder_Paint;

            // 3) Header dentro de card: título/subtítulo
            _title = lblDescripcion; // reutilizamos el label existente del diseñador
            _title.AutoSize = false;
            _title.Dock = DockStyle.Top;
            _title.Height = 48;
            _title.TextAlign = ContentAlignment.MiddleLeft;
            _title.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            _title.ForeColor = Color.FromArgb(22, 163, 74); // verde “OK”

            _subTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(55, 65, 81),
                BackColor = Color.Transparent
            };

            // 4) Hint grande (rellena) tipo equipos biométricos
            _iconCenter = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 170,
                SizeMode = PictureBoxSizeMode.CenterImage,
                BackColor = Color.Transparent
            };

            _iconCenter.Image = SystemIcons.Information.ToBitmap();

            _hint = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopCenter,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 0),
            };

            // montar en card
            _statusCard.Controls.Add(_hint);
            _footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(12)
            };
            _footer.Paint += PanelBorder_Paint;

            _lblTipoActual = new Label
            {
                Dock = DockStyle.Left,
                Width = 260,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "Tipo: ENTRADA"
            };

            _lblEstadoLector = new Label
            {
                Dock = DockStyle.Left,
                Width = 220,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 163, 74),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "Lector: LISTO"
            };

            _lblUltimo = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(55, 65, 81),
                TextAlign = ContentAlignment.MiddleRight,
                Text = "Último: -"
            };

            _footer.Controls.Add(_lblUltimo);
            _footer.Controls.Add(_lblEstadoLector);
            _footer.Controls.Add(_lblTipoActual);

            _statusCard.Controls.Add(_footer);
            _statusCard.Controls.Add(_iconCenter);
            _statusCard.Controls.Add(_subTitle);
            _statusCard.Controls.Add(_title);

            // 5) Panel reloj (arriba derecha): reubicar labels existentes
            _clockPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 8, 0, 0)
            };

            // Re-parent de labels (si antes estaban en panelTop o donde sea)
            MoveControlTo(lblHora, _clockPanel);
            MoveControlTo(lblSegundos, _clockPanel);
            MoveControlTo(lblFecha, _clockPanel);

            // estilo reloj tipo biométrico: grande, limpio, alineado a la derecha
            lblHora.Font = new Font("Segoe UI", 44, FontStyle.Bold);
            lblHora.ForeColor = Color.FromArgb(17, 24, 39);
            lblHora.AutoSize = true;

            lblSegundos.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblSegundos.ForeColor = Color.FromArgb(17, 24, 39);
            lblSegundos.AutoSize = true;

            lblFecha.Font = new Font("Segoe UI", 13, FontStyle.Regular);
            lblFecha.ForeColor = Color.FromArgb(17, 24, 39);
            lblFecha.AutoSize = true;

            // Posicionamiento del reloj (sin cálculos frágiles): lo anclamos a derecha
            lblHora.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSegundos.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFecha.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Ubicación relativa dentro del clockPanel (se mantiene al resize)
            lblHora.Location = new Point(0, 0);
            lblSegundos.Location = new Point(0, 18);
            lblFecha.Location = new Point(0, 86);

            _clockPanel.Resize += (_, __) => LayoutClock();
            LayoutClock();

            // 6) limpiar panelCenter y montar root
            panelCenter.Controls.Clear();
            panelCenter.Controls.Add(_centerRoot);

            // Agregar card a TODO el root ocupando ambas columnas/fila 2
            _centerRoot.Controls.Add(_statusCard, 0, 0);
            _centerRoot.SetColumnSpan(_statusCard, 2);
            _centerRoot.SetRowSpan(_statusCard, 2);

            // Encima del card, colocamos una franja superior transparente para status/clock
            // (sin espacios porque la card igual llena, y lo superponemos visualmente con Padding)
            // Solución simple: metemos un panel overlay dentro de la card para el header real.
            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 140,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68f));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));

            // Panel izquierdo header (título/sub)
            var leftHeader = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            leftHeader.Controls.Add(_subTitle);
            leftHeader.Controls.Add(_title);

            // Panel derecho header (reloj)
            header.Controls.Add(leftHeader, 0, 0);
            header.Controls.Add(_clockPanel, 1, 0);

            // IMPORTANTE: quitamos _title/_subTitle del card y los dejamos en header
            _statusCard.Controls.Remove(_title);
            _statusCard.Controls.Remove(_subTitle);

            // Reinsertar en el header
            leftHeader.Controls.Clear();
            leftHeader.Controls.Add(_subTitle);
            leftHeader.Controls.Add(_title);

            // Header arriba del hint (así no hay huecos)
            _statusCard.Controls.Add(header);
            header.BringToFront();

            // Ajustar hint para que quede debajo del header
            _hint.Dock = DockStyle.Fill;
            _hint.BringToFront();
        }

        private void LayoutClock()
        {
            if (_clockPanel == null) return;
            if (lblHora == null || lblSegundos == null || lblFecha == null) return;

            // Alinear reloj a la derecha dentro del panel
            int right = _clockPanel.ClientSize.Width;
            int gap = 8;

            // Medir bloque hora+segundos
            int blockWidth = lblHora.Width + gap + lblSegundos.Width;

            lblHora.Left = right - blockWidth;
            lblHora.Top = 0;

            lblSegundos.Left = lblHora.Right + gap;
            lblSegundos.Top = lblHora.Top + 20;

            lblFecha.Left = right - lblFecha.Width;
            lblFecha.Top = lblHora.Bottom - 6;
        }

        private static void MoveControlTo(Control c, Control newParent)
        {
            if (c == null || newParent == null) return;
            if (c.Parent == newParent) return;

            c.Parent?.Controls.Remove(c);
            newParent.Controls.Add(c);
            c.BringToFront();
        }

        private void SetEstadoUI(EstadoMarcacion estado, string extra = "")
        {
            // Ocultado definitivo (lo pediste)
            if (lblRegistrosPendientes != null) lblRegistrosPendientes.Visible = false;

            if (_title == null || _subTitle == null || _hint == null) return;

            switch (estado)
            {
                case EstadoMarcacion.Esperando:
                    _title.Text = "Esperando marcación";
                    _title.ForeColor = Color.FromArgb(22, 163, 74);
                    _subTitle.Text = "Coloque su huella en el lector para registrar su asistencia.";
                    _hint.Text = "COLOQUE SU HUELLA\n\nMantenga el dedo 1–2 segundos";
                    _lblTipoActual.Text = "Tipo: " + GetTipoSeleccionadoTexto();
                    _lblEstadoLector.Text = "Lector: LISTO";
                    break;

                case EstadoMarcacion.Exitoso:
                    _title.Text = "Registro exitoso";
                    _title.ForeColor = Color.FromArgb(22, 163, 74);
                    _subTitle.Text = string.IsNullOrWhiteSpace(extra) ? "Marcación registrada correctamente." : extra;
                    _hint.Text = "✅ REGISTRO OK\n\nPuede retirarse";
                    _lblUltimo.Text = "Último: " + extra;
                    _lblTipoActual.Text = "Tipo: " + GetTipoSeleccionadoTexto();
                    break;

                case EstadoMarcacion.Fallo:
                    _title.Text = "Huella no verificada";
                    _title.ForeColor = Color.FromArgb(220, 38, 38);
                    _subTitle.Text = string.IsNullOrWhiteSpace(extra) ? "Intente nuevamente. Asegure el dedo bien apoyado." : extra;
                    _hint.Text = "❌ INTENTE DE NUEVO\n\nLimpie el sensor y vuelva a intentar";
                    break;

                case EstadoMarcacion.Alerta:
                    _title.Text = "Atención";
                    _title.ForeColor = Color.FromArgb(234, 88, 12);
                    _subTitle.Text = extra;
                    _hint.Text = "⚠️ REVISAR\n\nSiga las indicaciones";
                    break;
            }
        }

        // =========================
        // Bottom grid (sin huecos)
        // =========================
        private void LayoutBottomGrid()
        {
            if (panelBottom == null || gvAsistencias == null) return;

            gvAsistencias.Left = panelBottom.Padding.Left;
            gvAsistencias.Top = 83;

            gvAsistencias.Width = panelBottom.ClientSize.Width - panelBottom.Padding.Left - panelBottom.Padding.Right;
            gvAsistencias.Height = panelBottom.ClientSize.Height - gvAsistencias.Top - panelBottom.Padding.Bottom;

            if (gvAsistencias.Height < 120) gvAsistencias.Height = 120;
        }

        // =========================
        // SQLite
        // =========================
        private void RecargarAsistencias()
        {
            _asistenciasCache = ObtenerAsistencias();
            gvAsistencias.DataSource = _asistenciasCache;
        }

        private DataTable ObtenerAsistencias()
        {
            DataTable dt = new DataTable();

            using (SQLiteConnection con = new SQLiteConnection(ConnStr))
            {
                con.Open();

                string sql = @"
            select 
                dni,
                case 
                    when tipo='IA' THEN 'ENTRADA'
                    when tipo='AA' THEN 'SALIDA ALMUERZO'
                    when tipo='AB' THEN 'RETORNO ALMUERZO'
                    when tipo='IB' THEN 'SALIDA'
                    when tipo='PA' THEN 'PAPELETA'
                    else ''
                end as tipo,
                FechMarca as fechMarca,
                time(hora) as hora,
                codPapeleta
            from asistencia order by id_orden desc;";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                {
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }

            return dt;
        }

        private void AplicarFiltros()
        {
            if (_asistenciasCache == null) return;

            var dv = _asistenciasCache.DefaultView;

            var dni = (txtDNI.Text ?? "").Replace("'", "''");
            var fecha = dateTimePicker1.Value.ToString("yyyy/MM/dd").Replace("'", "''");

            dv.RowFilter = $"dni LIKE '%{dni}%' AND fechMarca LIKE '%{fecha}%'";
            gvAsistencias.DataSource = dv.ToTable();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e) => AplicarFiltros();
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) => AplicarFiltros();

        //private void hacerHablar(string texto)
        //{
        //    synthesizer.SpeakAsyncCancelAll();
        //    synthesizer.SpeakAsync(texto);
        //}

        // =========================
        // Proceso biométrico
        // =========================
        private void Process(DPFP.Sample Sample)
        {
            if (Sample == null) return;
            if (IsDisposed || Disposing) return;

            SampleVerificar = Sample;

            Bitmap bmp = ConvertSampleToBitmap(Sample);
            if (bmp != null)
                DrawPicture(bmp);

            DataTable huellas = new DataTable();

            try
            {
                using (SQLiteConnection con = new SQLiteConnection(ConnStr))
                {
                    con.Open();

                    using (SQLiteCommand cmd = new SQLiteCommand("select idTrabajadorHuella, vCodArea, vDniTrabajador, vbHuella from trabajadorHuellas;", con))
                    {
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            huellas.Load(reader);
                        }
                    }
                }
            }
            catch
            {
                SafeUI(() => SetEstadoUI(EstadoMarcacion.Alerta, "No se pudieron cargar las huellas registradas."));
                return;
            }

            bool coincidenciaEncontrada = false;

            foreach (DataRow dr in huellas.Rows)
            {
                if (IsDisposed || Disposing) return;

                if (dr["vbHuella"] == DBNull.Value) continue;

                byte[] imgBytes = dr["vbHuella"] as byte[];
                if (imgBytes == null || imgBytes.Length == 0) continue;

                try
                {
                    using (MemoryStream ms = new MemoryStream(imgBytes))
                    {
                        DPFP.Template template = new DPFP.Template();
                        template.DeSerialize(ms);

                        DPFP.Verification.Verification verificator = new DPFP.Verification.Verification();
                        DPFP.FeatureSet features = ExtractFeatures(Sample, DPFP.Processing.DataPurpose.Verification);
                        if (features == null) continue;

                        DPFP.Verification.Verification.Result result = new DPFP.Verification.Verification.Result();
                        verificator.Verify(features, template, ref result);

                        if (!result.Verified)
                            continue;

                        coincidenciaEncontrada = true;
                        verificado = true;

                        DateTime ahora = DateTime.Now;
                        string fechaMarca = ahora.ToString("yyyy/MM/dd");
                        string hora = ahora.ToString("HH:mm:ss");

                        DateTime ingreso = DateTime.Today.AddHours(8);
                        DateTime salida = DateTime.Today.AddHours(17);

                        int tardanzaMin = Math.Max(0, (int)(ahora - ingreso).TotalMinutes);
                        int salidaPreviaMin = Math.Max(0, (int)(salida - ahora).TotalMinutes);

                        // Determinar tipo
                        if (txtPapeleta.Enabled)
                        {
                            tipoAsistencia = "PA";
                        }
                        else
                        {
                            if (rbIA.Checked) tipoAsistencia = "IA";
                            else if (rbAA.Checked) tipoAsistencia = "AA";
                            else if (rbAB.Checked) tipoAsistencia = "AB";
                            else if (rbIB.Checked) tipoAsistencia = "IB";
                            else
                            {
                                SafeUI(() =>
                                    SetEstadoUI(EstadoMarcacion.Alerta, "Seleccione un tipo de marcación o active papeleta."));
                                return;
                            }
                        }

                        // Validación papeleta
                        if (txtPapeleta.Enabled && string.IsNullOrWhiteSpace(txtPapeleta.Text))
                        {
                            SafeUI(() =>
                            {
                                SetEstadoUI(EstadoMarcacion.Alerta, "El campo papeleta no puede estar vacío.");
                                txtPapeleta.Text = "";
                                txtPapeleta.Enabled = false;
                                btnPapeleta.Text = "PAPELETA";
                            });

                            return;
                        }

                        // Aviso UI antes del insert
                        SafeUI(() => SetEstadoUI(EstadoMarcacion.Alerta, "Procesando..."));

                        // Insert asistencia
                        using (SQLiteConnection con = new SQLiteConnection(ConnStr))
                        {
                            con.Open();

                            const string insert = @"
INSERT INTO asistencia
(cod_area,dni,tipo,fechMarca,hora,horas,minutos,tardanza,salidaPrevia,codPapeleta,Exportado)
VALUES
(@cod_area,@dni,@tipo,@fechMarca,@hora,@horas,@minutos,@tardanza,@salidaPrevia,@codPapeleta,0);";

                            using (SQLiteCommand cmd = new SQLiteCommand(insert, con))
                            {
                                cmd.Parameters.AddWithValue("@cod_area", dr["vCodArea"] != null ? dr["vCodArea"].ToString() : "");
                                cmd.Parameters.AddWithValue("@dni", dr["vDniTrabajador"] != null ? dr["vDniTrabajador"].ToString() : "");
                                cmd.Parameters.AddWithValue("@tipo", tipoAsistencia);
                                cmd.Parameters.AddWithValue("@fechMarca", fechaMarca);
                                cmd.Parameters.AddWithValue("@hora", hora);
                                cmd.Parameters.AddWithValue("@horas", ahora.Hour.ToString());
                                cmd.Parameters.AddWithValue("@minutos", ahora.Minute.ToString());
                                cmd.Parameters.AddWithValue("@codPapeleta", txtPapeleta.Enabled ? txtPapeleta.Text.Trim() : "");
                                cmd.Parameters.AddWithValue("@tardanza", tipoAsistencia == "IA" ? tardanzaMin.ToString() : "0");
                                cmd.Parameters.AddWithValue("@salidaPrevia", tipoAsistencia == "IB" ? salidaPreviaMin.ToString() : "0");

                                cmd.ExecuteNonQuery();
                            }
                        }

                        SafeUI(() =>
                        {
                            string dniOk = dr["vDniTrabajador"] != null ? dr["vDniTrabajador"].ToString() : "";
                            SetEstadoUI(EstadoMarcacion.Exitoso, "DNI: " + dniOk + "  |  Tipo: " + tipoAsistencia + "  |  " + DateTime.Now.ToString("HH:mm:ss"));

                            txtPapeleta.Text = "";
                            txtPapeleta.Enabled = false;
                            btnPapeleta.Text = "PAPELETA";
                        });

                        RecargarAsistencias();
                        return;
                    }
                }
                catch
                {
                    // si alguna huella está corrupta o falla el SDK, continúa con la siguiente
                    continue;
                }
            }

            if (!coincidenciaEncontrada)
            {
                verificado = false;
                SafeUI(() => SetEstadoUI(EstadoMarcacion.Fallo, "Huella no registrada."));
            }
        }

        // =========================
        // Timers / Buttons
        // =========================
        private void timer1_Tick_1(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToString("HH:mm");
            lblSegundos.Text = DateTime.Now.ToString("ss");
            lblFecha.Text = DateTime.Now.ToString("dddd dd MMMM yyyy");

            LayoutClock();
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            // OCULTO (no lo quieres ver), pero si igual lo quieres en background, déjalo
            // Si quieres, puedes comentar todo este método.
            try
            {
                using (SQLiteConnection con = new SQLiteConnection(ConnStr))
                {
                    con.Open();

                    using (SQLiteCommand cmd = new SQLiteCommand("select count(*) from asistencia where Exportado=0;", con))
                    {
                        int conteo = Convert.ToInt32(cmd.ExecuteScalar());
                        lblRegistrosPendientes.Text = "Cantidad de Registros sin enviar: " + conteo;
                    }
                }

                // siempre oculto
                lblRegistrosPendientes.Visible = false;
            }
            catch
            {
                // ignorar
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            try
            {
                Stop();
            }
            catch
            {
            }

            Close();
        }

        private void btnPapeleta_Click(object sender, EventArgs e)
        {
            if (btnPapeleta.Text == "PAPELETA")
            {
                txtPapeleta.Text = "";
                txtPapeleta.Enabled = true;
                btnPapeleta.Text = "DESACTIVAR PAPELETA";
            }
            else
            {
                txtPapeleta.Text = "";
                txtPapeleta.Enabled = false;
                btnPapeleta.Text = "PAPELETA";
            }
        }

        private void Form1_FormClosed_1(object sender, FormClosedEventArgs e)
        {
            try
            {
                Stop();
            }
            catch
            {
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {


            Stop();

            using (var frm = new FrmTrabajador())
            {
                frm.ShowDialog();
            }

            Start();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string clave = PromptPassword("Ingrese la contraseña para acceder al registro:");

            if (clave != "4gr02026.$") // tu contraseña
            {
                MessageBox.Show("Contraseña incorrecta.", "Acceso denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }



            Stop();

            using (var frm = new FrmRegistro())
            {
                frm.ShowDialog();
            }

            Start();
        }

        private string PromptPassword(string text)
        {
            Form prompt = new Form()
            {
                Width = 300,
                Height = 150,
                Text = "Autenticación",
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Text = text, Width = 240 };

            TextBox textBox = new TextBox()
            {
                Left = 20,
                Top = 45,
                Width = 240,
                PasswordChar = '*'
            };

            Button confirmation = new Button()
            {
                Text = "Aceptar",
                Left = 170,
                Width = 90,
                Top = 75,
                DialogResult = DialogResult.OK
            };

            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }

        private void btnRespaldo_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show(
                "¿Seguro que quiere realizar un backup?",
                "BackUp",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r != DialogResult.Yes) return;

            try
            {
                Stop();

                // Validaciones básicas
                if (string.IsNullOrWhiteSpace(RutaSQLLite) || !File.Exists(RutaSQLLite))
                {
                    MessageBox.Show("No se encontró la base SQLite en la ruta configurada.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(RutaBackup))
                {
                    MessageBox.Show("RutaBackup no está configurada en config.ini.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Asegurar carpeta de backup
                Directory.CreateDirectory(RutaBackup);

                // 1) Backup
                Respaldo rp = new Respaldo();
                string backupFile = rp.Backup(RutaSQLLite, RutaBackup);

                // 2) Marcar como exportado
                using (SQLiteConnection con = new SQLiteConnection("Data Source=" + RutaSQLLite))
                {
                    con.Open();

                    using (SQLiteCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandText = "UPDATE asistencia SET Exportado = 1 WHERE Exportado = 0;";
                        cmd.ExecuteNonQuery();
                    }
                }

                // 3) Abrir carpeta donde se guardó el backup
                string carpetaBackup = Path.GetDirectoryName(backupFile);

                if (!string.IsNullOrWhiteSpace(carpetaBackup) && Directory.Exists(carpetaBackup))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = carpetaBackup,
                        UseShellExecute = true
                    });
                }

                MessageBox.Show("Backup realizado correctamente.", "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al realizar backup:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Start();
            }
        }

        // =========================
        // Imagen huella
        // =========================
        private void DrawPicture(Bitmap bitmap)
        {
            if (bitmap == null) return;

            SafeUI(() =>
            {
                if (picture2 == null || picture2.IsDisposed || !picture2.IsHandleCreated)
                    return;

                var old = picture2.Image;
                picture2.Image = new Bitmap(bitmap, picture2.Size);
                old?.Dispose();
            });
        }

        protected Bitmap ConvertSampleToBitmap(DPFP.Sample Sample)
        {
            var convertor = new DPFP.Capture.SampleConversion();
            Bitmap bitmap = null;
            convertor.ConvertToPicture(Sample, ref bitmap);
            return bitmap;
        }

        // =========================
        // Bordes estilo “enterprise”
        // =========================
        private void PanelBorder_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null) return;

            using (Pen pen = new Pen(Color.FromArgb(208, 215, 222), 1))
            {
                Rectangle r = p.ClientRectangle;
                r.Width -= 1;
                r.Height -= 1;
                e.Graphics.DrawRectangle(pen, r);
            }
        }

        private void GroupBoxBorder_Paint(object sender, PaintEventArgs e)
        {
            // si quieres borde custom de groupbox, aquí lo dibujas
        }

        private void dateTimePicker1_KeyPress(object sender, KeyPressEventArgs e) { }
        private void timer2_Tick(object sender, EventArgs e) { }
        private void Form1_Shown_1(object sender, EventArgs e) { }
        private string GetTipoSeleccionadoTexto()
        {
            if (rbIA.Checked) return "ENTRADA";
            if (rbAA.Checked) return "SALIDA ALMUERZO";
            if (rbAB.Checked) return "RETORNO ALMUERZO";
            if (rbIB.Checked) return "SALIDA";
            if (txtPapeleta.Enabled) return "PAPELETA";
            return "-";
        }

        private void btnEliminarHuella_Click(object sender, EventArgs e)
        {
            string clave = PromptPassword("Ingrese la contraseña para acceder a la eliminacion de huellas:");

            if (clave != "4gr02026.$") // tu contraseña
            {
                MessageBox.Show("Contraseña incorrecta.", "Acceso denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Stop();

            using (var frm = new FrmEliminarHuella())
            {
                frm.ShowDialog();
            }

            Start();
        }
    }
}