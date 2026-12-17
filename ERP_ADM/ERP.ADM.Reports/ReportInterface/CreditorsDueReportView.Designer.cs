namespace atACC.ADM.Reports
{
    partial class CreditorsDueReportView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreditorsDueReportView));
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.grpRadioButtons = new atACCFramework.UserControls.atGroupBox();
            this.radDue = new atACCFramework.UserControls.atRadioButton();
            this.radOverDue = new atACCFramework.UserControls.atRadioButton();
            this.ucReportCriteria = new atACCFramework.UserControls.ucReportCriteria();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.label3 = new System.Windows.Forms.Label();
            this.chkIgnoreZeroDueDays = new atACCFramework.UserControls.atCheckBox();
            this.chkPartyVoucherDate = new atACCFramework.UserControls.atCheckBox();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.cmbGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.atPanel1.SuspendLayout();
            this.grpRadioButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // atPanel1
            // 
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.grpRadioButtons);
            this.atPanel1.Name = "atPanel1";
            // 
            // grpRadioButtons
            // 
            resources.ApplyResources(this.grpRadioButtons, "grpRadioButtons");
            this.grpRadioButtons.BackColor = System.Drawing.Color.Transparent;
            this.grpRadioButtons.Controls.Add(this.radDue);
            this.grpRadioButtons.Controls.Add(this.radOverDue);
            this.grpRadioButtons.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.grpRadioButtons.Name = "grpRadioButtons";
            this.grpRadioButtons.TabStop = false;
            // 
            // radDue
            // 
            resources.ApplyResources(this.radDue, "radDue");
            this.radDue.Checked = true;
            this.radDue.Name = "radDue";
            this.radDue.TabStop = true;
            this.radDue.UseVisualStyleBackColor = true;
            // 
            // radOverDue
            // 
            resources.ApplyResources(this.radOverDue, "radOverDue");
            this.radOverDue.Name = "radOverDue";
            this.radOverDue.UseVisualStyleBackColor = true;
            // 
            // ucReportCriteria
            // 
            this.ucReportCriteria.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ucReportCriteria, "ucReportCriteria");
            this.ucReportCriteria.FromDate = new System.DateTime(2019, 2, 18, 19, 13, 55, 0);
            this.ucReportCriteria.Name = "ucReportCriteria";
            this.ucReportCriteria.ToDate = new System.DateTime(2019, 2, 18, 19, 13, 55, 997);
            // 
            // cmbBranch
            // 
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Name = "cmbBranch";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // chkIgnoreZeroDueDays
            // 
            resources.ApplyResources(this.chkIgnoreZeroDueDays, "chkIgnoreZeroDueDays");
            this.chkIgnoreZeroDueDays.Checked = true;
            this.chkIgnoreZeroDueDays.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIgnoreZeroDueDays.Name = "chkIgnoreZeroDueDays";
            this.chkIgnoreZeroDueDays.UseVisualStyleBackColor = true;
            // 
            // chkPartyVoucherDate
            // 
            resources.ApplyResources(this.chkPartyVoucherDate, "chkPartyVoucherDate");
            this.chkPartyVoucherDate.Name = "chkPartyVoucherDate";
            this.chkPartyVoucherDate.UseVisualStyleBackColor = true;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // cmbGroup
            // 
            this.cmbGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbGroup.DropDownHeight = 300;
            resources.ApplyResources(this.cmbGroup, "cmbGroup");
            this.cmbGroup.FormattingEnabled = true;
            this.cmbGroup.Name = "cmbGroup";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // CreditorsDueReportView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cmbGroup);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chkPartyVoucherDate);
            this.Controls.Add(this.chkIgnoreZeroDueDays);
            this.Controls.Add(this.cmbBranch);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ucReportCriteria);
            this.Controls.Add(this.atPanel1);
            this.Name = "CreditorsDueReportView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.DebtorsDueReportView_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.CreditorsDueReportView_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.DebtorsDueReportView_atValidate);
            this.Load += new System.EventHandler(this.DebtorsDueReportView_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.atPanel1, 0);
            this.Controls.SetChildIndex(this.ucReportCriteria, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.cmbBranch, 0);
            this.Controls.SetChildIndex(this.chkIgnoreZeroDueDays, 0);
            this.Controls.SetChildIndex(this.chkPartyVoucherDate, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.cmbGroup, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.atPanel1.ResumeLayout(false);
            this.grpRadioButtons.ResumeLayout(false);
            this.grpRadioButtons.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atRadioButton radOverDue;
        private atACCFramework.UserControls.atRadioButton radDue;
        private atACCFramework.UserControls.ucReportCriteria ucReportCriteria;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private System.Windows.Forms.Label label3;
        private atACCFramework.UserControls.atCheckBox chkIgnoreZeroDueDays;
        private atACCFramework.UserControls.atCheckBox chkPartyVoucherDate;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atGroupBox grpRadioButtons;
        private atACCFramework.UserControls.ComboBoxExt cmbGroup;
        private System.Windows.Forms.Label label1;
    }
}