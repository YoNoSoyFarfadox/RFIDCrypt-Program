using System;
using System.Drawing;
using System.Windows.Forms;

namespace FPCrypt.MainWindow
{
    partial class MainWindow
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnChangePort;

        private Button btnDeleteUID;
        private Button btnFingerPrint;
        private Button btnUnlock;
        private Button btnLock;
        private Button btnPassword;
        private Panel panelMenu; // ya no se usa visualmente, queda para compatibilidad
        private Label labelTitle;
        private Panel panelTitle;
        private FlowLayoutPanel flowLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel3;
        private Panel panel3;
        private Label label4;
        private Button btnMinimize;
        private Button btnClose;
        private Button btnLogout;
        private Panel slidingPanel;
        private Button btnTogglePanel;
        private Button btnLogs;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            panelMenu = new Panel();
            btnFingerPrint = new Button();
            btnDeleteUID = new Button();
            btnUnlock = new Button();
            btnLock = new Button();
            btnPassword = new Button();
            labelTitle = new Label();
            panelTitle = new Panel();
            btnTogglePanel = new Button();
            btnMinimize = new Button();
            btnClose = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            panel3 = new Panel();
            label4 = new Label();
            btnLogout = new Button();
            slidingPanel = new Panel();

            panelTitle.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            slidingPanel.SuspendLayout();
            SuspendLayout();

            // --- panelMenu (no mostrar) ---
            panelMenu.BackColor = Color.FromArgb(125, 125, 255);
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(240, 600);

            // === Botones del panel slide (configuración básica) ===
            btnPassword.FlatAppearance.BorderSize = 0;
            btnPassword.FlatStyle = FlatStyle.Flat;
            btnPassword.Font = new Font("Segoe UI", 11F);
            btnPassword.ForeColor = Color.FromArgb(125, 125, 255);
            btnPassword.BackColor = Color.FromArgb(125, 125, 255);
            btnPassword.ImageAlign = ContentAlignment.MiddleLeft;
            btnPassword.Image = RFIDCrypt.Properties.Resources.key_5_48;
            btnPassword.Padding = new Padding(18, 0, 0, 0);
            btnPassword.Text = "  Contraseña";
            btnPassword.Height = 56;
            btnPassword.Dock = DockStyle.Top;
            btnPassword.Click += btnPassword_Click;
            btnPassword.FlatAppearance.MouseOverBackColor = Color.FromArgb(112, 112, 229);
            btnPassword.FlatAppearance.MouseDownBackColor = Color.FromArgb(112, 112, 229);

            btnLock.FlatAppearance.BorderSize = 0;
            btnLock.FlatStyle = FlatStyle.Flat;
            btnLock.Font = new Font("Segoe UI", 11F);
            btnLock.ForeColor = Color.FromArgb(125, 125, 255);
            btnLock.BackColor = Color.FromArgb(125, 125, 255);
            btnLock.ImageAlign = ContentAlignment.MiddleLeft;
            btnLock.Image = RFIDCrypt.Properties.Resources.padlock_48;
            btnLock.Padding = new Padding(18, 0, 0, 0);
            btnLock.Text = "  Encriptar";
            btnLock.Height = 56;
            btnLock.Dock = DockStyle.Top;
            btnLock.Click += btnLock_Click;
            btnLock.FlatAppearance.MouseOverBackColor = Color.FromArgb(112, 112, 229);
            btnLock.FlatAppearance.MouseDownBackColor = Color.FromArgb(112, 112, 229);

            btnUnlock.FlatAppearance.BorderSize = 0;
            btnUnlock.FlatStyle = FlatStyle.Flat;
            btnUnlock.Font = new Font("Segoe UI", 11F);
            btnUnlock.ForeColor = Color.FromArgb(125, 125, 255);
            btnUnlock.BackColor = Color.FromArgb(125, 125, 255);
            btnUnlock.ImageAlign = ContentAlignment.MiddleLeft;
            btnUnlock.Image = RFIDCrypt.Properties.Resources.padlock_2_48;
            btnUnlock.Padding = new Padding(18, 0, 0, 0);
            btnUnlock.Text = "  Desencriptar";
            btnUnlock.Height = 56;
            btnUnlock.Dock = DockStyle.Top;
            btnUnlock.Click += btnUnlock_Click;
            btnUnlock.FlatAppearance.MouseOverBackColor = Color.FromArgb(112, 112, 229);
            btnUnlock.FlatAppearance.MouseDownBackColor = Color.FromArgb(112, 112, 229);

            btnDeleteUID.FlatAppearance.BorderSize = 0;
            btnDeleteUID.FlatStyle = FlatStyle.Flat;
            btnDeleteUID.Font = new Font("Segoe UI", 11F);
            btnDeleteUID.ForeColor = Color.FromArgb(125, 125, 255);
            btnDeleteUID.BackColor = Color.FromArgb(125, 125, 255);
            btnDeleteUID.ImageAlign = ContentAlignment.MiddleLeft;
            btnDeleteUID.Image = RFIDCrypt.Properties.Resources.delete_48;
            btnDeleteUID.Padding = new Padding(18, 0, 0, 0);
            btnDeleteUID.Text = "  Eliminar UID";
            btnDeleteUID.Height = 56;
            btnDeleteUID.Dock = DockStyle.Top;
            btnDeleteUID.Click += btnDeleteUID_Click;
            btnDeleteUID.FlatAppearance.MouseOverBackColor = Color.FromArgb(112, 112, 229);
            btnDeleteUID.FlatAppearance.MouseDownBackColor = Color.FromArgb(112, 112, 229);

            btnFingerPrint.FlatAppearance.BorderSize = 0;
            btnFingerPrint.FlatStyle = FlatStyle.Flat;
            btnFingerPrint.Font = new Font("Segoe UI", 11F);
            btnFingerPrint.ImageAlign = ContentAlignment.MiddleLeft;
            btnFingerPrint.Image = RFIDCrypt.Properties.Resources.agregar_tarjeta;
            btnFingerPrint.ForeColor = Color.FromArgb(125, 125, 255);
            btnFingerPrint.BackColor = Color.FromArgb(125, 125, 255);
            btnFingerPrint.Padding = new Padding(18, 0, 0, 0);
            btnFingerPrint.Text = "  Añadir UID";
            btnFingerPrint.Height = 56;
            btnFingerPrint.Dock = DockStyle.Top;
            btnFingerPrint.Click += btnFingerPrint_Click;
            btnFingerPrint.FlatAppearance.MouseOverBackColor = Color.FromArgb(112, 112, 229);
            btnFingerPrint.FlatAppearance.MouseDownBackColor = Color.FromArgb(112, 112, 229);

            // --- btnLogout ---
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11F);
            btnLogout.ImageAlign = ContentAlignment.TopLeft;
            btnLogout.Image = RFIDCrypt.Properties.Resources.cerrar_sesión;
            btnLogout.ForeColor = Color.FromArgb(220, 225, 230);
            btnLogout.Padding = new Padding(18, 0, 0, 0);
            btnLogout.Text = "    Cerrar sesión";
            btnLogout.Height = 56;
            btnLogout.Click += btnLogout_Click;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(112, 112, 229);
            btnLogout.FlatAppearance.MouseDownBackColor = Color.FromArgb(112, 112, 229);

            btnChangePort = new Button();
            btnChangePort.FlatAppearance.BorderSize = 0;
            btnChangePort.FlatStyle = FlatStyle.Flat;
            btnChangePort.Font = new Font("Segoe UI", 11F);
            btnChangePort.ForeColor = Color.FromArgb(220, 225, 230);
            btnChangePort.ImageAlign = ContentAlignment.MiddleLeft;
            btnChangePort.Image = RFIDCrypt.Properties.Resources.logo_cambiar_puerto;
            btnChangePort.Padding = new Padding(18, 0, 0, 0);
            btnChangePort.Text = "           Cambiar puerto";
            btnChangePort.Height = 56;
            btnChangePort.Dock = DockStyle.Top;
            btnChangePort.Click += btnChangePort_Click;
            btnChangePort.BringToFront();
            btnChangePort.FlatAppearance.MouseOverBackColor = Color.FromArgb(112, 112, 229);
            btnChangePort.FlatAppearance.MouseDownBackColor = Color.FromArgb(112, 112, 229);

            // --- btnTogglePanel (se crea antes de añadir al panelTitle) ---
            btnTogglePanel = new Button();
            btnTogglePanel.FlatAppearance.BorderSize = 0;
            btnTogglePanel.FlatStyle = FlatStyle.Flat;
            btnTogglePanel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnTogglePanel.ForeColor = Color.FromArgb(220, 225, 230);
            btnTogglePanel.BackColor = Color.FromArgb(125, 125, 255);
            btnTogglePanel.Text = "☰";
            btnTogglePanel.Width = 60;
            btnTogglePanel.Height = 36;
            btnTogglePanel.Dock = DockStyle.Left;
            btnTogglePanel.Click += btnTogglePanel_Click;
            btnTogglePanel.TabStop = false;

            // --- slidingPanel ---
            slidingPanel.BackColor = Color.FromArgb(125, 125, 255);
            slidingPanel.Controls.Add(btnLogout);
            slidingPanel.Controls.Add(btnLogs);
            slidingPanel.Controls.Add(btnFingerPrint);
            slidingPanel.Controls.Add(btnDeleteUID);
            slidingPanel.Controls.Add(btnUnlock);
            slidingPanel.Controls.Add(btnLock);
            slidingPanel.Controls.Add(btnPassword);
            slidingPanel.Controls.Add(btnChangePort);
            slidingPanel.Location = new Point(-200, 88); // oculto inicialmente (Left = -Width)
            slidingPanel.Size = new Size(200, 500);
            slidingPanel.Visible = true;
            slidingPanel.Dock = DockStyle.None;

            // --- labelTitle ---
            labelTitle = new Label();
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            labelTitle.Text = "RFIDCrypt";
            labelTitle.BackColor = Color.FromArgb(125, 125, 255);
            labelTitle.ForeColor = Color.FromArgb(125, 125, 255);
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            labelTitle.AutoSize = false;

            // --- panelTitle ---
            panelTitle.BackColor = Color.FromArgb(125, 125, 125);
            panelTitle.Controls.Add(labelTitle);
            panelTitle.Controls.Add(btnTogglePanel); // agregar toggle al panelTitle
            panelTitle.Dock = DockStyle.Top;
            panelTitle.Size = new Size(800, 88);

            // 
            // btnLogs
            // 
            this.btnLogs = new System.Windows.Forms.Button();
            this.btnLogs.FlatAppearance.BorderSize = 0;
            this.btnLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogs.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnLogs.ForeColor = System.Drawing.Color.FromArgb(125, 125, 255);
            this.btnLogs.Image = RFIDCrypt.Properties.Resources.logo_historial;
            this.btnLogs.ImageAlign = ContentAlignment.MiddleLeft;
            this.btnLogs.Padding = new Padding(18, 0, 0, 0);
            this.btnLogs.Text = "  Historial";
            this.btnLogs.Height = 56;
            this.btnLogs.Dock = DockStyle.Top;
            this.btnLogs.Click += new System.EventHandler(this.btnLogs_Click);
            this.btnLogs.FlatAppearance.MouseOverBackColor = Color.FromArgb(112, 112, 229);
            this.btnLogs.FlatAppearance.MouseDownBackColor = Color.FromArgb(112, 112, 229);

            this.slidingPanel.Controls.Add(this.btnLogs);

            // asegurar que el toggle quede arriba dentro del panelTitle
            panelTitle.Controls.SetChildIndex(btnTogglePanel, 0);
            btnTogglePanel.BringToFront();

            // --- flowLayoutPanel ---
            flowLayoutPanel1 = new FlowLayoutPanel();
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.FromArgb(125, 125, 255);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Padding = new Padding(20, 120, 20, 20);

            // --- tableLayoutPanel3 / panel3 / label4 (opcionales) ---
            tableLayoutPanel3 = new TableLayoutPanel();
            tableLayoutPanel3.BackColor = Color.FromArgb(24, 28, 34);
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(200, 120);
            panel3 = new Panel();
            panel3.BackgroundImage = RFIDCrypt.Properties.Resources.icons8_touch_id_100;
            panel3.BackgroundImageLayout = ImageLayout.Center;
            panel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Controls.Add(panel3, 0, 0);

            label4 = new Label();
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.ForeColor = Color.FromArgb(220, 225, 230);
            label4.Text = "Huella 1";

            // --- MainWindow ---
            ClientSize = new Size(991, 545);
            Controls.Add(flowLayoutPanel1);    // contenido al fondo
            Controls.Add(slidingPanel);        // sliding panel encima del contenido
            Controls.Add(panelTitle);          // title bar arriba de todo
            Name = "MainWindow";

            // --- FORCE Z-ORDER CORRECTO ---
            this.Controls.SetChildIndex(panelTitle, 0);      // title bar en la capa superior
            this.Controls.SetChildIndex(slidingPanel, 1);    // sliding panel debajo del título
            this.Controls.SetChildIndex(flowLayoutPanel1, 2); // contenido al fondo

            // Ajustes iniciales del slidingPanel según tamaño actual
            slidingPanel.Top = panelTitle.Height;
            slidingPanel.Height = Math.Max(0, this.ClientSize.Height - panelTitle.Height);
            slidingPanel.BringToFront();
            btnTogglePanel.BringToFront();

            panelTitle.ResumeLayout(false);
            panelTitle.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            slidingPanel.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion
    }
}
