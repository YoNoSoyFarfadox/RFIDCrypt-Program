namespace FPCrypt
{
    partial class MasterPinPersonalForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label label1;
        private TextBox txtPin;
        private Button btnOk;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            txtPin = new TextBox();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();

            label1.Text = "Ingresá tu PIN";
            label1.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.AutoSize = true;
            label1.Location = new Point(40, 20);

            txtPin.PasswordChar = '*';
            txtPin.Font = new Font("Segoe UI", 16);
            txtPin.Location = new Point(40, 70);
            txtPin.Size = new Size(260, 40);

            btnOk.Text = "Aceptar";
            btnOk.BackColor = Color.FromArgb(40, 40, 40);
            btnOk.ForeColor = Color.White;
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.Location = new Point(40, 140);
            btnOk.Size = new Size(120, 40);
            btnOk.Click += btnOk_Click;

            btnCancel.Text = "Cancelar";
            btnCancel.BackColor = Color.FromArgb(40, 40, 40);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(180, 140);
            btnCancel.Size = new Size(120, 40);
            btnCancel.Click += btnCancel_Click;

            BackColor = Color.FromArgb(80, 80, 200);
            ClientSize = new Size(340, 210);
            Controls.Add(label1);
            Controls.Add(txtPin);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PIN";
            ResumeLayout(false);
        }
    }
}
