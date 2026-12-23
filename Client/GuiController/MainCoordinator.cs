namespace Client.GuiController
{
    public class MainCoordinator
    {
        private static MainCoordinator instance;
        private FrmMain frmMain;
        private UserGuiController userGuiController;
        private ReservationGuiController reservationGuiController;
        private CertificateGuiController certificateGuiController;
        public static MainCoordinator Instance
        {
            get
            {
                if (instance == null)
                    instance = new MainCoordinator();
                return instance;
            }
        }
        private MainCoordinator()
        {
            userGuiController = new UserGuiController();
            reservationGuiController = new ReservationGuiController();
            certificateGuiController = new CertificateGuiController();
        }
        internal void ShowFrmMain()
        {
            frmMain = new FrmMain();
            frmMain.AutoSize = true;
            frmMain.ShowDialog();
        }
        internal void ShowAddUserPanel()
        {
            frmMain.ChangePanel(userGuiController.CreateAddUser());
        }
        internal void ShowSearchUserPanel()
        {
            frmMain.ChangePanel(userGuiController.CreateSearchUser());
        }
        internal void ShowFrmReservation()
        {
            reservationGuiController.ShowFrmReservation(frmMain);
        }
        internal void ShowSearchReservationPanel()
        {
            frmMain.ChangePanel(reservationGuiController.CreateSearchReservation());
        }

        internal void ShowAddCertificate()
        {
            frmMain.ChangePanel(certificateGuiController.CreateCertificate());
        }
    }
}