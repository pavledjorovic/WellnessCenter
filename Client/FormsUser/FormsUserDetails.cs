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
    public partial class FrmUserDetails : Form
    {
        private User user;

        public FrmUserDetails(User user)
        {
            InitializeComponent();
            this.user = user;
            try
            {
                cmbMedicalProfile.DataSource = Communication.Instance.GetAllMedicalProfiles();
                cmbMedicalProfile.DisplayMember = "HealthCondition";
                cmbMedicalProfile.ValueMember = "MedicalProfileId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ne mogu da ucitam medicinske profile: " + ex.Message);
            }
            FillFields();
        }

        private void FillFields()
        {
            txtFirstName.Text = user.FirstName;
            txtLastName.Text = user.LastName;
            txtEmail.Text = user.Email;
            cmbMedicalProfile.Text = user.MedicalProfile?.HealthCondition;
        }

       
    }
}

