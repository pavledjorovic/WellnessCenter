namespace Client.FormsUser
{
    partial class UCSearchUser
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            btnDetails = new Button();
            btnShow = new Button();
            btnFindUser = new Button();
            txtName = new TextBox();
            cmbMedicalProfile = new ComboBox();
            dgvGetAllUsers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvGetAllUsers).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 38);
            label1.Name = "label1";
            label1.Size = new Size(120, 20);
            label1.TabIndex = 0;
            label1.Text = "Health condition";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 103);
            label2.Name = "label2";
            label2.Size = new Size(114, 20);
            label2.TabIndex = 1;
            label2.Text = "Search by name";
            // 
            // btnDetails
            // 
            btnDetails.Location = new Point(404, 445);
            btnDetails.Name = "btnDetails";
            btnDetails.Size = new Size(94, 29);
            btnDetails.TabIndex = 2;
            btnDetails.Text = "Details";
            btnDetails.UseVisualStyleBackColor = true;
            // 
            // btnShow
            // 
            btnShow.Location = new Point(404, 35);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(94, 29);
            btnShow.TabIndex = 3;
            btnShow.Text = "Show";
            btnShow.UseVisualStyleBackColor = true;
            // 
            // btnFindUser
            // 
            btnFindUser.Location = new Point(404, 99);
            btnFindUser.Name = "btnFindUser";
            btnFindUser.Size = new Size(94, 29);
            btnFindUser.TabIndex = 4;
            btnFindUser.Text = "Find user";
            btnFindUser.UseVisualStyleBackColor = true;
            // 
            // txtName
            // 
            txtName.Location = new Point(206, 96);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 5;
            // 
            // cmbMedicalProfile
            // 
            cmbMedicalProfile.FormattingEnabled = true;
            cmbMedicalProfile.Location = new Point(206, 36);
            cmbMedicalProfile.Name = "cmbMedicalProfile";
            cmbMedicalProfile.Size = new Size(125, 28);
            cmbMedicalProfile.TabIndex = 6;
            // 
            // dgvGetAllUsers
            // 
            dgvGetAllUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGetAllUsers.Location = new Point(29, 173);
            dgvGetAllUsers.Name = "dgvGetAllUsers";
            dgvGetAllUsers.RowHeadersWidth = 51;
            dgvGetAllUsers.RowTemplate.Height = 29;
            dgvGetAllUsers.Size = new Size(502, 255);
            dgvGetAllUsers.TabIndex = 7;
            // 
            // UCSearchUser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvGetAllUsers);
            Controls.Add(cmbMedicalProfile);
            Controls.Add(txtName);
            Controls.Add(btnFindUser);
            Controls.Add(btnShow);
            Controls.Add(btnDetails);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "UCSearchUser";
            Size = new Size(618, 509);
            ((System.ComponentModel.ISupportInitialize)dgvGetAllUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Label label1;
        public Label label2;
        public Button btnDetails;
        public Button btnShow;
        public Button btnFindUser;
        public TextBox txtName;
        public ComboBox cmbMedicalProfile;
        public DataGridView dgvGetAllUsers;
    }
}
