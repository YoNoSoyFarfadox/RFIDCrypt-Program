namespace FPCrypt
{
    partial class AuthForm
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
            LogInButton = new Button();
            RegisterButton = new Button();
            TitleLabel = new Label();
            SuspendLayout();
            // 
            // LogInButton
            // 
            LogInButton.BackColor = Color.FromArgb(32, 32, 32);
            LogInButton.ForeColor = Color.White;
            LogInButton.FlatStyle = FlatStyle.Flat;
            LogInButton.Location = new Point(150, 150);
            LogInButton.Size = new Size(200, 40);
            LogInButton.Text = "Iniciar Sesión";
            LogInButton.Click += LogInButton_Click;
            // 
            // RegisterButton
            // 
            RegisterButton.BackColor = Color.FromArgb(32, 32, 32);
            RegisterButton.ForeColor = Color.White;
            RegisterButton.FlatStyle = FlatStyle.Flat;
            RegisterButton.Location = new Point(150, 210);
            RegisterButton.Size = new Size(200, 40);
            RegisterButton.Text = "Registrarse";
            RegisterButton.Click += RegisterButton_Click;
            // 
            // TitleLabel
            // 
            TitleLabel.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            TitleLabel.ForeColor = Color.White;
            TitleLabel.Location = new Point(80, 40);
            TitleLabel.Size = new Size(350, 70);
            TitleLabel.Text = "RFIDCrypt";
            TitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // AuthForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(125, 125, 255);
            ClientSize = new Size(500, 350);
            Controls.Add(TitleLabel);
            Controls.Add(LogInButton);
            Controls.Add(RegisterButton);
            Name = "AuthForm";
            Text = "RFIDCrypt - Inicio";
            ResumeLayout(false);
        }

        #endregion

        private Button LogInButton;
        private Button RegisterButton;
        private Label TitleLabel;
    }
}
