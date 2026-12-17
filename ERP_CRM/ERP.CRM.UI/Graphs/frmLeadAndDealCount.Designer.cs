namespace atACC.CRM.UI.Graphs
{
    partial class frmLeadAndDealCount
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLeadAndDealCount));
            this.lblDownArrowEmployee = new atACCFramework.UserControls.atLabel();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.lblDownArrowPeriods = new atACCFramework.UserControls.atLabel();
            this.lblPeriods = new atACCFramework.UserControls.atLabel();
            this.cmbPeriods = new atACCFramework.UserControls.ComboBoxExt();
            this.lblTitle = new atACCFramework.UserControls.atLabel();
            this.cmbEmployee = new atACCFramework.UserControls.ComboBoxExt();
            this.cpBarLead = new atACCFramework.UserControls.UserControls.CircularProgressBar();
            this.cpBarDeal = new atACCFramework.UserControls.UserControls.CircularProgressBar();
            this.lblDownArrowLeadStatus = new atACCFramework.UserControls.atLabel();
            this.lblLeadStatus = new atACCFramework.UserControls.atLabel();
            this.cmbLeadStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbDealStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDownArrowDealStatus = new atACCFramework.UserControls.atLabel();
            this.lblDealStatus = new atACCFramework.UserControls.atLabel();
            this.pnlLeadIdentifier = new atACCFramework.UserControls.atGradientPanel();
            this.lblDeal = new atACCFramework.UserControls.atLabel();
            this.lblLead = new atACCFramework.UserControls.atLabel();
            this.pnlDealIdentifier = new atACCFramework.UserControls.atGradientPanel();
            this.lblPendingLeadCount = new atACCFramework.UserControls.atLabel();
            this.lblPendingDealCount = new atACCFramework.UserControls.atLabel();
            this.lblLeadNoRecord = new atACCFramework.UserControls.atLabel();
            this.lblDealNoRecord = new atACCFramework.UserControls.atLabel();
            this.SuspendLayout();
            // 
            // lblDownArrowEmployee
            // 
            resources.ApplyResources(this.lblDownArrowEmployee, "lblDownArrowEmployee");
            this.lblDownArrowEmployee.BackColor = System.Drawing.Color.Transparent;
            this.lblDownArrowEmployee.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDownArrowEmployee.Name = "lblDownArrowEmployee";
            this.lblDownArrowEmployee.RequiredField = false;
            this.lblDownArrowEmployee.Click += new System.EventHandler(this.lblDownArrowEmployee_Click);
            // 
            // lblEmployee
            // 
            resources.ApplyResources(this.lblEmployee, "lblEmployee");
            this.lblEmployee.BackColor = System.Drawing.Color.Transparent;
            this.lblEmployee.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.RequiredField = false;
            // 
            // lblDownArrowPeriods
            // 
            resources.ApplyResources(this.lblDownArrowPeriods, "lblDownArrowPeriods");
            this.lblDownArrowPeriods.BackColor = System.Drawing.Color.Transparent;
            this.lblDownArrowPeriods.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDownArrowPeriods.Name = "lblDownArrowPeriods";
            this.lblDownArrowPeriods.RequiredField = false;
            this.lblDownArrowPeriods.Click += new System.EventHandler(this.lblDownArrowPeriods_Click);
            // 
            // lblPeriods
            // 
            resources.ApplyResources(this.lblPeriods, "lblPeriods");
            this.lblPeriods.BackColor = System.Drawing.Color.Transparent;
            this.lblPeriods.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblPeriods.Name = "lblPeriods";
            this.lblPeriods.RequiredField = false;
            // 
            // cmbPeriods
            // 
            resources.ApplyResources(this.cmbPeriods, "cmbPeriods");
            this.cmbPeriods.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPeriods.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPeriods.DropDownHeight = 300;
            this.cmbPeriods.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriods.FormattingEnabled = true;
            this.cmbPeriods.Name = "cmbPeriods";
            this.cmbPeriods.SelectedIndexChanged += new System.EventHandler(this.cmbPeriods_SelectedIndexChanged);
            this.cmbPeriods.SelectedValueChanged += new System.EventHandler(this.cmbPeriods_SelectedValueChanged);
            // 
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.RequiredField = false;
            // 
            // cmbEmployee
            // 
            resources.ApplyResources(this.cmbEmployee, "cmbEmployee");
            this.cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployee.DropDownHeight = 300;
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.SelectedIndexChanged += new System.EventHandler(this.cmbEmployee_SelectedIndexChanged);
            this.cmbEmployee.SelectedValueChanged += new System.EventHandler(this.cmbEmployee_SelectedValueChanged);
            // 
            // cpBarLead
            // 
            resources.ApplyResources(this.cpBarLead, "cpBarLead");
            this.cpBarLead.ForeColor = System.Drawing.Color.DimGray;
            this.cpBarLead.LineColor = System.Drawing.Color.Silver;
            this.cpBarLead.Maximum = ((long)(100));
            this.cpBarLead.Name = "cpBarLead";
            this.cpBarLead.ProgressColor1 = System.Drawing.Color.SteelBlue;
            this.cpBarLead.ProgressColor2 = System.Drawing.Color.LightSkyBlue;
            this.cpBarLead.ProgressShape = atACCFramework.UserControls.UserControls.CircularProgressBar._ProgressShape.Flat;
            this.cpBarLead.Value = ((long)(57));
            // 
            // cpBarDeal
            // 
            resources.ApplyResources(this.cpBarDeal, "cpBarDeal");
            this.cpBarDeal.ForeColor = System.Drawing.Color.DimGray;
            this.cpBarDeal.LineColor = System.Drawing.Color.Silver;
            this.cpBarDeal.Maximum = ((long)(100));
            this.cpBarDeal.Name = "cpBarDeal";
            this.cpBarDeal.ProgressColor1 = System.Drawing.Color.Orange;
            this.cpBarDeal.ProgressColor2 = System.Drawing.Color.Goldenrod;
            this.cpBarDeal.ProgressShape = atACCFramework.UserControls.UserControls.CircularProgressBar._ProgressShape.Flat;
            this.cpBarDeal.Value = ((long)(57));
            // 
            // lblDownArrowLeadStatus
            // 
            resources.ApplyResources(this.lblDownArrowLeadStatus, "lblDownArrowLeadStatus");
            this.lblDownArrowLeadStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblDownArrowLeadStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDownArrowLeadStatus.Name = "lblDownArrowLeadStatus";
            this.lblDownArrowLeadStatus.RequiredField = false;
            this.lblDownArrowLeadStatus.Click += new System.EventHandler(this.lblDownArrowLeadStatus_Click);
            // 
            // lblLeadStatus
            // 
            resources.ApplyResources(this.lblLeadStatus, "lblLeadStatus");
            this.lblLeadStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblLeadStatus.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblLeadStatus.Name = "lblLeadStatus";
            this.lblLeadStatus.RequiredField = false;
            // 
            // cmbLeadStatus
            // 
            resources.ApplyResources(this.cmbLeadStatus, "cmbLeadStatus");
            this.cmbLeadStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLeadStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLeadStatus.DropDownHeight = 300;
            this.cmbLeadStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLeadStatus.FormattingEnabled = true;
            this.cmbLeadStatus.Name = "cmbLeadStatus";
            this.cmbLeadStatus.SelectedIndexChanged += new System.EventHandler(this.cmbLeadStatus_SelectedIndexChanged);
            this.cmbLeadStatus.SelectedValueChanged += new System.EventHandler(this.cmbLeadStatus_SelectedValueChanged);
            // 
            // cmbDealStatus
            // 
            resources.ApplyResources(this.cmbDealStatus, "cmbDealStatus");
            this.cmbDealStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDealStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDealStatus.DropDownHeight = 300;
            this.cmbDealStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDealStatus.FormattingEnabled = true;
            this.cmbDealStatus.Name = "cmbDealStatus";
            this.cmbDealStatus.SelectedIndexChanged += new System.EventHandler(this.cmbDealStatus_SelectedIndexChanged);
            this.cmbDealStatus.SelectedValueChanged += new System.EventHandler(this.cmbDealStatus_SelectedValueChanged);
            // 
            // lblDownArrowDealStatus
            // 
            resources.ApplyResources(this.lblDownArrowDealStatus, "lblDownArrowDealStatus");
            this.lblDownArrowDealStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblDownArrowDealStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDownArrowDealStatus.Name = "lblDownArrowDealStatus";
            this.lblDownArrowDealStatus.RequiredField = false;
            this.lblDownArrowDealStatus.Click += new System.EventHandler(this.lblDownArrowDealStatus_Click);
            // 
            // lblDealStatus
            // 
            resources.ApplyResources(this.lblDealStatus, "lblDealStatus");
            this.lblDealStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblDealStatus.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblDealStatus.Name = "lblDealStatus";
            this.lblDealStatus.RequiredField = false;
            // 
            // pnlLeadIdentifier
            // 
            resources.ApplyResources(this.pnlLeadIdentifier, "pnlLeadIdentifier");
            this.pnlLeadIdentifier.AllowMultiSelect = false;
            this.pnlLeadIdentifier.Angle = 0F;
            this.pnlLeadIdentifier.BottomColor = System.Drawing.Color.LightSkyBlue;
            this.pnlLeadIdentifier.Name = "pnlLeadIdentifier";
            this.pnlLeadIdentifier.Selected = false;
            this.pnlLeadIdentifier.TextAdjestmentHeight = 0;
            this.pnlLeadIdentifier.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlLeadIdentifier.TopColor = System.Drawing.Color.SteelBlue;
            // 
            // lblDeal
            // 
            resources.ApplyResources(this.lblDeal, "lblDeal");
            this.lblDeal.BackColor = System.Drawing.Color.White;
            this.lblDeal.Name = "lblDeal";
            this.lblDeal.RequiredField = false;
            // 
            // lblLead
            // 
            resources.ApplyResources(this.lblLead, "lblLead");
            this.lblLead.BackColor = System.Drawing.Color.White;
            this.lblLead.Name = "lblLead";
            this.lblLead.RequiredField = false;
            // 
            // pnlDealIdentifier
            // 
            resources.ApplyResources(this.pnlDealIdentifier, "pnlDealIdentifier");
            this.pnlDealIdentifier.AllowMultiSelect = false;
            this.pnlDealIdentifier.Angle = 0F;
            this.pnlDealIdentifier.BottomColor = System.Drawing.Color.Goldenrod;
            this.pnlDealIdentifier.Name = "pnlDealIdentifier";
            this.pnlDealIdentifier.Selected = false;
            this.pnlDealIdentifier.TextAdjestmentHeight = 0;
            this.pnlDealIdentifier.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlDealIdentifier.TopColor = System.Drawing.Color.Orange;
            // 
            // lblPendingLeadCount
            // 
            resources.ApplyResources(this.lblPendingLeadCount, "lblPendingLeadCount");
            this.lblPendingLeadCount.BackColor = System.Drawing.Color.White;
            this.lblPendingLeadCount.Name = "lblPendingLeadCount";
            this.lblPendingLeadCount.RequiredField = false;
            // 
            // lblPendingDealCount
            // 
            resources.ApplyResources(this.lblPendingDealCount, "lblPendingDealCount");
            this.lblPendingDealCount.BackColor = System.Drawing.Color.White;
            this.lblPendingDealCount.Name = "lblPendingDealCount";
            this.lblPendingDealCount.RequiredField = false;
            // 
            // lblLeadNoRecord
            // 
            resources.ApplyResources(this.lblLeadNoRecord, "lblLeadNoRecord");
            this.lblLeadNoRecord.BackColor = System.Drawing.Color.Transparent;
            this.lblLeadNoRecord.ForeColor = System.Drawing.Color.DarkGray;
            this.lblLeadNoRecord.Name = "lblLeadNoRecord";
            this.lblLeadNoRecord.RequiredField = false;
            // 
            // lblDealNoRecord
            // 
            resources.ApplyResources(this.lblDealNoRecord, "lblDealNoRecord");
            this.lblDealNoRecord.BackColor = System.Drawing.Color.Transparent;
            this.lblDealNoRecord.ForeColor = System.Drawing.Color.DarkGray;
            this.lblDealNoRecord.Name = "lblDealNoRecord";
            this.lblDealNoRecord.RequiredField = false;
            // 
            // frmLeadAndDealCount
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblDealNoRecord);
            this.Controls.Add(this.lblLeadNoRecord);
            this.Controls.Add(this.lblPendingDealCount);
            this.Controls.Add(this.lblPendingLeadCount);
            this.Controls.Add(this.lblLead);
            this.Controls.Add(this.pnlDealIdentifier);
            this.Controls.Add(this.lblDeal);
            this.Controls.Add(this.pnlLeadIdentifier);
            this.Controls.Add(this.lblDealStatus);
            this.Controls.Add(this.lblDownArrowDealStatus);
            this.Controls.Add(this.cmbDealStatus);
            this.Controls.Add(this.lblDownArrowLeadStatus);
            this.Controls.Add(this.lblLeadStatus);
            this.Controls.Add(this.cmbLeadStatus);
            this.Controls.Add(this.cpBarDeal);
            this.Controls.Add(this.cpBarLead);
            this.Controls.Add(this.lblDownArrowEmployee);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.lblDownArrowPeriods);
            this.Controls.Add(this.lblPeriods);
            this.Controls.Add(this.cmbPeriods);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.cmbEmployee);
            this.Name = "frmLeadAndDealCount";
            this.Load += new System.EventHandler(this.frmLeadAndDealCount_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblDownArrowEmployee;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.atLabel lblDownArrowPeriods;
        private atACCFramework.UserControls.atLabel lblPeriods;
        private atACCFramework.UserControls.ComboBoxExt cmbPeriods;
        private atACCFramework.UserControls.atLabel lblTitle;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployee;
        private atACCFramework.UserControls.UserControls.CircularProgressBar cpBarLead;
        private atACCFramework.UserControls.UserControls.CircularProgressBar cpBarDeal;
        private atACCFramework.UserControls.atLabel lblDownArrowLeadStatus;
        private atACCFramework.UserControls.atLabel lblLeadStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbLeadStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbDealStatus;
        private atACCFramework.UserControls.atLabel lblDownArrowDealStatus;
        private atACCFramework.UserControls.atLabel lblDealStatus;
        private atACCFramework.UserControls.atGradientPanel pnlLeadIdentifier;
        private atACCFramework.UserControls.atLabel lblDeal;
        private atACCFramework.UserControls.atLabel lblLead;
        private atACCFramework.UserControls.atGradientPanel pnlDealIdentifier;
        private atACCFramework.UserControls.atLabel lblPendingLeadCount;
        private atACCFramework.UserControls.atLabel lblPendingDealCount;
        private atACCFramework.UserControls.atLabel lblLeadNoRecord;
        private atACCFramework.UserControls.atLabel lblDealNoRecord;
    }
}
