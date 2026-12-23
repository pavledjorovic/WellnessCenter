using Client.FormsUser;
using Common;
using Common.Communication;
using Domain;

namespace Client.GuiController
{
    public class UserGuiController
    {
        private UCAddUser addUser;
        private FrmUserDetails detailsForm;
        private UCSearchUser searchUser;

        internal Control CreateAddUser()
        {
            addUser = new UCAddUser();
            addUser.btnAdd.Click += AddUser;
            return addUser;
        }

        internal Control CreateSearchUser()
        {
            searchUser = new UCSearchUser();
            searchUser.btnShow.Click += ShowAllUsers;
            searchUser.btnFindUser.Click += FindUserByName;
            searchUser.dgvGetAllUsers.CellDoubleClick += DgvGetAllUsers_CellDoubleClick;
            return searchUser;
        }

        private void AddUser(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(addUser.txtFirstName.Text) ||
                    string.IsNullOrEmpty(addUser.txtLastName.Text) ||
                    string.IsNullOrEmpty(addUser.txtEmail.Text) ||
                    addUser.cmbMedicalProfile.SelectedItem == null)
                {
                    MessageBox.Show("Sva polja moraju biti popunjena!");
                    return;
                }
                User user = new User
                {
                    FirstName = addUser.txtFirstName.Text,
                    LastName = addUser.txtLastName.Text,
                    Email = addUser.txtEmail.Text,
                    MedicalProfile = (MedicalProfile)addUser.cmbMedicalProfile.SelectedItem
                };

                Response response = Communication.Instance.CreateUser(user);

                if (string.IsNullOrEmpty(response.ExceptionMessage))
                {
                    MessageBox.Show("Korisnik uspešno dodat!");
                    addUser.Visible = false;
                }
                else
                {
                    MessageBox.Show("Greška prilikom dodavanja korisnika: " + response.ExceptionMessage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dogodila se greška: " + ex.Message);
            }
        }

        private void ShowAllUsers(object sender, EventArgs e)
        {
            try
            {
                MedicalProfile selectedProfile = searchUser.cmbMedicalProfile.SelectedItem as MedicalProfile;
                int? medicalProfileId = selectedProfile?.MedicalProfileId;

                List<User> users = Communication.Instance.SearchUsers(null, medicalProfileId);
                searchUser.dgvGetAllUsers.DataSource = users;

                foreach (DataGridViewColumn col in searchUser.dgvGetAllUsers.Columns)
                {
                    if (col.Name != "FirstName" && col.Name != "LastName" && col.Name != "Email" && col.Name != "MedicalProfile")
                        col.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom učitavanja korisnika: " + ex.Message);
            }
        }

        private void FindUserByName(object sender, EventArgs e)
        {
            try
            {
                string name = searchUser.txtName.Text.Trim();
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Unesite ime korisnika za pretragu.");
                    return;
                }

                List<User> users = Communication.Instance.SearchUsers(name, null);
                searchUser.dgvGetAllUsers.DataSource = users;

                foreach (DataGridViewColumn col in searchUser.dgvGetAllUsers.Columns)
                {
                    if (col.Name != "FirstName" && col.Name != "LastName" && col.Name != "Email" && col.Name != "MedicalProfile")
                        col.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom pretrage korisnika: " + ex.Message);
            }
        }

        private void DgvGetAllUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                User selectedUser = (User)searchUser.dgvGetAllUsers.Rows[e.RowIndex].DataBoundItem;
                ShowUserDetails(selectedUser);
            }
        }

        public void ShowUserDetails(User user)
        {
            try
            {
                Form mainForm = searchUser.FindForm();
                mainForm.Hide();

                using (detailsForm = new FrmUserDetails(user))
                {
                    detailsForm.btnSave.Click += (s, e) => UpdateUser(user, detailsForm);
                    detailsForm.btnDelete.Click += (s, e) => DeleteUser(user);
                    MessageBox.Show("Sistem je učitao korisnika!");
                    detailsForm.ShowDialog();
                    mainForm.Show();
                }
            }
            catch
            {
                MessageBox.Show("Sistem ne može da učita korisnika!");
            }
        }

        private void UpdateUser(User user, FrmUserDetails detailsForm)
        {
            try
            {
                user.FirstName = detailsForm.txtFirstName.Text;
                user.LastName = detailsForm.txtLastName.Text;
                user.Email = detailsForm.txtEmail.Text;
                user.MedicalProfile = (MedicalProfile)detailsForm.cmbMedicalProfile.SelectedItem;

                Response response = Communication.Instance.UpdateUser(user);

                if (string.IsNullOrEmpty(response.ExceptionMessage))
                {
                    MessageBox.Show("Korisnik uspešno ažuriran!");
                    detailsForm.Close();
                    RefreshUsers();
                }
                else
                {
                    MessageBox.Show("Greška prilikom čuvanja korisnika: " + response.ExceptionMessage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dogodila se greška: " + ex.Message);
            }
        }

        private void DeleteUser(User user)
        {
            try
            {
                Response response = Communication.Instance.DeleteUser(user);

                if (string.IsNullOrEmpty(response.ExceptionMessage))
                {
                    MessageBox.Show("Korisnik uspešno obrisan!");
                    detailsForm.Close();
                    RefreshUsers();
                }
                else
                {
                    MessageBox.Show("Greška prilikom brisanja korisnika: " + response.ExceptionMessage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dogodila se greška: " + ex.Message);
            }
        }
        private void RefreshUsers()
        {
            MedicalProfile selectedProfile = searchUser.cmbMedicalProfile.SelectedItem as MedicalProfile;
            int? medicalProfileId = selectedProfile?.MedicalProfileId;
            string name = searchUser.txtName.Text.Trim();

            List<User> users = Communication.Instance.SearchUsers(
                string.IsNullOrEmpty(name) ? null : name,
                medicalProfileId
            );

            searchUser.dgvGetAllUsers.DataSource = users;

            foreach (DataGridViewColumn col in searchUser.dgvGetAllUsers.Columns)
                col.Visible = col.Name == "FirstName" || col.Name == "LastName" || col.Name == "Email" || col.Name == "MedicalProfile";
        }
    }
}