using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FPCrypt.ModalWindows
{
    public partial class InfoForm : Form
    {
        public InfoForm(string message)
        {
            InitializeComponent();
            infoLabel.Text = message;

            this.TopMost = true;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BringToFront();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void InfoForm_Load(object sender, EventArgs e)
        {

        }

        private void btnInfo_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
