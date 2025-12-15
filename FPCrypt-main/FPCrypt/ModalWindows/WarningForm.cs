namespace FPCrypt.ModalWindows
{
    public partial class WarningForm : Form
    {
        public WarningForm(string warningMessage)
        {
            InitializeComponent();
            this.textBox1.Text = warningMessage;

            this.TopMost = true;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BringToFront();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void WarningForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
