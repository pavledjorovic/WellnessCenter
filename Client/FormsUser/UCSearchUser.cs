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
    public partial class UCSearchUser : UserControl
    {
        public UCSearchUser()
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

            dgvGetAllUsers.CellFormatting += (s, e) =>
            {
                var dgv = s as DataGridView;
                if (dgv.Columns[e.ColumnIndex].Name == "MedicalProfile" && e.Value != null)
                {
                    MedicalProfile mp = e.Value as MedicalProfile;
                    e.Value = mp?.HealthCondition;
                    e.FormattingApplied = true;
                }
            };
        }
    }
}