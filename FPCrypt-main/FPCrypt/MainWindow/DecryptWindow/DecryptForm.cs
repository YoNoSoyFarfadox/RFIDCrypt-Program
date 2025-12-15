using RFIDCrypt.Database;
using System;
using System.Windows.Forms;

namespace FPCrypt.MainWindow.DecryptWindow
{
    public partial class DecryptForm : Form
    {
        private int userId;
        private byte[] userKey;
        private byte[] masterKey;

        public DecryptForm(int userId, byte[] userKey, byte[] masterKey)
        {
            InitializeComponent();
            labelError.Text = "";

            this.userId = userId;
            this.userKey = userKey ?? Array.Empty<byte>();
            this.masterKey = masterKey ?? Array.Empty<byte>();
        }

        private void btnFld_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "FPCrypt files (*.fpc)|*.fpc";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                textPath.Text = ofd.FileName;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            labelError.Text = "";
            if (string.IsNullOrEmpty(textPath.Text))
            {
                labelError.Text = "La ruta del archivo no puede estar vacía";
                return;
            }

            var pinForm = new MasterPinPersonalForm();

            if (pinForm.ShowDialog() != DialogResult.OK)
            {
                labelError.Text = "Operación cancelada";
            }

            string enteredPin = pinForm.EnteredPin;

            var db = new SQLiteManager("RFIDCrypt.db");
            if (!db.ValidateUserPin(AppSession.UserId, enteredPin))
            {
                labelError.Text = "PIN Maestro incorrecto";
                return;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                var fingerprintManager = FingerprintManager.getInstance();

                // Leemos la UID del lector
                string uid = ArduinoCom.readFingerPrint();

                if (!fingerprintManager.isPresent(uid))
                {
                    labelError.Text = "No hay una tarjeta o llavero registrado";
                    return;
                }

                // Usamos userKey para desencriptar
                cryptoUtils.CipherTool.GetInstance().DecryptFile(textPath.Text, uid, userKey, masterKey);

                WindowsUtils.WindowsUtils.changeView(this, new ModalWindows.InfoForm("El archivo fue desencriptado correctamente"));

                try
                {
                    string fileName = Path.GetFileName(textPath.Text); // o Path.GetFileName(inputPath) según quieras
                    db.LogFileAction(fileName, AppSession.UserName, AppSession.Sector, "Decrypt");
                }
                catch
                {
                    // ignorar fallo de logging
                }

            }
            catch (Exception ex)
            {
                labelError.Text = ex.Message;
            }
            finally
            {
                Cursor = Cursors.Arrow;
            }
        }
    }
}
