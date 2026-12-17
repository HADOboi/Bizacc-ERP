namespace atACC.ANI.Masters
{
    partial class ChartofAccountView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChartofAccountView));
            this.tacAccount = new atACCFramework.UserControls.atTabControl();
            this.tabAccountGroup = new System.Windows.Forms.TabPage();
            this.pnlAccountGroup = new atACCFramework.UserControls.atPanel();
            this.lblGroupDescription = new atACCFramework.UserControls.atLabel();
            this.txtGroupName2 = new atACCFramework.UserControls.TextBoxExt();
            this.lblAccountGroup = new atACCFramework.UserControls.atLabel();
            this.rbtInactive1 = new atACCFramework.UserControls.atRadioButton();
            this.lblBuiltInGroup = new atACCFramework.UserControls.atLabel();
            this.rbtActive1 = new atACCFramework.UserControls.atRadioButton();
            this.lblParent = new atACCFramework.UserControls.atLabel();
            this.lblStatus1 = new atACCFramework.UserControls.atLabel();
            this.lblCannotCreateGroup = new atACCFramework.UserControls.atLabel();
            this.lblGroupName = new atACCFramework.UserControls.atLabel();
            this.txtGroupName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.txtGroupCode = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.cmbParentGroup1 = new atACCFramework.UserControls.ComboBoxExt();
            this.lblGroupCode = new atACCFramework.UserControls.atLabel();
            this.tabAccountLedger = new System.Windows.Forms.TabPage();
            this.pnlAccountLedger = new atACCFramework.UserControls.atPanel();
            this.txtledgername2 = new atACCFramework.UserControls.TextBoxExt();
            this.lblDescription = new atACCFramework.UserControls.atLabel();
            this.lblAccountLedger = new atACCFramework.UserControls.atLabel();
            this.gbWACTaxSett = new atACCFramework.UserControls.atGroupBox();
            this.lblTaxRate = new atACCFramework.UserControls.atLabel();
            this.txtTaxRate = new atACCFramework.UserControls.TextBoxExt();
            this.chkTaxableAccount = new atACCFramework.UserControls.atCheckBox();
            this.chkTaxAccount = new atACCFramework.UserControls.atCheckBox();
            this.pnlStatus2 = new atACCFramework.UserControls.atPanel2();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.rbtInactive2 = new atACCFramework.UserControls.atRadioButton();
            this.rbtActive2 = new atACCFramework.UserControls.atRadioButton();
            this.lblBuiltInLedger = new atACCFramework.UserControls.atLabel();
            this.lblLedgerCode = new atACCFramework.UserControls.atLabel();
            this.lblCannotEditorDelete = new atACCFramework.UserControls.atLabel();
            this.lblMandatory8 = new System.Windows.Forms.Label();
            this.txtLedName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory7 = new System.Windows.Forms.Label();
            this.lblMandatory6 = new System.Windows.Forms.Label();
            this.lblExchangingRate = new atACCFramework.UserControls.atLabel();
            this.lblMandatory5 = new System.Windows.Forms.Label();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.txtExRate = new atACCFramework.UserControls.TextBoxExt();
            this.lblParentGroup = new atACCFramework.UserControls.atLabel();
            this.lblLedgerName = new atACCFramework.UserControls.atLabel();
            this.cmbParentGroup2 = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCountry = new atACCFramework.UserControls.atLabel();
            this.cmbCountry = new atACCFramework.UserControls.ComboBoxExt();
            this.txtLedCode = new atACCFramework.UserControls.TextBoxExt();
            this.btnAccountGroup = new System.Windows.Forms.Button();
            this.btnAccountLedger = new System.Windows.Forms.Button();
            this.pnlTree = new atACCFramework.UserControls.atPanel();
            this.trvMenue = new atACCFramework.UserControls.atTreeView();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            this.btnSelected = new atACCFramework.UserControls.atGradientPanel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.tacAccount.SuspendLayout();
            this.tabAccountGroup.SuspendLayout();
            this.pnlAccountGroup.SuspendLayout();
            this.tabAccountLedger.SuspendLayout();
            this.pnlAccountLedger.SuspendLayout();
            this.gbWACTaxSett.SuspendLayout();
            this.pnlStatus2.SuspendLayout();
            this.pnlTree.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // tacAccount
            // 
            resources.ApplyResources(this.tacAccount, "tacAccount");
            this.tacAccount.Controls.Add(this.tabAccountGroup);
            this.tacAccount.Controls.Add(this.tabAccountLedger);
            this.errProvider.SetIconAlignment(this.tacAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("tacAccount.IconAlignment"))));
            this.tacAccount.Name = "tacAccount";
            this.tacAccount.SelectedIndex = 0;
            // 
            // tabAccountGroup
            // 
            this.tabAccountGroup.BackColor = System.Drawing.SystemColors.Window;
            this.tabAccountGroup.Controls.Add(this.pnlAccountGroup);
            resources.ApplyResources(this.tabAccountGroup, "tabAccountGroup");
            this.errProvider.SetIconAlignment(this.tabAccountGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("tabAccountGroup.IconAlignment"))));
            this.tabAccountGroup.Name = "tabAccountGroup";
            // 
            // pnlAccountGroup
            // 
            resources.ApplyResources(this.pnlAccountGroup, "pnlAccountGroup");
            this.pnlAccountGroup.BackColor = System.Drawing.SystemColors.Window;
            this.pnlAccountGroup.Controls.Add(this.lblGroupDescription);
            this.pnlAccountGroup.Controls.Add(this.txtGroupName2);
            this.pnlAccountGroup.Controls.Add(this.lblAccountGroup);
            this.pnlAccountGroup.Controls.Add(this.rbtInactive1);
            this.pnlAccountGroup.Controls.Add(this.lblBuiltInGroup);
            this.pnlAccountGroup.Controls.Add(this.rbtActive1);
            this.pnlAccountGroup.Controls.Add(this.lblParent);
            this.pnlAccountGroup.Controls.Add(this.lblStatus1);
            this.pnlAccountGroup.Controls.Add(this.lblCannotCreateGroup);
            this.pnlAccountGroup.Controls.Add(this.lblGroupName);
            this.pnlAccountGroup.Controls.Add(this.txtGroupName);
            this.pnlAccountGroup.Controls.Add(this.lblMandatory1);
            this.pnlAccountGroup.Controls.Add(this.txtGroupCode);
            this.pnlAccountGroup.Controls.Add(this.lblMandatory3);
            this.pnlAccountGroup.Controls.Add(this.lblMandatory2);
            this.pnlAccountGroup.Controls.Add(this.cmbParentGroup1);
            this.pnlAccountGroup.Controls.Add(this.lblGroupCode);
            this.pnlAccountGroup.Name = "pnlAccountGroup";
            // 
            // lblGroupDescription
            // 
            resources.ApplyResources(this.lblGroupDescription, "lblGroupDescription");
            this.lblGroupDescription.Editable = false;
            this.lblGroupDescription.Edited = false;
            this.errProvider.SetIconAlignment(this.lblGroupDescription, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGroupDescription.IconAlignment"))));
            this.lblGroupDescription.Name = "lblGroupDescription";
            this.lblGroupDescription.RequiredField = false;
            // 
            // txtGroupName2
            // 
            resources.ApplyResources(this.txtGroupName2, "txtGroupName2");
            this.txtGroupName2.BackColor = System.Drawing.SystemColors.Window;
            this.txtGroupName2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGroupName2.Format = null;
            this.errProvider.SetIconAlignment(this.txtGroupName2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtGroupName2.IconAlignment"))));
            this.txtGroupName2.isAllowNegative = false;
            this.txtGroupName2.isAllowSpecialChar = false;
            this.txtGroupName2.isNumbersOnly = false;
            this.txtGroupName2.isNumeric = false;
            this.txtGroupName2.isReverseSign = false;
            this.txtGroupName2.isTouchable = false;
            this.txtGroupName2.Name = "txtGroupName2";
            this.txtGroupName2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtGroupName2.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAccountGroup
            // 
            resources.ApplyResources(this.lblAccountGroup, "lblAccountGroup");
            this.lblAccountGroup.Editable = false;
            this.lblAccountGroup.Edited = false;
            this.lblAccountGroup.Name = "lblAccountGroup";
            this.lblAccountGroup.RequiredField = false;
            // 
            // rbtInactive1
            // 
            resources.ApplyResources(this.rbtInactive1, "rbtInactive1");
            this.errProvider.SetIconAlignment(this.rbtInactive1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtInactive1.IconAlignment"))));
            this.rbtInactive1.Name = "rbtInactive1";
            this.rbtInactive1.UseVisualStyleBackColor = true;
            this.rbtInactive1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rbtInactive1_KeyDown);
            // 
            // lblBuiltInGroup
            // 
            resources.ApplyResources(this.lblBuiltInGroup, "lblBuiltInGroup");
            this.lblBuiltInGroup.Editable = false;
            this.lblBuiltInGroup.Edited = false;
            this.lblBuiltInGroup.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblBuiltInGroup.Name = "lblBuiltInGroup";
            this.lblBuiltInGroup.RequiredField = false;
            // 
            // rbtActive1
            // 
            resources.ApplyResources(this.rbtActive1, "rbtActive1");
            this.rbtActive1.Checked = true;
            this.errProvider.SetIconAlignment(this.rbtActive1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtActive1.IconAlignment"))));
            this.rbtActive1.Name = "rbtActive1";
            this.rbtActive1.TabStop = true;
            this.rbtActive1.UseVisualStyleBackColor = true;
            this.rbtActive1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rbtActive1_KeyDown);
            // 
            // lblParent
            // 
            resources.ApplyResources(this.lblParent, "lblParent");
            this.lblParent.Editable = false;
            this.lblParent.Edited = false;
            this.errProvider.SetIconAlignment(this.lblParent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblParent.IconAlignment"))));
            this.lblParent.Name = "lblParent";
            this.lblParent.RequiredField = false;
            // 
            // lblStatus1
            // 
            resources.ApplyResources(this.lblStatus1, "lblStatus1");
            this.lblStatus1.Editable = false;
            this.lblStatus1.Edited = false;
            this.errProvider.SetIconAlignment(this.lblStatus1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStatus1.IconAlignment"))));
            this.lblStatus1.Name = "lblStatus1";
            this.lblStatus1.RequiredField = false;
            // 
            // lblCannotCreateGroup
            // 
            resources.ApplyResources(this.lblCannotCreateGroup, "lblCannotCreateGroup");
            this.lblCannotCreateGroup.Editable = false;
            this.lblCannotCreateGroup.Edited = false;
            this.lblCannotCreateGroup.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblCannotCreateGroup.Name = "lblCannotCreateGroup";
            this.lblCannotCreateGroup.RequiredField = false;
            // 
            // lblGroupName
            // 
            resources.ApplyResources(this.lblGroupName, "lblGroupName");
            this.lblGroupName.Editable = false;
            this.lblGroupName.Edited = false;
            this.errProvider.SetIconAlignment(this.lblGroupName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGroupName.IconAlignment"))));
            this.lblGroupName.Name = "lblGroupName";
            this.lblGroupName.RequiredField = false;
            // 
            // txtGroupName
            // 
            resources.ApplyResources(this.txtGroupName, "txtGroupName");
            this.txtGroupName.BackColor = System.Drawing.SystemColors.Window;
            this.txtGroupName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGroupName.Format = null;
            this.errProvider.SetIconAlignment(this.txtGroupName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtGroupName.IconAlignment"))));
            this.txtGroupName.isAllowNegative = false;
            this.txtGroupName.isAllowSpecialChar = false;
            this.txtGroupName.isNumbersOnly = false;
            this.txtGroupName.isNumeric = false;
            this.txtGroupName.isReverseSign = false;
            this.txtGroupName.isTouchable = false;
            this.txtGroupName.Name = "txtGroupName";
            this.txtGroupName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtGroupName.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // txtGroupCode
            // 
            resources.ApplyResources(this.txtGroupCode, "txtGroupCode");
            this.txtGroupCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtGroupCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGroupCode.Format = null;
            this.txtGroupCode.isAllowNegative = false;
            this.txtGroupCode.isAllowSpecialChar = false;
            this.txtGroupCode.isNumbersOnly = false;
            this.txtGroupCode.isNumeric = false;
            this.txtGroupCode.isReverseSign = false;
            this.txtGroupCode.isTouchable = false;
            this.txtGroupCode.Name = "txtGroupCode";
            this.txtGroupCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtGroupCode.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtGroupCode.Validated += new System.EventHandler(this.txtGroupCode_Validated);
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // cmbParentGroup1
            // 
            resources.ApplyResources(this.cmbParentGroup1, "cmbParentGroup1");
            this.cmbParentGroup1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbParentGroup1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbParentGroup1.DropDownHeight = 300;
            this.cmbParentGroup1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbParentGroup1.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbParentGroup1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbParentGroup1.IconAlignment"))));
            this.cmbParentGroup1.Name = "cmbParentGroup1";
            this.cmbParentGroup1.Validating += new System.ComponentModel.CancelEventHandler(this.cmbParentGroup1_Validating);
            // 
            // lblGroupCode
            // 
            resources.ApplyResources(this.lblGroupCode, "lblGroupCode");
            this.lblGroupCode.Editable = false;
            this.lblGroupCode.Edited = false;
            this.errProvider.SetIconAlignment(this.lblGroupCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGroupCode.IconAlignment"))));
            this.lblGroupCode.Name = "lblGroupCode";
            this.lblGroupCode.RequiredField = false;
            // 
            // tabAccountLedger
            // 
            this.tabAccountLedger.BackColor = System.Drawing.SystemColors.Window;
            this.tabAccountLedger.Controls.Add(this.pnlAccountLedger);
            resources.ApplyResources(this.tabAccountLedger, "tabAccountLedger");
            this.errProvider.SetIconAlignment(this.tabAccountLedger, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("tabAccountLedger.IconAlignment"))));
            this.tabAccountLedger.Name = "tabAccountLedger";
            // 
            // pnlAccountLedger
            // 
            resources.ApplyResources(this.pnlAccountLedger, "pnlAccountLedger");
            this.pnlAccountLedger.BackColor = System.Drawing.SystemColors.Window;
            this.pnlAccountLedger.Controls.Add(this.txtledgername2);
            this.pnlAccountLedger.Controls.Add(this.lblDescription);
            this.pnlAccountLedger.Controls.Add(this.lblAccountLedger);
            this.pnlAccountLedger.Controls.Add(this.gbWACTaxSett);
            this.pnlAccountLedger.Controls.Add(this.pnlStatus2);
            this.pnlAccountLedger.Controls.Add(this.lblBuiltInLedger);
            this.pnlAccountLedger.Controls.Add(this.lblLedgerCode);
            this.pnlAccountLedger.Controls.Add(this.lblCannotEditorDelete);
            this.pnlAccountLedger.Controls.Add(this.lblMandatory8);
            this.pnlAccountLedger.Controls.Add(this.txtLedName);
            this.pnlAccountLedger.Controls.Add(this.lblMandatory7);
            this.pnlAccountLedger.Controls.Add(this.lblMandatory6);
            this.pnlAccountLedger.Controls.Add(this.lblExchangingRate);
            this.pnlAccountLedger.Controls.Add(this.lblMandatory5);
            this.pnlAccountLedger.Controls.Add(this.lblMandatory4);
            this.pnlAccountLedger.Controls.Add(this.txtExRate);
            this.pnlAccountLedger.Controls.Add(this.lblParentGroup);
            this.pnlAccountLedger.Controls.Add(this.lblLedgerName);
            this.pnlAccountLedger.Controls.Add(this.cmbParentGroup2);
            this.pnlAccountLedger.Controls.Add(this.lblCountry);
            this.pnlAccountLedger.Controls.Add(this.cmbCountry);
            this.pnlAccountLedger.Controls.Add(this.txtLedCode);
            this.pnlAccountLedger.Name = "pnlAccountLedger";
            // 
            // txtledgername2
            // 
            resources.ApplyResources(this.txtledgername2, "txtledgername2");
            this.txtledgername2.BackColor = System.Drawing.SystemColors.Window;
            this.txtledgername2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtledgername2.Format = null;
            this.errProvider.SetIconAlignment(this.txtledgername2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtledgername2.IconAlignment"))));
            this.txtledgername2.isAllowNegative = false;
            this.txtledgername2.isAllowSpecialChar = false;
            this.txtledgername2.isNumbersOnly = false;
            this.txtledgername2.isNumeric = false;
            this.txtledgername2.isReverseSign = false;
            this.txtledgername2.isTouchable = false;
            this.txtledgername2.Name = "txtledgername2";
            this.txtledgername2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtledgername2.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblDescription
            // 
            resources.ApplyResources(this.lblDescription, "lblDescription");
            this.lblDescription.Editable = false;
            this.lblDescription.Edited = false;
            this.errProvider.SetIconAlignment(this.lblDescription, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDescription.IconAlignment"))));
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.RequiredField = false;
            // 
            // lblAccountLedger
            // 
            resources.ApplyResources(this.lblAccountLedger, "lblAccountLedger");
            this.lblAccountLedger.Editable = false;
            this.lblAccountLedger.Edited = false;
            this.lblAccountLedger.Name = "lblAccountLedger";
            this.lblAccountLedger.RequiredField = false;
            // 
            // gbWACTaxSett
            // 
            this.gbWACTaxSett.BackColor = System.Drawing.Color.Transparent;
            this.gbWACTaxSett.Controls.Add(this.lblTaxRate);
            this.gbWACTaxSett.Controls.Add(this.txtTaxRate);
            this.gbWACTaxSett.Controls.Add(this.chkTaxableAccount);
            this.gbWACTaxSett.Controls.Add(this.chkTaxAccount);
            resources.ApplyResources(this.gbWACTaxSett, "gbWACTaxSett");
            this.gbWACTaxSett.Name = "gbWACTaxSett";
            this.gbWACTaxSett.TabStop = false;
            // 
            // lblTaxRate
            // 
            resources.ApplyResources(this.lblTaxRate, "lblTaxRate");
            this.lblTaxRate.Editable = false;
            this.lblTaxRate.Edited = false;
            this.lblTaxRate.Name = "lblTaxRate";
            this.lblTaxRate.RequiredField = false;
            // 
            // txtTaxRate
            // 
            resources.ApplyResources(this.txtTaxRate, "txtTaxRate");
            this.txtTaxRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtTaxRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTaxRate.Format = null;
            this.txtTaxRate.isAllowNegative = false;
            this.txtTaxRate.isAllowSpecialChar = false;
            this.txtTaxRate.isNumbersOnly = false;
            this.txtTaxRate.isNumeric = true;
            this.txtTaxRate.isReverseSign = false;
            this.txtTaxRate.isTouchable = false;
            this.txtTaxRate.Name = "txtTaxRate";
            this.txtTaxRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtTaxRate.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtTaxRate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTaxRate_KeyDown);
            // 
            // chkTaxableAccount
            // 
            resources.ApplyResources(this.chkTaxableAccount, "chkTaxableAccount");
            this.chkTaxableAccount.Name = "chkTaxableAccount";
            this.chkTaxableAccount.UseVisualStyleBackColor = true;
            this.chkTaxableAccount.CheckedChanged += new System.EventHandler(this.chkTaxableAccount_CheckedChanged);
            this.chkTaxableAccount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.chkTaxableAccount_KeyDown);
            // 
            // chkTaxAccount
            // 
            resources.ApplyResources(this.chkTaxAccount, "chkTaxAccount");
            this.chkTaxAccount.Name = "chkTaxAccount";
            this.chkTaxAccount.UseVisualStyleBackColor = true;
            this.chkTaxAccount.CheckedChanged += new System.EventHandler(this.chkTaxAccount_CheckedChanged);
            // 
            // pnlStatus2
            // 
            this.pnlStatus2.Controls.Add(this.lblStatus);
            this.pnlStatus2.Controls.Add(this.rbtInactive2);
            this.pnlStatus2.Controls.Add(this.rbtActive2);
            resources.ApplyResources(this.pnlStatus2, "pnlStatus2");
            this.pnlStatus2.Name = "pnlStatus2";
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.Editable = false;
            this.lblStatus.Edited = false;
            this.errProvider.SetIconAlignment(this.lblStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStatus.IconAlignment"))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // rbtInactive2
            // 
            resources.ApplyResources(this.rbtInactive2, "rbtInactive2");
            this.rbtInactive2.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetIconAlignment(this.rbtInactive2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtInactive2.IconAlignment"))));
            this.rbtInactive2.Name = "rbtInactive2";
            this.rbtInactive2.UseVisualStyleBackColor = false;
            this.rbtInactive2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rbtInactive2_KeyDown);
            // 
            // rbtActive2
            // 
            resources.ApplyResources(this.rbtActive2, "rbtActive2");
            this.rbtActive2.Checked = true;
            this.errProvider.SetIconAlignment(this.rbtActive2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtActive2.IconAlignment"))));
            this.rbtActive2.Name = "rbtActive2";
            this.rbtActive2.TabStop = true;
            this.rbtActive2.UseVisualStyleBackColor = true;
            this.rbtActive2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rbtActive2_KeyDown);
            // 
            // lblBuiltInLedger
            // 
            resources.ApplyResources(this.lblBuiltInLedger, "lblBuiltInLedger");
            this.lblBuiltInLedger.Editable = false;
            this.lblBuiltInLedger.Edited = false;
            this.lblBuiltInLedger.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblBuiltInLedger.Name = "lblBuiltInLedger";
            this.lblBuiltInLedger.RequiredField = false;
            // 
            // lblLedgerCode
            // 
            resources.ApplyResources(this.lblLedgerCode, "lblLedgerCode");
            this.lblLedgerCode.Editable = false;
            this.lblLedgerCode.Edited = false;
            this.errProvider.SetIconAlignment(this.lblLedgerCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLedgerCode.IconAlignment"))));
            this.lblLedgerCode.Name = "lblLedgerCode";
            this.lblLedgerCode.RequiredField = false;
            // 
            // lblCannotEditorDelete
            // 
            resources.ApplyResources(this.lblCannotEditorDelete, "lblCannotEditorDelete");
            this.lblCannotEditorDelete.Editable = false;
            this.lblCannotEditorDelete.Edited = false;
            this.lblCannotEditorDelete.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblCannotEditorDelete.Name = "lblCannotEditorDelete";
            this.lblCannotEditorDelete.RequiredField = false;
            // 
            // lblMandatory8
            // 
            resources.ApplyResources(this.lblMandatory8, "lblMandatory8");
            this.lblMandatory8.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory8.Name = "lblMandatory8";
            // 
            // txtLedName
            // 
            resources.ApplyResources(this.txtLedName, "txtLedName");
            this.txtLedName.BackColor = System.Drawing.SystemColors.Window;
            this.txtLedName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLedName.Format = null;
            this.errProvider.SetIconAlignment(this.txtLedName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtLedName.IconAlignment"))));
            this.txtLedName.isAllowNegative = false;
            this.txtLedName.isAllowSpecialChar = false;
            this.txtLedName.isNumbersOnly = false;
            this.txtLedName.isNumeric = false;
            this.txtLedName.isReverseSign = false;
            this.txtLedName.isTouchable = false;
            this.txtLedName.Name = "txtLedName";
            this.txtLedName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLedName.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMandatory7
            // 
            resources.ApplyResources(this.lblMandatory7, "lblMandatory7");
            this.lblMandatory7.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory7.Name = "lblMandatory7";
            // 
            // lblMandatory6
            // 
            resources.ApplyResources(this.lblMandatory6, "lblMandatory6");
            this.lblMandatory6.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory6.Name = "lblMandatory6";
            // 
            // lblExchangingRate
            // 
            resources.ApplyResources(this.lblExchangingRate, "lblExchangingRate");
            this.lblExchangingRate.Editable = false;
            this.lblExchangingRate.Edited = false;
            this.lblExchangingRate.Name = "lblExchangingRate";
            this.lblExchangingRate.RequiredField = false;
            // 
            // lblMandatory5
            // 
            resources.ApplyResources(this.lblMandatory5, "lblMandatory5");
            this.lblMandatory5.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory5.Name = "lblMandatory5";
            // 
            // lblMandatory4
            // 
            resources.ApplyResources(this.lblMandatory4, "lblMandatory4");
            this.lblMandatory4.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory4.Name = "lblMandatory4";
            // 
            // txtExRate
            // 
            resources.ApplyResources(this.txtExRate, "txtExRate");
            this.txtExRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtExRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtExRate.Format = null;
            this.txtExRate.isAllowNegative = false;
            this.txtExRate.isAllowSpecialChar = false;
            this.txtExRate.isNumbersOnly = false;
            this.txtExRate.isNumeric = true;
            this.txtExRate.isReverseSign = false;
            this.txtExRate.isTouchable = false;
            this.txtExRate.Name = "txtExRate";
            this.txtExRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtExRate.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblParentGroup
            // 
            resources.ApplyResources(this.lblParentGroup, "lblParentGroup");
            this.lblParentGroup.Editable = false;
            this.lblParentGroup.Edited = false;
            this.errProvider.SetIconAlignment(this.lblParentGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblParentGroup.IconAlignment"))));
            this.lblParentGroup.Name = "lblParentGroup";
            this.lblParentGroup.RequiredField = false;
            // 
            // lblLedgerName
            // 
            resources.ApplyResources(this.lblLedgerName, "lblLedgerName");
            this.lblLedgerName.Editable = false;
            this.lblLedgerName.Edited = false;
            this.errProvider.SetIconAlignment(this.lblLedgerName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLedgerName.IconAlignment"))));
            this.lblLedgerName.Name = "lblLedgerName";
            this.lblLedgerName.RequiredField = false;
            // 
            // cmbParentGroup2
            // 
            resources.ApplyResources(this.cmbParentGroup2, "cmbParentGroup2");
            this.cmbParentGroup2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbParentGroup2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbParentGroup2.BackColor = System.Drawing.Color.White;
            this.cmbParentGroup2.DropDownHeight = 300;
            this.cmbParentGroup2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbParentGroup2.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbParentGroup2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbParentGroup2.IconAlignment"))));
            this.cmbParentGroup2.Name = "cmbParentGroup2";
            this.cmbParentGroup2.Validating += new System.ComponentModel.CancelEventHandler(this.cmbParentGroup2_Validating);
            // 
            // lblCountry
            // 
            resources.ApplyResources(this.lblCountry, "lblCountry");
            this.lblCountry.Editable = false;
            this.lblCountry.Edited = false;
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.RequiredField = false;
            // 
            // cmbCountry
            // 
            resources.ApplyResources(this.cmbCountry, "cmbCountry");
            this.cmbCountry.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCountry.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCountry.DropDownHeight = 300;
            this.cmbCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCountry.FormattingEnabled = true;
            this.cmbCountry.Name = "cmbCountry";
            this.cmbCountry.SelectedIndexChanged += new System.EventHandler(this.cmbCountry_SelectedIndexChanged);
            this.cmbCountry.SelectedValueChanged += new System.EventHandler(this.cmbCountry_SelectedValueChanged);
            // 
            // txtLedCode
            // 
            resources.ApplyResources(this.txtLedCode, "txtLedCode");
            this.txtLedCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtLedCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLedCode.Format = null;
            this.errProvider.SetIconAlignment(this.txtLedCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtLedCode.IconAlignment"))));
            this.txtLedCode.isAllowNegative = false;
            this.txtLedCode.isAllowSpecialChar = false;
            this.txtLedCode.isNumbersOnly = false;
            this.txtLedCode.isNumeric = false;
            this.txtLedCode.isReverseSign = false;
            this.txtLedCode.isTouchable = false;
            this.txtLedCode.Name = "txtLedCode";
            this.txtLedCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLedCode.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLedCode.Validated += new System.EventHandler(this.txtLedCode_Validated);
            // 
            // btnAccountGroup
            // 
            this.btnAccountGroup.BackColor = System.Drawing.Color.White;
            this.btnAccountGroup.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnAccountGroup, "btnAccountGroup");
            this.btnAccountGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAccountGroup.Name = "btnAccountGroup";
            this.btnAccountGroup.UseVisualStyleBackColor = false;
            this.btnAccountGroup.Click += new System.EventHandler(this.btnAccountGroup_Click);
            // 
            // btnAccountLedger
            // 
            this.btnAccountLedger.BackColor = System.Drawing.Color.Transparent;
            this.btnAccountLedger.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnAccountLedger, "btnAccountLedger");
            this.btnAccountLedger.ForeColor = System.Drawing.Color.White;
            this.btnAccountLedger.Name = "btnAccountLedger";
            this.btnAccountLedger.UseVisualStyleBackColor = false;
            this.btnAccountLedger.Click += new System.EventHandler(this.btnAccountLedger_Click);
            // 
            // pnlTree
            // 
            resources.ApplyResources(this.pnlTree, "pnlTree");
            this.pnlTree.BackColor = System.Drawing.SystemColors.Window;
            this.pnlTree.Controls.Add(this.trvMenue);
            this.pnlTree.Controls.Add(this.btnSeperator0);
            this.pnlTree.Name = "pnlTree";
            // 
            // trvMenue
            // 
            resources.ApplyResources(this.trvMenue, "trvMenue");
            this.trvMenue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.trvMenue.Name = "trvMenue";
            this.trvMenue.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.trvMenue_NodeMouseClick);
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlOptionalBar
            // 
            this.pnlOptionalBar.AllowMultiSelect = false;
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.Angle = 120F;
            this.pnlOptionalBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.pnlOptionalBar.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.pnlOptionalBar.Controls.Add(this.btnSelected);
            this.pnlOptionalBar.Controls.Add(this.btnAccountLedger);
            this.pnlOptionalBar.Controls.Add(this.btnAccountGroup);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Selected = false;
            this.pnlOptionalBar.TextAdjestmentHeight = 0;
            this.pnlOptionalBar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlOptionalBar.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
            // 
            // btnSelected
            // 
            this.btnSelected.AllowMultiSelect = false;
            this.btnSelected.Angle = 110F;
            this.btnSelected.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSelected.BottomColor = System.Drawing.Color.MediumSpringGreen;
            resources.ApplyResources(this.btnSelected, "btnSelected");
            this.btnSelected.Name = "btnSelected";
            this.btnSelected.Selected = false;
            this.btnSelected.TextAdjestmentHeight = 0;
            this.btnSelected.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSelected.TopColor = System.Drawing.Color.DodgerBlue;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.tacAccount);
            this.pnlMain.Name = "pnlMain";
            // 
            // ChartofAccountView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlTree);
            this.Name = "ChartofAccountView";
            this.NewRecord = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.ChartofAccountView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.ChartofAccountView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.ChartofAccountView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.ChartofAccountView_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.ChartofAccountView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.ChartofAccountView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.ChartofAccountView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.ChartofAccountView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.ChartofAccountView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.ChartofAccountView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.ChartofAccountView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.ChartofAccountView_atBeforeSearch);
            this.Activated += new System.EventHandler(this.ChartofAccountView_Activated);
            this.Load += new System.EventHandler(this.ChartofAccountView_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ChartofAccountView_KeyDown);
            this.Controls.SetChildIndex(this.pnlTree, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.tacAccount.ResumeLayout(false);
            this.tabAccountGroup.ResumeLayout(false);
            this.pnlAccountGroup.ResumeLayout(false);
            this.pnlAccountGroup.PerformLayout();
            this.tabAccountLedger.ResumeLayout(false);
            this.pnlAccountLedger.ResumeLayout(false);
            this.pnlAccountLedger.PerformLayout();
            this.gbWACTaxSett.ResumeLayout(false);
            this.gbWACTaxSett.PerformLayout();
            this.pnlStatus2.ResumeLayout(false);
            this.pnlStatus2.PerformLayout();
            this.pnlTree.ResumeLayout(false);
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabPage tabAccountGroup;
        private System.Windows.Forms.TabPage tabAccountLedger;
        private atACCFramework.UserControls.atLabel lblGroupName;
        private atACCFramework.UserControls.atRadioButton rbtInactive1;
        private atACCFramework.UserControls.atRadioButton rbtActive1;
        private atACCFramework.UserControls.atLabel lblStatus1;
        private atACCFramework.UserControls.ComboBoxExt cmbParentGroup1;
        private atACCFramework.UserControls.TextBoxExt txtGroupName;
        private atACCFramework.UserControls.atLabel lblGroupCode;
        private atACCFramework.UserControls.atLabel lblParent;
        private atACCFramework.UserControls.atRadioButton rbtInactive2;
        private atACCFramework.UserControls.atRadioButton rbtActive2;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbParentGroup2;
        private atACCFramework.UserControls.TextBoxExt txtLedName;
        private atACCFramework.UserControls.TextBoxExt txtLedCode;
        private atACCFramework.UserControls.atLabel lblParentGroup;
        private atACCFramework.UserControls.atLabel lblLedgerName;
        private atACCFramework.UserControls.atLabel lblLedgerCode;
        private atACCFramework.UserControls.atLabel lblCountry;
        private atACCFramework.UserControls.ComboBoxExt cmbCountry;
        private atACCFramework.UserControls.atLabel lblExchangingRate;
        private atACCFramework.UserControls.TextBoxExt txtExRate;
        private System.Windows.Forms.Button btnAccountGroup;
        private System.Windows.Forms.Button btnAccountLedger;
        private atACCFramework.UserControls.atPanel pnlTree;
        private atACCFramework.UserControls.TextBoxExt txtGroupCode;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory4;
        private System.Windows.Forms.Label lblMandatory5;
        private System.Windows.Forms.Label lblMandatory6;
        private System.Windows.Forms.Label lblMandatory7;
        private System.Windows.Forms.Label lblMandatory8;
        private atACCFramework.UserControls.atLabel lblBuiltInGroup;
        private atACCFramework.UserControls.atLabel lblBuiltInLedger;
		private atACCFramework.UserControls.atLabel lblCannotCreateGroup;
		private atACCFramework.UserControls.atLabel lblCannotEditorDelete;
        public atACCFramework.UserControls.atTabControl tacAccount;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private atACCFramework.UserControls.atGradientPanel btnSelected;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atPanel pnlAccountGroup;
        private atACCFramework.UserControls.atPanel pnlAccountLedger;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atTreeView trvMenue;
        private atACCFramework.UserControls.atPanel2 pnlStatus2;
		private atACCFramework.UserControls.atGroupBox gbWACTaxSett;
		private atACCFramework.UserControls.atLabel lblTaxRate;
		private atACCFramework.UserControls.TextBoxExt txtTaxRate;
		private atACCFramework.UserControls.atCheckBox chkTaxableAccount;
		private atACCFramework.UserControls.atCheckBox chkTaxAccount;
        private atACCFramework.UserControls.atLabel lblAccountGroup;
        private atACCFramework.UserControls.atLabel lblAccountLedger;
        private atACCFramework.UserControls.atLabel lblGroupDescription;
        private atACCFramework.UserControls.TextBoxExt txtGroupName2;
        private atACCFramework.UserControls.TextBoxExt txtledgername2;
        private atACCFramework.UserControls.atLabel lblDescription;
    }
}