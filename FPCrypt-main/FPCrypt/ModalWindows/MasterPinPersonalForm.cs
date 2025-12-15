using System;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace FPCrypt
{
    public partial class MasterPinPersonalForm : Form
    {
        public string EnteredPin { get; private set; } = "";
        
        public MasterPinPersonalForm(string title = "Ingresá tu PIN")
        {
            InitializeComponent();
            label1.Text = title;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            EnteredPin = txtPin.Text.Trim();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            EnteredPin = "";
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
