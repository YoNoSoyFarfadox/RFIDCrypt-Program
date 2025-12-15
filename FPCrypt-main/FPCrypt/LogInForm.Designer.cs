using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace FPCrypt
{
    partial class LogInForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            UserName = new TextBox();
            PasswordTextBox = new TextBox();
            LoginButton = new Button();
            BackButton = new Button();
            Title = new Label();
            SuspendLayout();
            // 
            // UserName
            // 
            UserName.Location = new Point(140, 120);
            UserName.Size = new Size(200, 23);
            UserName.PlaceholderText = "Usuario";
            // 
            // PasswordTextBox
            // 
            PasswordTextBox.Location = new Point(140, 160);
            PasswordTextBox.Size = new Size(200, 23);
            PasswordTextBox.PasswordChar = '*';
            PasswordTextBox.PlaceholderText = "Contraseña";
            // 
            // LoginButton
            // 
            LoginButton.BackColor = Color.FromArgb(32, 32, 32);
            LoginButton.ForeColor = Color.White;
            LoginButton.FlatStyle = FlatStyle.Flat;
            LoginButton.Location = new Point(140, 210);
            LoginButton.Size = new Size(200, 35);
            LoginButton.Text = "Iniciar Sesión";
            LoginButton.Click += LoginButton_Click;
            // 
            // BackButton
            // 
            BackButton.BackColor = Color.FromArgb(32, 32, 32);
            BackButton.ForeColor = Color.White;
            BackButton.FlatStyle = FlatStyle.Flat;
            BackButton.Location = new Point(140, 260);
            BackButton.Size = new Size(200, 35);
            BackButton.Text = "Volver";
            BackButton.Click += BackButton_Click;
            // 
            // Title
            // 
            Title.Text = "Iniciar Sesión";
            Title.Font = new System.Drawing.Font("Segoe UI", 20F, FontStyle.Bold);
            Title.ForeColor = Color.White;
            Title.Location = new Point(140, 40);
            Title.Size = new Size(200, 50);
            Title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LogInForm
            // 
            BackColor = Color.FromArgb(125, 125, 255);
            ClientSize = new Size(500, 350);
            Controls.Add(UserName);
            Controls.Add(PasswordTextBox);
            Controls.Add(LoginButton);
            Controls.Add(BackButton);
            Controls.Add(Title);
            Name = "LogInForm";
            Text = "RFIDCrypt - Iniciar Sesión";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox UserName;
        private TextBox PasswordTextBox;
        private Button LoginButton;
        private Button BackButton;
        private Label Title;
    }
}
