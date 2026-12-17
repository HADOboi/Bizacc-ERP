namespace atACC.HTL.UI.UserControls
{
    partial class atBookingReminderView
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(atBookingReminderView));
            this.grpReminder = new System.Windows.Forms.GroupBox();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblRoomNoCap = new System.Windows.Forms.Label();
            this.lblVoucherNo = new System.Windows.Forms.Label();
            this.lblVoucherNoCap = new System.Windows.Forms.Label();
            this.lblRoomNo = new System.Windows.Forms.Label();
            this.lblBookingDate = new System.Windows.Forms.Label();
            this.btnok = new System.Windows.Forms.Button();
            this.lblGuestName = new System.Windows.Forms.Label();
            this.grpReminder.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpReminder
            // 
            resources.ApplyResources(this.grpReminder, "grpReminder");
            this.grpReminder.BackColor = System.Drawing.Color.White;
            this.grpReminder.Controls.Add(this.lblHeading);
            this.grpReminder.Controls.Add(this.lblRoomNoCap);
            this.grpReminder.Controls.Add(this.lblVoucherNo);
            this.grpReminder.Controls.Add(this.lblVoucherNoCap);
            this.grpReminder.Controls.Add(this.lblRoomNo);
            this.grpReminder.Controls.Add(this.lblBookingDate);
            this.grpReminder.Controls.Add(this.btnok);
            this.grpReminder.Controls.Add(this.lblGuestName);
            this.grpReminder.Name = "grpReminder";
            this.grpReminder.TabStop = false;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.lblHeading.Name = "lblHeading";
            // 
            // lblRoomNoCap
            // 
            resources.ApplyResources(this.lblRoomNoCap, "lblRoomNoCap");
            this.lblRoomNoCap.Name = "lblRoomNoCap";
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Name = "lblVoucherNo";
            // 
            // lblVoucherNoCap
            // 
            resources.ApplyResources(this.lblVoucherNoCap, "lblVoucherNoCap");
            this.lblVoucherNoCap.Name = "lblVoucherNoCap";
            // 
            // lblRoomNo
            // 
            resources.ApplyResources(this.lblRoomNo, "lblRoomNo");
            this.lblRoomNo.Name = "lblRoomNo";
            // 
            // lblBookingDate
            // 
            resources.ApplyResources(this.lblBookingDate, "lblBookingDate");
            this.lblBookingDate.Name = "lblBookingDate";
            // 
            // btnok
            // 
            resources.ApplyResources(this.btnok, "btnok");
            this.btnok.BackColor = System.Drawing.Color.MediumVioletRed;
            this.btnok.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnok.FlatAppearance.BorderSize = 0;
            this.btnok.ForeColor = System.Drawing.Color.White;
            this.btnok.Name = "btnok";
            this.btnok.UseVisualStyleBackColor = false;
            this.btnok.Click += new System.EventHandler(this.btnok_Click);
            // 
            // lblGuestName
            // 
            resources.ApplyResources(this.lblGuestName, "lblGuestName");
            this.lblGuestName.Name = "lblGuestName";
            // 
            // atBookingReminderView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grpReminder);
            this.Name = "atBookingReminderView";
            this.grpReminder.ResumeLayout(false);
            this.grpReminder.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpReminder;
        private System.Windows.Forms.Label lblRoomNo;
        private System.Windows.Forms.Label lblBookingDate;
        private System.Windows.Forms.Button btnok;
        private System.Windows.Forms.Label lblGuestName;
        private System.Windows.Forms.Label lblRoomNoCap;
        private System.Windows.Forms.Label lblVoucherNo;
        private System.Windows.Forms.Label lblVoucherNoCap;
        private System.Windows.Forms.Label lblHeading;
    }
}