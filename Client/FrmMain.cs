using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Client.GuiController;

namespace Client
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            itemAddUser.Click += (s, a) => MainCoordinator.Instance.ShowAddUserPanel();
            itemSearchUser.Click += (s, a) => MainCoordinator.Instance.ShowSearchUserPanel();
            itemCreateReservation.Click += (s, a) => MainCoordinator.Instance.ShowFrmReservation();
            itemSearchReservation.Click += (s, a) => MainCoordinator.Instance.ShowSearchReservationPanel();
            itemCertificate.Click += (s, a) => MainCoordinator.Instance.ShowAddCertificate();
        }

        public void ChangePanel(Control control)
        {
            pnlMain.Controls.Clear();
            pnlMain.Controls.Add(control);
            control.Dock = DockStyle.Fill;
        }
    }
}