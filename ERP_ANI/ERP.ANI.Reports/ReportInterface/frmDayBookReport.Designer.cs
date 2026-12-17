namespace atACC.ANI.Reports
{
    partial class frmDayBookReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDayBookReport));
            this.lblDayBookReport = new atACCFramework.UserControls.atLabel();
            this.radSummarised = new atACCFramework.UserControls.atRadioButton();
            this.radDetailed = new atACCFramework.UserControls.atRadioButton();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.grpAnalysisWise = new atACCFramework.UserControls.atGroupBox();
            this.cmbAnalysisValue = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbAnalysistype = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.chkBranchUnder = new atACCFramework.UserControls.atCheckBox();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlOptionalBar2 = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCurrencyCriteria = new atACCFramework.UserControls.atPanel();
            this.rbtTransactionCurreny = new atACCFramework.UserControls.atRadioButton();
            this.lblCurrency = new atACCFramework.UserControls.atLabel();
            this.btnSeperator5 = new System.Windows.Forms.Button();
            this.rbtHomeCurrency = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.chkAnalysisWise = new atACCFramework.UserControls.atCheckBox();
            this.button2 = new System.Windows.Forms.Button();
            this.lblAdditionalFormats = new atACCFramework.UserControls.atLabel();
            this.cmbFormats = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlSearchBy = new atACCFramework.UserControls.atPanel();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.FlowLayoutPanel();
            this.grpBranch = new atACCFramework.UserControls.atGroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.grpAnalysisWise.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlOptionalBar2.SuspendLayout();
            this.pnlCurrencyCriteria.SuspendLayout();
            this.pnlSearchBy.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpBranch.SuspendLayout();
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
            this.pnlHeader2.Controls.Add(this.lblDayBookReport);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // lblDayBookReport
            // 
            resources.ApplyResources(this.lblDayBookReport, "lblDayBookReport");
            this.errProvider.SetError(this.lblDayBookReport, resources.GetString("lblDayBookReport.Error"));
            this.errProvider.SetIconAlignment(this.lblDayBookReport, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDayBookReport.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDayBookReport, ((int)(resources.GetObject("lblDayBookReport.IconPadding"))));
            this.lblDayBookReport.Name = "lblDayBookReport";
            this.lblDayBookReport.RequiredField = false;
            // 
            // radSummarised
            // 
            resources.ApplyResources(this.radSummarised, "radSummarised");
            this.radSummarised.Checked = true;
            this.errProvider.SetError(this.radSummarised, resources.GetString("radSummarised.Error"));
            this.errProvider.SetIconAlignment(this.radSummarised, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radSummarised.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radSummarised, ((int)(resources.GetObject("radSummarised.IconPadding"))));
            this.radSummarised.Name = "radSummarised";
            this.radSummarised.TabStop = true;
            this.radSummarised.UseVisualStyleBackColor = true;
            this.radSummarised.CheckedChanged += new System.EventHandler(this.radSummarised_CheckedChanged);
            // 
            // radDetailed
            // 
            resources.ApplyResources(this.radDetailed, "radDetailed");
            this.errProvider.SetError(this.radDetailed, resources.GetString("radDetailed.Error"));
            this.errProvider.SetIconAlignment(this.radDetailed, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radDetailed.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radDetailed, ((int)(resources.GetObject("radDetailed.IconPadding"))));
            this.radDetailed.Name = "radDetailed";
            this.radDetailed.UseVisualStyleBackColor = true;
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
            // grpAnalysisWise
            // 
            resources.ApplyResources(this.grpAnalysisWise, "grpAnalysisWise");
            this.grpAnalysisWise.BackColor = System.Drawing.Color.Transparent;
            this.grpAnalysisWise.Controls.Add(this.cmbAnalysisValue);
            this.grpAnalysisWise.Controls.Add(this.cmbAnalysistype);
            this.grpAnalysisWise.Controls.Add(this.atLabel2);
            this.grpAnalysisWise.Controls.Add(this.atLabel1);
            this.errProvider.SetError(this.grpAnalysisWise, resources.GetString("grpAnalysisWise.Error"));
            this.errProvider.SetIconAlignment(this.grpAnalysisWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpAnalysisWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpAnalysisWise, ((int)(resources.GetObject("grpAnalysisWise.IconPadding"))));
            this.grpAnalysisWise.Name = "grpAnalysisWise";
            this.grpAnalysisWise.TabStop = false;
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
            // cmbAnalysistype
            // 
            resources.ApplyResources(this.cmbAnalysistype, "cmbAnalysistype");
            this.cmbAnalysistype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAnalysistype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAnalysistype.DropDownHeight = 300;
            this.cmbAnalysistype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAnalysistype, resources.GetString("cmbAnalysistype.Error"));
            this.cmbAnalysistype.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAnalysistype, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAnalysistype.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAnalysistype, ((int)(resources.GetObject("cmbAnalysistype.IconPadding"))));
            this.cmbAnalysistype.Name = "cmbAnalysistype";
            this.cmbAnalysistype.SelectedIndexChanged += new System.EventHandler(this.cmbAnalysistype_SelectedIndexChanged);
            this.cmbAnalysistype.SelectedValueChanged += new System.EventHandler(this.cmbAnalysistype_SelectedValueChanged);
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.errProvider.SetError(this.atLabel2, resources.GetString("atLabel2.Error"));
            this.errProvider.SetIconAlignment(this.atLabel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel2, ((int)(resources.GetObject("atLabel2.IconPadding"))));
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errProvider.SetError(this.atLabel1, resources.GetString("atLabel1.Error"));
            this.errProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel1, ((int)(resources.GetObject("atLabel1.IconPadding"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // chkBranchUnder
            // 
            resources.ApplyResources(this.chkBranchUnder, "chkBranchUnder");
            this.errProvider.SetError(this.chkBranchUnder, resources.GetString("chkBranchUnder.Error"));
            this.errProvider.SetIconAlignment(this.chkBranchUnder, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkBranchUnder.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkBranchUnder, ((int)(resources.GetObject("chkBranchUnder.IconPadding"))));
            this.chkBranchUnder.Name = "chkBranchUnder";
            this.chkBranchUnder.UseVisualStyleBackColor = true;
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
            // lblBranchName
            // 
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.errProvider.SetError(this.lblBranchName, resources.GetString("lblBranchName.Error"));
            this.errProvider.SetIconAlignment(this.lblBranchName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBranchName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBranchName, ((int)(resources.GetObject("lblBranchName.IconPadding"))));
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlOptionalBar2);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBy);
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
            this.pnlOptionalBar2.Controls.Add(this.chkAnalysisWise);
            this.pnlOptionalBar2.Controls.Add(this.button2);
            this.pnlOptionalBar2.Controls.Add(this.lblAdditionalFormats);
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
            this.pnlCurrencyCriteria.Controls.Add(this.rbtTransactionCurreny);
            this.pnlCurrencyCriteria.Controls.Add(this.lblCurrency);
            this.pnlCurrencyCriteria.Controls.Add(this.btnSeperator5);
            this.pnlCurrencyCriteria.Controls.Add(this.rbtHomeCurrency);
            this.pnlCurrencyCriteria.Controls.Add(this.btnSeperator4);
            this.errProvider.SetError(this.pnlCurrencyCriteria, resources.GetString("pnlCurrencyCriteria.Error"));
            this.errProvider.SetIconAlignment(this.pnlCurrencyCriteria, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlCurrencyCriteria.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlCurrencyCriteria, ((int)(resources.GetObject("pnlCurrencyCriteria.IconPadding"))));
            this.pnlCurrencyCriteria.Name = "pnlCurrencyCriteria";
            // 
            // rbtTransactionCurreny
            // 
            resources.ApplyResources(this.rbtTransactionCurreny, "rbtTransactionCurreny");
            this.rbtTransactionCurreny.Checked = true;
            this.errProvider.SetError(this.rbtTransactionCurreny, resources.GetString("rbtTransactionCurreny.Error"));
            this.errProvider.SetIconAlignment(this.rbtTransactionCurreny, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtTransactionCurreny.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtTransactionCurreny, ((int)(resources.GetObject("rbtTransactionCurreny.IconPadding"))));
            this.rbtTransactionCurreny.Name = "rbtTransactionCurreny";
            this.rbtTransactionCurreny.TabStop = true;
            this.rbtTransactionCurreny.UseVisualStyleBackColor = true;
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
            // btnSeperator5
            // 
            resources.ApplyResources(this.btnSeperator5, "btnSeperator5");
            this.btnSeperator5.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator5, resources.GetString("btnSeperator5.Error"));
            this.btnSeperator5.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator5, ((int)(resources.GetObject("btnSeperator5.IconPadding"))));
            this.btnSeperator5.Name = "btnSeperator5";
            this.btnSeperator5.UseVisualStyleBackColor = false;
            // 
            // rbtHomeCurrency
            // 
            resources.ApplyResources(this.rbtHomeCurrency, "rbtHomeCurrency");
            this.errProvider.SetError(this.rbtHomeCurrency, resources.GetString("rbtHomeCurrency.Error"));
            this.errProvider.SetIconAlignment(this.rbtHomeCurrency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtHomeCurrency.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtHomeCurrency, ((int)(resources.GetObject("rbtHomeCurrency.IconPadding"))));
            this.rbtHomeCurrency.Name = "rbtHomeCurrency";
            this.rbtHomeCurrency.UseVisualStyleBackColor = true;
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
            // pnlSearchBy
            // 
            resources.ApplyResources(this.pnlSearchBy, "pnlSearchBy");
            this.pnlSearchBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBy.Controls.Add(this.btnSeperator3);
            this.pnlSearchBy.Controls.Add(this.radSummarised);
            this.pnlSearchBy.Controls.Add(this.lblReportFormat);
            this.pnlSearchBy.Controls.Add(this.radDetailed);
            this.pnlSearchBy.Controls.Add(this.btnSeperator1);
            this.errProvider.SetError(this.pnlSearchBy, resources.GetString("pnlSearchBy.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBy, ((int)(resources.GetObject("pnlSearchBy.IconPadding"))));
            this.pnlSearchBy.Name = "pnlSearchBy";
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
            this.pnlMain.Controls.Add(this.grpBranch);
            this.pnlMain.Controls.Add(this.grpAnalysisWise);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpBranch
            // 
            resources.ApplyResources(this.grpBranch, "grpBranch");
            this.grpBranch.BackColor = System.Drawing.Color.Transparent;
            this.grpBranch.Controls.Add(this.chkBranchUnder);
            this.grpBranch.Controls.Add(this.lblBranchName);
            this.grpBranch.Controls.Add(this.cmbBranchName);
            this.errProvider.SetError(this.grpBranch, resources.GetString("grpBranch.Error"));
            this.errProvider.SetIconAlignment(this.grpBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpBranch, ((int)(resources.GetObject("grpBranch.IconPadding"))));
            this.grpBranch.Name = "grpBranch";
            this.grpBranch.TabStop = false;
            // 
            // frmDayBookReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmDayBookReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmDayBookReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmDayBookReport_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmDayBookReport_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmDayBookReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmDayBookReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.grpAnalysisWise.ResumeLayout(false);
            this.grpAnalysisWise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar2.ResumeLayout(false);
            this.pnlOptionalBar2.PerformLayout();
            this.pnlCurrencyCriteria.ResumeLayout(false);
            this.pnlCurrencyCriteria.PerformLayout();
            this.pnlSearchBy.ResumeLayout(false);
            this.pnlSearchBy.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpBranch.ResumeLayout(false);
            this.grpBranch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblDayBookReport;
        private atACCFramework.UserControls.atRadioButton radSummarised;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.atRadioButton radDetailed;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBy;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atCheckBox chkBranchUnder;
        private atACCFramework.UserControls.atPanel pnlCurrencyCriteria;
        private atACCFramework.UserControls.atRadioButton rbtTransactionCurreny;
        private atACCFramework.UserControls.atLabel lblCurrency;
        private System.Windows.Forms.Button btnSeperator5;
        private atACCFramework.UserControls.atRadioButton rbtHomeCurrency;
        private System.Windows.Forms.Button btnSeperator4;
		private atACCFramework.UserControls.ComboBoxExt cmbAnalysisValue;
		private atACCFramework.UserControls.atLabel atLabel2;
		private atACCFramework.UserControls.ComboBoxExt cmbAnalysistype;
		private atACCFramework.UserControls.atLabel atLabel1;
		private atACCFramework.UserControls.atCheckBox chkAnalysisWise;
		private atACCFramework.UserControls.atGroupBox grpAnalysisWise;
        private System.Windows.Forms.FlowLayoutPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpBranch;
        private System.Windows.Forms.Button btnSeperator3;
        private System.Windows.Forms.FlowLayoutPanel pnlOptionalBar2;
        private atACCFramework.UserControls.ComboBoxExt cmbFormats;
        private atACCFramework.UserControls.atLabel lblAdditionalFormats;
        private System.Windows.Forms.Button button2;
    }
}