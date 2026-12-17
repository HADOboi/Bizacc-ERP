namespace atACC.ANI.Reports
{
    partial class frmBatchExpiryReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBatchExpiryReport));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.rbtDay = new atACCFramework.UserControls.atRadioButton();
            this.rbtPeriod = new atACCFramework.UserControls.atRadioButton();
            this.rbtBatchwise = new atACCFramework.UserControls.atRadioButton();
            this.rbtGroupwise = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtProductwise = new atACCFramework.UserControls.atRadioButton();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.grpProductWise = new atACCFramework.UserControls.atGroupBox();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.grpGroupWise = new atACCFramework.UserControls.atGroupBox();
            this.cmbGroupName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblGroupName = new atACCFramework.UserControls.atLabel();
            this.grpBatchWise = new atACCFramework.UserControls.atGroupBox();
            this.txtBatchName = new atACCFramework.UserControls.TextBoxExt();
            this.lblBatchName = new atACCFramework.UserControls.atLabel();
            this.txtDays = new atACCFramework.UserControls.TextBoxExt();
            this.grpDays = new atACCFramework.UserControls.atGroupBox();
            this.lblWithin = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.TabSearchPeriodRange = new atACCFramework.UserControls.atTabControl();
            this.tabDate = new System.Windows.Forms.TabPage();
            this.tabDays = new System.Windows.Forms.TabPage();
            this.pnlTabControl = new atACCFramework.UserControls.atPanel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.atPanel6 = new atACCFramework.UserControls.atPanel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.pnlCurrencyCriteria = new atACCFramework.UserControls.atPanel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.grpProductWise.SuspendLayout();
            this.grpGroupWise.SuspendLayout();
            this.grpBatchWise.SuspendLayout();
            this.grpDays.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.TabSearchPeriodRange.SuspendLayout();
            this.tabDate.SuspendLayout();
            this.tabDays.SuspendLayout();
            this.pnlTabControl.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.atPanel6.SuspendLayout();
            this.pnlCurrencyCriteria.SuspendLayout();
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
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // rbtDay
            // 
            resources.ApplyResources(this.rbtDay, "rbtDay");
            this.rbtDay.Name = "rbtDay";
            this.rbtDay.UseVisualStyleBackColor = true;
            this.rbtDay.CheckedChanged += new System.EventHandler(this.rbtDay_CheckedChanged);
            // 
            // rbtPeriod
            // 
            resources.ApplyResources(this.rbtPeriod, "rbtPeriod");
            this.rbtPeriod.Checked = true;
            this.rbtPeriod.Name = "rbtPeriod";
            this.rbtPeriod.TabStop = true;
            this.rbtPeriod.UseVisualStyleBackColor = true;
            this.rbtPeriod.CheckedChanged += new System.EventHandler(this.rbtPeriod_CheckedChanged);
            // 
            // rbtBatchwise
            // 
            resources.ApplyResources(this.rbtBatchwise, "rbtBatchwise");
            this.rbtBatchwise.Name = "rbtBatchwise";
            this.rbtBatchwise.UseVisualStyleBackColor = true;
            this.rbtBatchwise.CheckedChanged += new System.EventHandler(this.rbtBatchwise_CheckedChanged);
            // 
            // rbtGroupwise
            // 
            resources.ApplyResources(this.rbtGroupwise, "rbtGroupwise");
            this.rbtGroupwise.Name = "rbtGroupwise";
            this.rbtGroupwise.UseVisualStyleBackColor = true;
            this.rbtGroupwise.CheckedChanged += new System.EventHandler(this.rbtGroupwise_CheckedChanged);
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // rbtProductwise
            // 
            resources.ApplyResources(this.rbtProductwise, "rbtProductwise");
            this.rbtProductwise.Checked = true;
            this.rbtProductwise.Name = "rbtProductwise";
            this.rbtProductwise.TabStop = true;
            this.rbtProductwise.UseVisualStyleBackColor = true;
            this.rbtProductwise.CheckedChanged += new System.EventHandler(this.rbtProductwise_CheckedChanged);
            // 
            // ucrDatePicker
            // 
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            // 
            // grpProductWise
            // 
            this.grpProductWise.BackColor = System.Drawing.Color.Transparent;
            this.grpProductWise.Controls.Add(this.txtProductName);
            this.grpProductWise.Controls.Add(this.lblProductName);
            resources.ApplyResources(this.grpProductWise, "grpProductWise");
            this.grpProductWise.Name = "grpProductWise";
            this.grpProductWise.TabStop = false;
            // 
            // txtProductName
            // 
            resources.ApplyResources(this.txtProductName, "txtProductName");
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProductName.Format = null;
            this.txtProductName.isAllowNegative = false;
            this.txtProductName.isAllowSpecialChar = false;
            this.txtProductName.isNumbersOnly = false;
            this.txtProductName.isNumeric = false;
            this.txtProductName.isTouchable = false;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductName_KeyPress);
            // 
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            // 
            // grpGroupWise
            // 
            this.grpGroupWise.BackColor = System.Drawing.Color.Transparent;
            this.grpGroupWise.Controls.Add(this.cmbGroupName);
            this.grpGroupWise.Controls.Add(this.lblGroupName);
            resources.ApplyResources(this.grpGroupWise, "grpGroupWise");
            this.grpGroupWise.Name = "grpGroupWise";
            this.grpGroupWise.TabStop = false;
            // 
            // cmbGroupName
            // 
            this.cmbGroupName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbGroupName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbGroupName.DropDownHeight = 300;
            resources.ApplyResources(this.cmbGroupName, "cmbGroupName");
            this.cmbGroupName.FormattingEnabled = true;
            this.cmbGroupName.Name = "cmbGroupName";
            // 
            // lblGroupName
            // 
            resources.ApplyResources(this.lblGroupName, "lblGroupName");
            this.lblGroupName.Name = "lblGroupName";
            this.lblGroupName.RequiredField = false;
            // 
            // grpBatchWise
            // 
            this.grpBatchWise.BackColor = System.Drawing.Color.Transparent;
            this.grpBatchWise.Controls.Add(this.txtBatchName);
            this.grpBatchWise.Controls.Add(this.lblBatchName);
            resources.ApplyResources(this.grpBatchWise, "grpBatchWise");
            this.grpBatchWise.Name = "grpBatchWise";
            this.grpBatchWise.TabStop = false;
            // 
            // txtBatchName
            // 
            resources.ApplyResources(this.txtBatchName, "txtBatchName");
            this.txtBatchName.BackColor = System.Drawing.SystemColors.Window;
            this.txtBatchName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBatchName.Format = null;
            this.txtBatchName.isAllowNegative = false;
            this.txtBatchName.isAllowSpecialChar = false;
            this.txtBatchName.isNumbersOnly = false;
            this.txtBatchName.isNumeric = false;
            this.txtBatchName.isTouchable = false;
            this.txtBatchName.Name = "txtBatchName";
            this.txtBatchName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBatchName
            // 
            resources.ApplyResources(this.lblBatchName, "lblBatchName");
            this.lblBatchName.Name = "lblBatchName";
            this.lblBatchName.RequiredField = false;
            // 
            // txtDays
            // 
            resources.ApplyResources(this.txtDays, "txtDays");
            this.txtDays.BackColor = System.Drawing.SystemColors.Window;
            this.txtDays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDays.Format = null;
            this.txtDays.isAllowNegative = false;
            this.txtDays.isAllowSpecialChar = false;
            this.txtDays.isNumbersOnly = false;
            this.txtDays.isNumeric = true;
            this.txtDays.isTouchable = false;
            this.txtDays.Name = "txtDays";
            this.txtDays.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // grpDays
            // 
            this.grpDays.BackColor = System.Drawing.Color.Transparent;
            this.grpDays.Controls.Add(this.lblWithin);
            this.grpDays.Controls.Add(this.txtDays);
            resources.ApplyResources(this.grpDays, "grpDays");
            this.grpDays.Name = "grpDays";
            this.grpDays.TabStop = false;
            // 
            // lblWithin
            // 
            resources.ApplyResources(this.lblWithin, "lblWithin");
            this.lblWithin.Name = "lblWithin";
            this.lblWithin.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpProductWise);
            this.pnlMain.Controls.Add(this.grpGroupWise);
            this.pnlMain.Controls.Add(this.grpBatchWise);
            this.pnlMain.Name = "pnlMain";
            // 
            // TabSearchPeriodRange
            // 
            resources.ApplyResources(this.TabSearchPeriodRange, "TabSearchPeriodRange");
            this.TabSearchPeriodRange.Controls.Add(this.tabDate);
            this.TabSearchPeriodRange.Controls.Add(this.tabDays);
            this.TabSearchPeriodRange.Name = "TabSearchPeriodRange";
            this.TabSearchPeriodRange.SelectedIndex = 0;
            // 
            // tabDate
            // 
            this.tabDate.BackColor = System.Drawing.SystemColors.Window;
            this.tabDate.Controls.Add(this.ucrDatePicker);
            resources.ApplyResources(this.tabDate, "tabDate");
            this.tabDate.Name = "tabDate";
            // 
            // tabDays
            // 
            this.tabDays.BackColor = System.Drawing.SystemColors.Window;
            this.tabDays.Controls.Add(this.grpDays);
            resources.ApplyResources(this.tabDays, "tabDays");
            this.tabDays.Name = "tabDays";
            // 
            // pnlTabControl
            // 
            resources.ApplyResources(this.pnlTabControl, "pnlTabControl");
            this.pnlTabControl.BackColor = System.Drawing.SystemColors.Window;
            this.pnlTabControl.Controls.Add(this.TabSearchPeriodRange);
            this.pnlTabControl.Name = "pnlTabControl";
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.atPanel6);
            this.pnlOptionalBar.Controls.Add(this.pnlCurrencyCriteria);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // atPanel6
            // 
            this.atPanel6.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel6.Controls.Add(this.rbtAll);
            this.atPanel6.Controls.Add(this.rbtBatchwise);
            this.atPanel6.Controls.Add(this.atLabel1);
            this.atPanel6.Controls.Add(this.rbtGroupwise);
            this.atPanel6.Controls.Add(this.btnSeperator2);
            this.atPanel6.Controls.Add(this.btnSeperator1);
            this.atPanel6.Controls.Add(this.rbtProductwise);
            resources.ApplyResources(this.atPanel6, "atPanel6");
            this.atPanel6.Name = "atPanel6";
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // btnSeperator1
            // 
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // pnlCurrencyCriteria
            // 
            this.pnlCurrencyCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCurrencyCriteria.Controls.Add(this.rbtDay);
            this.pnlCurrencyCriteria.Controls.Add(this.rbtPeriod);
            resources.ApplyResources(this.pnlCurrencyCriteria, "pnlCurrencyCriteria");
            this.pnlCurrencyCriteria.Name = "pnlCurrencyCriteria";
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // frmBatchExpiryReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlTabControl);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmBatchExpiryReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmBatchExpiryReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmBatchExpiryReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmBatchExpiryReport_atValidate);
            this.Load += new System.EventHandler(this.frmBatchExpiryReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlTabControl, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.grpProductWise.ResumeLayout(false);
            this.grpProductWise.PerformLayout();
            this.grpGroupWise.ResumeLayout(false);
            this.grpBatchWise.ResumeLayout(false);
            this.grpBatchWise.PerformLayout();
            this.grpDays.ResumeLayout(false);
            this.grpDays.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.TabSearchPeriodRange.ResumeLayout(false);
            this.tabDate.ResumeLayout(false);
            this.tabDays.ResumeLayout(false);
            this.pnlTabControl.ResumeLayout(false);
            this.pnlOptionalBar.ResumeLayout(false);
            this.atPanel6.ResumeLayout(false);
            this.atPanel6.PerformLayout();
            this.pnlCurrencyCriteria.ResumeLayout(false);
            this.pnlCurrencyCriteria.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atRadioButton rbtBatchwise;
        private atACCFramework.UserControls.atRadioButton rbtGroupwise;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtProductwise;
        private atACCFramework.UserControls.atRadioButton rbtDay;
        private atACCFramework.UserControls.atRadioButton rbtPeriod;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atGroupBox grpProductWise;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atLabel lblProductName;
        private atACCFramework.UserControls.atGroupBox grpGroupWise;
        private atACCFramework.UserControls.atLabel lblGroupName;
        private atACCFramework.UserControls.atGroupBox grpBatchWise;
        private atACCFramework.UserControls.TextBoxExt txtBatchName;
        private atACCFramework.UserControls.atLabel lblBatchName;
        private atACCFramework.UserControls.TextBoxExt txtDays;
        private atACCFramework.UserControls.atGroupBox grpDays;
        private atACCFramework.UserControls.atLabel lblWithin;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atTabControl TabSearchPeriodRange;
        private System.Windows.Forms.TabPage tabDate;
        private System.Windows.Forms.TabPage tabDays;
        private atACCFramework.UserControls.atPanel pnlTabControl;
        private atACCFramework.UserControls.ComboBoxExt cmbGroupName;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel atPanel6;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atPanel pnlCurrencyCriteria;
        private System.Windows.Forms.Button btnSeperator0;
    }
}