using ClosedXML.Excel;
using RFIDCrypt.Database;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace FPCrypt
{
    public partial class RegisterForm : Form
    {
        private SQLiteManager db;

        public RegisterForm()
        {
            InitializeComponent();
            db = new SQLiteManager("RFIDCrypt.db");

            CargarDatosDesdeExcel();
        }

        /// <summary>
        /// CARGA SECTOR Y ROL DESDE EL EXCEL (col A = Sector, col B = Rol)
        /// </summary>
        private void CargarDatosDesdeExcel()
        {
            try
            {
                string excelPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DatosEmpresa.xlsx");

                if (!File.Exists(excelPath))
                {
                    MessageBox.Show(
                        "No se encontró el archivo DatosEmpresa.xlsx.\n" +
                        "Asegurate de colocarlo en la misma carpeta del programa.",
                        "Archivo no encontrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                using var wb = new XLWorkbook(excelPath);
                var ws = wb.Worksheet(1);

                var used = ws.RangeUsed();

                if (used == null)
                {
                    MessageBox.Show("El archivo Excel está vacío.", "Datos inexistentes");
                    return;
                }

                HashSet<string> sectores = new();
                HashSet<string> roles = new();

                int firstRow = used.RangeAddress.FirstAddress.RowNumber + 1;
                int lastRow = used.RangeAddress.LastAddress.RowNumber;

                for (int i = firstRow; i <= lastRow; i++)
                {
                    string sector = ws.Cell(i, 1).GetString().Trim();
                    string rol = ws.Cell(i, 2).GetString().Trim();

                    if (!string.IsNullOrWhiteSpace(sector))
                        sectores.Add(sector);

                    if (!string.IsNullOrWhiteSpace(rol))
                        roles.Add(rol);
                }

                // Relleno de combos
                SectorCombo.Items.Clear();
                RolCombo.Items.Clear();

                SectorCombo.Items.Add("-- Selecciona un sector --");
                RolCombo.Items.Add("-- Selecciona un rol --");

                SectorCombo.Items.AddRange(sectores.ToArray());
                RolCombo.Items.AddRange(roles.ToArray());

                SectorCombo.SelectedIndex = 0;
                RolCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hubo un problema al leer el archivo Excel:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            string user = UserName.Text.Trim();
            string pass = Password.Text.Trim();
            string sector = SectorCombo.SelectedItem?.ToString() ?? "";
            string role = RolCombo.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Usuario y contraseña obligatorios.");
                return;

            }
            else if (pass.Length < 4)
            {
                MessageBox.Show("La contraseña tiene que tener por lo menos 4 caracteres");
                return;
            }

            if (SectorCombo.SelectedIndex <= 0)
            {
                MessageBox.Show("Selecciona un sector.");
                return;
            }

            if (RolCombo.SelectedIndex <= 0)
            {
                MessageBox.Show("Selecciona un rol.");
                return;
            }

            // === 1) Pedir PIN PERSONAL al registrarse ===
            var pinForm = new MasterPinPersonalForm("Ingresá tu PIN personal");
            if (pinForm.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show("Registro cancelado: no ingresaste PIN personal.");
                return;

            }

            string pin1 = pinForm.EnteredPin;

            // Confirmar
            var pinForm2 = new MasterPinPersonalForm("Confirmá tu PIN personal");
            if (pinForm2.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show("Registro cancelado: no confirmaste el PIN.");
                return;
            } 
            else if (pin1.Length < 4)
            {
                MessageBox.Show("El PIN personal debe tener al menos 4 dígitos.");
                return;
            }

                string pin2 = pinForm2.EnteredPin;

            if (pin1 != pin2)
            {
                MessageBox.Show("Los PIN no coinciden.");
                return;
            }
            else if (!Regex.IsMatch(pin1, @"^\d+$"))
            {
                MessageBox.Show("El PIN personal debe contener solo dígitos.");
                return;
            }

            // === 2) Validar que no exista otro usuario con ese PIN (por fingerprint determinista) ===
            if (db.DoesUserPinExist(pin1))
            {
                MessageBox.Show("Ese PIN ya está registrado por otro usuario. Elegí uno diferente.");
                return;
            }

            // === 3) Obtener masterKey del sistema (si tu flujo requiere una masterKey global) ===
            // Si usás otro flujo, adaptá acá. Yo asumo que la masterKey del sistema ya existe y la obtenés así:
            byte[] masterKey = SQLiteManager.DeriveMasterKeyFromPIN("DEFAULT_SYSTEM_PIN");
            // <-- REEMPLAZÁ con la forma que uses para obtener la masterKey del sistema.
            // Si no querés master global, podés pasar un random o Array.Empty<byte>() y ajustar la lógica.

            // === 4) Registrar usuario con PIN personal incluido ===
            if (db.Register(user, pass, sector, role, out string? error, masterKey, pin1))
            {
                MessageBox.Show("Registro exitoso.");
                new AuthForm().Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(error ?? "Error al registrar usuario.");
            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            var menu = new AuthForm();
            menu.Show();
            this.Hide();
        }
    }
}
