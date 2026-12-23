
namespace Client.FormsReservation
{
    partial class FrmReservation
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblEmployee = new Label();
            lblUser = new Label();
            lblAppointment = new Label();
            cmbEmployee = new ComboBox();
            cmbUser = new ComboBox();
            dtpAppointmentTime = new DateTimePicker();
            dgvReservationItems = new DataGridView();
            btnAddItem = new Button();
            btnDeleteItem = new Button();
            btnSave = new Button();
            lblTotalAmount = new Label();
            txtTotalAmount = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvReservationItems).BeginInit();
            SuspendLayout();

            lblEmployee.AutoSize = true;
            lblEmployee.Location = new Point(20, 20);
            lblEmployee.Text = "Employee:";

            lblUser.AutoSize = true;
            lblUser.Location = new Point(300, 20);
            lblUser.Text = "User:";

            lblAppointment.AutoSize = true;
            lblAppointment.Location = new Point(20, 60);
            lblAppointment.Text = "Appointment:";

            cmbEmployee.Location = new Point(100, 17);
            cmbEmployee.Size = new Size(160, 27);
            cmbEmployee.Name = "cmbEmployee";

            cmbUser.Location = new Point(360, 17);
            cmbUser.Size = new Size(160, 27);
            cmbUser.Name = "cmbUser";

            dtpAppointmentTime.Location = new Point(120, 57);
            dtpAppointmentTime.Size = new Size(200, 27);
            dtpAppointmentTime.Name = "dtpAppointmentTime";
            dtpAppointmentTime.Format = DateTimePickerFormat.Custom;
            dtpAppointmentTime.CustomFormat = "yyyy-MM-dd HH:mm";

            dgvReservationItems.Location = new Point(20, 100);
            dgvReservationItems.Size = new Size(550, 200);
            dgvReservationItems.Name = "dgvReservationItems";
            dgvReservationItems.ReadOnly = true;
            dgvReservationItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            btnAddItem.Location = new Point(20, 315);
            btnAddItem.Size = new Size(110, 29);
            btnAddItem.Text = "ADD ITEM";
            btnAddItem.Name = "btnAddItem";

            btnDeleteItem.Location = new Point(150, 315);
            btnDeleteItem.Size = new Size(150, 29);
            btnDeleteItem.Text = "delete selected item";
            btnDeleteItem.Name = "btnDeleteItem";

            btnSave.Location = new Point(430, 315);
            btnSave.Size = new Size(120, 29);
            btnSave.Text = "SAVE RESERVATION";
            btnSave.Name = "btnSave";

            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(20, 355);
            lblTotalAmount.Text = "Total Amount:";

            txtTotalAmount.Location = new Point(130, 352);
            txtTotalAmount.Size = new Size(120, 27);
            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.ReadOnly = true;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 420);
            Controls.Add(lblEmployee);
            Controls.Add(lblUser);
            Controls.Add(lblAppointment);
            Controls.Add(cmbEmployee);
            Controls.Add(cmbUser);
            Controls.Add(dtpAppointmentTime);
            Controls.Add(dgvReservationItems);
            Controls.Add(btnAddItem);
            Controls.Add(btnDeleteItem);
            Controls.Add(btnSave);
            Controls.Add(lblTotalAmount);
            Controls.Add(txtTotalAmount);
            Name = "FrmReservation";
            Text = "CREATE RESERVATION";
            ((System.ComponentModel.ISupportInitialize)dgvReservationItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblEmployee;
        private Label lblUser;
        private Label lblAppointment;
        public ComboBox cmbEmployee;
        public ComboBox cmbUser;
        public DateTimePicker dtpAppointmentTime;
        public DataGridView dgvReservationItems;
        public Button btnAddItem;
        public Button btnDeleteItem;
        public Button btnSave;
        private Label lblTotalAmount;
        public TextBox txtTotalAmount;


        public ComboBox CmbEmployee { get => cmbEmployee; set => cmbEmployee = value; }
        public ComboBox CmbUser { get => cmbUser; set => cmbUser = value; }
        public DateTimePicker DtpAppointmentTime { get => dtpAppointmentTime; set => dtpAppointmentTime = value; }
        public DataGridView DgvReservationItems { get => dgvReservationItems; set => dgvReservationItems = value; }
        public Button BtnAddItem { get => btnAddItem; set => btnAddItem = value; }
        public Button BtnDeleteItem { get => btnDeleteItem; set => btnDeleteItem = value; }
        public Button BtnSave { get => btnSave; set => btnSave = value; }
        public TextBox TxtTotalAmount { get => txtTotalAmount; set => txtTotalAmount = value; }
    }
}



