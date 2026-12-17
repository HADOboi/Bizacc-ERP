namespace atACC.CRM.UI.Graphs
{
    partial class frmReminderDetailView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReminderDetailView));
            this.lblReminderDate = new atACCFramework.UserControls.atLabel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.lblMessage = new atACCFramework.UserControls.atLabel();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.lblRegisteredByCap = new atACCFramework.UserControls.atLabel();
            this.lblReportToCap = new atACCFramework.UserControls.atLabel();
            this.lblReportTo = new atACCFramework.UserControls.atLabel();
            this.lblRegisteredBy = new atACCFramework.UserControls.atLabel();
            this.btnTimeLogo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblReminderDate
            // 
            resources.ApplyResources(this.lblReminderDate, "lblReminderDate");
            this.lblReminderDate.Name = "lblReminderDate";
            this.lblReminderDate.RequiredField = false;
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblMessage
            // 
            resources.ApplyResources(this.lblMessage, "lblMessage");
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.RequiredField = false;
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // lblRegisteredByCap
            // 
            resources.ApplyResources(this.lblRegisteredByCap, "lblRegisteredByCap");
            this.lblRegisteredByCap.Name = "lblRegisteredByCap";
            this.lblRegisteredByCap.RequiredField = false;
            // 
            // lblReportToCap
            // 
            resources.ApplyResources(this.lblReportToCap, "lblReportToCap");
            this.lblReportToCap.Name = "lblReportToCap";
            this.lblReportToCap.RequiredField = false;
            // 
            // lblReportTo
            // 
            resources.ApplyResources(this.lblReportTo, "lblReportTo");
            this.lblReportTo.Name = "lblReportTo";
            this.lblReportTo.RequiredField = false;
            // 
            // lblRegisteredBy
            // 
            resources.ApplyResources(this.lblRegisteredBy, "lblRegisteredBy");
            this.lblRegisteredBy.Name = "lblRegisteredBy";
            this.lblRegisteredBy.RequiredField = false;
            // 
            // btnTimeLogo
            // 
            resources.ApplyResources(this.btnTimeLogo, "btnTimeLogo");
            this.btnTimeLogo.BackColor = System.Drawing.Color.Transparent;
            this.btnTimeLogo.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.btnTimeLogo.FlatAppearance.BorderSize = 0;
            this.btnTimeLogo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnTimeLogo.ForeColor = System.Drawing.Color.White;
            this.btnTimeLogo.Name = "btnTimeLogo";
            this.btnTimeLogo.UseVisualStyleBackColor = false;
            // 
            // frmReminderDetailView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnTimeLogo);
            this.Controls.Add(this.lblRegisteredBy);
            this.Controls.Add(this.lblReportTo);
            this.Controls.Add(this.lblReportToCap);
            this.Controls.Add(this.lblReminderDate);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.lblRegisteredByCap);
            this.Controls.Add(this.btnOK);
            this.Name = "frmReminderDetailView";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblReminderDate;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atLabel lblMessage;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atLabel lblRegisteredByCap;
        private atACCFramework.UserControls.atLabel lblReportToCap;
        private atACCFramework.UserControls.atLabel lblReportTo;
        private atACCFramework.UserControls.atLabel lblRegisteredBy;
        private System.Windows.Forms.Button btnTimeLogo;
    }
}