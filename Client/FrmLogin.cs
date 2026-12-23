using Client.GuiController;

namespace Client
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            btnLogin.Click += LoginGuiController.Instance.Login;
        }
        public bool Validacija()
        {
            txtUsername.BackColor = Color.White;
            txtPassword.BackColor = Color.White;
            bool isValid = true;
            if (string.IsNullOrEmpty(txtUsername.Text))
            {
                txtUsername.BackColor = Color.Salmon;
                isValid = false;
            }
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                txtPassword.BackColor = Color.Salmon;
                isValid = false;
            }
            return isValid;
        }
    }
}
