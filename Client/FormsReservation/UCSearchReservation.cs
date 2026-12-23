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

namespace Client.FormsReservation
{
    public partial class UCSearchReservation : UserControl
    {
        public UCSearchReservation()
        {
            InitializeComponent();
            LoadEmployees();
            LoadUsers();
            LoadServices();

            cmbStatus.Items.AddRange(new object[] { "", "Pending", "Confirmed", "Cancelled", "Completed" });
            cmbStatus.SelectedIndex = 0;

            dgvReservations.CellFormatting += (s, e) =>
            {
                var dgv = s as DataGridView;
                if (dgv.Columns[e.ColumnIndex].Name == "User" && e.Value is User u)
                {
                    e.Value = u.Name;
                    e.FormattingApplied = true;
                }
                if (dgv.Columns[e.ColumnIndex].Name == "Employee" && e.Value is Employee emp)
                {
                    e.Value = emp.FullName;
                    e.FormattingApplied = true;
                }
            };
        }

        private void LoadEmployees()
        {
            try
            {
                cmbEmployee.DataSource = Communication.Instance.GetAllEmployees();
                cmbEmployee.DisplayMember = "FullName";
                cmbEmployee.ValueMember = "IdEmployee";
                cmbEmployee.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ne mogu da ucitam zaposlene: " + ex.Message);
            }
        }

        private void LoadUsers()
        {
            try
            {
                cmbUser.DataSource = Communication.Instance.GetAllUsers();
                cmbUser.DisplayMember = "Name";
                cmbUser.ValueMember = "IdUser";
                cmbUser.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ne mogu da ucitam korisnike: " + ex.Message);
            }
        }

        private void LoadServices()
        {
            try
            {
                cmbService.DataSource = Communication.Instance.GetAllService();
                cmbService.DisplayMember = "Name";
                cmbService.ValueMember = "IdService";
                cmbService.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ne mogu da ucitam servise: " + ex.Message);
            }
        }
    }
}
