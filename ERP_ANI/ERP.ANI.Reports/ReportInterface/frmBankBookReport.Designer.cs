namespace atACC.ANI.Reports
{
    partial class frmBankBookReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBankBookReport));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.grpAnalysisWise = new atACCFramework.UserControls.atGroupBox();
            this.lblAnalysisValue = new atACCFramework.UserControls.atLabel();
            this.cmbAnalysisValue = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAnalysisType = new atACCFramework.UserControls.atLabel();
            this.cmbAnalysisType = new atACCFramework.UserControls.ComboBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.cmbBankName = new atACCFramework.UserControls.ComboBoxExt();
            this.grpOpeningBalance = new atACCFramework.UserControls.atGroupBox();
            this.txtManualOB = new atACCFramework.UserControls.TextBoxExt();
            this.cmbCrDr = new atACCFramework.UserControls.ComboBoxExt();
            this.ChkManualOB = new atACCFramework.UserControls.atCheckBox();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBankName = new atACCFramework.UserControls.atLabel();
            this.chkPDC = new atACCFramework.UserControls.atCheckBox();
            this.pnlCurrencyCriteria = new atACCFramework.UserControls.atPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.rbtTransaction = new atACCFramework.UserControls.atRadioButton();
            this.rbtCompany = new atACCFramework.UserControls.atRadioButton();
            this.radAll = new atACCFramework.UserControls.atRadioButton();
            this.radBankwise = new atACCFramework.UserControls.atRadioButton();
            this.atLabel9 = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlOptionalBar2 = new System.Windows.Forms.FlowLayoutPanel();
            this.chkAnalysisWise = new atACCFramework.UserControls.atCheckBox();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.lblAdditionalFormats = new atACCFramework.UserControls.atLabel();
            this.cmbFormats = new atACCFramework.UserControls.ComboBoxExt();
            this.atPanel6 = new atACCFramework.UserControls.atPanel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.FlowLayoutPanel();
            this.grpMain = new atACCFramework.UserControls.atGroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.grpAnalysisWise.SuspendLayout();
            this.grpOpeningBalance.SuspendLayout();
            this.pnlCurrencyCriteria.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlOptionalBar2.SuspendLayout();
            this.atPanel6.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.errProvider.SetError(this.pnlBottom, resources.GetString("pnlBottom.Error"));
            this.errProvider.SetIconAlignment(this.pnlBottom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlBottom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlBottom, ((int)(resources.GetObject("pnlBottom.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.lblHeading);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errProvider.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errProvider.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // grpAnalysisWise
            // 
            resources.ApplyResources(this.grpAnalysisWise, "grpAnalysisWise");
            this.grpAnalysisWise.BackColor = System.Drawing.Color.Transparent;
            this.grpAnalysisWise.Controls.Add(this.lblAnalysisValue);
            this.grpAnalysisWise.Controls.Add(this.cmbAnalysisValue);
            this.grpAnalysisWise.Controls.Add(this.lblAnalysisType);
            this.grpAnalysisWise.Controls.Add(this.cmbAnalysisType);
            this.errProvider.SetError(this.grpAnalysisWise, resources.GetString("grpAnalysisWise.Error"));
            this.errProvider.SetIconAlignment(this.grpAnalysisWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpAnalysisWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpAnalysisWise, ((int)(resources.GetObject("grpAnalysisWise.IconPadding"))));
            this.grpAnalysisWise.Name = "grpAnalysisWise";
            this.grpAnalysisWise.TabStop = false;
            // 
            // lblAnalysisValue
            // 
            resources.ApplyResources(this.lblAnalysisValue, "lblAnalysisValue");
            this.errProvider.SetError(this.lblAnalysisValue, resources.GetString("lblAnalysisValue.Error"));
            this.errProvider.SetIconAlignment(this.lblAnalysisValue, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAnalysisValue.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAnalysisValue, ((int)(resources.GetObject("lblAnalysisValue.IconPadding"))));
            this.lblAnalysisValue.Name = "lblAnalysisValue";
            this.lblAnalysisValue.RequiredField = false;
            // 
            // cmbAnalysisValue
            // 
            resources.ApplyResources(this.cmbAnalysisValue, "cmbAnalysisValue");
            this.cmbAnalysisValue.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAnalysisValue.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAnalysisValue.DropDownHeight = 300;
            this.cmbAnalysisValue.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAnalysisValue, resources.GetString("cmbAnalysisValue.Error"));
            this.cmbAnalysisValue.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAnalysisValue, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAnalysisValue.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAnalysisValue, ((int)(resources.GetObject("cmbAnalysisValue.IconPadding"))));
            this.cmbAnalysisValue.Name = "cmbAnalysisValue";
            // 
            // lblAnalysisType
            // 
            resources.ApplyResources(this.lblAnalysisType, "lblAnalysisType");
            this.errProvider.SetError(this.lblAnalysisType, resources.GetString("lblAnalysisType.Error"));
            this.errProvider.SetIconAlignment(this.lblAnalysisType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAnalysisType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAnalysisType, ((int)(resources.GetObject("lblAnalysisType.IconPadding"))));
            this.lblAnalysisType.Name = "lblAnalysisType";
            this.lblAnalysisType.RequiredField = false;
            // 
            // cmbAnalysisType
            // 
            resources.ApplyResources(this.cmbAnalysisType, "cmbAnalysisType");
            this.cmbAnalysisType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAnalysisType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAnalysisType.DropDownHeight = 300;
            this.cmbAnalysisType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAnalysisType, resources.GetString("cmbAnalysisType.Error"));
            this.cmbAnalysisType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAnalysisType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAnalysisType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAnalysisType, ((int)(resources.GetObject("cmbAnalysisType.IconPadding"))));
            this.cmbAnalysisType.Name = "cmbAnalysisType";
            this.cmbAnalysisType.SelectedValueChanged += new System.EventHandler(this.cmbAnalysisType_SelectedValueChanged);
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.ucrDatePicker, resources.GetString("ucrDatePicker.Error"));
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            this.errProvider.SetIconAlignment(this.ucrDatePicker, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucrDatePicker.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ucrDatePicker, ((int)(resources.GetObject("ucrDatePicker.IconPadding"))));
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            // 
            // cmbBankName
            // 
            resources.ApplyResources(this.cmbBankName, "cmbBankName");
            this.cmbBankName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBankName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBankName.DropDownHeight = 300;
            this.errProvider.SetError(this.cmbBankName, resources.GetString("cmbBankName.Error"));
            this.cmbBankName.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBankName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBankName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBankName, ((int)(resources.GetObject("cmbBankName.IconPadding"))));
            this.cmbBankName.Name = "cmbBankName";
            // 
            // grpOpeningBalance
            // 
            resources.ApplyResources(this.grpOpeningBalance, "grpOpeningBalance");
            this.grpOpeningBalance.BackColor = System.Drawing.Color.Transparent;
            this.grpOpeningBalance.Controls.Add(this.txtManualOB);
            this.grpOpeningBalance.Controls.Add(this.cmbCrDr);
            this.grpOpeningBalance.Controls.Add(this.ChkManualOB);
            this.errProvider.SetError(this.grpOpeningBalance, resources.GetString("grpOpeningBalance.Error"));
            this.errProvider.SetIconAlignment(this.grpOpeningBalance, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpOpeningBalance.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpOpeningBalance, ((int)(resources.GetObject("grpOpeningBalance.IconPadding"))));
            this.grpOpeningBalance.Name = "grpOpeningBalance";
            this.grpOpeningBalance.TabStop = false;
            // 
            // txtManualOB
            // 
            resources.ApplyResources(this.txtManualOB, "txtManualOB");
            this.txtManualOB.BackColor = System.Drawing.SystemColors.Window;
            this.txtManualOB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtManualOB, resources.GetString("txtManualOB.Error"));
            this.txtManualOB.Format = null;
            this.errProvider.SetIconAlignment(this.txtManualOB, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtManualOB.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtManualOB, ((int)(resources.GetObject("txtManualOB.IconPadding"))));
            this.txtManualOB.isAllowNegative = true;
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
            this.errProvider.SetError(this.cmbCrDr, resources.GetString("cmbCrDr.Error"));
            this.cmbCrDr.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbCrDr, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCrDr.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbCrDr, ((int)(resources.GetObject("cmbCrDr.IconPadding"))));
            this.cmbCrDr.Name = "cmbCrDr";
            // 
            // ChkManualOB
            // 
            resources.ApplyResources(this.ChkManualOB, "ChkManualOB");
            this.errProvider.SetError(this.ChkManualOB, resources.GetString("ChkManualOB.Error"));
            this.errProvider.SetIconAlignment(this.ChkManualOB, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ChkManualOB.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ChkManualOB, ((int)(resources.GetObject("ChkManualOB.IconPadding"))));
            this.ChkManualOB.Name = "ChkManualOB";
            this.ChkManualOB.UseVisualStyleBackColor = true;
            this.ChkManualOB.CheckedChanged += new System.EventHandler(this.ChkManualOB_CheckedChanged);
            // 
            // lblBranchName
            // 
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.errProvider.SetError(this.lblBranchName, resources.GetString("lblBranchName.Error"));
            this.errProvider.SetIconAlignment(this.lblBranchName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBranchName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBranchName, ((int)(resources.GetObject("lblBranchName.IconPadding"))));
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.RequiredField = false;
            // 
            // cmbBranchName
            // 
            resources.ApplyResources(this.cmbBranchName, "cmbBranchName");
            this.cmbBranchName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranchName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranchName.DropDownHeight = 300;
            this.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBranchName, resources.GetString("cmbBranchName.Error"));
            this.cmbBranchName.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBranchName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBranchName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBranchName, ((int)(resources.GetObject("cmbBranchName.IconPadding"))));
            this.cmbBranchName.Name = "cmbBranchName";
            // 
            // lblBankName
            // 
            resources.ApplyResources(this.lblBankName, "lblBankName");
            this.errProvider.SetError(this.lblBankName, resources.GetString("lblBankName.Error"));
            this.errProvider.SetIconAlignment(this.lblBankName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBankName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBankName, ((int)(resources.GetObject("lblBankName.IconPadding"))));
            this.lblBankName.Name = "lblBankName";
            this.lblBankName.RequiredField = false;
            // 
            // chkPDC
            // 
            resources.ApplyResources(this.chkPDC, "chkPDC");
            this.errProvider.SetError(this.chkPDC, resources.GetString("chkPDC.Error"));
            this.errProvider.SetIconAlignment(this.chkPDC, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkPDC.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkPDC, ((int)(resources.GetObject("chkPDC.IconPadding"))));
            this.chkPDC.Name = "chkPDC";
            this.chkPDC.UseVisualStyleBackColor = true;
            // 
            // pnlCurrencyCriteria
            // 
            resources.ApplyResources(this.pnlCurrencyCriteria, "pnlCurrencyCriteria");
            this.pnlCurrencyCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCurrencyCriteria.Controls.Add(this.button1);
            this.pnlCurrencyCriteria.Controls.Add(this.button2);
            this.pnlCurrencyCriteria.Controls.Add(this.atLabel4);
            this.pnlCurrencyCriteria.Controls.Add(this.rbtTransaction);
            this.pnlCurrencyCriteria.Controls.Add(this.rbtCompany);
            this.errProvider.SetError(this.pnlCurrencyCriteria, resources.GetString("pnlCurrencyCriteria.Error"));
            this.errProvider.SetIconAlignment(this.pnlCurrencyCriteria, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlCurrencyCriteria.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlCurrencyCriteria, ((int)(resources.GetObject("pnlCurrencyCriteria.IconPadding"))));
            this.pnlCurrencyCriteria.Name = "pnlCurrencyCriteria";
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.button1, resources.GetString("button1.Error"));
            this.button1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.button1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("button1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.button1, ((int)(resources.GetObject("button1.IconPadding"))));
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            resources.ApplyResources(this.button2, "button2");
            this.button2.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.button2, resources.GetString("button2.Error"));
            this.button2.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.button2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("button2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.button2, ((int)(resources.GetObject("button2.IconPadding"))));
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.errProvider.SetError(this.atLabel4, resources.GetString("atLabel4.Error"));
            this.errProvider.SetIconAlignment(this.atLabel4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel4, ((int)(resources.GetObject("atLabel4.IconPadding"))));
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // rbtTransaction
            // 
            resources.ApplyResources(this.rbtTransaction, "rbtTransaction");
            this.errProvider.SetError(this.rbtTransaction, resources.GetString("rbtTransaction.Error"));
            this.errProvider.SetIconAlignment(this.rbtTransaction, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtTransaction.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtTransaction, ((int)(resources.GetObject("rbtTransaction.IconPadding"))));
            this.rbtTransaction.Name = "rbtTransaction";
            this.rbtTransaction.UseVisualStyleBackColor = true;
            // 
            // rbtCompany
            // 
            resources.ApplyResources(this.rbtCompany, "rbtCompany");
            this.rbtCompany.Checked = true;
            this.errProvider.SetError(this.rbtCompany, resources.GetString("rbtCompany.Error"));
            this.errProvider.SetIconAlignment(this.rbtCompany, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtCompany.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtCompany, ((int)(resources.GetObject("rbtCompany.IconPadding"))));
            this.rbtCompany.Name = "rbtCompany";
            this.rbtCompany.TabStop = true;
            this.rbtCompany.UseVisualStyleBackColor = true;
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.errProvider.SetError(this.radAll, resources.GetString("radAll.Error"));
            this.errProvider.SetIconAlignment(this.radAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radAll, ((int)(resources.GetObject("radAll.IconPadding"))));
            this.radAll.Name = "radAll";
            this.radAll.UseVisualStyleBackColor = true;
            this.radAll.CheckedChanged += new System.EventHandler(this.radAll_CheckedChanged);
            // 
            // radBankwise
            // 
            resources.ApplyResources(this.radBankwise, "radBankwise");
            this.radBankwise.Checked = true;
            this.errProvider.SetError(this.radBankwise, resources.GetString("radBankwise.Error"));
            this.errProvider.SetIconAlignment(this.radBankwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radBankwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radBankwise, ((int)(resources.GetObject("radBankwise.IconPadding"))));
            this.radBankwise.Name = "radBankwise";
            this.radBankwise.TabStop = true;
            this.radBankwise.UseVisualStyleBackColor = true;
            this.radBankwise.CheckedChanged += new System.EventHandler(this.radBankwise_CheckedChanged);
            // 
            // atLabel9
            // 
            resources.ApplyResources(this.atLabel9, "atLabel9");
            this.errProvider.SetError(this.atLabel9, resources.GetString("atLabel9.Error"));
            this.errProvider.SetIconAlignment(this.atLabel9, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel9.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel9, ((int)(resources.GetObject("atLabel9.IconPadding"))));
            this.atLabel9.Name = "atLabel9";
            this.atLabel9.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlOptionalBar2);
            this.pnlOptionalBar.Controls.Add(this.atPanel6);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlOptionalBar2
            // 
            resources.ApplyResources(this.pnlOptionalBar2, "pnlOptionalBar2");
            this.pnlOptionalBar2.Controls.Add(this.pnlCurrencyCriteria);
            this.pnlOptionalBar2.Controls.Add(this.chkPDC);
            this.pnlOptionalBar2.Controls.Add(this.chkAnalysisWise);
            this.pnlOptionalBar2.Controls.Add(this.btnSeperator3);
            this.pnlOptionalBar2.Controls.Add(this.lblAdditionalFormats);
            this.pnlOptionalBar2.Controls.Add(this.cmbFormats);
            this.errProvider.SetError(this.pnlOptionalBar2, resources.GetString("pnlOptionalBar2.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar2, ((int)(resources.GetObject("pnlOptionalBar2.IconPadding"))));
            this.pnlOptionalBar2.Name = "pnlOptionalBar2";
            // 
            // chkAnalysisWise
            // 
            resources.ApplyResources(this.chkAnalysisWise, "chkAnalysisWise");
            this.errProvider.SetError(this.chkAnalysisWise, resources.GetString("chkAnalysisWise.Error"));
            this.errProvider.SetIconAlignment(this.chkAnalysisWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkAnalysisWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkAnalysisWise, ((int)(resources.GetObject("chkAnalysisWise.IconPadding"))));
            this.chkAnalysisWise.Name = "chkAnalysisWise";
            this.chkAnalysisWise.UseVisualStyleBackColor = true;
            this.chkAnalysisWise.CheckedChanged += new System.EventHandler(this.chkAnalysisWise_CheckedChanged);
            // 
            // btnSeperator3
            // 
            resources.ApplyResources(this.btnSeperator3, "btnSeperator3");
            this.btnSeperator3.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator3, resources.GetString("btnSeperator3.Error"));
            this.btnSeperator3.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator3, ((int)(resources.GetObject("btnSeperator3.IconPadding"))));
            this.btnSeperator3.Name = "btnSeperator3";
            this.btnSeperator3.UseVisualStyleBackColor = false;
            // 
            // lblAdditionalFormats
            // 
            resources.ApplyResources(this.lblAdditionalFormats, "lblAdditionalFormats");
            this.errProvider.SetError(this.lblAdditionalFormats, resources.GetString("lblAdditionalFormats.Error"));
            this.errProvider.SetIconAlignment(this.lblAdditionalFormats, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAdditionalFormats.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAdditionalFormats, ((int)(resources.GetObject("lblAdditionalFormats.IconPadding"))));
            this.lblAdditionalFormats.Name = "lblAdditionalFormats";
            this.lblAdditionalFormats.RequiredField = false;
            // 
            // cmbFormats
            // 
            resources.ApplyResources(this.cmbFormats, "cmbFormats");
            this.cmbFormats.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFormats.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFormats.DropDownHeight = 300;
            this.cmbFormats.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbFormats, resources.GetString("cmbFormats.Error"));
            this.cmbFormats.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbFormats, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbFormats.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbFormats, ((int)(resources.GetObject("cmbFormats.IconPadding"))));
            this.cmbFormats.Name = "cmbFormats";
            // 
            // atPanel6
            // 
            resources.ApplyResources(this.atPanel6, "atPanel6");
            this.atPanel6.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel6.Controls.Add(this.radAll);
            this.atPanel6.Controls.Add(this.atLabel9);
            this.atPanel6.Controls.Add(this.btnSeperator2);
            this.atPanel6.Controls.Add(this.radBankwise);
            this.atPanel6.Controls.Add(this.btnSeperator1);
            this.errProvider.SetError(this.atPanel6, resources.GetString("atPanel6.Error"));
            this.errProvider.SetIconAlignment(this.atPanel6, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel6.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel6, ((int)(resources.GetObject("atPanel6.IconPadding"))));
            this.atPanel6.Name = "atPanel6";
            // 
            // btnSeperator2
            // 
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator2, resources.GetString("btnSeperator2.Error"));
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator2, ((int)(resources.GetObject("btnSeperator2.IconPadding"))));
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // btnSeperator1
            // 
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator1, resources.GetString("btnSeperator1.Error"));
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator1, ((int)(resources.GetObject("btnSeperator1.IconPadding"))));
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator0, resources.GetString("btnSeperator0.Error"));
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator0, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator0.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator0, ((int)(resources.GetObject("btnSeperator0.IconPadding"))));
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Controls.Add(this.grpMain);
            this.pnlMain.Controls.Add(this.grpOpeningBalance);
            this.pnlMain.Controls.Add(this.grpAnalysisWise);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpMain
            // 
            resources.ApplyResources(this.grpMain, "grpMain");
            this.grpMain.BackColor = System.Drawing.Color.Transparent;
            this.grpMain.Controls.Add(this.lblBankName);
            this.grpMain.Controls.Add(this.cmbBankName);
            this.grpMain.Controls.Add(this.cmbBranchName);
            this.grpMain.Controls.Add(this.lblBranchName);
            this.errProvider.SetError(this.grpMain, resources.GetString("grpMain.Error"));
            this.errProvider.SetIconAlignment(this.grpMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpMain, ((int)(resources.GetObject("grpMain.IconPadding"))));
            this.grpMain.Name = "grpMain";
            this.grpMain.TabStop = false;
            // 
            // frmBankBookReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmBankBookReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmBankBookReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmBankBookReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmBankBookReport_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmBankBookReport_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmBankBookReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmBankBookReport_Load);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.grpAnalysisWise.ResumeLayout(false);
            this.grpAnalysisWise.PerformLayout();
            this.grpOpeningBalance.ResumeLayout(false);
            this.grpOpeningBalance.PerformLayout();
            this.pnlCurrencyCriteria.ResumeLayout(false);
            this.pnlCurrencyCriteria.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar2.ResumeLayout(false);
            this.pnlOptionalBar2.PerformLayout();
            this.atPanel6.ResumeLayout(false);
            this.atPanel6.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.ComboBoxExt cmbCrDr;
        private atACCFramework.UserControls.TextBoxExt txtManualOB;
        private atACCFramework.UserControls.atCheckBox ChkManualOB;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.atRadioButton radAll;
        private atACCFramework.UserControls.atRadioButton radBankwise;
        private atACCFramework.UserControls.atLabel lblBankName;
        private atACCFramework.UserControls.atGroupBox grpOpeningBalance;
        private atACCFramework.UserControls.ComboBoxExt cmbBankName;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atCheckBox chkPDC;
        private atACCFramework.UserControls.atPanel pnlCurrencyCriteria;
        private atACCFramework.UserControls.atRadioButton rbtTransaction;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atRadioButton rbtCompany;
        private atACCFramework.UserControls.atLabel atLabel9;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private System.Windows.Forms.Button button2;
        private atACCFramework.UserControls.atPanel atPanel6;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atGroupBox grpAnalysisWise;
        private atACCFramework.UserControls.atLabel lblAnalysisValue;
        private atACCFramework.UserControls.ComboBoxExt cmbAnalysisValue;
        private atACCFramework.UserControls.atLabel lblAnalysisType;
        private atACCFramework.UserControls.ComboBoxExt cmbAnalysisType;
        private atACCFramework.UserControls.atCheckBox chkAnalysisWise;
        private System.Windows.Forms.FlowLayoutPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpMain;
        private System.Windows.Forms.FlowLayoutPanel pnlOptionalBar2;
        private atACCFramework.UserControls.ComboBoxExt cmbFormats;
        private atACCFramework.UserControls.atLabel lblAdditionalFormats;
        private System.Windows.Forms.Button btnSeperator3;
    }
}