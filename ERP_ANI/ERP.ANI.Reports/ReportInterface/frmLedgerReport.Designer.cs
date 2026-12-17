namespace atACC.ANI.Reports
{
    partial class frmLedgerReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLedgerReport));
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlOptionalBar2 = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCurrencyCriteria = new atACCFramework.UserControls.atPanel();
            this.radLedCurr = new atACCFramework.UserControls.atRadioButton();
            this.lblCurrency = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.radHomeCur = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.chkPDC = new atACCFramework.UserControls.atCheckBox();
            this.chkAnalysisWise = new atACCFramework.UserControls.atCheckBox();
            this.button2 = new System.Windows.Forms.Button();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.cmbFormats = new atACCFramework.UserControls.ComboBoxExt();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.radGrp = new atACCFramework.UserControls.atRadioButton();
            this.radAll = new atACCFramework.UserControls.atRadioButton();
            this.radLed = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.lblCaption = new atACCFramework.UserControls.atLabel();
            this.grpAnalysisWise = new atACCFramework.UserControls.atGroupBox();
            this.lblAnalysisValue = new atACCFramework.UserControls.atLabel();
            this.cmbAnalysisValue = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAnalysisType = new atACCFramework.UserControls.atLabel();
            this.cmbAnalysisType = new atACCFramework.UserControls.ComboBoxExt();
            this.grpBranchwise = new atACCFramework.UserControls.atGroupBox();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.grpManualOpeningBalance = new atACCFramework.UserControls.atGroupBox();
            this.ChkManualOB = new atACCFramework.UserControls.atCheckBox();
            this.txtManualOB = new atACCFramework.UserControls.TextBoxExt();
            this.cmbCrDr = new atACCFramework.UserControls.ComboBoxExt();
            this.grpAccGrp = new atACCFramework.UserControls.atGroupBox();
            this.cmbAccGrp = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAccountGroup = new atACCFramework.UserControls.atLabel();
            this.grpled = new atACCFramework.UserControls.atGroupBox();
            this.cmbLedgerName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblLedgerName = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new System.Windows.Forms.FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlOptionalBar2.SuspendLayout();
            this.pnlCurrencyCriteria.SuspendLayout();
            this.grpAnalysisWise.SuspendLayout();
            this.grpBranchwise.SuspendLayout();
            this.grpManualOpeningBalance.SuspendLayout();
            this.grpAccGrp.SuspendLayout();
            this.grpled.SuspendLayout();
            this.pnlMain.SuspendLayout();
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
            this.pnlHeader2.Controls.Add(this.lblCaption);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlOptionalBar2);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator2);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator1);
            this.pnlOptionalBar.Controls.Add(this.radGrp);
            this.pnlOptionalBar.Controls.Add(this.radAll);
            this.pnlOptionalBar.Controls.Add(this.radLed);
            this.pnlOptionalBar.Controls.Add(this.lblSearchBy);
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
            this.pnlOptionalBar2.Controls.Add(this.button2);
            this.pnlOptionalBar2.Controls.Add(this.lblReportFormat);
            this.pnlOptionalBar2.Controls.Add(this.cmbFormats);
            this.errProvider.SetError(this.pnlOptionalBar2, resources.GetString("pnlOptionalBar2.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar2, ((int)(resources.GetObject("pnlOptionalBar2.IconPadding"))));
            this.pnlOptionalBar2.Name = "pnlOptionalBar2";
            // 
            // pnlCurrencyCriteria
            // 
            resources.ApplyResources(this.pnlCurrencyCriteria, "pnlCurrencyCriteria");
            this.pnlCurrencyCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCurrencyCriteria.Controls.Add(this.radLedCurr);
            this.pnlCurrencyCriteria.Controls.Add(this.lblCurrency);
            this.pnlCurrencyCriteria.Controls.Add(this.btnSeperator4);
            this.pnlCurrencyCriteria.Controls.Add(this.radHomeCur);
            this.pnlCurrencyCriteria.Controls.Add(this.btnSeperator3);
            this.errProvider.SetError(this.pnlCurrencyCriteria, resources.GetString("pnlCurrencyCriteria.Error"));
            this.errProvider.SetIconAlignment(this.pnlCurrencyCriteria, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlCurrencyCriteria.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlCurrencyCriteria, ((int)(resources.GetObject("pnlCurrencyCriteria.IconPadding"))));
            this.pnlCurrencyCriteria.Name = "pnlCurrencyCriteria";
            // 
            // radLedCurr
            // 
            resources.ApplyResources(this.radLedCurr, "radLedCurr");
            this.errProvider.SetError(this.radLedCurr, resources.GetString("radLedCurr.Error"));
            this.errProvider.SetIconAlignment(this.radLedCurr, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radLedCurr.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radLedCurr, ((int)(resources.GetObject("radLedCurr.IconPadding"))));
            this.radLedCurr.Name = "radLedCurr";
            this.radLedCurr.UseVisualStyleBackColor = true;
            // 
            // lblCurrency
            // 
            resources.ApplyResources(this.lblCurrency, "lblCurrency");
            this.errProvider.SetError(this.lblCurrency, resources.GetString("lblCurrency.Error"));
            this.errProvider.SetIconAlignment(this.lblCurrency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCurrency.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCurrency, ((int)(resources.GetObject("lblCurrency.IconPadding"))));
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.RequiredField = false;
            // 
            // btnSeperator4
            // 
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator4, resources.GetString("btnSeperator4.Error"));
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator4, ((int)(resources.GetObject("btnSeperator4.IconPadding"))));
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // radHomeCur
            // 
            resources.ApplyResources(this.radHomeCur, "radHomeCur");
            this.radHomeCur.Checked = true;
            this.errProvider.SetError(this.radHomeCur, resources.GetString("radHomeCur.Error"));
            this.errProvider.SetIconAlignment(this.radHomeCur, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radHomeCur.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radHomeCur, ((int)(resources.GetObject("radHomeCur.IconPadding"))));
            this.radHomeCur.Name = "radHomeCur";
            this.radHomeCur.TabStop = true;
            this.radHomeCur.UseVisualStyleBackColor = true;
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
            // chkPDC
            // 
            resources.ApplyResources(this.chkPDC, "chkPDC");
            this.errProvider.SetError(this.chkPDC, resources.GetString("chkPDC.Error"));
            this.errProvider.SetIconAlignment(this.chkPDC, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkPDC.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkPDC, ((int)(resources.GetObject("chkPDC.IconPadding"))));
            this.chkPDC.Name = "chkPDC";
            this.chkPDC.UseVisualStyleBackColor = true;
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
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.errProvider.SetError(this.lblReportFormat, resources.GetString("lblReportFormat.Error"));
            this.errProvider.SetIconAlignment(this.lblReportFormat, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblReportFormat.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblReportFormat, ((int)(resources.GetObject("lblReportFormat.IconPadding"))));
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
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
            this.btnSeperator1.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator1, ((int)(resources.GetObject("btnSeperator1.IconPadding"))));
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // radGrp
            // 
            resources.ApplyResources(this.radGrp, "radGrp");
            this.errProvider.SetError(this.radGrp, resources.GetString("radGrp.Error"));
            this.errProvider.SetIconAlignment(this.radGrp, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radGrp.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radGrp, ((int)(resources.GetObject("radGrp.IconPadding"))));
            this.radGrp.Name = "radGrp";
            this.radGrp.UseVisualStyleBackColor = true;
            this.radGrp.CheckedChanged += new System.EventHandler(this.radGrp_CheckedChanged);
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
            // radLed
            // 
            resources.ApplyResources(this.radLed, "radLed");
            this.radLed.Checked = true;
            this.errProvider.SetError(this.radLed, resources.GetString("radLed.Error"));
            this.errProvider.SetIconAlignment(this.radLed, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radLed.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radLed, ((int)(resources.GetObject("radLed.IconPadding"))));
            this.radLed.Name = "radLed";
            this.radLed.TabStop = true;
            this.radLed.UseVisualStyleBackColor = true;
            this.radLed.CheckedChanged += new System.EventHandler(this.radLed_CheckedChanged);
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.errProvider.SetError(this.lblSearchBy, resources.GetString("lblSearchBy.Error"));
            this.errProvider.SetIconAlignment(this.lblSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSearchBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSearchBy, ((int)(resources.GetObject("lblSearchBy.IconPadding"))));
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // lblCaption
            // 
            resources.ApplyResources(this.lblCaption, "lblCaption");
            this.errProvider.SetError(this.lblCaption, resources.GetString("lblCaption.Error"));
            this.errProvider.SetIconAlignment(this.lblCaption, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCaption.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCaption, ((int)(resources.GetObject("lblCaption.IconPadding"))));
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.RequiredField = false;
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
            // grpBranchwise
            // 
            resources.ApplyResources(this.grpBranchwise, "grpBranchwise");
            this.grpBranchwise.BackColor = System.Drawing.Color.Transparent;
            this.grpBranchwise.Controls.Add(this.lblBranchName);
            this.grpBranchwise.Controls.Add(this.cmbBranch);
            this.errProvider.SetError(this.grpBranchwise, resources.GetString("grpBranchwise.Error"));
            this.errProvider.SetIconAlignment(this.grpBranchwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpBranchwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpBranchwise, ((int)(resources.GetObject("grpBranchwise.IconPadding"))));
            this.grpBranchwise.Name = "grpBranchwise";
            this.grpBranchwise.TabStop = false;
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
            // cmbBranch
            // 
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBranch, resources.GetString("cmbBranch.Error"));
            this.cmbBranch.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBranch, ((int)(resources.GetObject("cmbBranch.IconPadding"))));
            this.cmbBranch.Name = "cmbBranch";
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
            // grpManualOpeningBalance
            // 
            resources.ApplyResources(this.grpManualOpeningBalance, "grpManualOpeningBalance");
            this.grpManualOpeningBalance.BackColor = System.Drawing.Color.Transparent;
            this.grpManualOpeningBalance.Controls.Add(this.ChkManualOB);
            this.grpManualOpeningBalance.Controls.Add(this.txtManualOB);
            this.grpManualOpeningBalance.Controls.Add(this.cmbCrDr);
            this.errProvider.SetError(this.grpManualOpeningBalance, resources.GetString("grpManualOpeningBalance.Error"));
            this.errProvider.SetIconAlignment(this.grpManualOpeningBalance, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpManualOpeningBalance.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpManualOpeningBalance, ((int)(resources.GetObject("grpManualOpeningBalance.IconPadding"))));
            this.grpManualOpeningBalance.Name = "grpManualOpeningBalance";
            this.grpManualOpeningBalance.TabStop = false;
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
            // txtManualOB
            // 
            resources.ApplyResources(this.txtManualOB, "txtManualOB");
            this.txtManualOB.BackColor = System.Drawing.SystemColors.Window;
            this.txtManualOB.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtManualOB, resources.GetString("txtManualOB.Error"));
            this.txtManualOB.Format = null;
            this.errProvider.SetIconAlignment(this.txtManualOB, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtManualOB.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtManualOB, ((int)(resources.GetObject("txtManualOB.IconPadding"))));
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
            this.errProvider.SetError(this.cmbCrDr, resources.GetString("cmbCrDr.Error"));
            this.cmbCrDr.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbCrDr, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCrDr.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbCrDr, ((int)(resources.GetObject("cmbCrDr.IconPadding"))));
            this.cmbCrDr.Name = "cmbCrDr";
            // 
            // grpAccGrp
            // 
            resources.ApplyResources(this.grpAccGrp, "grpAccGrp");
            this.grpAccGrp.BackColor = System.Drawing.Color.Transparent;
            this.grpAccGrp.Controls.Add(this.cmbAccGrp);
            this.grpAccGrp.Controls.Add(this.lblAccountGroup);
            this.errProvider.SetError(this.grpAccGrp, resources.GetString("grpAccGrp.Error"));
            this.errProvider.SetIconAlignment(this.grpAccGrp, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpAccGrp.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpAccGrp, ((int)(resources.GetObject("grpAccGrp.IconPadding"))));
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
            this.errProvider.SetError(this.cmbAccGrp, resources.GetString("cmbAccGrp.Error"));
            this.cmbAccGrp.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAccGrp, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAccGrp.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAccGrp, ((int)(resources.GetObject("cmbAccGrp.IconPadding"))));
            this.cmbAccGrp.Name = "cmbAccGrp";
            // 
            // lblAccountGroup
            // 
            resources.ApplyResources(this.lblAccountGroup, "lblAccountGroup");
            this.errProvider.SetError(this.lblAccountGroup, resources.GetString("lblAccountGroup.Error"));
            this.errProvider.SetIconAlignment(this.lblAccountGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAccountGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAccountGroup, ((int)(resources.GetObject("lblAccountGroup.IconPadding"))));
            this.lblAccountGroup.Name = "lblAccountGroup";
            this.lblAccountGroup.RequiredField = false;
            // 
            // grpled
            // 
            resources.ApplyResources(this.grpled, "grpled");
            this.grpled.BackColor = System.Drawing.Color.Transparent;
            this.grpled.Controls.Add(this.cmbLedgerName);
            this.grpled.Controls.Add(this.lblLedgerName);
            this.errProvider.SetError(this.grpled, resources.GetString("grpled.Error"));
            this.errProvider.SetIconAlignment(this.grpled, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpled.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpled, ((int)(resources.GetObject("grpled.IconPadding"))));
            this.grpled.Name = "grpled";
            this.grpled.TabStop = false;
            // 
            // cmbLedgerName
            // 
            resources.ApplyResources(this.cmbLedgerName, "cmbLedgerName");
            this.cmbLedgerName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLedgerName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLedgerName.DropDownHeight = 300;
            this.errProvider.SetError(this.cmbLedgerName, resources.GetString("cmbLedgerName.Error"));
            this.cmbLedgerName.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbLedgerName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbLedgerName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbLedgerName, ((int)(resources.GetObject("cmbLedgerName.IconPadding"))));
            this.cmbLedgerName.Name = "cmbLedgerName";
            // 
            // lblLedgerName
            // 
            resources.ApplyResources(this.lblLedgerName, "lblLedgerName");
            this.errProvider.SetError(this.lblLedgerName, resources.GetString("lblLedgerName.Error"));
            this.errProvider.SetIconAlignment(this.lblLedgerName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLedgerName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblLedgerName, ((int)(resources.GetObject("lblLedgerName.IconPadding"))));
            this.lblLedgerName.Name = "lblLedgerName";
            this.lblLedgerName.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Controls.Add(this.grpled);
            this.pnlMain.Controls.Add(this.grpAccGrp);
            this.pnlMain.Controls.Add(this.grpManualOpeningBalance);
            this.pnlMain.Controls.Add(this.grpBranchwise);
            this.pnlMain.Controls.Add(this.grpAnalysisWise);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // frmLedgerReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmLedgerReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmLedgerReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmLedgerReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmLedgerReport_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmLedgerReport_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmLedgerReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmLedgerReport_Load);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlOptionalBar2.ResumeLayout(false);
            this.pnlOptionalBar2.PerformLayout();
            this.pnlCurrencyCriteria.ResumeLayout(false);
            this.pnlCurrencyCriteria.PerformLayout();
            this.grpAnalysisWise.ResumeLayout(false);
            this.grpAnalysisWise.PerformLayout();
            this.grpBranchwise.ResumeLayout(false);
            this.grpBranchwise.PerformLayout();
            this.grpManualOpeningBalance.ResumeLayout(false);
            this.grpManualOpeningBalance.PerformLayout();
            this.grpAccGrp.ResumeLayout(false);
            this.grpAccGrp.PerformLayout();
            this.grpled.ResumeLayout(false);
            this.grpled.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atGroupBox grpled;
        private atACCFramework.UserControls.atLabel lblLedgerName;
        private atACCFramework.UserControls.atRadioButton radAll;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atRadioButton radLed;
        private atACCFramework.UserControls.atCheckBox chkPDC;
        private atACCFramework.UserControls.TextBoxExt txtManualOB;
        private atACCFramework.UserControls.atCheckBox ChkManualOB;
        private atACCFramework.UserControls.atGroupBox grpAccGrp;
        private atACCFramework.UserControls.ComboBoxExt cmbAccGrp;
        private atACCFramework.UserControls.atLabel lblAccountGroup;
        private atACCFramework.UserControls.atRadioButton radGrp;
        private atACCFramework.UserControls.atRadioButton radLedCurr;
        private atACCFramework.UserControls.atRadioButton radHomeCur;
        private atACCFramework.UserControls.atLabel lblCurrency;
        private atACCFramework.UserControls.ComboBoxExt cmbCrDr;
        private atACCFramework.UserControls.atGroupBox grpManualOpeningBalance;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.ComboBoxExt cmbLedgerName;
        private atACCFramework.UserControls.atGroupBox grpBranchwise;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private System.Windows.Forms.Button btnSeperator3;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlCurrencyCriteria;
        private atACCFramework.UserControls.atLabel lblCaption;
        private atACCFramework.UserControls.atCheckBox chkAnalysisWise;
        private atACCFramework.UserControls.atGroupBox grpAnalysisWise;
        private atACCFramework.UserControls.atLabel lblAnalysisValue;
        private atACCFramework.UserControls.ComboBoxExt cmbAnalysisValue;
        private atACCFramework.UserControls.atLabel lblAnalysisType;
        private atACCFramework.UserControls.ComboBoxExt cmbAnalysisType;
        private System.Windows.Forms.FlowLayoutPanel pnlMain;
        private System.Windows.Forms.FlowLayoutPanel pnlOptionalBar2;
        private atACCFramework.UserControls.ComboBoxExt cmbFormats;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private System.Windows.Forms.Button button2;
    }
}