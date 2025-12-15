using RFIDCrypt.Database;

namespace FPCrypt
{
    public partial class LogInForm : Form
    {
        private SQLiteManager db;

        public LogInForm()
        {
            InitializeComponent();
            db = new SQLiteManager("RFIDCrypt.db");
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string username = UserName.Text.Trim();
            string password = PasswordTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Completá usuario y contraseña.");
                return;
            } 
            else if (password.Length < 4)
            {
                MessageBox.Show("La contraseña debe tener al menos 4 caracteres.");
            }

            // 1) LOGIN usuario + pass (sin master PIN)
            if (!db.LoginAndGetUserKey(username, password,
                out int userId, out string? sector, out string? role, out byte[]? userKey, masterKey: Array.Empty<byte>()))
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
                return;
            }

            // 2) Pedir PIN PERSONAL
            var pinForm = new MasterPinPersonalForm("Ingresá tu PIN personal");
            if (pinForm.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show("Login cancelado.");
                return;
            }

            if (!db.ValidateUserPin(userId, pinForm.EnteredPin))
            {
                MessageBox.Show("PIN incorrecto.");
                return;
            }

            // 3) Obtener la clave maestra del sistema
            byte[] masterKey = db.GetSystemMasterKey();

            // 4) Entrar al sistema
            var main = new FPCrypt.MainWindow.MainWindow(
                userId, username, sector ?? "", role ?? "", userKey!, masterKey);

            main.Show();
            this.Hide();
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            var menu = new AuthForm();
            this.Hide();
            menu.Show();
        }
    }
}
