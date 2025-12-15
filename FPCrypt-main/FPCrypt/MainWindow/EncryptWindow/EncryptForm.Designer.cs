namespace FPCrypt.MainWindow.EncryptWindow
{
    partial class EncryptForm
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
            textPath = new TextBox();
            btnFld = new Button();
            labelError = new Label();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Sans", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(102, 111);
            label1.Name = "label1";
            label1.Size = new Size(322, 34);
            label1.TabIndex = 0;
            label1.Text = "Seleccione el archivo";
            // 
            // textPath
            // 
            textPath.Location = new Point(160, 152);
            textPath.Margin = new Padding(3, 4, 3, 4);
            textPath.Name = "textPath";
            textPath.Size = new Size(180, 27);
            textPath.TabIndex = 1;
            // 
            // btnFld
            // 
            btnFld.BackgroundImage = RFIDCrypt.Properties.Resources.report_3_24;
            btnFld.FlatAppearance.BorderSize = 0;
            btnFld.FlatStyle = FlatStyle.Flat;
            btnFld.Location = new Point(347, 149);
            btnFld.Margin = new Padding(3, 4, 3, 4);
            btnFld.Name = "btnFld";
            btnFld.Size = new Size(27, 32);
            btnFld.TabIndex = 2;
            btnFld.UseVisualStyleBackColor = true;
            btnFld.Click += btnFld_Click;
            // 
            // labelError
            // 
            labelError.AutoSize = true;
            labelError.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            labelError.ForeColor = Color.Red;
            labelError.Location = new Point(65, 188);
            labelError.Name = "labelError";
            labelError.Size = new Size(47, 23);
            labelError.TabIndex = 3;
            labelError.Text = "error";
            // 
            // button2
            // 
            button2.BackgroundImage = RFIDCrypt.Properties.Resources.padlock_48;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = SystemColors.ControlDark;
            button2.Location = new Point(238, 223);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(55, 64);
            button2.TabIndex = 5;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // EncryptForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(80, 80, 200);
            ClientSize = new Size(502, 360);
            Controls.Add(button2);
            Controls.Add(labelError);
            Controls.Add(btnFld);
            Controls.Add(textPath);
            Controls.Add(label1);
            ForeColor = SystemColors.ControlDarkDark;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            Name = "EncryptForm";
            Text = "EncryptForm";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label label1;
        private TextBox textPath;
        private Button btnFld;
        private Label labelError;
        private Button button2;
    }
}