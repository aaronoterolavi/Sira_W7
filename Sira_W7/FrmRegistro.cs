using System.Data.SQLite;
using Newtonsoft.Json;
using Sira_W7.Clases;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.NetworkInformation;
using System.Windows.Forms;

namespace Sira_W7
{
    public partial class FrmRegistro : Form, DPFP.Capture.EventHandler
    {
        public delegate void OnTemplateEventHandler(DPFP.Template template);
        private delegate void Function();

        private List<Trabajador> result;
        private readonly IniFile MyIni = new IniFile("config.ini");

        private string rutaApi = "";
        private string RutaSQLLite = "";
        private string Offline = ""; // "1" ONLINE(API) | "0" OFFLINE(SQLite)
        private string IP = "";

        private DPFP.Capture.Capture Capturer;
        private DPFP.Processing.Enrollment Enroller;
        private DPFP.Template Template;
        private DPFP.Sample SampleVerificar;

        private bool _closing = false;

        public FrmRegistro()
        {
            InitializeComponent();
            ApplyBusinessStyle();

            FormClosing += FrmRegistro_FormClosing;
            FormClosed += FrmRegistro_FormClosed;
        }

        private void FrmRegistro_Load(object sender, EventArgs e)
        {
            RutaSQLLite = MyIni.Read("RutaSQLLite");
            Offline = MyIni.Read("Offline");
            IP = MyIni.Read("IP");
            rutaApi = MyIni.Read("RutaApi");

            Offline = ping(IP) ? "1" : "0";

            comboBoxPersonas.SelectedValueChanged -= comboBoxPersonas_SelectedValueChanged;
            comboBoxPersonas.SelectedValueChanged += comboBoxPersonas_SelectedValueChanged;

            llenarComboPersonas();

            Init();
            Start();

            timer1.Start();
        }

        private void ApplyBusinessStyle()
        {
            Text = "Registro de Huella";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;

            btnRegresar.FlatStyle = FlatStyle.Flat;
            btnRegresar.FlatAppearance.BorderSize = 0;

            comboBoxPersonas.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void FrmRegistro_FormClosing(object sender, FormClosingEventArgs e)
        {
            _closing = true;
            timer1.Stop();

            try { Stop(); } catch { }
        }

        private void FrmRegistro_FormClosed(object sender, FormClosedEventArgs e)
        {
            _closing = true;
            timer1.Stop();

            try { Stop(); } catch { }
        }

        private bool FormDisponible()
        {
            return !_closing && !IsDisposed && !Disposing && IsHandleCreated;
        }

        private void SafeUI(Action action)
        {
            if (action == null) return;
            if (!FormDisponible()) return;

            try
            {
                if (InvokeRequired)
                    BeginInvoke(action);
                else
                    action();
            }
            catch
            {
                // Ignorar si el formulario ya se está cerrando
            }
        }

        protected virtual void Init()
        {
            Enroller = new DPFP.Processing.Enrollment();
            UpdateStatus();

            try
            {
                Capturer = new DPFP.Capture.Capture();

                if (Capturer != null)
                    Capturer.EventHandler = this;
                else
                    SetStatus("No se pudo iniciar el capturador.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo iniciar el capturador.\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected void Start()
        {
            if (_closing) return;
            if (Capturer == null) return;

            try
            {
                Capturer.StartCapture();
                SetStatus("Coloque su dedo en el lector.");
            }
            catch
            {
                SetStatus("No se pudo iniciar la captura.");
            }
        }

        protected void Stop()
        {
            if (Capturer == null) return;

            try
            {
                Capturer.StopCapture();
            }
            catch
            {
                if (FormDisponible())
                    SetStatus("No se pudo detener la captura.");
            }
        }

        private bool ping(string ip)
        {
            try
            {
                using (Ping p = new Ping())
                {
                    PingReply reply = p.Send(ip);
                    return reply.Status == IPStatus.Success;
                }
            }
            catch
            {
                return false;
            }
        }

        private void comboBoxPersonas_SelectedValueChanged(object sender, EventArgs e)
        {
            if (result == null || comboBoxPersonas.SelectedIndex < 0) return;
            if (comboBoxPersonas.SelectedIndex >= result.Count) return;

            obtenerCodArea_x_index_ComboPersonas(comboBoxPersonas.SelectedIndex);
        }

        public void llenarComboPersonas()
        {
            if (Offline == "0")
            {
                try
                {
                    using (SQLiteConnection conne = new SQLiteConnection("Data Source=" + RutaSQLLite))
                    {
                        conne.Open();

                        string elQuery =
                            "select (dsc_paterno || ' '|| dsc_materno || ' ' || dsc_nombres) as Nombre," +
                            "cod_area [cod_Area],num_documento [numerodocumento] ," +
                            "count(t2.vDniTrabajador) cantidad " +
                            "from trabajadores t1 " +
                            "left join trabajadorHuellas t2 on t1.num_documento=t2.vDniTrabajador " +
                            "group by (dsc_paterno || ' '|| dsc_materno || ' ' || dsc_nombres),cod_area,num_documento,t2.vDniTrabajador " +
                            "HAVING COUNT(t2.vDniTrabajador) < 11";

                        DataTable tabla = new DataTable();

                        using (SQLiteCommand cmd = new SQLiteCommand(elQuery, conne))
                        {
                            using (SQLiteDataReader reader = cmd.ExecuteReader())
                            {
                                tabla.Load(reader);
                            }
                        }

                        result = tabla.DataTableToList<Trabajador>();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error SQLite", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    result = new List<Trabajador>();
                }
            }
            else
            {
                try
                {
                    using (HttpClient client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(rutaApi);

                        StringContent content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
                        HttpResponseMessage response = client.PostAsync("api/Sira/listarTrabajadores", content).Result;

                        string json = response.Content.ReadAsStringAsync().Result;
                        result = JsonConvert.DeserializeObject<List<Trabajador>>(json) ?? new List<Trabajador>();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error API", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    result = new List<Trabajador>();
                }
            }

            InsertarItemSeleccione();
            BindCombo();
        }

        private void InsertarItemSeleccione()
        {
            if (result == null)
                result = new List<Trabajador>();

            Trabajador t = new Trabajador
            {
                Nombre = "-Seleccione-",
                numerodocumento = "0",
                cod_Area = "0"
            };

            if (result.Count == 0 || result[0].numerodocumento != "0")
                result.Insert(0, t);
        }

        private void BindCombo()
        {
            comboBoxPersonas.DataSource = null;
            comboBoxPersonas.DataSource = result;
            comboBoxPersonas.DisplayMember = "Nombre";
            comboBoxPersonas.ValueMember = "numerodocumento";

            comboBoxPersonas.AutoCompleteMode = AutoCompleteMode.None;
            comboBoxPersonas.AutoCompleteSource = AutoCompleteSource.None;

            lblCodigoArea.Text = "0";
            lblNumDocumento.Text = "0";
            comboBoxPersonas.SelectedIndex = 0;
        }

        public void obtenerCodArea_x_index_ComboPersonas(int index)
        {
            if (result == null) return;
            if (index < 0 || index >= result.Count) return;

            lblCodigoArea.Text = result[index].cod_Area;
            lblNumDocumento.Text = result[index].numerodocumento;
        }

        protected virtual void Process(DPFP.Sample Sample)
        {
            if (Sample == null) return;
            if (_closing) return;
            if (!FormDisponible()) return;

            SampleVerificar = Sample;

            var bitmap = ConvertSampleToBitmap(Sample);
            if (bitmap != null)
                DrawPicture(bitmap);

            DPFP.FeatureSet features = ExtractFeatures(Sample, DPFP.Processing.DataPurpose.Enrollment);

            if (features == null) return;

            try
            {
                Enroller.AddFeatures(features);
            }
            catch
            {
                SafeUI(() => SetStatus("No se pudo procesar la muestra de huella."));
                return;
            }
            finally
            {
                UpdateStatus();

                try
                {
                    switch (Enroller.TemplateStatus)
                    {
                        case DPFP.Processing.Enrollment.Status.Ready:
                            OnTemplate(Enroller.Template);
                            Stop();
                            break;

                        case DPFP.Processing.Enrollment.Status.Failed:
                            Enroller.Clear();
                            Stop();
                            UpdateStatus();
                            OnTemplate(null);
                            if (!_closing) Start();
                            break;
                    }
                }
                catch
                {
                    // evitar que el SDK tumbe el form
                }
            }
        }

        private void OnTemplate(DPFP.Template template)
        {
            SafeUI(() =>
            {
                Template = template;

                if (Template != null)
                {
                    SetStatus("Huella lista para guardar.");
                    MessageBox.Show("La huella digital está lista para ser guardada.",
                        "Registro de huellas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("La huella no es válida. Repita el registro.",
                        "Registro de huellas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            });
        }

        private void UpdateStatus()
        {
            if (Enroller == null) return;
            SetStatus($"Se necesitan {Enroller.FeaturesNeeded} muestras más.");
        }

        protected Bitmap ConvertSampleToBitmap(DPFP.Sample Sample)
        {
            try
            {
                var convertor = new DPFP.Capture.SampleConversion();
                Bitmap bitmap = null;
                convertor.ConvertToPicture(Sample, ref bitmap);
                return bitmap;
            }
            catch
            {
                return null;
            }
        }

        protected DPFP.FeatureSet ExtractFeatures(DPFP.Sample Sample, DPFP.Processing.DataPurpose Purpose)
        {
            try
            {
                var extractor = new DPFP.Processing.FeatureExtraction();
                var feedback = DPFP.Capture.CaptureFeedback.None;
                var features = new DPFP.FeatureSet();

                extractor.CreateFeatureSet(Sample, Purpose, ref feedback, ref features);

                return feedback == DPFP.Capture.CaptureFeedback.Good ? features : null;
            }
            catch
            {
                return null;
            }
        }

        protected void SetStatus(string status)
        {
            SafeUI(() =>
            {
                if (StatusLine == null || StatusLine.IsDisposed || !StatusLine.IsHandleCreated) return;
                StatusLine.Text = status;
            });
        }

        private void DrawPicture(Bitmap bitmap)
        {
            if (bitmap == null) return;

            SafeUI(() =>
            {
                if (Picture == null || Picture.IsDisposed || !Picture.IsHandleCreated) return;

                var old = Picture.Image;
                Picture.Image = new Bitmap(bitmap, Picture.Size);
                old?.Dispose();
            });
        }

        // DPFP EventHandler
        public void OnComplete(object Capture, string ReaderSerialNumber, DPFP.Sample Sample)
        {
            if (_closing) return;
            if (!FormDisponible()) return;

            try
            {
                Process(Sample);
            }
            catch
            {
                // evita que el SDK lance excepción fatal
            }
        }

        public void OnFingerGone(object Capture, string ReaderSerialNumber) { }
        public void OnFingerTouch(object Capture, string ReaderSerialNumber) { }
        public void OnReaderConnect(object Capture, string ReaderSerialNumber) { }
        public void OnReaderDisconnect(object Capture, string ReaderSerialNumber) { }
        public void OnSampleQuality(object Capture, string ReaderSerialNumber, DPFP.Capture.CaptureFeedback CaptureFeedback) { }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Template == null)
            {
                MessageBox.Show("Primero registre la huella (faltan muestras).", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lblNumDocumento.Text == "0")
            {
                MessageBox.Show("Seleccione un trabajador.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            byte[] bytes;
            using (var fingerprintData = new MemoryStream())
            {
                Template.Serialize(fingerprintData);
                bytes = fingerprintData.ToArray();
            }

            if (Offline == "0")
                GuardarEnSQLite(bytes);
            else
                GuardarEnApi(bytes);

            Enroller?.Clear();
            Stop();
            UpdateStatus();
            if (!_closing) Start();

            lblCodigoArea.Text = "0";
            lblNumDocumento.Text = "0";
            comboBoxPersonas.SelectedIndex = 0;
            Template = null;
        }

        private void GuardarEnSQLite(byte[] bytes)
        {
            int existe = 0;

            using (SQLiteConnection conne = new SQLiteConnection("Data Source=" + RutaSQLLite))
            {
                conne.Open();

                DataTable dt = new DataTable();
                using (SQLiteCommand cmd = new SQLiteCommand("select vbHuella from trabajadorHuellas where vbHuella is not null", conne))
                {
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }

                foreach (DataRow dr in dt.Rows)
                {
                    if (dr["vbHuella"] == DBNull.Value) continue;

                    byte[] _img = dr["vbHuella"] as byte[];
                    if (_img == null || _img.Length == 0) continue;

                    using (MemoryStream ms = new MemoryStream(_img))
                    {
                        DPFP.Template tmp = new DPFP.Template();
                        tmp.DeSerialize(ms);

                        DPFP.Verification.Verification verificator = new DPFP.Verification.Verification();
                        DPFP.FeatureSet features = ExtractFeatures(SampleVerificar, DPFP.Processing.DataPurpose.Verification);

                        if (features == null) continue;

                        DPFP.Verification.Verification.Result r = new DPFP.Verification.Verification.Result();
                        verificator.Verify(features, tmp, ref r);

                        if (r.Verified)
                        {
                            existe = 1;
                            MessageBox.Show("Ya existe el registro de esta huella.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;
                        }
                    }
                }

                if (existe == 0)
                {
                    using (SQLiteCommand com = conne.CreateCommand())
                    {
                        com.CommandText = "INSERT INTO trabajadorHuellas (vbHuella,vDniTrabajador,vCodArea) VALUES(@vbHuella,@vDniTrabajador,@vCodArea)";
                        com.Parameters.AddWithValue("@vbHuella", bytes);
                        com.Parameters.AddWithValue("@vDniTrabajador", lblNumDocumento.Text);
                        com.Parameters.AddWithValue("@vCodArea", lblCodigoArea.Text);
                        com.ExecuteNonQuery();
                    }

                    MessageBox.Show("Guardado en base de datos (SQLite).", "OK",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void GuardarEnApi(byte[] bytes)
        {
            int existe = 0;

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(rutaApi);

                StringContent content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
                HttpResponseMessage responseHuella = client.PostAsync("api/Sira/buscarHuellaDigital", content).Result;

                string json = responseHuella.Content.ReadAsStringAsync().Result;

                List<Trabajador> resultApi = JsonConvert.DeserializeObject<List<Trabajador>>(json) ?? new List<Trabajador>();

                DataTable tabla = resultApi.ToDataTable();

                foreach (DataRow dr in tabla.Rows)
                {
                    if (!tabla.Columns.Contains("huella")) continue;
                    if (dr["huella"] == DBNull.Value) continue;

                    byte[] _img = dr["huella"] as byte[];
                    if (_img == null || _img.Length == 0) continue;

                    using (MemoryStream ms = new MemoryStream(_img))
                    {
                        DPFP.Template tmp = new DPFP.Template();
                        tmp.DeSerialize(ms);

                        DPFP.Verification.Verification verificator = new DPFP.Verification.Verification();
                        DPFP.FeatureSet features = ExtractFeatures(SampleVerificar, DPFP.Processing.DataPurpose.Verification);

                        if (features == null) continue;

                        DPFP.Verification.Verification.Result r = new DPFP.Verification.Verification.Result();
                        verificator.Verify(features, tmp, ref r);

                        if (r.Verified)
                        {
                            existe = 1;
                            MessageBox.Show("Ya existe el registro de esta huella.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;
                        }
                    }
                }

                if (existe == 0)
                {
                    Trabajador trabajadorSend = new Trabajador
                    {
                        huella = bytes,
                        numerodocumento = lblNumDocumento.Text,
                        cod_Area = lblCodigoArea.Text
                    };

                    string jsonEnviar = JsonConvert.SerializeObject(trabajadorSend);
                    StringContent contentInsert = new StringContent(jsonEnviar, System.Text.Encoding.UTF8, "application/json");

                    HttpResponseMessage response = client.PostAsync("api/Sira/insertarHuellaDigital", contentInsert).Result;

                    string jsonIns = response.Content.ReadAsStringAsync().Result;

                    List<Trabajador> res = JsonConvert.DeserializeObject<List<Trabajador>>(jsonIns);

                    if (res != null && res.Count > 0 && (res[0].vMensaje ?? "").ToUpper() == "OK")
                    {
                        MessageBox.Show("Guardado en API.", "OK",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(res != null && res.Count > 0 ? res[0].vMensaje : "Error al guardar.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Offline = ping(IP) ? "1" : "0";
        }
    }
}