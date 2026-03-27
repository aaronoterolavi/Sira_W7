
using Sira_W7.Clases;
using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Sira_W7
{
    public partial class FrmTrabajador : Form
    {
        private string RutaSQLLite = "";
        private readonly IniFile MyIni = new IniFile("config.ini");

        public FrmTrabajador()
        {
            InitializeComponent();
            ApplyBusinessStyle();
        }

        private void FrmTrabajador_Load(object sender, EventArgs e)
        {
            RutaSQLLite = MyIni.Read("RutaSQLLite");
            SetStatus("Listo para registrar trabajador.");
        }

        private void ApplyBusinessStyle()
        {
            // Form
            this.Text = "Registro de Trabajador";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Botones (flat)
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;

            btnRegresar.FlatStyle = FlatStyle.Flat;
            btnRegresar.FlatAppearance.BorderSize = 0;

            // Inputs
            txtNombres.CharacterCasing = CharacterCasing.Upper;
            txtApepat.CharacterCasing = CharacterCasing.Upper;
            txtApemat.CharacterCasing = CharacterCasing.Upper;
            txtDni.MaxLength = 8;

            // DNI solo números
            txtDni.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };
        }

        private void SetStatus(string text)
        {
            lblStatus.Text = text;
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombres = (txtNombres.Text ?? "").Trim().ToUpper();
            string apepat = (txtApepat.Text ?? "").Trim().ToUpper();
            string apemat = (txtApemat.Text ?? "").Trim().ToUpper();
            string dni = (txtDni.Text ?? "").Trim();

            // Validaciones
            if (string.IsNullOrWhiteSpace(nombres) ||
                string.IsNullOrWhiteSpace(apepat) ||
                string.IsNullOrWhiteSpace(apemat))
            {
                MessageBox.Show("Complete Nombres, Apellido Paterno y Apellido Materno.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetStatus("Faltan datos.");
                return;
            }

            if (dni.Length != 8 || !long.TryParse(dni, out _))
            {
                MessageBox.Show("El DNI debe tener 8 dígitos numéricos.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetStatus("DNI inválido.");
                return;
            }

            if (string.IsNullOrWhiteSpace(RutaSQLLite))
            {
                MessageBox.Show("No se encontró RutaSQLLite en config.ini.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("Ruta SQLite no configurada.");
                return;
            }

            try
            {
                using (var conne = new SQLiteConnection("Data Source=" + RutaSQLLite))
                {
                    conne.Open();

                    // Evitar duplicados por DNI
                    using (var checkCmd = conne.CreateCommand())
                    {
                        checkCmd.CommandText = "SELECT COUNT(1) FROM trabajadores WHERE num_documento = @dni";
                        checkCmd.Parameters.AddWithValue("@dni", dni);
                        long exists = (long)(checkCmd.ExecuteScalar() ?? 0);

                        if (exists > 0)
                        {
                            MessageBox.Show("Ya existe un trabajador con ese DNI.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            SetStatus("DNI ya registrado.");
                            return;
                        }
                    }

                    // Insert
                    using (var com = conne.CreateCommand())
                    {
                        com.CommandText =
                            "INSERT INTO trabajadores (dsc_paterno,dsc_materno,dsc_nombres,num_documento) " +
                            "VALUES (@dsc_paterno,@dsc_materno,@dsc_nombres,@num_documento)";

                        com.Parameters.AddWithValue("@dsc_paterno", apepat);
                        com.Parameters.AddWithValue("@dsc_materno", apemat);
                        com.Parameters.AddWithValue("@dsc_nombres", nombres);
                        com.Parameters.AddWithValue("@num_documento", dni);

                        com.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Guardado en base de datos.", "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                SetStatus("Trabajador registrado correctamente.");

                // Limpiar
                txtNombres.Clear();
                txtApepat.Clear();
                txtApemat.Clear();
                txtDni.Clear();
                txtNombres.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error SQLite: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("Error al guardar.");
            }
        }
    }
}