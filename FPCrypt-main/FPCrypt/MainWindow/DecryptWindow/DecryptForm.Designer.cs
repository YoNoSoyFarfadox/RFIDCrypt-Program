namespace FPCrypt.MainWindow.DecryptWindow
{
    partial class DecryptForm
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
            button2 = new Button();
            labelError = new Label();
            btnFld = new Button();
            textPath = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // button2
            // 
            button2.BackgroundImage = RFIDCrypt.Properties.Resources.padlock_2_48;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = SystemColors.ControlDark;
            button2.Location = new Point(221, 204);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(55, 64);
            button2.TabIndex = 10;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // labelError
            // 
            labelError.AutoSize = true;
            labelError.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            labelError.ForeColor = Color.Red;
            labelError.Location = new Point(63, 172);
            labelError.Name = "labelError";
            labelError.Size = new Size(47, 23);
            labelError.TabIndex = 9;
            labelError.Text = "error";
            // 
            // btnFld
            // 
            btnFld.BackgroundImage = RFIDCrypt.Properties.Resources.report_3_24;
            btnFld.FlatAppearance.BorderSize = 0;
            btnFld.FlatStyle = FlatStyle.Flat;
            btnFld.Location = new Point(330, 131);
            btnFld.Margin = new Padding(3, 4, 3, 4);
            btnFld.Name = "btnFld";
            btnFld.Size = new Size(27, 32);
            btnFld.TabIndex = 8;
            btnFld.UseVisualStyleBackColor = true;
            btnFld.Click += btnFld_Click;
            // 
            // textPath
            // 
            textPath.Location = new Point(143, 133);
            textPath.Margin = new Padding(3, 4, 3, 4);
            textPath.Name = "textPath";
            textPath.Size = new Size(180, 27);
            textPath.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Lucida Sans", 18F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(96, 93);
            label1.Name = "label1";
            label1.Size = new Size(322, 34);
            label1.TabIndex = 6;
            label1.Text = "Seleccione el archivo";
            // 
            // DecryptForm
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
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            Name = "DecryptForm";
            Text = "DecryptForm";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Button button2;
        private Label labelError;
        private Button btnFld;
        private TextBox textPath;
        private Label label1;
    }
}