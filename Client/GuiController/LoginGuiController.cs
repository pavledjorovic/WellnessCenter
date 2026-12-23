
using Common;
using Domain;
using System.Net.Sockets;

namespace Client.GuiController
{
    public class LoginGuiController
    {
        private static LoginGuiController instance;
        public static LoginGuiController Instance
        {
            get
            {
                if (instance == null)
                    instance = new LoginGuiController();
                return instance;
            }
        }
        private LoginGuiController() { }

        private FrmLogin frmLogin;

        internal void ShowFrmLogin()
        {
            try
            {
                Communication.Instance.Connect();
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                frmLogin = new FrmLogin();
                frmLogin.AutoSize = true;
                Application.Run(frmLogin);
            }
            catch (SocketException)
            {
                MessageBox.Show("Nije moguce uspostaviti komunikaciju sa serverom!");
            }
        }

        public void Login(object sender, EventArgs e)
        {
            if (!frmLogin.Validacija())
            {
                MessageBox.Show("Molimo popunite sva polja.");
                return;
            }

            Employee em = new Employee
            {
                Username = frmLogin.TxtUsername.Text,
                Password = frmLogin.TxtPassword.Text,
            };

            Response response = Communication.Instance.Login(em);
            if (response.ExceptionMessage == null)
            {
                frmLogin.Visible = false;
                MainCoordinator.Instance.ShowFrmMain();
            }
            else
            {
                MessageBox.Show("Greška prilikom prijave: " + response.ExceptionMessage);
            }
        }
    }
}