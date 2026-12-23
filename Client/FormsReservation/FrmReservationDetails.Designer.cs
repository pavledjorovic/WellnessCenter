namespace Client.FormsReservation
{
    partial class FrmReservationDetails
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
            lblStatus = new Label();
            lblAppointment = new Label();
            lblEmployee = new Label();
            lblUser = new Label();
            lblItems = new Label();
            lblTotalAmount = new Label();
            cmbStatus = new ComboBox();
            dtpAppointmentTime = new DateTimePicker();
            cmbEmployee = new ComboBox();
            cmbUser = new ComboBox();
            dgvReservationItems = new DataGridView();
            btnAddItem = new Button();
            btnDeleteItem = new Button();
            btnSave = new Button();
            txtTotalAmount = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvReservationItems).BeginInit();
            SuspendLayout();

            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(30, 30);
            lblStatus.Text = "Status:";

            lblAppointment.AutoSize = true;
            lblAppointment.Location = new Point(30, 70);
            lblAppointment.Text = "Appointment:";

            lblEmployee.AutoSize = true;
            lblEmployee.Location = new Point(30, 110);
            lblEmployee.Text = "Employee:";

            lblUser.AutoSize = true;
            lblUser.Location = new Point(30, 150);
            lblUser.Text = "User:";

            lblItems.AutoSize = true;
            lblItems.Location = new Point(350, 30);
            lblItems.Text = "Items:";

            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(30, 200);
            lblTotalAmount.Text = "Total Amount:";

            cmbStatus.Location = new Point(140, 27);
            cmbStatus.Size = new Size(160, 27);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Items.AddRange(new object[] { "Pending", "Confirmed", "Cancelled", "Completed" });

            dtpAppointmentTime.Location = new Point(140, 67);
            dtpAppointmentTime.Size = new Size(160, 27);
            dtpAppointmentTime.Name = "dtpAppointmentTime";
            dtpAppointmentTime.Format = DateTimePickerFormat.Custom;
            dtpAppointmentTime.CustomFormat = "yyyy-MM-dd HH:mm";

            cmbEmployee.Location = new Point(140, 107);
            cmbEmployee.Size = new Size(160, 27);
            cmbEmployee.Name = "cmbEmployee";

            cmbUser.Location = new Point(140, 147);
            cmbUser.Size = new Size(160, 27);
            cmbUser.Name = "cmbUser";

            txtTotalAmount.Location = new Point(140, 197);
            txtTotalAmount.Size = new Size(120, 27);
            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.ReadOnly = true;

            dgvReservationItems.Location = new Point(350, 50);
            dgvReservationItems.Size = new Size(350, 220);
            dgvReservationItems.Name = "dgvReservationItems";
            dgvReservationItems.ReadOnly = true;
            dgvReservationItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            btnAddItem.Location = new Point(350, 285);
            btnAddItem.Size = new Size(100, 29);
            btnAddItem.Text = "Add item";
            btnAddItem.Name = "btnAddItem";

            btnDeleteItem.Location = new Point(465, 285);
            btnDeleteItem.Size = new Size(150, 29);
            btnDeleteItem.Text = "Delete selected item";
            btnDeleteItem.Name = "btnDeleteItem";

            btnSave.Location = new Point(140, 330);
            btnSave.Size = new Size(94, 29);
            btnSave.Text = "Save";
            btnSave.Name = "btnSave";

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(740, 400);
            Controls.Add(lblStatus);
            Controls.Add(lblAppointment);
            Controls.Add(lblEmployee);
            Controls.Add(lblUser);
            Controls.Add(lblItems);
            Controls.Add(lblTotalAmount);
            Controls.Add(cmbStatus);
            Controls.Add(dtpAppointmentTime);
            Controls.Add(cmbEmployee);
            Controls.Add(cmbUser);
            Controls.Add(txtTotalAmount);
            Controls.Add(dgvReservationItems);
            Controls.Add(btnAddItem);
            Controls.Add(btnDeleteItem);
            Controls.Add(btnSave);
            Name = "FrmReservationDetails";
            Text = "Reservation Details";
            ((System.ComponentModel.ISupportInitialize)dgvReservationItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblStatus;
        private Label lblAppointment;
        private Label lblEmployee;
        private Label lblUser;
        private Label lblItems;
        private Label lblTotalAmount;
        public ComboBox cmbStatus;
        public DateTimePicker dtpAppointmentTime;
        public ComboBox cmbEmployee;
        public ComboBox cmbUser;
        public TextBox txtTotalAmount;
        public DataGridView dgvReservationItems;
        public Button btnAddItem;
        public Button btnDeleteItem;
        public Button btnSave;

        public ComboBox CmbStatus { get => cmbStatus; set => cmbStatus = value; }
        public DateTimePicker DtpAppointmentTime { get => dtpAppointmentTime; set => dtpAppointmentTime = value; }
        public ComboBox CmbEmployee { get => cmbEmployee; set => cmbEmployee = value; }
        public ComboBox CmbUser { get => cmbUser; set => cmbUser = value; }
        public TextBox TxtTotalAmount { get => txtTotalAmount; set => txtTotalAmount = value; }
        public DataGridView DgvReservationItems { get => dgvReservationItems; set => dgvReservationItems = value; }
        public Button BtnAddItem { get => btnAddItem; set => btnAddItem = value; }
        public Button BtnDeleteItem { get => btnDeleteItem; set => btnDeleteItem = value; }
        public Button BtnSave { get => btnSave; set => btnSave = value; }
    }
}