using Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Client.FormsReservation
{
    public partial class UCAddReservationItem : UserControl
    {
        public UCAddReservationItem()
        {
            InitializeComponent();
            try
            {
                cmbService.DataSource = Communication.Instance.GetAllService();
                cmbService.SelectedIndex = -1;
                cmbService.DisplayMember = "Name";
                cmbService.ValueMember = "IdService";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ne mogu da ucitam servise: " + ex.Message);
            }

            cmbDayOfWeek.DataSource = Enum.GetValues(typeof(Domain.DayOfWeek));

            dtpStartTime.Format = DateTimePickerFormat.Time;
            dtpStartTime.ShowUpDown = true;
            dtpEndTime.Format = DateTimePickerFormat.Time;
            dtpEndTime.ShowUpDown = true;

            cmbService.SelectedIndexChanged += (s, e) =>
            {
                if (cmbService.SelectedItem is Service svc)
                    txtTotalPrice.Text = svc.TotalPrice.ToString("F2");
                else
                    txtTotalPrice.Text = "0.00";
            };
        }

        internal ReservationItem GetReservationItem()
        {
            if (!(cmbService.SelectedItem is Service service))
                throw new Exception("Izaberite servis!");

            ReservationItem item = new ReservationItem
            {
                Service = service,
                DayOfWeek = (Domain.DayOfWeek)cmbDayOfWeek.SelectedItem,
                StartTime = TimeOnly.FromTimeSpan(dtpStartTime.Value.TimeOfDay),
                EndTime = TimeOnly.FromTimeSpan(dtpEndTime.Value.TimeOfDay),
                TotalPrice = service.TotalPrice
            };
            return item;
        }

    }
}
