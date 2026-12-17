namespace atACC.ADM.Masters
{
    partial class POSReportView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(POSReportView));
            this.lblCloseCash = new atACCFramework.UserControls.atLabel();
            this.ucReportCriteria = new atACCFramework.UserControls.ucReportCriteria();
            this.cmbSalesMan = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDepot = new atACCFramework.UserControls.atLabel();
            this.atGroupBox1 = new atACCFramework.UserControls.atGroupBox();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.chkSummary = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.atGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblCloseCash);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // lblCloseCash
            // 
            resources.ApplyResources(this.lblCloseCash, "lblCloseCash");
            this.lblCloseCash.Editable = false;
            this.lblCloseCash.Edited = false;
            this.lblCloseCash.Name = "lblCloseCash";
            this.lblCloseCash.RequiredField = false;
            // 
            // ucReportCriteria
            // 
            this.ucReportCriteria.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ucReportCriteria, "ucReportCriteria");
            this.ucReportCriteria.FromDate = new System.DateTime(2019, 2, 18, 19, 13, 55, 0);
            this.ucReportCriteria.Name = "ucReportCriteria";
            this.ucReportCriteria.ToDate = new System.DateTime(2019, 2, 18, 19, 13, 55, 997);
            // 
            // cmbSalesMan
            // 
            resources.ApplyResources(this.cmbSalesMan, "cmbSalesMan");
            this.cmbSalesMan.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalesMan.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalesMan.DropDownHeight = 300;
            this.cmbSalesMan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSalesMan.FormattingEnabled = true;
            this.cmbSalesMan.Name = "cmbSalesMan";
            // 
            // lblDepot
            // 
            resources.ApplyResources(this.lblDepot, "lblDepot");
            this.lblDepot.Editable = false;
            this.lblDepot.Edited = false;
            this.lblDepot.Name = "lblDepot";
            this.lblDepot.RequiredField = false;
            // 
            // atGroupBox1
            // 
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.cmbBranchName);
            this.atGroupBox1.Controls.Add(this.lblBranch);
            this.atGroupBox1.Controls.Add(this.cmbSalesMan);
            this.atGroupBox1.Controls.Add(this.lblDepot);
            resources.ApplyResources(this.atGroupBox1, "atGroupBox1");
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.TabStop = false;
            // 
            // cmbBranchName
            // 
            resources.ApplyResources(this.cmbBranchName, "cmbBranchName");
            this.cmbBranchName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranchName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranchName.DropDownHeight = 300;
            this.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranchName.FormattingEnabled = true;
            this.cmbBranchName.Name = "cmbBranchName";
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.lblBranch.Editable = false;
            this.lblBranch.Edited = false;
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // chkSummary
            // 
            resources.ApplyResources(this.chkSummary, "chkSummary");
            this.chkSummary.Name = "chkSummary";
            this.chkSummary.UseVisualStyleBackColor = true;
            // 
            // POSReportView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.chkSummary);
            this.Controls.Add(this.atGroupBox1);
            this.Controls.Add(this.ucReportCriteria);
            this.Name = "POSReportView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.POSReportView_atPreviewClick);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.POSReportView_atSubReportProcessing);
            this.Load += new System.EventHandler(this.POSReportView_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.ucReportCriteria, 0);
            this.Controls.SetChildIndex(this.atGroupBox1, 0);
            this.Controls.SetChildIndex(this.chkSummary, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.atGroupBox1.ResumeLayout(false);
            this.atGroupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblCloseCash;
        private atACCFramework.UserControls.ucReportCriteria ucReportCriteria;
        private atACCFramework.UserControls.ComboBoxExt cmbSalesMan;
        private atACCFramework.UserControls.atLabel lblDepot;
        private atACCFramework.UserControls.atGroupBox atGroupBox1;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private atACCFramework.UserControls.atLabel lblBranch;
        private System.Windows.Forms.CheckBox chkSummary;
    }
}