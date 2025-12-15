using System.Windows.Forms;
using System.Drawing;

namespace FPCrypt
{
    partial class RegisterForm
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

        private void InitializeComponent()
        {
            UserName = new TextBox();
            Password = new TextBox();
            SectorCombo = new ComboBox();
            RolCombo = new ComboBox();
            RegisterButton = new Button();
            BackButton = new Button();
            Title = new Label();
            SuspendLayout();
            // 
            // UserName
            // 
            UserName.Location = new Point(32, 98);
            UserName.Name = "UserName";
            UserName.PlaceholderText = "Usuario";
            UserName.Size = new Size(200, 23);
            UserName.TabIndex = 1;
            // 
            // Password
            // 
            Password.Location = new Point(261, 98);
            Password.Name = "Password";
            Password.PasswordChar = '*';
            Password.PlaceholderText = "Contraseña";
            Password.Size = new Size(200, 23);
            Password.TabIndex = 2;
            // 
            // SectorCombo
            // 
            SectorCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            SectorCombo.Location = new Point(32, 165);
            SectorCombo.Name = "SectorCombo";
            SectorCombo.Size = new Size(200, 23);
            SectorCombo.TabIndex = 3;
            // 
            // RolCombo
            // 
            RolCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            RolCombo.Location = new Point(261, 165);
            RolCombo.Name = "RolCombo";
            RolCombo.Size = new Size(200, 23);
            RolCombo.TabIndex = 4;
            // 
            // RegisterButton
            // 
            RegisterButton.BackColor = Color.FromArgb(32, 32, 32);
            RegisterButton.FlatStyle = FlatStyle.Flat;
            RegisterButton.ForeColor = Color.White;
            RegisterButton.Location = new Point(140, 223);
            RegisterButton.Name = "RegisterButton";
            RegisterButton.Size = new Size(200, 35);
            RegisterButton.TabIndex = 5;
            RegisterButton.Text = "Registrar";
            RegisterButton.UseVisualStyleBackColor = false;
            RegisterButton.Click += RegisterButton_Click;
            // 
            // BackButton
            // 
            BackButton.BackColor = Color.FromArgb(32, 32, 32);
            BackButton.FlatStyle = FlatStyle.Flat;
            BackButton.ForeColor = Color.White;
            BackButton.Location = new Point(140, 282);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(200, 35);
            BackButton.TabIndex = 6;
            BackButton.Text = "Volver";
            BackButton.UseVisualStyleBackColor = false;
            BackButton.Click += BackButton_Click;
            // 
            // Title
            // 
            Title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            Title.ForeColor = Color.White;
            Title.Location = new Point(140, 30);
            Title.Name = "Title";
            Title.Size = new Size(200, 50);
            Title.TabIndex = 0;
            Title.Text = "Registro";
            Title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RegisterForm
            // 
            BackColor = Color.FromArgb(125, 125, 255);
            ClientSize = new Size(500, 370);
            Controls.Add(Title);
            Controls.Add(UserName);
            Controls.Add(Password);
            Controls.Add(SectorCombo);
            Controls.Add(RolCombo);
            Controls.Add(RegisterButton);
            Controls.Add(BackButton);
            Name = "RegisterForm";
            Text = "RFIDCrypt - Registro";
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox UserName;
        private TextBox Password;
        private ComboBox SectorCombo;
        private ComboBox RolCombo;
        private Button RegisterButton;
        private Button BackButton;
        private Label Title;
    }
}
