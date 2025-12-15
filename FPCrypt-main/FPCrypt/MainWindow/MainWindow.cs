using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FPCrypt.Permissions;
using System.Diagnostics;

namespace FPCrypt.MainWindow
{
    public partial class MainWindow : Form
    {
        private FingerprintManager fingerprintManager;

        // permisos JSON (debe existir UserRules.cs en el proyecto)
        private Permissions.UserRules userRules;

        // usuario / claves actuales
        private int userId;
        private string userName = "";
        private string sector = "";
        private string role = "";
        private byte[] userKey = Array.Empty<byte>();
        private byte[] masterKey = Array.Empty<byte>();

        // arrastre de ventana
        private bool dragging = false;
        private Point dragCursorPoint;
        private Point dragFormPoint;

        // Cerrar sesión
        private bool _loggingOut = false;

        // panel lateral
        private bool panelAbierto = false;

        public int UserId => this.userId;

        private ToolTip tooltip;

        public MainWindow()
        {
            InitializeComponent();

            // --- FIX inicial en runtime para evitar instancias duplicadas / handlers perdidos ---
            try
            {
                // asegurar handler del toggle y que el botón esté arriba
                if (btnTogglePanel != null)
                {
                    // evitar múltiples suscripciones
                    btnTogglePanel.Click -= btnTogglePanel_Click;
                    btnTogglePanel.Click += btnTogglePanel_Click;
                    btnTogglePanel.Enabled = true;
                    btnTogglePanel.BringToFront();
                }

                // posición correcta del sliding panel una vez que el layout ya existe
                if (slidingPanel != null && panelTitle != null)
                {
                    slidingPanel.Width = slidingPanel.Width <= 0 ? 200 : slidingPanel.Width;
                    slidingPanel.Left = -Math.Abs(slidingPanel.Width);               // fuera de pantalla
                    slidingPanel.Top = panelTitle.Height;                 // debajo del title bar
                    slidingPanel.Height = Math.Max(0, this.ClientSize.Height - panelTitle.Height);
                    slidingPanel.Visible = true;                          // siempre visible fuera de pantalla
                    slidingPanel.BringToFront();
                }

                // forzar Z-order por las dudas
                this.Controls.SetChildIndex(panelTitle, 0);
                this.Controls.SetChildIndex(slidingPanel, 1);
                this.Controls.SetChildIndex(flowLayoutPanel1, 2);
            }
            catch
            {
                // no romper en constructor
            }

            if (btnLogs != null)
            {
                btnLogs.Click -= btnLogs_Click;
                btnLogs.Click += btnLogs_Click;
                ConfigureButton(btnLogs);
            }

            this.Load += MainWindow_Load;

            // apariencia inicial (por si acaso)
            ApplyStyling();
        }

        // Constructor que recibe info de login — respetamos tu firma original y cargamos reglas
        public MainWindow(int userId, string userName, string sector, string role, byte[] userKey, byte[] masterKey) : this()
        {
            this.userId = userId;
            this.userName = userName;
            this.sector = sector;
            this.role = role;
            this.userKey = userKey ?? Array.Empty<byte>();
            this.masterKey = masterKey ?? Array.Empty<byte>();

            AppSession.UserId = userId;
            AppSession.UserName = userName;
            AppSession.Sector = sector;
            AppSession.Role = role;
            AppSession.UserKey = userKey ?? Array.Empty<byte>();
            AppSession.MasterKey = masterKey ?? Array.Empty<byte>();

            // Ahora sí: inicializamos correctamente
            fingerprintManager = FingerprintManager.getInstance();
            fingerprintManager.CurrentUserId = userId;

            fingerprintManager.LoadFromDatabase();  // ✔ carga real
            loadFingerprints();                     // ✔ muestra en pantalla

            try
            {
                userRules = SQLiteManagerPermissions.LoadUserRules(userId);
            }
            catch
            {
                userRules = null;
            }

            AplicarPermisos();

            this.Text = $"RFIDCrypt - {userName} ({role})";
        }


        private void btnPassword_Click(object sender, EventArgs e)
        {
            new PasswordWindow.PasswordForm(this.userId).ShowDialog();
        }

        private void btnLock_Click(object sender, EventArgs e)
        {
            // comprobación por reglas JSON
            if (userRules == null || !userRules.canEncrypt)
            {
                MessageBox.Show("No tenés permisos para encriptar archivos.");
                return;
            }

            // Encriptar archivo — PASAMOS userId, userKey, masterKey
            new EncryptWindow.EncryptForm(userId, userKey, masterKey).ShowDialog();
        }

        private void btnUnlock_Click(object sender, EventArgs e)
        {
            // comprobación por reglas JSON
            if (userRules == null || !userRules.canDecrypt)
            {
                MessageBox.Show("No tenés permisos para desencriptar archivos.");
                return;
            }

            new DecryptWindow.DecryptForm(userId, userKey, masterKey).ShowDialog();
        }

        private void btnFingerPrint_Click(object sender, EventArgs e)
        {
            new AddFingerPrintWindow.AddFingerpirntForm(this).ShowDialog();
            // después de cerrar la ventana de añadir, recargo la lista
            try { loadFingerprints(); } catch { }
        }

        public void loadFingerprints()
        {
            flowLayoutPanel1.Controls.Clear();

            // Limpio mensaje previo si existe
            var oldMsg = this.Controls.Find("MessageUIDPanel", true).FirstOrDefault();
            if (oldMsg != null)
                this.Controls.Remove(oldMsg);

            List<Fingerprint> fps = fingerprintManager != null
                ? fingerprintManager.getFingerprints()
                : new List<Fingerprint>();

            // --- MOSTRAR MENSAJE CENTRADO EN TODA LA PANTALLA ---
            if (fps.Count == 0)
            {
                Panel msgPanel = new Panel();
                msgPanel.Name = "MessageUIDPanel";
                msgPanel.Size = new Size(600, 120);
                msgPanel.BackColor = Color.Transparent;

                // Centrar en toda la ventana principal
                msgPanel.Left = (this.ClientSize.Width - msgPanel.Width) / 2;
                msgPanel.Top = (this.ClientSize.Height - msgPanel.Height) / 2;

                Label msg = new Label();
                msg.Text = "Registre una tarjeta o llavero con el botón Agregar UID";
                msg.ForeColor = Color.FromArgb(200, 200, 200);
                msg.Font = new Font("Segoe UI", 24, FontStyle.Italic);
                msg.AutoSize = false;
                msg.Dock = DockStyle.Fill;
                msg.TextAlign = ContentAlignment.MiddleCenter;

                msgPanel.Controls.Add(msg);

                // Agregar DIRECTO al MainWindow (no al flowLayoutPanel)
                this.Controls.Add(msgPanel);
                msgPanel.BringToFront();

                return;
            }

            // --- MOSTRAR ITEMS SI EXISTEN UIDs ---
            foreach (var fingerprint in fps)
            {
                var fpItem = new ListFingerprintItem(fingerprint, this);
                fpItem.Margin = new Padding(12);
                fpItem.Padding = new Padding(12);
                flowLayoutPanel1.Controls.Add(fpItem);
            }
        }

        private void btnDeleteUID_Click(object sender, EventArgs e)
        {
            // comprobación por reglas JSON
            if (userRules == null || !userRules.canDeleteUID)
            {
                MessageBox.Show("No tenés permisos para eliminar UIDs.");
                return;
            }

            if (userRules == null || !userRules.btnFingerPrint)
            {
                MessageBox.Show("No tenés permisos para agregar UIDs");
                return;
            }

            var confirm = new ModalWindows.WarningForm(
                "¿Deseás eliminar el UID detectado, aunque no tenga archivo asociado?"
            ).ShowDialog();

            if (confirm == DialogResult.OK)
            {
                Cursor = Cursors.WaitCursor;
                try
                {
                    string uid = ArduinoCom.readFingerPrint(); // o la UID seleccionada en UI

                    // borrar de memoria + DB
                    fingerprintManager.deleteByUID(uid);

                    loadFingerprints();
                    new ModalWindows.InfoForm("El UID fue eliminado correctamente.").ShowDialog(this);
                }
                catch (Exception ex)
                {
                    new ModalWindows.ErrorForm("Error al eliminar el UID: " + ex.Message).ShowDialog(this);
                }
                Cursor = Cursors.Arrow;
            }
        }

        /// <summary>
        /// Aplica permisos desde JSON cargado en userRules.
        /// Opción B: ignoramos 'sector' y usamos solo reglas JSON.
        /// </summary>
        private void AplicarPermisos()
        {
            // si no hay reglas cargadas, deshabilitamos todo crítico
            if (userRules == null)
            {
                btnLock.Enabled = false;
                btnUnlock.Enabled = false;
                btnDeleteUID.Enabled = false;
                return;
            }

            btnLock.Enabled = userRules.canEncrypt;
            btnUnlock.Enabled = userRules.canDecrypt;
            btnDeleteUID.Enabled = userRules.canDeleteUID;
            btnFingerPrint.Enabled = userRules.btnFingerPrint;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "¿Deseás cerrar sesión?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                _loggingOut = true; // evita que Application.Exit cierre todo

                // Limpiar sesión
                AppSession.Clear();

                // Mostrar AuthForm
                var auth = new AuthForm();
                auth.Show();

                this.Close();
            }
        }

        private async void btnTogglePanel_Click(object sender, EventArgs e)
        {
            // defensivo: si slidingPanel es null, evitar crash
            if (slidingPanel == null) return;

            int hidden = -Math.Abs(slidingPanel.Width);
            int shown = 0;

            // Abrir
            if (!panelAbierto)
            {
                // Asegurar Top/Height antes de animar (por si cambió tamaño)
                try
                {
                    slidingPanel.Top = panelTitle.Height;
                    slidingPanel.Height = Math.Max(0, this.ClientSize.Height - panelTitle.Height);
                }
                catch { }

                slidingPanel.BringToFront();
                while (slidingPanel.Left < shown)
                {
                    slidingPanel.Left = Math.Min(slidingPanel.Left + 20, shown);
                    await Task.Delay(5);
                }
                slidingPanel.Left = shown;
                panelAbierto = true;
                return;
            }

            // Cerrar
            while (slidingPanel.Left > hidden)
            {
                slidingPanel.Left = Math.Max(slidingPanel.Left - 20, hidden);
                await Task.Delay(5);
            }
            slidingPanel.Left = hidden;
            panelAbierto = false;
        }

        private void btnLogs_Click(object sender, EventArgs e)
        {
            try
            {
                var win = new FileLogWindow(AppSession.UserName, AppSession.Sector, AppSession.Role);
                win.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir el historial: " + ex.Message);
            }
        }

        private void MainWindow_Load(object sender, EventArgs e)
        {
            tooltip = new ToolTip();

            // Opcionales: configuraciones para que se vea más pro
            tooltip.AutoPopDelay = 5000;   // Tiempo visible
            tooltip.InitialDelay = 200;    // Retardo antes de aparecer
            tooltip.ReshowDelay = 100;     // Rapidez en aparecer nuevamente
            tooltip.ShowAlways = true;     // Que funcione incluso en controles deshabilitados

            // Asociar texto a los botones
            tooltip.SetToolTip(btnFingerPrint, "Añade un nueva tarjeta al sistema.");
            tooltip.SetToolTip(btnChangePort, "Cambiar configuración del puerto.");
            tooltip.SetToolTip(btnDeleteUID, "Elimina una tarjeta vinculada.");
            tooltip.SetToolTip(btnUnlock, "Desbloquea archivos encriptados.");
            tooltip.SetToolTip(btnLock, "Bloquea archivos con una tarjeta.");
            tooltip.SetToolTip(btnPassword, "Cambiar o gestionar la contraseña.");
            tooltip.SetToolTip(btnLogs, "Historial de encriptado y desencriptado de archivos.");
        }


        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void labelTitle_Click(object sender, EventArgs e)
        {
        }

        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panelLogo_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panelTitle_Paint(object sender, PaintEventArgs e)
        {
        }

        /// <summary>
        /// Aplica estilos básicos en runtime y carga reglas JSON para el usuario actual.
        /// </summary>
        private void ApplyStyling()
        {
            // colores y look-and-feel básicos (puedes ajustar)
            try
            {
                this.WindowState = FormWindowState.Maximized;

                this.BackColor = Color.FromArgb(13, 17, 23);
                panelMenu.BackColor = Color.FromArgb(30, 34, 40);
                panelTitle.BackColor = Color.FromArgb(24, 28, 34);
                flowLayoutPanel1.BackColor = Color.FromArgb(13, 17, 23);

                labelTitle.ForeColor = Color.FromArgb(220, 225, 230);

                // fuentes modernas si están disponibles (usar familia + estilo separado)
                labelTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);

                // botones estilo flat
                ConfigureButton(btnPassword);
                ConfigureButton(btnLock);
                ConfigureButton(btnUnlock);
                ConfigureButton(btnDeleteUID);
                ConfigureButton(btnFingerPrint);

                // titlebar buttons style (si existen)
                if (btnMinimize != null)
                {
                    btnMinimize.FlatAppearance.BorderSize = 0;
                    btnMinimize.FlatStyle = FlatStyle.Flat;
                    btnMinimize.BackColor = Color.Transparent;
                }
                if (btnClose != null)
                {
                    btnClose.FlatAppearance.BorderSize = 0;
                    btnClose.FlatStyle = FlatStyle.Flat;
                    btnClose.BackColor = Color.Transparent;
                }
            }
            catch
            {
                // si algo falla en styling, no rompemos la app
            }

            // cargar reglas JSON si tenemos userId (si no, se cargará en la sobrecarga)
            try
            {
                if (this.userId != 0)
                {
                    userRules = SQLiteManagerPermissions.LoadUserRules(this.userId);
                    AplicarPermisos();
                }
            }
            catch
            {
                // en caso de error, userRules queda null y AplicarPermisos deshabilita acciones
                userRules = null;
                AplicarPermisos();
            }
        }

        private void ConfigureButton(Button btn)
        {
            if (btn == null) return;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.Transparent;
            btn.ForeColor = Color.FromArgb(220, 225, 230);
            btn.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            btn.Padding = new Padding(18, 0, 0, 0);
            btn.Height = 56;

            btn.MouseEnter += (s, e) => { btn.BackColor = Color.FromArgb(40, 45, 50); };
            btn.MouseLeave += (s, e) => { btn.BackColor = Color.Transparent; };
        }

        private void btnChangePort_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Ingrese el nuevo puerto COM (ejemplo: COM5):",
                "Cambiar puerto Arduino",
                ArduinoCom.DefaultPort
            );

            if (string.IsNullOrWhiteSpace(input)) return;

            input = input.Trim().ToUpper();
            if (!System.Text.RegularExpressions.Regex.IsMatch(input, @"^COM\d+$"))
            {
                MessageBox.Show("Puerto inválido. Debe tener formato COMX, por ejemplo COM3.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                ArduinoCom.DefaultPort = input;
                MessageBox.Show($"Puerto cambiado exitosamente a {input}.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cambiar el puerto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Drag behavior for borderless window (wired in Designer)
        private void panelTitle_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            dragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void panelTitle_MouseMove(object sender, MouseEventArgs e)
        {
            if (!dragging) return;
            Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
            this.Location = Point.Add(dragFormPoint, new Size(dif));
        }

        private void panelTitle_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            if (!_loggingOut)
            {
                Application.Exit(); // cerrar completamente si NO es cierre de sesión
            }
        }
    }
}
