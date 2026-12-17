namespace atACC.ANI.Reports
{
    partial class frmTransactionAnalysis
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTransactionAnalysis));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.pnlSearchCriteria = new atACCFramework.UserControls.atPanel();
            this.grpUserFields = new atACCFramework.UserControls.atGroupBox();
            this.lblUserField10 = new atACCFramework.UserControls.atLabel();
            this.lblUserField9 = new atACCFramework.UserControls.atLabel();
            this.lblUserField8 = new atACCFramework.UserControls.atLabel();
            this.lblUserField7 = new atACCFramework.UserControls.atLabel();
            this.lblUserField6 = new atACCFramework.UserControls.atLabel();
            this.lblUserField5 = new atACCFramework.UserControls.atLabel();
            this.lblUserField4 = new atACCFramework.UserControls.atLabel();
            this.lblUserField3 = new atACCFramework.UserControls.atLabel();
            this.lblUserField2 = new atACCFramework.UserControls.atLabel();
            this.lblUserField1 = new atACCFramework.UserControls.atLabel();
            this.cmbUserField10 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField9 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField8 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField7 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField6 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField5 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField4 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField3 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField2 = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbUserField1 = new atACCFramework.UserControls.ComboBoxExt();
            this.grpGroupwise = new atACCFramework.UserControls.atGroupBox();
            this.lblGroupName = new atACCFramework.UserControls.atLabel();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.grpProductwise = new atACCFramework.UserControls.atGroupBox();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.grpBranchwise = new atACCFramework.UserControls.atGroupBox();
            this.lblSupplierName = new atACCFramework.UserControls.atLabel();
            this.lblDepotName = new atACCFramework.UserControls.atLabel();
            this.cmbSupplier = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbDepot = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtGroupwise = new atACCFramework.UserControls.atRadioButton();
            this.rbtProductwise = new atACCFramework.UserControls.atRadioButton();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.chkSupplierwise = new atACCFramework.UserControls.atCheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.chkUserFieldwise = new atACCFramework.UserControls.atCheckBox();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlSearchBy = new atACCFramework.UserControls.atPanel();
            this.rbtDetailed = new atACCFramework.UserControls.atRadioButton();
            this.rbtSummarised = new atACCFramework.UserControls.atRadioButton();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlSearchCriteria.SuspendLayout();
            this.grpUserFields.SuspendLayout();
            this.grpGroupwise.SuspendLayout();
            this.grpProductwise.SuspendLayout();
            this.grpBranchwise.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.pnlSearchBy.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Controls.Add(this.pnlSearchCriteria);
            this.pnlMain.Controls.Add(this.grpBranchwise);
            this.pnlMain.Name = "pnlMain";
            // 
            // ucrDatePicker
            // 
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 3, 2, 9, 27, 1, 0);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 3, 2, 9, 27, 1, 997);
            // 
            // pnlSearchCriteria
            // 
            resources.ApplyResources(this.pnlSearchCriteria, "pnlSearchCriteria");
            this.pnlSearchCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchCriteria.Controls.Add(this.grpUserFields);
            this.pnlSearchCriteria.Controls.Add(this.grpGroupwise);
            this.pnlSearchCriteria.Controls.Add(this.grpProductwise);
            this.pnlSearchCriteria.Name = "pnlSearchCriteria";
            // 
            // grpUserFields
            // 
            this.grpUserFields.BackColor = System.Drawing.Color.Transparent;
            this.grpUserFields.Controls.Add(this.lblUserField10);
            this.grpUserFields.Controls.Add(this.lblUserField9);
            this.grpUserFields.Controls.Add(this.lblUserField8);
            this.grpUserFields.Controls.Add(this.lblUserField7);
            this.grpUserFields.Controls.Add(this.lblUserField6);
            this.grpUserFields.Controls.Add(this.lblUserField5);
            this.grpUserFields.Controls.Add(this.lblUserField4);
            this.grpUserFields.Controls.Add(this.lblUserField3);
            this.grpUserFields.Controls.Add(this.lblUserField2);
            this.grpUserFields.Controls.Add(this.lblUserField1);
            this.grpUserFields.Controls.Add(this.cmbUserField10);
            this.grpUserFields.Controls.Add(this.cmbUserField9);
            this.grpUserFields.Controls.Add(this.cmbUserField8);
            this.grpUserFields.Controls.Add(this.cmbUserField7);
            this.grpUserFields.Controls.Add(this.cmbUserField6);
            this.grpUserFields.Controls.Add(this.cmbUserField5);
            this.grpUserFields.Controls.Add(this.cmbUserField4);
            this.grpUserFields.Controls.Add(this.cmbUserField3);
            this.grpUserFields.Controls.Add(this.cmbUserField2);
            this.grpUserFields.Controls.Add(this.cmbUserField1);
            resources.ApplyResources(this.grpUserFields, "grpUserFields");
            this.grpUserFields.Name = "grpUserFields";
            this.grpUserFields.TabStop = false;
            // 
            // lblUserField10
            // 
            this.lblUserField10.Editable = false;
            this.lblUserField10.Edited = false;
            resources.ApplyResources(this.lblUserField10, "lblUserField10");
            this.lblUserField10.Name = "lblUserField10";
            this.lblUserField10.RequiredField = false;
            // 
            // lblUserField9
            // 
            this.lblUserField9.Editable = false;
            this.lblUserField9.Edited = false;
            resources.ApplyResources(this.lblUserField9, "lblUserField9");
            this.lblUserField9.Name = "lblUserField9";
            this.lblUserField9.RequiredField = false;
            // 
            // lblUserField8
            // 
            this.lblUserField8.Editable = false;
            this.lblUserField8.Edited = false;
            resources.ApplyResources(this.lblUserField8, "lblUserField8");
            this.lblUserField8.Name = "lblUserField8";
            this.lblUserField8.RequiredField = false;
            // 
            // lblUserField7
            // 
            this.lblUserField7.Editable = false;
            this.lblUserField7.Edited = false;
            resources.ApplyResources(this.lblUserField7, "lblUserField7");
            this.lblUserField7.Name = "lblUserField7";
            this.lblUserField7.RequiredField = false;
            // 
            // lblUserField6
            // 
            this.lblUserField6.Editable = false;
            this.lblUserField6.Edited = false;
            resources.ApplyResources(this.lblUserField6, "lblUserField6");
            this.lblUserField6.Name = "lblUserField6";
            this.lblUserField6.RequiredField = false;
            // 
            // lblUserField5
            // 
            this.lblUserField5.Editable = false;
            this.lblUserField5.Edited = false;
            resources.ApplyResources(this.lblUserField5, "lblUserField5");
            this.lblUserField5.Name = "lblUserField5";
            this.lblUserField5.RequiredField = false;
            // 
            // lblUserField4
            // 
            this.lblUserField4.Editable = false;
            this.lblUserField4.Edited = false;
            resources.ApplyResources(this.lblUserField4, "lblUserField4");
            this.lblUserField4.Name = "lblUserField4";
            this.lblUserField4.RequiredField = false;
            // 
            // lblUserField3
            // 
            this.lblUserField3.Editable = false;
            this.lblUserField3.Edited = false;
            resources.ApplyResources(this.lblUserField3, "lblUserField3");
            this.lblUserField3.Name = "lblUserField3";
            this.lblUserField3.RequiredField = false;
            // 
            // lblUserField2
            // 
            this.lblUserField2.Editable = false;
            this.lblUserField2.Edited = false;
            resources.ApplyResources(this.lblUserField2, "lblUserField2");
            this.lblUserField2.Name = "lblUserField2";
            this.lblUserField2.RequiredField = false;
            // 
            // lblUserField1
            // 
            this.lblUserField1.Editable = false;
            this.lblUserField1.Edited = false;
            resources.ApplyResources(this.lblUserField1, "lblUserField1");
            this.lblUserField1.Name = "lblUserField1";
            this.lblUserField1.RequiredField = false;
            // 
            // cmbUserField10
            // 
            resources.ApplyResources(this.cmbUserField10, "cmbUserField10");
            this.cmbUserField10.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField10.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField10.DropDownHeight = 300;
            this.cmbUserField10.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserField10.FormattingEnabled = true;
            this.cmbUserField10.Name = "cmbUserField10";
            // 
            // cmbUserField9
            // 
            resources.ApplyResources(this.cmbUserField9, "cmbUserField9");
            this.cmbUserField9.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField9.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField9.DropDownHeight = 300;
            this.cmbUserField9.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserField9.FormattingEnabled = true;
            this.cmbUserField9.Name = "cmbUserField9";
            // 
            // cmbUserField8
            // 
            resources.ApplyResources(this.cmbUserField8, "cmbUserField8");
            this.cmbUserField8.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField8.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField8.DropDownHeight = 300;
            this.cmbUserField8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserField8.FormattingEnabled = true;
            this.cmbUserField8.Name = "cmbUserField8";
            // 
            // cmbUserField7
            // 
            resources.ApplyResources(this.cmbUserField7, "cmbUserField7");
            this.cmbUserField7.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField7.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField7.DropDownHeight = 300;
            this.cmbUserField7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserField7.FormattingEnabled = true;
            this.cmbUserField7.Name = "cmbUserField7";
            // 
            // cmbUserField6
            // 
            resources.ApplyResources(this.cmbUserField6, "cmbUserField6");
            this.cmbUserField6.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField6.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField6.DropDownHeight = 300;
            this.cmbUserField6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserField6.FormattingEnabled = true;
            this.cmbUserField6.Name = "cmbUserField6";
            // 
            // cmbUserField5
            // 
            resources.ApplyResources(this.cmbUserField5, "cmbUserField5");
            this.cmbUserField5.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField5.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField5.DropDownHeight = 300;
            this.cmbUserField5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserField5.FormattingEnabled = true;
            this.cmbUserField5.Name = "cmbUserField5";
            // 
            // cmbUserField4
            // 
            resources.ApplyResources(this.cmbUserField4, "cmbUserField4");
            this.cmbUserField4.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField4.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField4.DropDownHeight = 300;
            this.cmbUserField4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserField4.FormattingEnabled = true;
            this.cmbUserField4.Name = "cmbUserField4";
            // 
            // cmbUserField3
            // 
            resources.ApplyResources(this.cmbUserField3, "cmbUserField3");
            this.cmbUserField3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField3.DropDownHeight = 300;
            this.cmbUserField3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserField3.FormattingEnabled = true;
            this.cmbUserField3.Name = "cmbUserField3";
            // 
            // cmbUserField2
            // 
            resources.ApplyResources(this.cmbUserField2, "cmbUserField2");
            this.cmbUserField2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField2.DropDownHeight = 300;
            this.cmbUserField2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserField2.FormattingEnabled = true;
            this.cmbUserField2.Name = "cmbUserField2";
            // 
            // cmbUserField1
            // 
            resources.ApplyResources(this.cmbUserField1, "cmbUserField1");
            this.cmbUserField1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField1.DropDownHeight = 300;
            this.cmbUserField1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserField1.FormattingEnabled = true;
            this.cmbUserField1.Name = "cmbUserField1";
            // 
            // grpGroupwise
            // 
            resources.ApplyResources(this.grpGroupwise, "grpGroupwise");
            this.grpGroupwise.BackColor = System.Drawing.Color.Transparent;
            this.grpGroupwise.Controls.Add(this.lblGroupName);
            this.grpGroupwise.Controls.Add(this.cmbProductGroup);
            this.grpGroupwise.Name = "grpGroupwise";
            this.grpGroupwise.TabStop = false;
            // 
            // lblGroupName
            // 
            resources.ApplyResources(this.lblGroupName, "lblGroupName");
            this.lblGroupName.Editable = false;
            this.lblGroupName.Edited = false;
            this.lblGroupName.Name = "lblGroupName";
            this.lblGroupName.RequiredField = false;
            // 
            // cmbProductGroup
            // 
            resources.ApplyResources(this.cmbProductGroup, "cmbProductGroup");
            this.cmbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProductGroup.DropDownHeight = 300;
            this.cmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProductGroup.FormattingEnabled = true;
            this.cmbProductGroup.Name = "cmbProductGroup";
            // 
            // grpProductwise
            // 
            resources.ApplyResources(this.grpProductwise, "grpProductwise");
            this.grpProductwise.BackColor = System.Drawing.Color.Transparent;
            this.grpProductwise.Controls.Add(this.lblProductName);
            this.grpProductwise.Controls.Add(this.txtProductName);
            this.grpProductwise.Name = "grpProductwise";
            this.grpProductwise.TabStop = false;
            // 
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.lblProductName.Editable = false;
            this.lblProductName.Edited = false;
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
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
            this.txtProductName.isReverseSign = false;
            this.txtProductName.isTouchable = false;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtProductName_KeyDown);
            this.txtProductName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductName_KeyPress);
            // 
            // grpBranchwise
            // 
            resources.ApplyResources(this.grpBranchwise, "grpBranchwise");
            this.grpBranchwise.BackColor = System.Drawing.Color.Transparent;
            this.grpBranchwise.Controls.Add(this.lblSupplierName);
            this.grpBranchwise.Controls.Add(this.lblDepotName);
            this.grpBranchwise.Controls.Add(this.cmbSupplier);
            this.grpBranchwise.Controls.Add(this.cmbDepot);
            this.grpBranchwise.Controls.Add(this.lblBranchName);
            this.grpBranchwise.Controls.Add(this.cmbBranch);
            this.grpBranchwise.Name = "grpBranchwise";
            this.grpBranchwise.TabStop = false;
            // 
            // lblSupplierName
            // 
            resources.ApplyResources(this.lblSupplierName, "lblSupplierName");
            this.lblSupplierName.Editable = false;
            this.lblSupplierName.Edited = false;
            this.lblSupplierName.Name = "lblSupplierName";
            this.lblSupplierName.RequiredField = false;
            // 
            // lblDepotName
            // 
            resources.ApplyResources(this.lblDepotName, "lblDepotName");
            this.lblDepotName.Editable = false;
            this.lblDepotName.Edited = false;
            this.lblDepotName.Name = "lblDepotName";
            this.lblDepotName.RequiredField = false;
            // 
            // cmbSupplier
            // 
            resources.ApplyResources(this.cmbSupplier, "cmbSupplier");
            this.cmbSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSupplier.DropDownHeight = 300;
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.FormattingEnabled = true;
            this.cmbSupplier.Name = "cmbSupplier";
            // 
            // cmbDepot
            // 
            resources.ApplyResources(this.cmbDepot, "cmbDepot");
            this.cmbDepot.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDepot.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDepot.DropDownHeight = 300;
            this.cmbDepot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepot.FormattingEnabled = true;
            this.cmbDepot.Name = "cmbDepot";
            // 
            // lblBranchName
            // 
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.lblBranchName.Editable = false;
            this.lblBranchName.Edited = false;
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
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.SelectedValueChanged += new System.EventHandler(this.cmbBranch_SelectedValueChanged);
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Editable = false;
            this.lblSearchBy.Edited = false;
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // rbtGroupwise
            // 
            resources.ApplyResources(this.rbtGroupwise, "rbtGroupwise");
            this.rbtGroupwise.Name = "rbtGroupwise";
            this.rbtGroupwise.UseVisualStyleBackColor = true;
            this.rbtGroupwise.CheckedChanged += new System.EventHandler(this.rbtGroupwise_CheckedChanged);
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
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchBylist
            // 
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.pnlSearchBy);
            this.pnlSearchBylist.Controls.Add(this.chkSupplierwise);
            this.pnlSearchBylist.Controls.Add(this.button1);
            this.pnlSearchBylist.Controls.Add(this.chkUserFieldwise);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator3);
            this.pnlSearchBylist.Controls.Add(this.rbtAll);
            this.pnlSearchBylist.Controls.Add(this.lblSearchBy);
            this.pnlSearchBylist.Controls.Add(this.rbtGroupwise);
            this.pnlSearchBylist.Controls.Add(this.rbtProductwise);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // chkSupplierwise
            // 
            resources.ApplyResources(this.chkSupplierwise, "chkSupplierwise");
            this.chkSupplierwise.Name = "chkSupplierwise";
            this.chkSupplierwise.UseVisualStyleBackColor = true;
            this.chkSupplierwise.CheckedChanged += new System.EventHandler(this.chkSupplierwise_CheckedChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // chkUserFieldwise
            // 
            resources.ApplyResources(this.chkUserFieldwise, "chkUserFieldwise");
            this.chkUserFieldwise.Name = "chkUserFieldwise";
            this.chkUserFieldwise.UseVisualStyleBackColor = true;
            this.chkUserFieldwise.CheckedChanged += new System.EventHandler(this.chkUserFieldwise_CheckedChanged);
            // 
            // btnSeperator3
            // 
            this.btnSeperator3.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator3.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator3, "btnSeperator3");
            this.btnSeperator3.Name = "btnSeperator3";
            this.btnSeperator3.UseVisualStyleBackColor = false;
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlSearchBy
            // 
            this.pnlSearchBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBy.Controls.Add(this.rbtDetailed);
            this.pnlSearchBy.Controls.Add(this.rbtSummarised);
            this.pnlSearchBy.Controls.Add(this.lblReportFormat);
            this.pnlSearchBy.Controls.Add(this.btnSeperator1);
            resources.ApplyResources(this.pnlSearchBy, "pnlSearchBy");
            this.pnlSearchBy.Name = "pnlSearchBy";
            // 
            // rbtDetailed
            // 
            resources.ApplyResources(this.rbtDetailed, "rbtDetailed");
            this.rbtDetailed.Name = "rbtDetailed";
            this.rbtDetailed.UseVisualStyleBackColor = true;
            // 
            // rbtSummarised
            // 
            resources.ApplyResources(this.rbtSummarised, "rbtSummarised");
            this.rbtSummarised.Checked = true;
            this.rbtSummarised.Name = "rbtSummarised";
            this.rbtSummarised.TabStop = true;
            this.rbtSummarised.UseVisualStyleBackColor = true;
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.lblReportFormat.Editable = false;
            this.lblReportFormat.Edited = false;
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // btnSeperator1
            // 
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // frmTransactionAnalysis
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmTransactionAnalysis";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmTransactionAnalysis_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmTransactionAnalysis_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmTransactionAnalysis_atValidate);
            this.Load += new System.EventHandler(this.frmTransactionAnalysis_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmTransactionAnalysis_KeyDown);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlSearchCriteria.ResumeLayout(false);
            this.grpUserFields.ResumeLayout(false);
            this.grpGroupwise.ResumeLayout(false);
            this.grpGroupwise.PerformLayout();
            this.grpProductwise.ResumeLayout(false);
            this.grpProductwise.PerformLayout();
            this.grpBranchwise.ResumeLayout(false);
            this.grpBranchwise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.pnlSearchBy.ResumeLayout(false);
            this.pnlSearchBy.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atPanel pnlSearchCriteria;
        private atACCFramework.UserControls.atGroupBox grpGroupwise;
        private atACCFramework.UserControls.atLabel lblGroupName;
        private atACCFramework.UserControls.ComboBoxExt cmbProductGroup;
        private atACCFramework.UserControls.atGroupBox grpProductwise;
        private atACCFramework.UserControls.atLabel lblProductName;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atGroupBox grpBranchwise;
        private atACCFramework.UserControls.atLabel lblDepotName;
        private atACCFramework.UserControls.ComboBoxExt cmbDepot;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtGroupwise;
        private atACCFramework.UserControls.atRadioButton rbtProductwise;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atGroupBox grpUserFields;
        private atACCFramework.UserControls.atLabel lblUserField10;
        private atACCFramework.UserControls.atLabel lblUserField9;
        private atACCFramework.UserControls.atLabel lblUserField8;
        private atACCFramework.UserControls.atLabel lblUserField7;
        private atACCFramework.UserControls.atLabel lblUserField6;
        private atACCFramework.UserControls.atLabel lblUserField5;
        private atACCFramework.UserControls.atLabel lblUserField4;
        private atACCFramework.UserControls.atLabel lblUserField3;
        private atACCFramework.UserControls.atLabel lblUserField2;
        private atACCFramework.UserControls.atLabel lblUserField1;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField10;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField9;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField8;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField7;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField6;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField5;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField4;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField3;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField2;
        private atACCFramework.UserControls.ComboBoxExt cmbUserField1;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atCheckBox chkUserFieldwise;
        private System.Windows.Forms.Button btnSeperator3;
        private atACCFramework.UserControls.atLabel lblSupplierName;
        private atACCFramework.UserControls.ComboBoxExt cmbSupplier;
        private atACCFramework.UserControls.atCheckBox chkSupplierwise;
        private atACCFramework.UserControls.atPanel pnlSearchBy;
        private atACCFramework.UserControls.atRadioButton rbtDetailed;
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private System.Windows.Forms.Button btnSeperator1;
    }
}