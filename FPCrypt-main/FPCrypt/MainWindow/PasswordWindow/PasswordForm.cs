using RFIDCrypt.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FPCrypt.MainWindow.PasswordWindow
{
    public partial class PasswordForm : Form
    {
        private int CurrentUserId;

        public PasswordForm(int userId)
        {
            InitializeComponent();
            CurrentUserId = userId;
            errorLabel1.Text = "";
            errorLabel2.Text = "";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string? error1 = WindowsUtils.WindowsUtils.detectErrors(oldPasswordText.Text);
            string? error2 = WindowsUtils.WindowsUtils.detectErrors(newPasswordText.Text);
            errorLabel1.Text = error1;
            errorLabel2.Text = error2;

            if (error1 == null && error2 == null)
            {
                var db = new SQLiteManager("RFIDCrypt.db");

                if (!db.ChangeUserPassword(CurrentUserId, oldPasswordText.Text, newPasswordText.Text, out string? dbError))
                {
                    errorLabel1.Text = dbError;
                }
                else
                {
                    var infoForm = new ModalWindows.InfoForm("Contraseña actualizada con éxito");
                    WindowsUtils.WindowsUtils.changeView(this, infoForm);
                }
            }
        }
    }
}
