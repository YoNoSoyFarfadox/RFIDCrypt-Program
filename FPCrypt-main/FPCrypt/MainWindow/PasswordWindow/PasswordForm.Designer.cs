namespace FPCrypt.MainWindow.PasswordWindow
{
    partial class PasswordForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            oldPasswordText = new TextBox();
            newPasswordText = new TextBox();
            button1 = new Button();
            errorLabel1 = new Label();
            errorLabel2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Sans", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(201, 73);
            label1.Name = "label1";
            label1.Size = new Size(258, 34);
            label1.TabIndex = 0;
            label1.Text = "Vieja contraseña";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Lucida Sans", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label2.ForeColor = Color.White;
            label2.Location = new Point(189, 211);
            label2.Name = "label2";
            label2.Size = new Size(280, 34);
            label2.TabIndex = 1;
            label2.Text = "Nueva contraseña";
            label2.Click += label2_Click;
            // 
            // oldPasswordText
            // 
            oldPasswordText.Location = new Point(227, 121);
            oldPasswordText.Margin = new Padding(3, 4, 3, 4);
            oldPasswordText.Name = "oldPasswordText";
            oldPasswordText.PasswordChar = '*';
            oldPasswordText.PlaceholderText = "Vieja contraseña";
            oldPasswordText.Size = new Size(201, 27);
            oldPasswordText.TabIndex = 2;
            oldPasswordText.UseSystemPasswordChar = true;
            // 
            // newPasswordText
            // 
            newPasswordText.Location = new Point(227, 258);
            newPasswordText.Margin = new Padding(3, 4, 3, 4);
            newPasswordText.Name = "newPasswordText";
            newPasswordText.PasswordChar = '*';
            newPasswordText.PlaceholderText = "New password";
            newPasswordText.Size = new Size(201, 27);
            newPasswordText.TabIndex = 3;
            newPasswordText.UseSystemPasswordChar = true;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(32, 32, 32);
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(246, 366);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(161, 31);
            button1.TabIndex = 4;
            button1.Text = "Cambiar contraseña";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // errorLabel1
            // 
            errorLabel1.AutoSize = true;
            errorLabel1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            errorLabel1.ForeColor = Color.Red;
            errorLabel1.Location = new Point(227, 155);
            errorLabel1.Name = "errorLabel1";
            errorLabel1.Size = new Size(71, 28);
            errorLabel1.TabIndex = 5;
            errorLabel1.Text = "error 1";
            // 
            // errorLabel2
            // 
            errorLabel2.AutoSize = true;
            errorLabel2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            errorLabel2.ForeColor = Color.Red;
            errorLabel2.Location = new Point(227, 293);
            errorLabel2.Name = "errorLabel2";
            errorLabel2.Size = new Size(71, 28);
            errorLabel2.TabIndex = 6;
            errorLabel2.Text = "error 2";
            // 
            // PasswordForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(80, 80, 200);
            ClientSize = new Size(678, 469);
            Controls.Add(errorLabel2);
            Controls.Add(errorLabel1);
            Controls.Add(button1);
            Controls.Add(newPasswordText);
            Controls.Add(oldPasswordText);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            Name = "PasswordForm";
            Text = "PasswordForm";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox oldPasswordText;
        private TextBox newPasswordText;
        private Button button1;
        private Label errorLabel1;
        private Label errorLabel2;
    }
}