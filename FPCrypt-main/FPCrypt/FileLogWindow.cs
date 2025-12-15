using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;

namespace FPCrypt
{
    public partial class FileLogWindow : Form
    {
        private readonly string userName;
        private readonly string sector;
        private readonly string role;

        public FileLogWindow(string userName, string sector, string role)
        {
            InitializeComponent();
            this.userName = userName ?? "";
            this.sector = sector ?? "";
            this.role = role ?? "";
            LoadLogs();
        }

        private void LoadLogs()
        {
            try
            {
                using var conn = new SqliteConnection($"Data Source=RFIDCrypt.db");
                conn.Open();

                string query = "";

                if (role.ToLower() == "admin" || role.ToLower() == "jefe")
                {
                    query = "SELECT fileName AS 'Archivo', userName AS 'Usuario', sector AS 'Sector', action AS 'Acción', timestamp AS 'Fecha' FROM file_logs ORDER BY timestamp DESC";
                }
                else
                {
                    query = "SELECT fileName AS 'Archivo', userName AS 'Usuario', sector AS 'Sector', action AS 'Acción', timestamp AS 'Fecha' FROM file_logs WHERE sector = $sec ORDER BY timestamp DESC";
                }

                using var cmd = new SqliteCommand(query, conn);

                if (!(role.ToLower() == "admin" || role.ToLower() == "jefe"))
                {
                    cmd.Parameters.AddWithValue("$sec", sector);
                }

                DataTable dt = new DataTable();
                using (var reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                
                    if (dt.Columns.Contains("Fecha"))
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            if (DateTime.TryParse(row["Fecha"]?.ToString(), out DateTime parsed))
                            {
                                row["Fecha"] = parsed.ToString("dd/MM/yyyy HH:mm:ss");
                            }
                        }
                    }
                }

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar logs: " + ex.Message);
            }
        }
    }
}
