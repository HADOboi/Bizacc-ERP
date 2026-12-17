namespace atACC.CRM.UI.Graphs
{
    partial class frmReminder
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReminder));
            this.gpBackground = new System.Windows.Forms.GroupBox();
            this.lblReportTo = new System.Windows.Forms.Label();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblReminderDate = new System.Windows.Forms.Label();
            this.btnView = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            this.gpBackground.SuspendLayout();
            this.SuspendLayout();
            // 
            // gpBackground
            // 
            resources.ApplyResources(this.gpBackground, "gpBackground");
            this.gpBackground.Controls.Add(this.lblReportTo);
            this.gpBackground.Controls.Add(this.lblHeading);
            this.gpBackground.Controls.Add(this.lblReminderDate);
            this.gpBackground.Controls.Add(this.btnView);
            this.gpBackground.Controls.Add(this.lblMessage);
            this.gpBackground.Name = "gpBackground";
            this.gpBackground.TabStop = false;
            // 
            // lblReportTo
            // 
            resources.ApplyResources(this.lblReportTo, "lblReportTo");
            this.lblReportTo.Name = "lblReportTo";
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblHeading.Name = "lblHeading";
            // 
            // lblReminderDate
            // 
            resources.ApplyResources(this.lblReminderDate, "lblReminderDate");
            this.lblReminderDate.Name = "lblReminderDate";
            // 
            // btnView
            // 
            resources.ApplyResources(this.btnView, "btnView");
            this.btnView.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnView.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnView.FlatAppearance.BorderSize = 0;
            this.btnView.ForeColor = System.Drawing.Color.White;
            this.btnView.Name = "btnView";
            this.btnView.UseVisualStyleBackColor = false;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // lblMessage
            // 
            resources.ApplyResources(this.lblMessage, "lblMessage");
            this.lblMessage.Name = "lblMessage";
            // 
            // frmReminder
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.gpBackground);
            this.Name = "frmReminder";
            this.gpBackground.ResumeLayout(false);
            this.gpBackground.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gpBackground;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblReminderDate;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblReportTo;
    }
}
