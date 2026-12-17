namespace atACC.ANI.Reports
{
    partial class frmChequeRegister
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChequeRegister));
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlCurrencyCriteria = new atACCFramework.UserControls.atPanel();
            this.radLedCurr = new atACCFramework.UserControls.atRadioButton();
            this.lblCurrency = new atACCFramework.UserControls.atLabel();
            this.btnSeperator5 = new System.Windows.Forms.Button();
            this.radCompanyCurrency = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.pnlTranOrCheqDate = new atACCFramework.UserControls.atPanel();
            this.radChequeDate = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.radTransactionDate = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.pnlSearchCriteria = new atACCFramework.UserControls.atPanel();
            this.radReceivedCheques = new atACCFramework.UserControls.atRadioButton();
            this.radAll = new atACCFramework.UserControls.atRadioButton();
            this.radPaidCheques = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpBankandBranch = new atACCFramework.UserControls.atGroupBox();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBankName = new atACCFramework.UserControls.atLabel();
            this.cmbBankName = new atACCFramework.UserControls.ComboBoxExt();
            this.grpPartyandSupplier = new atACCFramework.UserControls.atGroupBox();
            this.cmbPartyOrSupplier = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbPartySupplierGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.chkPartySupplierGroup = new atACCFramework.UserControls.atCheckBox();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlCurrencyCriteria.SuspendLayout();
            this.pnlTranOrCheqDate.SuspendLayout();
            this.pnlSearchCriteria.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpBankandBranch.SuspendLayout();
            this.grpPartyandSupplier.SuspendLayout();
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
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlCurrencyCriteria);
            this.pnlOptionalBar.Controls.Add(this.lblSearchBy);
            this.pnlOptionalBar.Controls.Add(this.pnlTranOrCheqDate);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator2);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchCriteria);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlCurrencyCriteria
            // 
            resources.ApplyResources(this.pnlCurrencyCriteria, "pnlCurrencyCriteria");
            this.pnlCurrencyCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCurrencyCriteria.Controls.Add(this.radLedCurr);
            this.pnlCurrencyCriteria.Controls.Add(this.lblCurrency);
            this.pnlCurrencyCriteria.Controls.Add(this.btnSeperator5);
            this.pnlCurrencyCriteria.Controls.Add(this.radCompanyCurrency);
            this.pnlCurrencyCriteria.Controls.Add(this.btnSeperator4);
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
            // radCompanyCurrency
            // 
            resources.ApplyResources(this.radCompanyCurrency, "radCompanyCurrency");
            this.radCompanyCurrency.Checked = true;
            this.errProvider.SetError(this.radCompanyCurrency, resources.GetString("radCompanyCurrency.Error"));
            this.errProvider.SetIconAlignment(this.radCompanyCurrency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radCompanyCurrency.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radCompanyCurrency, ((int)(resources.GetObject("radCompanyCurrency.IconPadding"))));
            this.radCompanyCurrency.Name = "radCompanyCurrency";
            this.radCompanyCurrency.TabStop = true;
            this.radCompanyCurrency.UseVisualStyleBackColor = true;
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
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.errProvider.SetError(this.lblSearchBy, resources.GetString("lblSearchBy.Error"));
            this.errProvider.SetIconAlignment(this.lblSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSearchBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSearchBy, ((int)(resources.GetObject("lblSearchBy.IconPadding"))));
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // pnlTranOrCheqDate
            // 
            resources.ApplyResources(this.pnlTranOrCheqDate, "pnlTranOrCheqDate");
            this.pnlTranOrCheqDate.BackColor = System.Drawing.SystemColors.Window;
            this.pnlTranOrCheqDate.Controls.Add(this.radChequeDate);
            this.pnlTranOrCheqDate.Controls.Add(this.btnSeperator3);
            this.pnlTranOrCheqDate.Controls.Add(this.radTransactionDate);
            this.errProvider.SetError(this.pnlTranOrCheqDate, resources.GetString("pnlTranOrCheqDate.Error"));
            this.errProvider.SetIconAlignment(this.pnlTranOrCheqDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlTranOrCheqDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlTranOrCheqDate, ((int)(resources.GetObject("pnlTranOrCheqDate.IconPadding"))));
            this.pnlTranOrCheqDate.Name = "pnlTranOrCheqDate";
            // 
            // radChequeDate
            // 
            resources.ApplyResources(this.radChequeDate, "radChequeDate");
            this.errProvider.SetError(this.radChequeDate, resources.GetString("radChequeDate.Error"));
            this.errProvider.SetIconAlignment(this.radChequeDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radChequeDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radChequeDate, ((int)(resources.GetObject("radChequeDate.IconPadding"))));
            this.radChequeDate.Name = "radChequeDate";
            this.radChequeDate.UseVisualStyleBackColor = true;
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
            // radTransactionDate
            // 
            resources.ApplyResources(this.radTransactionDate, "radTransactionDate");
            this.radTransactionDate.Checked = true;
            this.errProvider.SetError(this.radTransactionDate, resources.GetString("radTransactionDate.Error"));
            this.errProvider.SetIconAlignment(this.radTransactionDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radTransactionDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radTransactionDate, ((int)(resources.GetObject("radTransactionDate.IconPadding"))));
            this.radTransactionDate.Name = "radTransactionDate";
            this.radTransactionDate.TabStop = true;
            this.radTransactionDate.UseVisualStyleBackColor = true;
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
            // pnlSearchCriteria
            // 
            resources.ApplyResources(this.pnlSearchCriteria, "pnlSearchCriteria");
            this.pnlSearchCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchCriteria.Controls.Add(this.radReceivedCheques);
            this.pnlSearchCriteria.Controls.Add(this.radAll);
            this.pnlSearchCriteria.Controls.Add(this.radPaidCheques);
            this.pnlSearchCriteria.Controls.Add(this.btnSeperator1);
            this.errProvider.SetError(this.pnlSearchCriteria, resources.GetString("pnlSearchCriteria.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchCriteria, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchCriteria.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchCriteria, ((int)(resources.GetObject("pnlSearchCriteria.IconPadding"))));
            this.pnlSearchCriteria.Name = "pnlSearchCriteria";
            // 
            // radReceivedCheques
            // 
            resources.ApplyResources(this.radReceivedCheques, "radReceivedCheques");
            this.errProvider.SetError(this.radReceivedCheques, resources.GetString("radReceivedCheques.Error"));
            this.errProvider.SetIconAlignment(this.radReceivedCheques, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radReceivedCheques.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radReceivedCheques, ((int)(resources.GetObject("radReceivedCheques.IconPadding"))));
            this.radReceivedCheques.Name = "radReceivedCheques";
            this.radReceivedCheques.UseVisualStyleBackColor = true;
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.radAll.Checked = true;
            this.errProvider.SetError(this.radAll, resources.GetString("radAll.Error"));
            this.errProvider.SetIconAlignment(this.radAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radAll, ((int)(resources.GetObject("radAll.IconPadding"))));
            this.radAll.Name = "radAll";
            this.radAll.TabStop = true;
            this.radAll.UseVisualStyleBackColor = true;
            // 
            // radPaidCheques
            // 
            resources.ApplyResources(this.radPaidCheques, "radPaidCheques");
            this.errProvider.SetError(this.radPaidCheques, resources.GetString("radPaidCheques.Error"));
            this.errProvider.SetIconAlignment(this.radPaidCheques, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radPaidCheques.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radPaidCheques, ((int)(resources.GetObject("radPaidCheques.IconPadding"))));
            this.radPaidCheques.Name = "radPaidCheques";
            this.radPaidCheques.UseVisualStyleBackColor = true;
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
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errProvider.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errProvider.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpBankandBranch);
            this.pnlMain.Controls.Add(this.grpPartyandSupplier);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpBankandBranch
            // 
            resources.ApplyResources(this.grpBankandBranch, "grpBankandBranch");
            this.grpBankandBranch.BackColor = System.Drawing.Color.Transparent;
            this.grpBankandBranch.Controls.Add(this.lblStatus);
            this.grpBankandBranch.Controls.Add(this.cmbStatus);
            this.grpBankandBranch.Controls.Add(this.lblBranch);
            this.grpBankandBranch.Controls.Add(this.cmbBranch);
            this.grpBankandBranch.Controls.Add(this.lblBankName);
            this.grpBankandBranch.Controls.Add(this.cmbBankName);
            this.errProvider.SetError(this.grpBankandBranch, resources.GetString("grpBankandBranch.Error"));
            this.errProvider.SetIconAlignment(this.grpBankandBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpBankandBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpBankandBranch, ((int)(resources.GetObject("grpBankandBranch.IconPadding"))));
            this.grpBankandBranch.Name = "grpBankandBranch";
            this.grpBankandBranch.TabStop = false;
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.errProvider.SetError(this.lblStatus, resources.GetString("lblStatus.Error"));
            this.errProvider.SetIconAlignment(this.lblStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblStatus, ((int)(resources.GetObject("lblStatus.IconPadding"))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // cmbStatus
            // 
            resources.ApplyResources(this.cmbStatus, "cmbStatus");
            this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStatus.DropDownHeight = 300;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbStatus, resources.GetString("cmbStatus.Error"));
            this.cmbStatus.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbStatus, ((int)(resources.GetObject("cmbStatus.IconPadding"))));
            this.cmbStatus.Name = "cmbStatus";
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.errProvider.SetError(this.lblBranch, resources.GetString("lblBranch.Error"));
            this.errProvider.SetIconAlignment(this.lblBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBranch, ((int)(resources.GetObject("lblBranch.IconPadding"))));
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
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
            // lblBankName
            // 
            resources.ApplyResources(this.lblBankName, "lblBankName");
            this.errProvider.SetError(this.lblBankName, resources.GetString("lblBankName.Error"));
            this.errProvider.SetIconAlignment(this.lblBankName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBankName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBankName, ((int)(resources.GetObject("lblBankName.IconPadding"))));
            this.lblBankName.Name = "lblBankName";
            this.lblBankName.RequiredField = false;
            // 
            // cmbBankName
            // 
            resources.ApplyResources(this.cmbBankName, "cmbBankName");
            this.cmbBankName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBankName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBankName.DropDownHeight = 300;
            this.cmbBankName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBankName, resources.GetString("cmbBankName.Error"));
            this.cmbBankName.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBankName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBankName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBankName, ((int)(resources.GetObject("cmbBankName.IconPadding"))));
            this.cmbBankName.Name = "cmbBankName";
            // 
            // grpPartyandSupplier
            // 
            resources.ApplyResources(this.grpPartyandSupplier, "grpPartyandSupplier");
            this.grpPartyandSupplier.BackColor = System.Drawing.Color.Transparent;
            this.grpPartyandSupplier.Controls.Add(this.cmbPartyOrSupplier);
            this.grpPartyandSupplier.Controls.Add(this.cmbPartySupplierGroup);
            this.grpPartyandSupplier.Controls.Add(this.chkPartySupplierGroup);
            this.grpPartyandSupplier.Controls.Add(this.lblName);
            this.errProvider.SetError(this.grpPartyandSupplier, resources.GetString("grpPartyandSupplier.Error"));
            this.errProvider.SetIconAlignment(this.grpPartyandSupplier, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpPartyandSupplier.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpPartyandSupplier, ((int)(resources.GetObject("grpPartyandSupplier.IconPadding"))));
            this.grpPartyandSupplier.Name = "grpPartyandSupplier";
            this.grpPartyandSupplier.TabStop = false;
            // 
            // cmbPartyOrSupplier
            // 
            resources.ApplyResources(this.cmbPartyOrSupplier, "cmbPartyOrSupplier");
            this.cmbPartyOrSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPartyOrSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPartyOrSupplier.DropDownHeight = 300;
            this.cmbPartyOrSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbPartyOrSupplier, resources.GetString("cmbPartyOrSupplier.Error"));
            this.cmbPartyOrSupplier.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbPartyOrSupplier, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbPartyOrSupplier.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbPartyOrSupplier, ((int)(resources.GetObject("cmbPartyOrSupplier.IconPadding"))));
            this.cmbPartyOrSupplier.Name = "cmbPartyOrSupplier";
            // 
            // cmbPartySupplierGroup
            // 
            resources.ApplyResources(this.cmbPartySupplierGroup, "cmbPartySupplierGroup");
            this.cmbPartySupplierGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPartySupplierGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPartySupplierGroup.DropDownHeight = 300;
            this.cmbPartySupplierGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbPartySupplierGroup, resources.GetString("cmbPartySupplierGroup.Error"));
            this.cmbPartySupplierGroup.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbPartySupplierGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbPartySupplierGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbPartySupplierGroup, ((int)(resources.GetObject("cmbPartySupplierGroup.IconPadding"))));
            this.cmbPartySupplierGroup.Name = "cmbPartySupplierGroup";
            // 
            // chkPartySupplierGroup
            // 
            resources.ApplyResources(this.chkPartySupplierGroup, "chkPartySupplierGroup");
            this.errProvider.SetError(this.chkPartySupplierGroup, resources.GetString("chkPartySupplierGroup.Error"));
            this.errProvider.SetIconAlignment(this.chkPartySupplierGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkPartySupplierGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkPartySupplierGroup, ((int)(resources.GetObject("chkPartySupplierGroup.IconPadding"))));
            this.chkPartySupplierGroup.Name = "chkPartySupplierGroup";
            this.chkPartySupplierGroup.UseVisualStyleBackColor = true;
            this.chkPartySupplierGroup.CheckedChanged += new System.EventHandler(this.chkGroup_CheckedChanged);
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.errProvider.SetError(this.lblName, resources.GetString("lblName.Error"));
            this.errProvider.SetIconAlignment(this.lblName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblName, ((int)(resources.GetObject("lblName.IconPadding"))));
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.ucrDatePicker, resources.GetString("ucrDatePicker.Error"));
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 2, 27, 16, 33, 29, 124);
            this.errProvider.SetIconAlignment(this.ucrDatePicker, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucrDatePicker.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ucrDatePicker, ((int)(resources.GetObject("ucrDatePicker.IconPadding"))));
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 2, 27, 16, 33, 29, 124);
            // 
            // frmChequeRegister
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmChequeRegister";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmChequeRegister_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmChequeRegister_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmChequeRegister_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmChequeRegister_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmChequeRegister_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlCurrencyCriteria.ResumeLayout(false);
            this.pnlCurrencyCriteria.PerformLayout();
            this.pnlTranOrCheqDate.ResumeLayout(false);
            this.pnlTranOrCheqDate.PerformLayout();
            this.pnlSearchCriteria.ResumeLayout(false);
            this.pnlSearchCriteria.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpBankandBranch.ResumeLayout(false);
            this.grpPartyandSupplier.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atPanel pnlTranOrCheqDate;
        private atACCFramework.UserControls.atRadioButton radChequeDate;
        private System.Windows.Forms.Button btnSeperator3;
        private atACCFramework.UserControls.atRadioButton radTransactionDate;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atPanel pnlSearchCriteria;
        private atACCFramework.UserControls.atRadioButton radReceivedCheques;
        private atACCFramework.UserControls.atRadioButton radAll;
        private atACCFramework.UserControls.atRadioButton radPaidCheques;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpBankandBranch;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atLabel lblBankName;
        private atACCFramework.UserControls.ComboBoxExt cmbBankName;
        private atACCFramework.UserControls.atGroupBox grpPartyandSupplier;
        private atACCFramework.UserControls.ComboBoxExt cmbPartySupplierGroup;
        private atACCFramework.UserControls.atCheckBox chkPartySupplierGroup;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.ComboBoxExt cmbPartyOrSupplier;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atPanel pnlCurrencyCriteria;
        private atACCFramework.UserControls.atRadioButton radLedCurr;
        private atACCFramework.UserControls.atLabel lblCurrency;
        private System.Windows.Forms.Button btnSeperator5;
        private atACCFramework.UserControls.atRadioButton radCompanyCurrency;
        private System.Windows.Forms.Button btnSeperator4;
    }
}