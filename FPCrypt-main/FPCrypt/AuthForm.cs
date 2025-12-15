namespace FPCrypt
{
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
        }

        private void LogInButton_Click(object sender, EventArgs e)
        {
            var login = new LogInForm();
            login.Show();
            this.Hide();
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            var reg = new RegisterForm();
            reg.Show();
            this.Hide();
        }
    }
}
