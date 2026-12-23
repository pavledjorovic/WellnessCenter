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

namespace Client.FormsUser
{
    public partial class UCAddUser : UserControl
    {
        public UCAddUser()
        {
            InitializeComponent();
            try
            {
                cmbMedicalProfile.DataSource = Communication.Instance.GetAllMedicalProfiles();
                cmbMedicalProfile.SelectedIndex = -1;
                cmbMedicalProfile.DisplayMember = "HealthCondition";
                cmbMedicalProfile.ValueMember = "MedicalProfileId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ne mogu da ucitam medicinske profile: " + ex.Message);
            }
        }
    }
}
