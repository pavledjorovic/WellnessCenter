namespace Client.FormsReservation
{
    partial class UCSearchReservation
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
            lblService = new Label();
            lblStatus = new Label();
            cmbEmployee = new ComboBox();
            cmbUser = new ComboBox();
            cmbService = new ComboBox();
            cmbStatus = new ComboBox();
            btnShow = new Button();
            dgvReservations = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
            SuspendLayout();

            lblEmployee.AutoSize = true;
            lblEmployee.Location = new Point(20, 20);
            lblEmployee.Text = "Select employee:";

            lblUser.AutoSize = true;
            lblUser.Location = new Point(20, 60);
            lblUser.Text = "Select user:";

            lblService.AutoSize = true;
            lblService.Location = new Point(20, 100);
            lblService.Text = "Select service:";

            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(20, 140);
            lblStatus.Text = "Status:";

            cmbEmployee.Location = new Point(150, 17);
            cmbEmployee.Size = new Size(160, 27);
            cmbEmployee.Name = "cmbEmployee";

            cmbUser.Location = new Point(150, 57);
            cmbUser.Size = new Size(160, 27);
            cmbUser.Name = "cmbUser";

            cmbService.Location = new Point(150, 97);
            cmbService.Size = new Size(160, 27);
            cmbService.Name = "cmbService";

            cmbStatus.Location = new Point(150, 137);
            cmbStatus.Size = new Size(160, 27);
            cmbStatus.Name = "cmbStatus";

            btnShow.Location = new Point(340, 57);
            btnShow.Size = new Size(80, 29);
            btnShow.Text = "OK";
            btnShow.Name = "btnShow";

            dgvReservations.Location = new Point(20, 185);
            dgvReservations.Size = new Size(580, 250);
            dgvReservations.Name = "dgvReservations";
            dgvReservations.ReadOnly = true;
            dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblEmployee);
            Controls.Add(lblUser);
            Controls.Add(lblService);
            Controls.Add(lblStatus);
            Controls.Add(cmbEmployee);
            Controls.Add(cmbUser);
            Controls.Add(cmbService);
            Controls.Add(cmbStatus);
            Controls.Add(btnShow);
            Controls.Add(dgvReservations);
            Name = "UCSearchReservation";
            Size = new Size(640, 470);
            ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblEmployee;
        private Label lblUser;
        private Label lblService;
        private Label lblStatus;
        public ComboBox cmbEmployee;
        public ComboBox cmbUser;
        public ComboBox cmbService;
        public ComboBox cmbStatus;
        public Button btnShow;
        public DataGridView dgvReservations;

        public ComboBox CmbEmployee { get => cmbEmployee; set => cmbEmployee = value; }
        public ComboBox CmbUser { get => cmbUser; set => cmbUser = value; }
        public ComboBox CmbService { get => cmbService; set => cmbService = value; }
        public ComboBox CmbStatus { get => cmbStatus; set => cmbStatus = value; }
        public Button BtnShow { get => btnShow; set => btnShow = value; }
        public DataGridView DgvReservations { get => dgvReservations; set => dgvReservations = value; }
    }
}