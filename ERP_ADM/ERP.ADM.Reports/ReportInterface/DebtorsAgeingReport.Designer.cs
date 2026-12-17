namespace atACC.ADM.Reports
{
    partial class DebtorsAgeingReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DebtorsAgeingReport));
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbPeriodType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblPeriodType = new atACCFramework.UserControls.atLabel();
            this.dtAsonDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblAsonDate = new atACCFramework.UserControls.atLabel();
            this.chkIgnoreZero = new atACCFramework.UserControls.atCheckBox();
            this.cmbGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbdebtors = new atACCFramework.UserControls.ComboBoxExt();
            this.txtPeriod6 = new atACCFramework.UserControls.TextBoxExt();
            this.lblPeriod7 = new atACCFramework.UserControls.atLabel();
            this.txtPeriod5 = new atACCFramework.UserControls.TextBoxExt();
            this.lblPeriod5 = new atACCFramework.UserControls.atLabel();
            this.txtPeriod4 = new atACCFramework.UserControls.TextBoxExt();
            this.lblPeriod4 = new atACCFramework.UserControls.atLabel();
            this.txtPeriod3 = new atACCFramework.UserControls.TextBoxExt();
            this.lblPeriod3 = new atACCFramework.UserControls.atLabel();
            this.txtPeriod2 = new atACCFramework.UserControls.TextBoxExt();
            this.lblPeriod2 = new atACCFramework.UserControls.atLabel();
            this.txtPeriod1 = new atACCFramework.UserControls.TextBoxExt();
            this.lblPeriod1 = new atACCFramework.UserControls.atLabel();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpSalemanOrServiceman = new atACCFramework.UserControls.atGroupBox();
            this.lblSalesman = new atACCFramework.UserControls.atLabel();
            this.cmbSalesman = new atACCFramework.UserControls.ComboBoxExt();
            this.grpBranch = new atACCFramework.UserControls.atGroupBox();
            this.grpPeriod = new atACCFramework.UserControls.atGroupBox();
            this.grpAccGrp = new atACCFramework.UserControls.atGroupBox();
            this.lblAccountGroup = new atACCFramework.UserControls.atLabel();
            this.grpled = new atACCFramework.UserControls.atGroupBox();
            this.lblLedgerName = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.chkSalesman = new atACCFramework.UserControls.atCheckBox();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.radAgeing = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.radBillwiseAgeing = new atACCFramework.UserControls.atRadioButton();
            this.button2 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.radGrp = new atACCFramework.UserControls.atRadioButton();
            this.radLed = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpSalemanOrServiceman.SuspendLayout();
            this.grpBranch.SuspendLayout();
            this.grpPeriod.SuspendLayout();
            this.grpAccGrp.SuspendLayout();
            this.grpled.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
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
            // cmbBranch
            // 
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Name = "cmbBranch";
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.lblBranch.Editable = false;
            this.lblBranch.Edited = false;
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // cmbPeriodType
            // 
            this.cmbPeriodType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPeriodType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPeriodType.DropDownHeight = 300;
            resources.ApplyResources(this.cmbPeriodType, "cmbPeriodType");
            this.cmbPeriodType.FormattingEnabled = true;
            this.cmbPeriodType.Name = "cmbPeriodType";
            // 
            // lblPeriodType
            // 
            resources.ApplyResources(this.lblPeriodType, "lblPeriodType");
            this.lblPeriodType.Editable = false;
            this.lblPeriodType.Edited = false;
            this.lblPeriodType.Name = "lblPeriodType";
            this.lblPeriodType.RequiredField = false;
            // 
            // dtAsonDate
            // 
            resources.ApplyResources(this.dtAsonDate, "dtAsonDate");
            this.dtAsonDate.BackColor = System.Drawing.Color.Transparent;
            this.dtAsonDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtAsonDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtAsonDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtAsonDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtAsonDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtAsonDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtAsonDate.Checked = true;
            this.dtAsonDate.DisableCheckingFinancialPeriod = false;
            this.dtAsonDate.DisbaleDateTimeFormat = false;
            this.dtAsonDate.DisbaleShortDateTimeFormat = false;
            this.dtAsonDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtAsonDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtAsonDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtAsonDate.Name = "dtAsonDate";
            this.dtAsonDate.Value = new System.DateTime(2019, 8, 13, 12, 55, 31, 919);
            // 
            // lblAsonDate
            // 
            resources.ApplyResources(this.lblAsonDate, "lblAsonDate");
            this.lblAsonDate.Editable = false;
            this.lblAsonDate.Edited = false;
            this.lblAsonDate.Name = "lblAsonDate";
            this.lblAsonDate.RequiredField = false;
            // 
            // chkIgnoreZero
            // 
            resources.ApplyResources(this.chkIgnoreZero, "chkIgnoreZero");
            this.chkIgnoreZero.Checked = true;
            this.chkIgnoreZero.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIgnoreZero.Name = "chkIgnoreZero";
            this.chkIgnoreZero.UseVisualStyleBackColor = true;
            // 
            // cmbGroup
            // 
            this.cmbGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbGroup.DropDownHeight = 300;
            this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbGroup, "cmbGroup");
            this.cmbGroup.FormattingEnabled = true;
            this.cmbGroup.Name = "cmbGroup";
            // 
            // cmbdebtors
            // 
            this.cmbdebtors.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbdebtors.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbdebtors.DropDownHeight = 300;
            this.cmbdebtors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbdebtors, "cmbdebtors");
            this.cmbdebtors.FormattingEnabled = true;
            this.cmbdebtors.Name = "cmbdebtors";
            // 
            // txtPeriod6
            // 
            resources.ApplyResources(this.txtPeriod6, "txtPeriod6");
            this.txtPeriod6.BackColor = System.Drawing.SystemColors.Window;
            this.txtPeriod6.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPeriod6.Format = null;
            this.txtPeriod6.isAllowNegative = false;
            this.txtPeriod6.isAllowSpecialChar = false;
            this.txtPeriod6.isNumbersOnly = false;
            this.txtPeriod6.isNumeric = true;
            this.txtPeriod6.isReverseSign = false;
            this.txtPeriod6.isTouchable = false;
            this.txtPeriod6.Name = "txtPeriod6";
            this.txtPeriod6.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPeriod6.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPeriod7
            // 
            resources.ApplyResources(this.lblPeriod7, "lblPeriod7");
            this.lblPeriod7.Editable = false;
            this.lblPeriod7.Edited = false;
            this.lblPeriod7.Name = "lblPeriod7";
            this.lblPeriod7.RequiredField = false;
            // 
            // txtPeriod5
            // 
            resources.ApplyResources(this.txtPeriod5, "txtPeriod5");
            this.txtPeriod5.BackColor = System.Drawing.SystemColors.Window;
            this.txtPeriod5.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPeriod5.Format = null;
            this.txtPeriod5.isAllowNegative = false;
            this.txtPeriod5.isAllowSpecialChar = false;
            this.txtPeriod5.isNumbersOnly = false;
            this.txtPeriod5.isNumeric = true;
            this.txtPeriod5.isReverseSign = false;
            this.txtPeriod5.isTouchable = false;
            this.txtPeriod5.Name = "txtPeriod5";
            this.txtPeriod5.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPeriod5.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPeriod5
            // 
            resources.ApplyResources(this.lblPeriod5, "lblPeriod5");
            this.lblPeriod5.Editable = false;
            this.lblPeriod5.Edited = false;
            this.lblPeriod5.Name = "lblPeriod5";
            this.lblPeriod5.RequiredField = false;
            // 
            // txtPeriod4
            // 
            resources.ApplyResources(this.txtPeriod4, "txtPeriod4");
            this.txtPeriod4.BackColor = System.Drawing.SystemColors.Window;
            this.txtPeriod4.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPeriod4.Format = null;
            this.txtPeriod4.isAllowNegative = false;
            this.txtPeriod4.isAllowSpecialChar = false;
            this.txtPeriod4.isNumbersOnly = false;
            this.txtPeriod4.isNumeric = true;
            this.txtPeriod4.isReverseSign = false;
            this.txtPeriod4.isTouchable = false;
            this.txtPeriod4.Name = "txtPeriod4";
            this.txtPeriod4.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPeriod4.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPeriod4
            // 
            resources.ApplyResources(this.lblPeriod4, "lblPeriod4");
            this.lblPeriod4.Editable = false;
            this.lblPeriod4.Edited = false;
            this.lblPeriod4.Name = "lblPeriod4";
            this.lblPeriod4.RequiredField = false;
            // 
            // txtPeriod3
            // 
            resources.ApplyResources(this.txtPeriod3, "txtPeriod3");
            this.txtPeriod3.BackColor = System.Drawing.SystemColors.Window;
            this.txtPeriod3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPeriod3.Format = null;
            this.txtPeriod3.isAllowNegative = false;
            this.txtPeriod3.isAllowSpecialChar = false;
            this.txtPeriod3.isNumbersOnly = false;
            this.txtPeriod3.isNumeric = true;
            this.txtPeriod3.isReverseSign = false;
            this.txtPeriod3.isTouchable = false;
            this.txtPeriod3.Name = "txtPeriod3";
            this.txtPeriod3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPeriod3.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPeriod3
            // 
            resources.ApplyResources(this.lblPeriod3, "lblPeriod3");
            this.lblPeriod3.Editable = false;
            this.lblPeriod3.Edited = false;
            this.lblPeriod3.Name = "lblPeriod3";
            this.lblPeriod3.RequiredField = false;
            // 
            // txtPeriod2
            // 
            resources.ApplyResources(this.txtPeriod2, "txtPeriod2");
            this.txtPeriod2.BackColor = System.Drawing.SystemColors.Window;
            this.txtPeriod2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPeriod2.Format = null;
            this.txtPeriod2.isAllowNegative = false;
            this.txtPeriod2.isAllowSpecialChar = false;
            this.txtPeriod2.isNumbersOnly = false;
            this.txtPeriod2.isNumeric = true;
            this.txtPeriod2.isReverseSign = false;
            this.txtPeriod2.isTouchable = false;
            this.txtPeriod2.Name = "txtPeriod2";
            this.txtPeriod2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPeriod2.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPeriod2
            // 
            resources.ApplyResources(this.lblPeriod2, "lblPeriod2");
            this.lblPeriod2.Editable = false;
            this.lblPeriod2.Edited = false;
            this.lblPeriod2.Name = "lblPeriod2";
            this.lblPeriod2.RequiredField = false;
            // 
            // txtPeriod1
            // 
            resources.ApplyResources(this.txtPeriod1, "txtPeriod1");
            this.txtPeriod1.BackColor = System.Drawing.SystemColors.Window;
            this.txtPeriod1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPeriod1.Format = null;
            this.txtPeriod1.isAllowNegative = false;
            this.txtPeriod1.isAllowSpecialChar = false;
            this.txtPeriod1.isNumbersOnly = false;
            this.txtPeriod1.isNumeric = true;
            this.txtPeriod1.isReverseSign = false;
            this.txtPeriod1.isTouchable = false;
            this.txtPeriod1.Name = "txtPeriod1";
            this.txtPeriod1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPeriod1.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPeriod1
            // 
            resources.ApplyResources(this.lblPeriod1, "lblPeriod1");
            this.lblPeriod1.Editable = false;
            this.lblPeriod1.Edited = false;
            this.lblPeriod1.Name = "lblPeriod1";
            this.lblPeriod1.RequiredField = false;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpSalemanOrServiceman);
            this.pnlMain.Controls.Add(this.grpBranch);
            this.pnlMain.Controls.Add(this.grpPeriod);
            this.pnlMain.Controls.Add(this.grpAccGrp);
            this.pnlMain.Controls.Add(this.grpled);
            this.pnlMain.Name = "pnlMain";
            // 
            // grpSalemanOrServiceman
            // 
            this.grpSalemanOrServiceman.BackColor = System.Drawing.Color.Transparent;
            this.grpSalemanOrServiceman.Controls.Add(this.lblSalesman);
            this.grpSalemanOrServiceman.Controls.Add(this.cmbSalesman);
            resources.ApplyResources(this.grpSalemanOrServiceman, "grpSalemanOrServiceman");
            this.grpSalemanOrServiceman.Name = "grpSalemanOrServiceman";
            this.grpSalemanOrServiceman.TabStop = false;
            // 
            // lblSalesman
            // 
            resources.ApplyResources(this.lblSalesman, "lblSalesman");
            this.lblSalesman.Editable = false;
            this.lblSalesman.Edited = false;
            this.lblSalesman.Name = "lblSalesman";
            this.lblSalesman.RequiredField = false;
            // 
            // cmbSalesman
            // 
            resources.ApplyResources(this.cmbSalesman, "cmbSalesman");
            this.cmbSalesman.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalesman.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalesman.DropDownHeight = 300;
            this.cmbSalesman.FormattingEnabled = true;
            this.cmbSalesman.Name = "cmbSalesman";
            // 
            // grpBranch
            // 
            this.grpBranch.BackColor = System.Drawing.Color.Transparent;
            this.grpBranch.Controls.Add(this.cmbBranch);
            this.grpBranch.Controls.Add(this.lblBranch);
            resources.ApplyResources(this.grpBranch, "grpBranch");
            this.grpBranch.Name = "grpBranch";
            this.grpBranch.TabStop = false;
            // 
            // grpPeriod
            // 
            this.grpPeriod.BackColor = System.Drawing.Color.Transparent;
            this.grpPeriod.Controls.Add(this.dtAsonDate);
            this.grpPeriod.Controls.Add(this.lblAsonDate);
            this.grpPeriod.Controls.Add(this.cmbPeriodType);
            this.grpPeriod.Controls.Add(this.txtPeriod6);
            this.grpPeriod.Controls.Add(this.lblPeriodType);
            this.grpPeriod.Controls.Add(this.lblPeriod7);
            this.grpPeriod.Controls.Add(this.txtPeriod1);
            this.grpPeriod.Controls.Add(this.txtPeriod5);
            this.grpPeriod.Controls.Add(this.lblPeriod3);
            this.grpPeriod.Controls.Add(this.lblPeriod5);
            this.grpPeriod.Controls.Add(this.txtPeriod2);
            this.grpPeriod.Controls.Add(this.lblPeriod1);
            this.grpPeriod.Controls.Add(this.txtPeriod3);
            this.grpPeriod.Controls.Add(this.txtPeriod4);
            this.grpPeriod.Controls.Add(this.lblPeriod2);
            this.grpPeriod.Controls.Add(this.lblPeriod4);
            resources.ApplyResources(this.grpPeriod, "grpPeriod");
            this.grpPeriod.Name = "grpPeriod";
            this.grpPeriod.TabStop = false;
            // 
            // grpAccGrp
            // 
            resources.ApplyResources(this.grpAccGrp, "grpAccGrp");
            this.grpAccGrp.BackColor = System.Drawing.Color.Transparent;
            this.grpAccGrp.Controls.Add(this.lblAccountGroup);
            this.grpAccGrp.Controls.Add(this.cmbGroup);
            this.grpAccGrp.Name = "grpAccGrp";
            this.grpAccGrp.TabStop = false;
            // 
            // lblAccountGroup
            // 
            resources.ApplyResources(this.lblAccountGroup, "lblAccountGroup");
            this.lblAccountGroup.Editable = false;
            this.lblAccountGroup.Edited = false;
            this.lblAccountGroup.Name = "lblAccountGroup";
            this.lblAccountGroup.RequiredField = false;
            // 
            // grpled
            // 
            resources.ApplyResources(this.grpled, "grpled");
            this.grpled.BackColor = System.Drawing.Color.Transparent;
            this.grpled.Controls.Add(this.lblLedgerName);
            this.grpled.Controls.Add(this.cmbdebtors);
            this.grpled.Name = "grpled";
            this.grpled.TabStop = false;
            // 
            // lblLedgerName
            // 
            resources.ApplyResources(this.lblLedgerName, "lblLedgerName");
            this.lblLedgerName.Editable = false;
            this.lblLedgerName.Edited = false;
            this.lblLedgerName.Name = "lblLedgerName";
            this.lblLedgerName.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.chkSalesman);
            this.pnlOptionalBar.Controls.Add(this.lblReportFormat);
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.button2);
            this.pnlOptionalBar.Controls.Add(this.chkIgnoreZero);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator2);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator1);
            this.pnlOptionalBar.Controls.Add(this.radGrp);
            this.pnlOptionalBar.Controls.Add(this.radLed);
            this.pnlOptionalBar.Controls.Add(this.lblSearchBy);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // chkSalesman
            // 
            resources.ApplyResources(this.chkSalesman, "chkSalesman");
            this.chkSalesman.Name = "chkSalesman";
            this.chkSalesman.UseVisualStyleBackColor = true;
            this.chkSalesman.CheckedChanged += new System.EventHandler(this.chkSalesman_CheckedChanged);
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.lblReportFormat.Editable = false;
            this.lblReportFormat.Edited = false;
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // pnlFormatslist
            // 
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.radAgeing);
            this.pnlFormatslist.Controls.Add(this.button1);
            this.pnlFormatslist.Controls.Add(this.radBillwiseAgeing);
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // radAgeing
            // 
            resources.ApplyResources(this.radAgeing, "radAgeing");
            this.radAgeing.Checked = true;
            this.radAgeing.Name = "radAgeing";
            this.radAgeing.TabStop = true;
            this.radAgeing.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // radBillwiseAgeing
            // 
            resources.ApplyResources(this.radBillwiseAgeing, "radBillwiseAgeing");
            this.radBillwiseAgeing.Name = "radBillwiseAgeing";
            this.radBillwiseAgeing.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LightGray;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.button2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button2, "button2");
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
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
            this.btnSeperator1.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // radGrp
            // 
            resources.ApplyResources(this.radGrp, "radGrp");
            this.radGrp.Name = "radGrp";
            this.radGrp.UseVisualStyleBackColor = true;
            // 
            // radLed
            // 
            resources.ApplyResources(this.radLed, "radLed");
            this.radLed.Checked = true;
            this.radLed.Name = "radLed";
            this.radLed.TabStop = true;
            this.radLed.UseVisualStyleBackColor = true;
            this.radLed.CheckedChanged += new System.EventHandler(this.radLed_CheckedChanged);
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Editable = false;
            this.lblSearchBy.Edited = false;
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // DebtorsAgeingReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "DebtorsAgeingReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.DebtorsAgeingReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.DebtorsAgeingReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.DebtorsAgeingReport_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.DebtorsAgeingReport_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.DebtorsAgeingReport_atHyperLinkClick);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DebtorsAgeingReport_FormClosing);
            this.Load += new System.EventHandler(this.DebtorsAgeingReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpSalemanOrServiceman.ResumeLayout(false);
            this.grpSalemanOrServiceman.PerformLayout();
            this.grpBranch.ResumeLayout(false);
            this.grpBranch.PerformLayout();
            this.grpPeriod.ResumeLayout(false);
            this.grpPeriod.PerformLayout();
            this.grpAccGrp.ResumeLayout(false);
            this.grpAccGrp.PerformLayout();
            this.grpled.ResumeLayout(false);
            this.grpled.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.ComboBoxExt cmbPeriodType;
        private atACCFramework.UserControls.atLabel lblPeriodType;
        private atACCFramework.UserControls.ComboBoxExt cmbGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbdebtors;
        private atACCFramework.UserControls.atDateTimePicker dtAsonDate;
        private atACCFramework.UserControls.atLabel lblAsonDate;
        private atACCFramework.UserControls.TextBoxExt txtPeriod6;
        private atACCFramework.UserControls.atLabel lblPeriod7;
        private atACCFramework.UserControls.TextBoxExt txtPeriod5;
        private atACCFramework.UserControls.atLabel lblPeriod5;
        private atACCFramework.UserControls.TextBoxExt txtPeriod4;
        private atACCFramework.UserControls.atLabel lblPeriod4;
        private atACCFramework.UserControls.TextBoxExt txtPeriod3;
        private atACCFramework.UserControls.atLabel lblPeriod3;
        private atACCFramework.UserControls.TextBoxExt txtPeriod2;
        private atACCFramework.UserControls.atLabel lblPeriod2;
        private atACCFramework.UserControls.TextBoxExt txtPeriod1;
        private atACCFramework.UserControls.atLabel lblPeriod1;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.atCheckBox chkIgnoreZero;
        private atACCFramework.UserControls.atGroupBox grpAccGrp;
        private atACCFramework.UserControls.atLabel lblAccountGroup;
        private atACCFramework.UserControls.atGroupBox grpled;
        private atACCFramework.UserControls.atLabel lblLedgerName;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atRadioButton radGrp;
        private atACCFramework.UserControls.atRadioButton radLed;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atGroupBox grpBranch;
        private atACCFramework.UserControls.atGroupBox grpPeriod;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.atRadioButton radAgeing;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atRadioButton radBillwiseAgeing;
        private System.Windows.Forms.Button button2;
        private atACCFramework.UserControls.atGroupBox grpSalemanOrServiceman;
        private atACCFramework.UserControls.atLabel lblSalesman;
        private atACCFramework.UserControls.ComboBoxExt cmbSalesman;
        private atACCFramework.UserControls.atCheckBox chkSalesman;
    }
}