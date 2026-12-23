using Client.FormsReservation;
using Common;
using Common.Communication;
using Domain;

namespace Client.GuiController
{
    public class ReservationGuiController
    {
        private FrmReservation frm;
        private UCAddReservationItem reservationItem;
        private UCSearchReservation searchReservation;
        private FrmReservationDetails detailsForm;
        private IReservationItemReceiver currentReceiver;

        internal void ShowFrmReservation(Form frmMain)
        {
            frmMain.Hide();
            frm = new FrmReservation();
            currentReceiver = frm;

            frm.BtnAddItem.Click += ShowAddItem;
            frm.BtnDeleteItem.Click += DeleteReservationItem;
            frm.BtnSave.Click += SaveReservation;

            frm.ShowDialog();
            frmMain.Show();
        }

        private void SaveReservation(object sender, EventArgs e)
        {
            try
            {
                if (frm.CmbEmployee.SelectedItem == null || frm.CmbUser.SelectedItem == null)
                {
                    MessageBox.Show("Morate izabrati zaposlenog i korisnika.");
                    return;
                }
                if (frm.ReservationItems == null || frm.ReservationItems.Count == 0)
                {
                    MessageBox.Show("Morate dodati barem jednu stavku rezervacije.");
                    return;
                }

                Reservation reservation = new Reservation
                {
                    Status = "Pending",
                    AppointmentTime = frm.DtpAppointmentTime.Value,
                    CreatedAt = DateTime.Now,
                    Employee = (Employee)frm.CmbEmployee.SelectedItem,
                    User = (User)frm.CmbUser.SelectedItem,
                    Items = frm.ReservationItems.ToList()
                };

                MessageBox.Show("Zapocelo je cuvanje!");
                Response response = Communication.Instance.CreateReservation(reservation);

                if (string.IsNullOrEmpty(response.ExceptionMessage))
                {
                    MessageBox.Show("Rezervacija uspešno sačuvana!");
                    frm.Close();
                }
                else
                {
                    MessageBox.Show("Doslo je do greske pri cuvanju rezervacije.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void DeleteReservationItem(object sender, EventArgs e)
        {
            var dgv = (currentReceiver as Form)?.Controls
                .OfType<DataGridView>()
                .FirstOrDefault(d => d.Name == "dgvReservationItems");

            if (dgv == null || dgv.CurrentRow == null)
            {
                MessageBox.Show("Molimo vas da izaberete stavku za brisanje.");
                return;
            }

            var selectedItem = dgv.CurrentRow.DataBoundItem as ReservationItem;

            if (selectedItem != null)
            {
                var result = MessageBox.Show("Da li ste sigurni da želite da obrišete ovu stavku?",
                                             "Potvrda brisanja",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                    currentReceiver.RemoveReservationItemFromGrid(selectedItem);
            }
        }

        private void ShowAddItem(object sender, EventArgs e)
        {
            reservationItem = new UCAddReservationItem();

            using (Form tempForm = new Form())
            {
                tempForm.Text = "Dodaj stavku rezervacije";
                tempForm.StartPosition = FormStartPosition.CenterParent;
                tempForm.AutoSize = true;
                tempForm.Controls.Add(reservationItem);
                reservationItem.Dock = DockStyle.Fill;

                reservationItem.BtnOK.Click += (s, args) =>
                {
                    tempForm.DialogResult = DialogResult.OK;
                    tempForm.Close();
                };

                reservationItem.BtnCancel.Click += (s, args) =>
                {
                    tempForm.DialogResult = DialogResult.Cancel;
                    tempForm.Close();
                };

                DialogResult result = tempForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    ReservationItem newItem = reservationItem.GetReservationItem();

                    //Validacija za addItem
                    bool overlap = currentReceiver.GetReservationItems().Any(existing =>
                                   existing.DayOfWeek == newItem.DayOfWeek &&
                                   existing.StartTime < newItem.EndTime &&
                                   existing.EndTime > newItem.StartTime
                    );

                    if (overlap)
                    {
                        MessageBox.Show($"Već postoji stavka koja se preklapa za dan {newItem.DayOfWeek}!");
                        return;
                    }

                    currentReceiver?.AddReservationItemToGrid(newItem);
                }
            }
        }

        internal Control CreateSearchReservation()
        {
            searchReservation = new UCSearchReservation();
            searchReservation.BtnShow.Click += SearchReservations;
            searchReservation.DgvReservations.CellDoubleClick += DgvReservations_CellDoubleClick;
            return searchReservation;
        }

        private void SearchReservations(object sender, EventArgs e)
        {
            try
            {
                User selectedUser = searchReservation.CmbUser.SelectedItem as User;
                Employee selectedEmployee = searchReservation.CmbEmployee.SelectedItem as Employee;
                Service selectedService = searchReservation.CmbService.SelectedItem as Service;
                string status = searchReservation.CmbStatus.SelectedItem?.ToString();

                long? idUser = selectedUser?.IdUser;
                int? idEmployee = selectedEmployee?.IdEmployee;
                int? idService = selectedService?.IdService;

                List<Reservation> reservations = Communication.Instance.SearchReservations(idUser, idEmployee, idService, status);
                searchReservation.DgvReservations.DataSource = reservations;

                foreach (DataGridViewColumn col in searchReservation.DgvReservations.Columns)
                {
                    if (col.Name != "Status" && col.Name != "Employee" && col.Name != "User" && col.Name != "AppointmentTime")
                        col.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom pretrage rezervacija: " + ex.Message);
            }
        }

        private void DgvReservations_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Reservation selectedReservation = (Reservation)searchReservation.DgvReservations.Rows[e.RowIndex].DataBoundItem;
                ShowReservationDetails(selectedReservation);
            }
        }

        public void ShowReservationDetails(Reservation reservation)
        {
            try
            {
                Form mainForm = searchReservation.FindForm();
                mainForm.Hide();

                using (detailsForm = new FrmReservationDetails(reservation))
                {
                    currentReceiver = detailsForm;
                    detailsForm.BtnAddItem.Click += ShowAddItem;
                    detailsForm.BtnDeleteItem.Click += DeleteReservationItem;
                    detailsForm.BtnSave.Click += UpdateReservation;

                    MessageBox.Show("Sistem je učitao rezervaciju!");
                    detailsForm.ShowDialog();
                    mainForm.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sistem ne može da učita rezervaciju! Greška: " + ex.Message);
            }
        }

        private void UpdateReservation(object sender, EventArgs e)
        {
            try
            {
                if (detailsForm == null)
                {
                    MessageBox.Show("Forma za detalje nije inicijalizovana.");
                    return;
                }

                Reservation updatedReservation = detailsForm.GetReservation();
                MessageBox.Show("Zapocelo je cuvanje izmena...");

                Response response = Communication.Instance.UpdateReservation(updatedReservation);

                if (string.IsNullOrEmpty(response.ExceptionMessage))
                {
                    MessageBox.Show("Rezervacija uspešno ažurirana!");
                    detailsForm.Close();
                }
                else
                {
                    MessageBox.Show("Došlo je do greške pri čuvanju rezervacije: " + response.ExceptionMessage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dogodila se greška: " + ex.Message);
            }
        }
    }
}