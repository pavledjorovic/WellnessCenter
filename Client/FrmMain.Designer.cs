namespace Client
{
    partial class FrmMain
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
            mnMain = new MenuStrip();
            userToolStripMenuItem = new ToolStripMenuItem();
            itemAddUser = new ToolStripMenuItem();
            itemSearchUser = new ToolStripMenuItem();
            reservationToolStripMenuItem = new ToolStripMenuItem();
            itemCreateReservation = new ToolStripMenuItem();
            itemSearchReservation = new ToolStripMenuItem();
            employeeToolStripMenuItem = new ToolStripMenuItem();
            itemCertificate = new ToolStripMenuItem();
            pnlMain = new Panel();
            mnMain.SuspendLayout();
            SuspendLayout();
            // 
            // mnMain
            // 
            mnMain.BackColor = SystemColors.ActiveCaption;
            mnMain.Dock = DockStyle.Left;
            mnMain.GripStyle = ToolStripGripStyle.Visible;
            mnMain.ImageScalingSize = new Size(20, 20);
            mnMain.Items.AddRange(new ToolStripItem[] { userToolStripMenuItem, reservationToolStripMenuItem, employeeToolStripMenuItem });
            mnMain.Location = new Point(0, 0);
            mnMain.Name = "mnMain";
            mnMain.Size = new Size(103, 450);
            mnMain.TabIndex = 0;
            mnMain.Text = "menuStrip1";
            // 
            // userToolStripMenuItem
            // 
            userToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { itemAddUser, itemSearchUser });
            userToolStripMenuItem.Name = "userToolStripMenuItem";
            userToolStripMenuItem.Size = new Size(96, 24);
            userToolStripMenuItem.Text = "User";
            // 
            // itemAddUser
            // 
            itemAddUser.Name = "itemAddUser";
            itemAddUser.Size = new Size(167, 26);
            itemAddUser.Text = "Add user";
            // 
            // itemSearchUser
            // 
            itemSearchUser.Name = "itemSearchUser";
            itemSearchUser.Size = new Size(167, 26);
            itemSearchUser.Text = "Search user";
            // 
            // reservationToolStripMenuItem
            // 
            reservationToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { itemCreateReservation, itemSearchReservation });
            reservationToolStripMenuItem.Name = "reservationToolStripMenuItem";
            reservationToolStripMenuItem.Size = new Size(96, 24);
            reservationToolStripMenuItem.Text = "Reservation";
            // 
            // itemCreateReservation
            // 
            itemCreateReservation.Name = "itemCreateReservation";
            itemCreateReservation.Size = new Size(213, 26);
            itemCreateReservation.Text = "Create reservation";
            // 
            // itemSearchReservation
            // 
            itemSearchReservation.Name = "itemSearchReservation";
            itemSearchReservation.Size = new Size(213, 26);
            itemSearchReservation.Text = "Search reservation";
            // 
            // employeeToolStripMenuItem
            // 
            employeeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { itemCertificate });
            employeeToolStripMenuItem.Name = "employeeToolStripMenuItem";
            employeeToolStripMenuItem.Size = new Size(96, 24);
            employeeToolStripMenuItem.Text = "Employee";
            // 
            // itemCertificate
            // 
            itemCertificate.Name = "itemCertificate";
            itemCertificate.Size = new Size(160, 26);
            itemCertificate.Text = "Certificate";
            // 
            // pnlMain
            // 
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(103, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(697, 450);
            pnlMain.TabIndex = 1;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlMain);
            Controls.Add(mnMain);
            MainMenuStrip = mnMain;
            Name = "FrmMain";
            Text = "Wellness Center";
            mnMain.ResumeLayout(false);
            mnMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip mnMain;
        private Panel pnlMain;
        private ToolStripMenuItem userToolStripMenuItem;
        private ToolStripMenuItem itemAddUser;
        private ToolStripMenuItem itemSearchUser;
        private ToolStripMenuItem reservationToolStripMenuItem;
        private ToolStripMenuItem itemCreateReservation;
        private ToolStripMenuItem itemSearchReservation;
        private ToolStripMenuItem employeeToolStripMenuItem;
        private ToolStripMenuItem itemCertificate;
    }
}