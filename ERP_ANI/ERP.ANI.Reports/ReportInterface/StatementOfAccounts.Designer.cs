namespace atACC.ANI.Reports
{
    partial class StatementOfAccounts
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StatementOfAccounts));
            this.lblHead = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCurrencyCriteria = new atACCFramework.UserControls.atPanel();
            this.radLedCurr = new atACCFramework.UserControls.atRadioButton();
            this.lblCurrency = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.radHomeCur = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.chkPDC = new atACCFramework.UserControls.atCheckBox();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.radGrp = new atACCFramework.UserControls.atRadioButton();
            this.radLed = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpAgeingPeriod = new atACCFramework.UserControls.atGroupBox();
            this.txtPeriod6 = new atACCFramework.UserControls.TextBoxExt();
            this.txtPeriod5 = new atACCFramework.UserControls.TextBoxExt();
            this.txtPeriod3 = new atACCFramework.UserControls.TextBoxExt();
            this.txtPeriod2 = new atACCFramework.UserControls.TextBoxExt();
            this.txtPeriod4 = new atACCFramework.UserControls.TextBoxExt();
            this.lblPeriod6 = new atACCFramework.UserControls.atLabel();
            this.lblPeriod5 = new atACCFramework.UserControls.atLabel();
            this.lblPeriod4 = new atACCFramework.UserControls.atLabel();
            this.lblPeriod3 = new atACCFramework.UserControls.atLabel();
            this.lblPeriod2 = new atACCFramework.UserControls.atLabel();
            this.lblPeriod1 = new atACCFramework.UserControls.atLabel();
            this.txtPeriod1 = new atACCFramework.UserControls.TextBoxExt();
            this.grpBranchwise = new atACCFramework.UserControls.atGroupBox();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.grpAccGrp = new atACCFramework.UserControls.atGroupBox();
            this.cmbAccGrp = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAccountGroup = new atACCFramework.UserControls.atLabel();
            this.grpled = new atACCFramework.UserControls.atGroupBox();
            this.cmbLedgerName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblLedgerName = new atACCFramework.UserControls.atLabel();
            this.grpManualOpeningBalance = new atACCFramework.UserControls.atGroupBox();
            this.ChkManualOB = new atACCFramework.UserControls.atCheckBox();
            this.txtManualOB = new atACCFramework.UserControls.TextBoxExt();
            this.cmbCrDr = new atACCFramework.UserControls.ComboBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.pnlCurrencyCriteria.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpAgeingPeriod.SuspendLayout();
            this.grpBranchwise.SuspendLayout();
            this.grpAccGrp.SuspendLayout();
            this.grpled.SuspendLayout();
            this.grpManualOpeningBalance.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHead);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // lblHead
            // 
            resources.ApplyResources(this.lblHead, "lblHead");
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.flowLayoutPanel1);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator2);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator1);
            this.pnlOptionalBar.Controls.Add(this.radGrp);
            this.pnlOptionalBar.Controls.Add(this.radLed);
            this.pnlOptionalBar.Controls.Add(this.lblSearchBy);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.pnlCurrencyCriteria);
            this.flowLayoutPanel1.Controls.Add(this.chkPDC);
            resources.ApplyResources(this.flowLayoutPanel1, "flowLayoutPanel1");
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            // 
            // pnlCurrencyCriteria
            // 
            this.pnlCurrencyCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCurrencyCriteria.Controls.Add(this.radLedCurr);
            this.pnlCurrencyCriteria.Controls.Add(this.lblCurrency);
            this.pnlCurrencyCriteria.Controls.Add(this.btnSeperator4);
            this.pnlCurrencyCriteria.Controls.Add(this.radHomeCur);
            this.pnlCurrencyCriteria.Controls.Add(this.btnSeperator3);
            resources.ApplyResources(this.pnlCurrencyCriteria, "pnlCurrencyCriteria");
            this.pnlCurrencyCriteria.Name = "pnlCurrencyCriteria";
            // 
            // radLedCurr
            // 
            resources.ApplyResources(this.radLedCurr, "radLedCurr");
            this.radLedCurr.Name = "radLedCurr";
            this.radLedCurr.UseVisualStyleBackColor = true;
            // 
            // lblCurrency
            // 
            resources.ApplyResources(this.lblCurrency, "lblCurrency");
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.RequiredField = false;
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // radHomeCur
            // 
            resources.ApplyResources(this.radHomeCur, "radHomeCur");
            this.radHomeCur.Checked = true;
            this.radHomeCur.Name = "radHomeCur";
            this.radHomeCur.TabStop = true;
            this.radHomeCur.UseVisualStyleBackColor = true;
            // 
            // btnSeperator3
            // 
            this.btnSeperator3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator3.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator3, "btnSeperator3");
            this.btnSeperator3.Name = "btnSeperator3";
            this.btnSeperator3.UseVisualStyleBackColor = false;
            // 
            // chkPDC
            // 
            resources.ApplyResources(this.chkPDC, "chkPDC");
            this.chkPDC.Name = "chkPDC";
            this.chkPDC.UseVisualStyleBackColor = true;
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
            this.radGrp.CheckedChanged += new System.EventHandler(this.radGrp_CheckedChanged);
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
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpAgeingPeriod);
            this.pnlMain.Controls.Add(this.grpBranchwise);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Controls.Add(this.grpAccGrp);
            this.pnlMain.Controls.Add(this.grpled);
            this.pnlMain.Controls.Add(this.grpManualOpeningBalance);
            this.pnlMain.Name = "pnlMain";
            // 
            // grpAgeingPeriod
            // 
            this.grpAgeingPeriod.BackColor = System.Drawing.Color.Transparent;
            this.grpAgeingPeriod.Controls.Add(this.txtPeriod6);
            this.grpAgeingPeriod.Controls.Add(this.txtPeriod5);
            this.grpAgeingPeriod.Controls.Add(this.txtPeriod3);
            this.grpAgeingPeriod.Controls.Add(this.txtPeriod2);
            this.grpAgeingPeriod.Controls.Add(this.txtPeriod4);
            this.grpAgeingPeriod.Controls.Add(this.lblPeriod6);
            this.grpAgeingPeriod.Controls.Add(this.lblPeriod5);
            this.grpAgeingPeriod.Controls.Add(this.lblPeriod4);
            this.grpAgeingPeriod.Controls.Add(this.lblPeriod3);
            this.grpAgeingPeriod.Controls.Add(this.lblPeriod2);
            this.grpAgeingPeriod.Controls.Add(this.lblPeriod1);
            this.grpAgeingPeriod.Controls.Add(this.txtPeriod1);
            resources.ApplyResources(this.grpAgeingPeriod, "grpAgeingPeriod");
            this.grpAgeingPeriod.Name = "grpAgeingPeriod";
            this.grpAgeingPeriod.TabStop = false;
            // 
            // txtPeriod6
            // 
            this.txtPeriod6.BackColor = System.Drawing.SystemColors.Window;
            this.txtPeriod6.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtPeriod6, "txtPeriod6");
            this.txtPeriod6.Format = null;
            this.txtPeriod6.isAllowNegative = false;
            this.txtPeriod6.isAllowSpecialChar = false;
            this.txtPeriod6.isNumbersOnly = false;
            this.txtPeriod6.isNumeric = true;
            this.txtPeriod6.isTouchable = false;
            this.txtPeriod6.Name = "txtPeriod6";
            this.txtPeriod6.Value = new decimal(new int[] {
            90,
            0,
            0,
            0});
            // 
            // txtPeriod5
            // 
            this.txtPeriod5.BackColor = System.Drawing.SystemColors.Window;
            this.txtPeriod5.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtPeriod5, "txtPeriod5");
            this.txtPeriod5.Format = null;
            this.txtPeriod5.isAllowNegative = false;
            this.txtPeriod5.isAllowSpecialChar = false;
            this.txtPeriod5.isNumbersOnly = false;
            this.txtPeriod5.isNumeric = true;
            this.txtPeriod5.isTouchable = false;
            this.txtPeriod5.Name = "txtPeriod5";
            this.txtPeriod5.Value = new decimal(new int[] {
            75,
            0,
            0,
            0});
            // 
            // txtPeriod3
            // 
            this.txtPeriod3.BackColor = System.Drawing.SystemColors.Window;
            this.txtPeriod3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtPeriod3, "txtPeriod3");
            this.txtPeriod3.Format = null;
            this.txtPeriod3.isAllowNegative = false;
            this.txtPeriod3.isAllowSpecialChar = false;
            this.txtPeriod3.isNumbersOnly = false;
            this.txtPeriod3.isNumeric = true;
            this.txtPeriod3.isTouchable = false;
            this.txtPeriod3.Name = "txtPeriod3";
            this.txtPeriod3.Value = new decimal(new int[] {
            45,
            0,
            0,
            0});
            // 
            // txtPeriod2
            // 
            this.txtPeriod2.BackColor = System.Drawing.SystemColors.Window;
            this.txtPeriod2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtPeriod2, "txtPeriod2");
            this.txtPeriod2.Format = null;
            this.txtPeriod2.isAllowNegative = false;
            this.txtPeriod2.isAllowSpecialChar = false;
            this.txtPeriod2.isNumbersOnly = false;
            this.txtPeriod2.isNumeric = true;
            this.txtPeriod2.isTouchable = false;
            this.txtPeriod2.Name = "txtPeriod2";
            this.txtPeriod2.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // txtPeriod4
            // 
            this.txtPeriod4.BackColor = System.Drawing.SystemColors.Window;
            this.txtPeriod4.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtPeriod4, "txtPeriod4");
            this.txtPeriod4.Format = null;
            this.txtPeriod4.isAllowNegative = false;
            this.txtPeriod4.isAllowSpecialChar = false;
            this.txtPeriod4.isNumbersOnly = false;
            this.txtPeriod4.isNumeric = true;
            this.txtPeriod4.isTouchable = false;
            this.txtPeriod4.Name = "txtPeriod4";
            this.txtPeriod4.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            // 
            // lblPeriod6
            // 
            resources.ApplyResources(this.lblPeriod6, "lblPeriod6");
            this.lblPeriod6.Name = "lblPeriod6";
            this.lblPeriod6.RequiredField = false;
            // 
            // lblPeriod5
            // 
            resources.ApplyResources(this.lblPeriod5, "lblPeriod5");
            this.lblPeriod5.Name = "lblPeriod5";
            this.lblPeriod5.RequiredField = false;
            // 
            // lblPeriod4
            // 
            resources.ApplyResources(this.lblPeriod4, "lblPeriod4");
            this.lblPeriod4.Name = "lblPeriod4";
            this.lblPeriod4.RequiredField = false;
            // 
            // lblPeriod3
            // 
            resources.ApplyResources(this.lblPeriod3, "lblPeriod3");
            this.lblPeriod3.Name = "lblPeriod3";
            this.lblPeriod3.RequiredField = false;
            // 
            // lblPeriod2
            // 
            resources.ApplyResources(this.lblPeriod2, "lblPeriod2");
            this.lblPeriod2.Name = "lblPeriod2";
            this.lblPeriod2.RequiredField = false;
            // 
            // lblPeriod1
            // 
            resources.ApplyResources(this.lblPeriod1, "lblPeriod1");
            this.lblPeriod1.Name = "lblPeriod1";
            this.lblPeriod1.RequiredField = false;
            // 
            // txtPeriod1
            // 
            this.txtPeriod1.BackColor = System.Drawing.SystemColors.Window;
            this.txtPeriod1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtPeriod1, "txtPeriod1");
            this.txtPeriod1.Format = null;
            this.txtPeriod1.isAllowNegative = false;
            this.txtPeriod1.isAllowSpecialChar = false;
            this.txtPeriod1.isNumbersOnly = false;
            this.txtPeriod1.isNumeric = true;
            this.txtPeriod1.isTouchable = false;
            this.txtPeriod1.Name = "txtPeriod1";
            this.txtPeriod1.Value = new decimal(new int[] {
            15,
            0,
            0,
            0});
            // 
            // grpBranchwise
            // 
            this.grpBranchwise.BackColor = System.Drawing.Color.Transparent;
            this.grpBranchwise.Controls.Add(this.lblBranchName);
            this.grpBranchwise.Controls.Add(this.cmbBranch);
            resources.ApplyResources(this.grpBranchwise, "grpBranchwise");
            this.grpBranchwise.Name = "grpBranchwise";
            this.grpBranchwise.TabStop = false;
            // 
            // lblBranchName
            // 
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.RequiredField = false;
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
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            // 
            // grpAccGrp
            // 
            resources.ApplyResources(this.grpAccGrp, "grpAccGrp");
            this.grpAccGrp.BackColor = System.Drawing.Color.Transparent;
            this.grpAccGrp.Controls.Add(this.cmbAccGrp);
            this.grpAccGrp.Controls.Add(this.lblAccountGroup);
            this.grpAccGrp.Name = "grpAccGrp";
            this.grpAccGrp.TabStop = false;
            // 
            // cmbAccGrp
            // 
            resources.ApplyResources(this.cmbAccGrp, "cmbAccGrp");
            this.cmbAccGrp.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAccGrp.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAccGrp.DropDownHeight = 300;
            this.cmbAccGrp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAccGrp.FormattingEnabled = true;
            this.cmbAccGrp.Name = "cmbAccGrp";
            // 
            // lblAccountGroup
            // 
            resources.ApplyResources(this.lblAccountGroup, "lblAccountGroup");
            this.lblAccountGroup.Name = "lblAccountGroup";
            this.lblAccountGroup.RequiredField = false;
            // 
            // grpled
            // 
            resources.ApplyResources(this.grpled, "grpled");
            this.grpled.BackColor = System.Drawing.Color.Transparent;
            this.grpled.Controls.Add(this.cmbLedgerName);
            this.grpled.Controls.Add(this.lblLedgerName);
            this.grpled.Name = "grpled";
            this.grpled.TabStop = false;
            // 
            // cmbLedgerName
            // 
            resources.ApplyResources(this.cmbLedgerName, "cmbLedgerName");
            this.cmbLedgerName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLedgerName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLedgerName.DropDownHeight = 300;
            this.cmbLedgerName.FormattingEnabled = true;
            this.cmbLedgerName.Name = "cmbLedgerName";
            // 
            // lblLedgerName
            // 
            resources.ApplyResources(this.lblLedgerName, "lblLedgerName");
            this.lblLedgerName.Name = "lblLedgerName";
            this.lblLedgerName.RequiredField = false;
            // 
            // grpManualOpeningBalance
            // 
            resources.ApplyResources(this.grpManualOpeningBalance, "grpManualOpeningBalance");
            this.grpManualOpeningBalance.BackColor = System.Drawing.Color.Transparent;
            this.grpManualOpeningBalance.Controls.Add(this.ChkManualOB);
            this.grpManualOpeningBalance.Controls.Add(this.txtManualOB);
            this.grpManualOpeningBalance.Controls.Add(this.cmbCrDr);
            this.grpManualOpeningBalance.Name = "grpManualOpeningBalance";
            this.grpManualOpeningBalance.TabStop = false;
            // 
            // ChkManualOB
            // 
            resources.ApplyResources(this.ChkManualOB, "ChkManualOB");
            this.ChkManualOB.Name = "ChkManualOB";
            this.ChkManualOB.UseVisualStyleBackColor = true;
            this.ChkManualOB.CheckedChanged += new System.EventHandler(this.ChkManualOB_CheckedChanged);
            // 
            // txtManualOB
            // 
            this.txtManualOB.BackColor = System.Drawing.SystemColors.Window;
            this.txtManualOB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtManualOB, "txtManualOB");
            this.txtManualOB.Format = null;
            this.txtManualOB.isAllowNegative = false;
            this.txtManualOB.isAllowSpecialChar = false;
            this.txtManualOB.isNumbersOnly = false;
            this.txtManualOB.isNumeric = true;
            this.txtManualOB.isTouchable = false;
            this.txtManualOB.Name = "txtManualOB";
            this.txtManualOB.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbCrDr
            // 
            resources.ApplyResources(this.cmbCrDr, "cmbCrDr");
            this.cmbCrDr.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCrDr.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCrDr.DropDownHeight = 300;
            this.cmbCrDr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCrDr.FormattingEnabled = true;
            this.cmbCrDr.Name = "cmbCrDr";
            // 
            // StatementOfAccounts
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "StatementOfAccounts";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.StatementOfAccounts_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.StatementOfAccounts_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.StatementOfAccounts_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.StatementOfAccounts_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.StatementOfAccounts_atHyperLinkClick);
            this.Load += new System.EventHandler(this.StatementOfAccounts_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.pnlCurrencyCriteria.ResumeLayout(false);
            this.pnlCurrencyCriteria.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpAgeingPeriod.ResumeLayout(false);
            this.grpAgeingPeriod.PerformLayout();
            this.grpBranchwise.ResumeLayout(false);
            this.grpBranchwise.PerformLayout();
            this.grpAccGrp.ResumeLayout(false);
            this.grpAccGrp.PerformLayout();
            this.grpled.ResumeLayout(false);
            this.grpled.PerformLayout();
            this.grpManualOpeningBalance.ResumeLayout(false);
            this.grpManualOpeningBalance.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHead;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlCurrencyCriteria;
        private atACCFramework.UserControls.atRadioButton radLedCurr;
        private atACCFramework.UserControls.atLabel lblCurrency;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.atRadioButton radHomeCur;
        private System.Windows.Forms.Button btnSeperator3;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atRadioButton radGrp;
        private atACCFramework.UserControls.atRadioButton radLed;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atCheckBox chkPDC;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpBranchwise;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atGroupBox grpManualOpeningBalance;
        private atACCFramework.UserControls.atCheckBox ChkManualOB;
        private atACCFramework.UserControls.TextBoxExt txtManualOB;
        private atACCFramework.UserControls.ComboBoxExt cmbCrDr;
        private atACCFramework.UserControls.atGroupBox grpAccGrp;
        private atACCFramework.UserControls.ComboBoxExt cmbAccGrp;
        private atACCFramework.UserControls.atLabel lblAccountGroup;
        private atACCFramework.UserControls.atGroupBox grpled;
        private atACCFramework.UserControls.ComboBoxExt cmbLedgerName;
        private atACCFramework.UserControls.atLabel lblLedgerName;
        private atACCFramework.UserControls.atGroupBox grpAgeingPeriod;
        private atACCFramework.UserControls.TextBoxExt txtPeriod6;
        private atACCFramework.UserControls.TextBoxExt txtPeriod5;
        private atACCFramework.UserControls.TextBoxExt txtPeriod3;
        private atACCFramework.UserControls.TextBoxExt txtPeriod2;
        private atACCFramework.UserControls.TextBoxExt txtPeriod4;
        private atACCFramework.UserControls.atLabel lblPeriod6;
        private atACCFramework.UserControls.atLabel lblPeriod5;
        private atACCFramework.UserControls.atLabel lblPeriod4;
        private atACCFramework.UserControls.atLabel lblPeriod3;
        private atACCFramework.UserControls.atLabel lblPeriod2;
        private atACCFramework.UserControls.atLabel lblPeriod1;
        private atACCFramework.UserControls.TextBoxExt txtPeriod1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
    }
}