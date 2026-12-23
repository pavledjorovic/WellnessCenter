using Client.GuiController;
using Domain;
using System.ComponentModel;

namespace Client.FormsReservation
{
    public partial class FrmReservation : Form, IReservationItemReceiver
    {
        private BindingList<ReservationItem> reservationItems;

        public BindingList<ReservationItem> ReservationItems { get { return reservationItems; } }

        public FrmReservation()
        {
            InitializeComponent();
            this.Load += FrmReservation_Load;
            LoadEmployees();
            LoadUsers();
            InitializeReservationItems();
        }

        private void InitializeReservationItems()
        {
            reservationItems = new BindingList<ReservationItem>();
            dgvReservationItems.AutoGenerateColumns = false;
            dgvReservationItems.DataSource = reservationItems;
            reservationItems.ListChanged += (s, e) => UpdateTotalAmount();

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
        public void AddReservationItemToGrid(ReservationItem item)
        {
            if (item != null)
            {
                reservationItems.Add(item);
                UpdateTotalAmount();
            }
        }

        public void RemoveReservationItemFromGrid(ReservationItem item)
        {
            reservationItems.Remove(item);
            UpdateTotalAmount();
        }
        public List<ReservationItem> GetReservationItems()
        {
            return reservationItems.ToList();
        }
        public void UpdateTotalAmount()
        {
            decimal total = reservationItems.Sum(item => item.TotalPrice);
            txtTotalAmount.Text = total.ToString("0.00");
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

        private void LoadEmployees()
        {
            try
            {
                cmbEmployee.DataSource = Communication.Instance.GetAllEmployees();
                cmbEmployee.DisplayMember = "FullName";
                cmbEmployee.ValueMember = "IdEmployee";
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
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ne mogu da ucitam korisnike: " + ex.Message);
            }
        }

        private void FrmReservation_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Kreirana je nova rezervacija, popunite polja");
        }

        
    }
}