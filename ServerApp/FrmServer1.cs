namespace ServerApp
{
    public partial class FrmServer1 : Form
    {
        Server server;
        public FrmServer1()
        {
            InitializeComponent();
            server = new Server();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
        }
        private void FrmServer1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void btnStart_Click_1(object sender, EventArgs e)
        {
            try
            {
                server.Listen();
                MessageBox.Show("Server je pokrenut!");
                Thread thread = new Thread(server.Start);
                thread.IsBackground = true;
                thread.Start();
                btnStart.Enabled = false;
                btnStop.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnStop_Click_1(object sender, EventArgs e)
        {
            server.Stop();
            btnStart.Enabled = true;
            btnStop.Enabled = false;

        }
    }
}
