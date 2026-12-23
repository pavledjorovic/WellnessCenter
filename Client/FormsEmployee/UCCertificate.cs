using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Domain;

namespace Client.FormsEmployee
{
    public partial class UCCertificate : UserControl
    {
        public UCCertificate()
        {
            InitializeComponent();
            cmbCertificateType.DataSource = Enum.GetValues(typeof(CertificateType));
            cmbCertificateType.SelectedIndex = 0;
        }
    }
}
