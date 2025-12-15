namespace FPCrypt.MainWindow
{
    partial class ListFingerprintItem
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>

        private void InitializeComponent()
        {
            labelFP = new Label();
            editNameButton = new PictureBox();
            tarjetaPicture = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)editNameButton).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tarjetaPicture).BeginInit();
            SuspendLayout();
            // 
            // labelFP
            // 
            labelFP.AutoSize = true;
            labelFP.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            labelFP.ForeColor = Color.White;
            labelFP.Location = new Point(3, 96);
            labelFP.Name = "labelFP";
            labelFP.Size = new Size(56, 16);
            labelFP.TabIndex = 2;
            labelFP.Text = "Tarjeta 1";
            labelFP.Click += labelFP_Click;
            // 
            // editNameButton
            // 
            editNameButton.Image = RFIDCrypt.Properties.Resources.edit_2_48;
            editNameButton.Location = new Point(79, 114);
            editNameButton.Name = "editNameButton";
            editNameButton.Size = new Size(24, 23);
            editNameButton.SizeMode = PictureBoxSizeMode.StretchImage;
            editNameButton.TabIndex = 4;
            editNameButton.TabStop = false;
            editNameButton.Click += editNameButton_Click;
            // 
            // tarjetaPicture
            // 
            tarjetaPicture.Image = RFIDCrypt.Properties.Resources.tarjeta;
            tarjetaPicture.Location = new Point(0, 0);
            tarjetaPicture.Name = "tarjetaPicture";
            tarjetaPicture.Size = new Size(106, 93);
            tarjetaPicture.SizeMode = PictureBoxSizeMode.StretchImage;
            tarjetaPicture.TabIndex = 5;
            tarjetaPicture.TabStop = false;
            tarjetaPicture.Click += tarjetaPicture_Click;
            // 
            // ListFingerprintItem
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            Controls.Add(editNameButton);
            Controls.Add(labelFP);
            Controls.Add(tarjetaPicture);
            Name = "ListFingerprintItem";
            Size = new Size(106, 140);
            Load += ListFingerprintItem_Load;
            ((System.ComponentModel.ISupportInitialize)editNameButton).EndInit();
            ((System.ComponentModel.ISupportInitialize)tarjetaPicture).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private Label labelFP;
        private PictureBox editNameButton;
        private PictureBox tarjetaPicture;
    }
}
