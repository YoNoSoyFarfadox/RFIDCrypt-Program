using RFIDCrypt.Database;
using System;
using System.Windows.Forms;

namespace FPCrypt.MainWindow.AddFingerPrintWindow
{
    public partial class AddFingerpirntForm : Form
    {
        private MainWindow mainForm;

        public AddFingerpirntForm(MainWindow mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            label2.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label2.Text = "";

            var pinForm = new FPCrypt.MasterPinPersonalForm();
            if (pinForm.ShowDialog() != DialogResult.OK)
            {
                label2.Text = "Operación cancelada.";
                return;
            }

            string enteredPin = pinForm.EnteredPin;

            var dbCheck = new SQLiteManager("RFIDCrypt.db");
            if (!dbCheck.ValidateUserPin(AppSession.UserId, enteredPin))
            {
                label2.Text = "PIN Maestro incorrecto";
                return;
            }

            if (string.IsNullOrEmpty(this.textBox1.Text))
            {
                label2.Text = "El nombre de la tarjeta o llavero no puede estar vacío";
                return;
            }

            var fingerprintManager = FPCrypt.FingerprintManager.getInstance();

            if (!fingerprintManager.isPickable(this.textBox1.Text))
            {
                label2.Text = "El nombre ya fue usado";
                return;
            }

            Cursor = Cursors.WaitCursor;

            try
            {
                string uid = ArduinoCom.readFingerPrint();

                if (fingerprintManager.existsUID(uid))
                {
                    label2.Text = "Esta tarjeta o llavero ya fue registrado";
                }
                else
                {
                    // Crear objeto fingerprint con el userId actual
                    var fp = new FPCrypt.Fingerprint(textBox1.Text, uid, mainForm.UserId);

                    // Guardar en memoria
                    fingerprintManager.addFP(fp);

                    // Persistir en DB
                    var db = new RFIDCrypt.Database.SQLiteManager("RFIDCrypt.db");
                    if (!db.AssignRfidToUser(uid, mainForm.UserId, textBox1.Text, out var err))
                    {
                        label2.Text = "Error guardando en DB: " + err;
                        // revertir memoria
                        fingerprintManager.deleteByUID(uid);
                    }
                    else
                    {
                        // Recargar UI
                        mainForm.loadFingerprints();
                        WindowsUtils.WindowsUtils.changeView(this, new ModalWindows.InfoForm("Se registró correctamente"));
                    }
                }
            }
            catch (Exception ex)
            {
                label2.Text = ex.Message;
            }

            Cursor = Cursors.Arrow;
        }

        private void AddFingerpirntForm_Load(object sender, EventArgs e)
        {
            // Opcional: inicializaciones al cargar
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
