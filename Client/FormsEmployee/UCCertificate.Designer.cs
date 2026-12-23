namespace Client.FormsEmployee
{
    partial class UCCertificate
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
            lblName = new Label();
            lblDifficulty = new Label();
            txtName = new TextBox();
            cmbCertificateType = new ComboBox();
            btnAdd = new Button();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(45, 40);
            lblName.Name = "lblName";
            lblName.Size = new Size(49, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            // 
            // lblDifficulty
            // 
            lblDifficulty.AutoSize = true;
            lblDifficulty.Location = new Point(45, 90);
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Size = new Size(113, 20);
            lblDifficulty.TabIndex = 1;
            lblDifficulty.Text = "Certificate type:";
            // 
            // txtName
            // 
            txtName.Location = new Point(170, 37);
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 27);
            txtName.TabIndex = 2;
            // 
            // cmbCertificateType
            // 
            cmbCertificateType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCertificateType.Location = new Point(170, 87);
            cmbCertificateType.Name = "cmbCertificateType";
            cmbCertificateType.Size = new Size(150, 28);
            cmbCertificateType.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(140, 150);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            // 
            // UCCertificate
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblName);
            Controls.Add(lblDifficulty);
            Controls.Add(txtName);
            Controls.Add(cmbCertificateType);
            Controls.Add(btnAdd);
            Name = "UCCertificate";
            Size = new Size(380, 220);
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblName;
        private Label lblDifficulty;
        public TextBox txtName;
        public ComboBox cmbCertificateType;
        public Button btnAdd;

        public TextBox TxtName { get => txtName; set => txtName = value; }
        public ComboBox CmbDifficultyLevel { get => cmbCertificateType; set => cmbCertificateType = value; }
        public Button BtnAdd { get => btnAdd; set => btnAdd = value; }
    }
}