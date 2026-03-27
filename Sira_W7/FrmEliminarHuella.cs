 
using Sira_W7.Clases;
using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Sira_W7
{
    public partial class FrmEliminarHuella : Form
    {
        private readonly IniFile MyIni = new IniFile("config.ini");
        private string RutaSQLLite = "";
        private DataTable _cache = new DataTable();

        public FrmEliminarHuella()
        {
            InitializeComponent();
            ApplyBusinessStyle();
        }

        private string ConnStr => $"Data Source={RutaSQLLite}";

        private void FrmEliminarHuella_Load(object sender, EventArgs e)
        {
            RutaSQLLite = MyIni.Read("RutaSQLLite");

            if (string.IsNullOrWhiteSpace(RutaSQLLite))
            {
                MessageBox.Show("No se encontró RutaSQLLite en config.ini.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CargarHuellas();
        }

        private void ApplyBusinessStyle()
        {
            this.Text = "Eliminar Huellas";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            dgvHuellas.AutoGenerateColumns = true;
            dgvHuellas.ReadOnly = true;
            dgvHuellas.AllowUserToAddRows = false;
            dgvHuellas.AllowUserToDeleteRows = false;
            dgvHuellas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHuellas.MultiSelect = false;
            dgvHuellas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.FlatAppearance.BorderSize = 0;

            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;

            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.FlatAppearance.BorderSize = 0;

            btnRegresar.FlatStyle = FlatStyle.Flat;
            btnRegresar.FlatAppearance.BorderSize = 0;
        }

        private void CargarHuellas()
        {
            try
            {
                using (SQLiteConnection con = new SQLiteConnection(ConnStr))
                {
                    con.Open();

                    string sql = @"
SELECT
    th.idTrabajadorHuella,
    th.vDniTrabajador AS DNI,
    COALESCE(
        (
            SELECT 
                IFNULL(t.dsc_paterno, '') || ' ' || IFNULL(t.dsc_materno, '') || ', ' || IFNULL(t.dsc_nombres, '')
            FROM trabajadores t
            WHERE t.num_documento = th.vDniTrabajador
            LIMIT 1
        ),
        ''
    ) AS Trabajador,
    th.vCodArea AS Area,
    CASE 
        WHEN th.vbHuella IS NOT NULL THEN 'SI'
        ELSE 'NO'
    END AS TieneHuella
FROM trabajadorHuellas th
ORDER BY th.vDniTrabajador, th.idTrabajadorHuella;";

                    using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
                    {
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            _cache = new DataTable();
                            _cache.Load(reader);
                        }
                    }

                    dgvHuellas.DataSource = _cache;

                    if (dgvHuellas.Columns.Contains("idTrabajadorHuella"))
                        dgvHuellas.Columns["idTrabajadorHuella"].Visible = false;

                    lblStatus.Text = "Registros encontrados: " + _cache.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar huellas: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                lblStatus.Text = "Error al cargar datos.";
            }
        }

        private void Filtrar()
        {
            if (_cache == null || _cache.Rows.Count == 0)
            {
                dgvHuellas.DataSource = _cache;
                return;
            }

            string dni = (txtBuscarDni.Text ?? "").Trim().Replace("'", "''");
            string nombre = (txtBuscarNombre.Text ?? "").Trim().Replace("'", "''");

            DataView dv = _cache.DefaultView;

            string filtro = "1=1";

            if (!string.IsNullOrWhiteSpace(dni))
                filtro += $" AND CONVERT(DNI, 'System.String') LIKE '%{dni}%'";

            if (!string.IsNullOrWhiteSpace(nombre))
                filtro += $" AND CONVERT(Trabajador, 'System.String') LIKE '%{nombre}%'";

            dv.RowFilter = filtro;
            dgvHuellas.DataSource = dv.ToTable();

            lblStatus.Text = $"Registros filtrados: {dgvHuellas.Rows.Count}";
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Filtrar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscarDni.Clear();
            txtBuscarNombre.Clear();
            dgvHuellas.DataSource = _cache;
            lblStatus.Text = $"Registros encontrados: {_cache.Rows.Count}";
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvHuellas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un trabajador con huella.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string idHuella = dgvHuellas.CurrentRow.Cells["idTrabajadorHuella"] != null &&
                              dgvHuellas.CurrentRow.Cells["idTrabajadorHuella"].Value != null
                              ? dgvHuellas.CurrentRow.Cells["idTrabajadorHuella"].Value.ToString()
                              : "";

            string dni = dgvHuellas.CurrentRow.Cells["DNI"] != null &&
                         dgvHuellas.CurrentRow.Cells["DNI"].Value != null
                         ? dgvHuellas.CurrentRow.Cells["DNI"].Value.ToString()
                         : "";

            string trabajador = dgvHuellas.CurrentRow.Cells["Trabajador"] != null &&
                                dgvHuellas.CurrentRow.Cells["Trabajador"].Value != null
                                ? dgvHuellas.CurrentRow.Cells["Trabajador"].Value.ToString()
                                : "";

            if (string.IsNullOrWhiteSpace(idHuella))
            {
                MessageBox.Show("No se pudo obtener el identificador de la huella seleccionada.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult r = MessageBox.Show(
                "¿Seguro que desea eliminar esta huella?\n\n" + trabajador + "\nDNI: " + dni + "\nID Huella: " + idHuella,
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r != DialogResult.Yes) return;

            try
            {
                using (SQLiteConnection con = new SQLiteConnection(ConnStr))
                {
                    con.Open();

                    using (SQLiteCommand cmd = con.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM trabajadorHuellas WHERE idTrabajadorHuella = @id;";
                        cmd.Parameters.AddWithValue("@id", idHuella);

                        int filas = cmd.ExecuteNonQuery();

                        if (filas > 0)
                        {
                            MessageBox.Show("Huella eliminada correctamente.", "OK",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            CargarHuellas();
                        }
                        else
                        {
                            MessageBox.Show("No se encontró la huella para eliminar.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar huella: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void txtBuscarDni_KeyUp(object sender, KeyEventArgs e)
        {
            Filtrar();
        }

        private void txtBuscarNombre_KeyUp(object sender, KeyEventArgs e)
        {
            Filtrar();
        }
    }
}