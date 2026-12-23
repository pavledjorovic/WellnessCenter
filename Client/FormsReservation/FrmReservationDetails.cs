using Client.GuiController;
using Domain;
using System.ComponentModel;

namespace Client.FormsReservation
{
    public partial class FrmReservationDetails : Form, IReservationItemReceiver
    {
        private Reservation reservation;
        private BindingList<ReservationItem> reservationItems;

        public FrmReservationDetails(Reservation reservation)
        {
            InitializeComponent();
            if (reservation == null)
                throw new ArgumentNullException(nameof(reservation), "Reservation ne sme biti null");

            this.reservation = reservation;
            LoadEmployees();
            LoadUsers();
            LoadReservationItems();
            FillFields();
           
        }

        private void FillFields()
        {
            cmbStatus.Text = reservation.Status;
            dtpAppointmentTime.Value = reservation.AppointmentTime;
            txtTotalAmount.Text = reservationItems.Sum(item => item.TotalPrice).ToString("0.00");
        }

        private void LoadEmployees()
        {
            try
            {
                cmbEmployee.DataSource = Communication.Instance.GetAllEmployees();
                cmbEmployee.DisplayMember = "FullName";
                cmbEmployee.ValueMember = "IdEmployee";
                cmbEmployee.SelectedValue = reservation.Employee.IdEmployee;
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
                cmbUser.SelectedValue = reservation.User.IdUser;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ne mogu da ucitam korisnike: " + ex.Message);
            }
        }
        public void UpdateTotalAmount()
        {
            decimal total = reservationItems.Sum(item => item.TotalPrice);
            txtTotalAmount.Text = total.ToString("0.00");
        }

        private void LoadReservationItems()
        {
            reservationItems = new BindingList<ReservationItem>(reservation.Items ?? new List<ReservationItem>());
            reservationItems.ListChanged += (s, e) => UpdateTotalAmount();
            dgvReservationItems.AutoGenerateColumns = false;
            dgvReservationItems.DataSource = reservationItems;
            

            if (dgvReservationItems.Columns.Count == 0)
            {
                dgvReservationItems.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Service",
                    DataPropertyName = "Service",
                    Name = "Service"
                });

                dgvReservationItems.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Day",
                    DataPropertyName = "DayOfWeek",
                    Name = "DayOfWeek"
                });

                dgvReservationItems.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Start Time",
                    DataPropertyName = "StartTime"
                });

                dgvReservationItems.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "End Time",
                    DataPropertyName = "EndTime"
                });

                dgvReservationItems.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Total Price",
                    DataPropertyName = "TotalPrice",
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "F2" }
                });

                dgvReservationItems.CellFormatting += DgvReservationItems_CellFormatting;
            }
        }

        private void DgvReservationItems_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv.Columns[e.ColumnIndex].Name == "Service" && e.Value is Service svc)
            {
                e.Value = svc.Name;
                e.FormattingApplied = true;
            }
        }

        public void AddReservationItemToGrid(ReservationItem item)
        {
            if (item != null)
            {
                reservationItems.Add(item);
                reservation.Items = reservationItems.ToList();
                UpdateTotalAmount();
            }
        }

        public void RemoveReservationItemFromGrid(ReservationItem item)
        {
            if (item != null && reservationItems.Contains(item))
            {
                reservationItems.Remove(item);
                reservation.Items = reservationItems.ToList();
                UpdateTotalAmount();
            }
        }
        public List<ReservationItem> GetReservationItems()
        {
            return reservationItems.ToList();
        }
        public Reservation GetReservation()
        {
            if (cmbEmployee.SelectedItem == null)
                throw new Exception("Morate izabrati zaposlenog.");
            if (cmbUser.SelectedItem == null)
                throw new Exception("Morate izabrati korisnika.");
            if (reservationItems == null || reservationItems.Count == 0)
                throw new Exception("Rezervacija mora imati bar jednu stavku.");

            reservation.Status = cmbStatus.Text;
            reservation.AppointmentTime = dtpAppointmentTime.Value;
            reservation.Employee = (Employee)cmbEmployee.SelectedItem;
            reservation.User = (User)cmbUser.SelectedItem;
            reservation.Items = reservationItems.ToList();
            reservation.TotalAmount = reservationItems.Sum(item => item.TotalPrice);

            return reservation;
        }
    }
}