namespace Client.FormsReservation
{
    partial class UCAddReservationItem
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
            lblService = new Label();
            lblDay = new Label();
            lblStart = new Label();
            lblEnd = new Label();
            lblTotalPrice = new Label();
            cmbService = new ComboBox();
            cmbDayOfWeek = new ComboBox();
            dtpStartTime = new DateTimePicker();
            dtpEndTime = new DateTimePicker();
            txtTotalPrice = new TextBox();
            btnOK = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblService
            // 
            lblService.AutoSize = true;
            lblService.Location = new Point(20, 20);
            lblService.Name = "lblService";
            lblService.Size = new Size(101, 20);
            lblService.TabIndex = 0;
            lblService.Text = "Select service:";
            // 
            // lblDay
            // 
            lblDay.AutoSize = true;
            lblDay.Location = new Point(20, 60);
            lblDay.Name = "lblDay";
            lblDay.Size = new Size(94, 20);
            lblDay.TabIndex = 1;
            lblDay.Text = "Day of week:";
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Location = new Point(20, 100);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(77, 20);
            lblStart.TabIndex = 2;
            lblStart.Text = "Start time:";
            // 
            // lblEnd
            // 
            lblEnd.AutoSize = true;
            lblEnd.Location = new Point(20, 140);
            lblEnd.Name = "lblEnd";
            lblEnd.Size = new Size(71, 20);
            lblEnd.TabIndex = 3;
            lblEnd.Text = "End time:";
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Location = new Point(20, 180);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(82, 20);
            lblTotalPrice.TabIndex = 4;
            lblTotalPrice.Text = "Total price:";
            // 
            // cmbService
            // 
            cmbService.Location = new Point(140, 17);
            cmbService.Name = "cmbService";
            cmbService.Size = new Size(180, 28);
            cmbService.TabIndex = 5;
            // 
            // cmbDayOfWeek
            // 
            cmbDayOfWeek.Location = new Point(140, 57);
            cmbDayOfWeek.Name = "cmbDayOfWeek";
            cmbDayOfWeek.Size = new Size(150, 28);
            cmbDayOfWeek.TabIndex = 6;
            // 
            // dtpStartTime
            // 
            dtpStartTime.Location = new Point(140, 97);
            dtpStartTime.Name = "dtpStartTime";
            dtpStartTime.Size = new Size(150, 27);
            dtpStartTime.TabIndex = 7;
            // 
            // dtpEndTime
            // 
            dtpEndTime.Location = new Point(140, 137);
            dtpEndTime.Name = "dtpEndTime";
            dtpEndTime.Size = new Size(150, 27);
            dtpEndTime.TabIndex = 8;
            // 
            // txtTotalPrice
            // 
            txtTotalPrice.Location = new Point(140, 177);
            txtTotalPrice.Name = "txtTotalPrice";
            txtTotalPrice.ReadOnly = true;
            txtTotalPrice.Size = new Size(100, 27);
            txtTotalPrice.TabIndex = 9;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(80, 230);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(80, 29);
            btnOK.TabIndex = 10;
            btnOK.Text = "OK";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(180, 230);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 29);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Cancel";
            // 
            // UCAddReservationItem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblService);
            Controls.Add(lblDay);
            Controls.Add(lblStart);
            Controls.Add(lblEnd);
            Controls.Add(lblTotalPrice);
            Controls.Add(cmbService);
            Controls.Add(cmbDayOfWeek);
            Controls.Add(dtpStartTime);
            Controls.Add(dtpEndTime);
            Controls.Add(txtTotalPrice);
            Controls.Add(btnOK);
            Controls.Add(btnCancel);
            Name = "UCAddReservationItem";
            Size = new Size(360, 290);
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblService;
        private Label lblDay;
        private Label lblStart;
        private Label lblEnd;
        private Label lblTotalPrice;
        public ComboBox cmbService;
        public ComboBox cmbDayOfWeek;
        public DateTimePicker dtpStartTime;
        public DateTimePicker dtpEndTime;
        public TextBox txtTotalPrice;
        public Button btnOK;
        public Button btnCancel;

        public ComboBox CmbService { get => cmbService; set => cmbService = value; }
        public ComboBox CmbDayOfWeek { get => cmbDayOfWeek; set => cmbDayOfWeek = value; }
        public DateTimePicker DtpStartTime { get => dtpStartTime; set => dtpStartTime = value; }
        public DateTimePicker DtpEndTime { get => dtpEndTime; set => dtpEndTime = value; }
        public TextBox TxtPrice { get => txtTotalPrice; set => txtTotalPrice = value; }
        public Button BtnOK { get => btnOK; set => btnOK = value; }
        public Button BtnCancel { get => btnCancel; set => btnCancel = value; }
    }
}