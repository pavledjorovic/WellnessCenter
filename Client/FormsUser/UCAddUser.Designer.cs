namespace Client.FormsUser
{
    partial class UCAddUser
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
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtEmail = new TextBox();
            cmbMedicalProfile = new ComboBox();
            btnAdd = new Button();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 62);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 1;
            label2.Text = "FirstName";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(48, 119);
            label1.Name = "label1";
            label1.Size = new Size(75, 20);
            label1.TabIndex = 2;
            label1.Text = "LastName";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(76, 169);
            label3.Name = "label3";
            label3.Size = new Size(46, 20);
            label3.TabIndex = 3;
            label3.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 220);
            label4.Name = "label4";
            label4.Size = new Size(120, 20);
            label4.TabIndex = 4;
            label4.Text = "Health condition";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(173, 59);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(125, 27);
            txtFirstName.TabIndex = 7;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(173, 116);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(125, 27);
            txtLastName.TabIndex = 8;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(173, 166);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(125, 27);
            txtEmail.TabIndex = 9;
            // 
            // cmbMedicalProfile
            // 
            cmbMedicalProfile.FormattingEnabled = true;
            cmbMedicalProfile.Location = new Point(173, 217);
            cmbMedicalProfile.Name = "cmbMedicalProfile";
            cmbMedicalProfile.Size = new Size(125, 28);
            cmbMedicalProfile.TabIndex = 10;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(103, 283);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // UCAddUser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnAdd);
            Controls.Add(cmbMedicalProfile);
            Controls.Add(txtEmail);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(label2);
            Name = "UCAddUser";
            Size = new Size(325, 354);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Label label2;
        public Label label1;
        public Label label3;
        public Label label4;
        public TextBox txtFirstName;
        public TextBox txtLastName;
        public TextBox txtEmail;
        public ComboBox cmbMedicalProfile;
        public Button btnAdd;
    }
}
