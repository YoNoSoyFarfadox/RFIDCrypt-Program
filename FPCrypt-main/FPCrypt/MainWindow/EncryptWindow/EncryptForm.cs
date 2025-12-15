using RFIDCrypt.Database;
using System;
using System.Windows.Forms;

namespace FPCrypt.MainWindow.EncryptWindow
{
    public partial class EncryptForm : Form
    {
        private int userId;
        private byte[] userKey;
        private byte[] masterKey;

        public EncryptForm(int userId, byte[] userKey, byte[] masterKey)
        {
            InitializeComponent();
            this.labelError.Text = "";

            this.userId = userId;
            this.userKey = userKey ?? Array.Empty<byte>();
            this.masterKey = masterKey ?? Array.Empty<byte>();
        }

        private void btnFld_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "All files (*.*)|*.*";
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

                // Llamamos al CipherTool con la userKey (clave real del usuario)
                cryptoUtils.CipherTool.GetInstance().EncryptFile(textPath.Text, uid, userKey, masterKey);

                WindowsUtils.WindowsUtils.changeView(this, new ModalWindows.InfoForm("El archivo fue encriptado correctamente"));

                try
                {
                    // encriptación completada
                    var db = new SQLiteManager("RFIDCrypt.db");
                    string fileName = Path.GetFileName(textPath.Text);
                    db.LogFileAction(fileName, AppSession.UserName, AppSession.Sector, "Encrypt");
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
