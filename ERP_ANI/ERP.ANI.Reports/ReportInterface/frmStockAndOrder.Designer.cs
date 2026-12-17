namespace atACC.ANI.Reports
{
    partial class frmStockAndOrder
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStockAndOrder));
            this.grpProductwise = new atACCFramework.UserControls.atGroupBox();
            this.lblProduct = new atACCFramework.UserControls.atLabel();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.lblGroup = new atACCFramework.UserControls.atLabel();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.radProduct = new atACCFramework.UserControls.atRadioButton();
            this.radProductGroup = new atACCFramework.UserControls.atRadioButton();
            this.radAll = new atACCFramework.UserControls.atRadioButton();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.chkUserFieldwise = new atACCFramework.UserControls.atCheckBox();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.grpAsOnDate = new atACCFramework.UserControls.atGroupBox();
            this.dtpAsOnDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblAsOn = new atACCFramework.UserControls.atLabel();
            this.grpBranchwise = new atACCFramework.UserControls.atGroupBox();
            this.cmbDepotName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDepotName = new atACCFramework.UserControls.atLabel();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.grpGroupwise = new atACCFramework.UserControls.atGroupBox();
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
            this.atGroupBox1 = new atACCFramework.UserControls.atGroupBox();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.cmbsupplier = new atACCFramework.UserControls.ComboBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.grpProductwise.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.grpAsOnDate.SuspendLayout();
            this.grpBranchwise.SuspendLayout();
            this.grpGroupwise.SuspendLayout();
            this.grpUserFields.SuspendLayout();
            this.atGroupBox1.SuspendLayout();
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
            // grpProductwise
            // 
            resources.ApplyResources(this.grpProductwise, "grpProductwise");
            this.grpProductwise.BackColor = System.Drawing.Color.Transparent;
            this.grpProductwise.Controls.Add(this.lblProduct);
            this.grpProductwise.Controls.Add(this.txtProductName);
            this.grpProductwise.Name = "grpProductwise";
            this.grpProductwise.TabStop = false;
            // 
            // lblProduct
            // 
            resources.ApplyResources(this.lblProduct, "lblProduct");
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.RequiredField = false;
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
            this.txtProductName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtProductName_KeyDown);
            this.txtProductName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductName_KeyPress);
            // 
            // lblGroup
            // 
            resources.ApplyResources(this.lblGroup, "lblGroup");
            this.lblGroup.Name = "lblGroup";
            this.lblGroup.RequiredField = false;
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
            // radProduct
            // 
            resources.ApplyResources(this.radProduct, "radProduct");
            this.radProduct.Checked = true;
            this.radProduct.Name = "radProduct";
            this.radProduct.TabStop = true;
            this.radProduct.UseVisualStyleBackColor = true;
            this.radProduct.CheckedChanged += new System.EventHandler(this.radProduct_CheckedChanged);
            // 
            // radProductGroup
            // 
            resources.ApplyResources(this.radProductGroup, "radProductGroup");
            this.radProductGroup.Name = "radProductGroup";
            this.radProductGroup.UseVisualStyleBackColor = true;
            this.radProductGroup.CheckedChanged += new System.EventHandler(this.radProductGroup_CheckedChanged);
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.radAll.Name = "radAll";
            this.radAll.UseVisualStyleBackColor = true;
            this.radAll.CheckedChanged += new System.EventHandler(this.radAllProduct_CheckedChanged);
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
            this.pnlSearchBylist.Controls.Add(this.button1);
            this.pnlSearchBylist.Controls.Add(this.chkUserFieldwise);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator3);
            this.pnlSearchBylist.Controls.Add(this.lblSearchBy);
            this.pnlSearchBylist.Controls.Add(this.radProduct);
            this.pnlSearchBylist.Controls.Add(this.radAll);
            this.pnlSearchBylist.Controls.Add(this.radProductGroup);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.Name = "pnlSearchBylist";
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
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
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
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // grpAsOnDate
            // 
            resources.ApplyResources(this.grpAsOnDate, "grpAsOnDate");
            this.grpAsOnDate.BackColor = System.Drawing.Color.Transparent;
            this.grpAsOnDate.Controls.Add(this.dtpAsOnDate);
            this.grpAsOnDate.Controls.Add(this.lblAsOn);
            this.grpAsOnDate.Name = "grpAsOnDate";
            this.grpAsOnDate.TabStop = false;
            // 
            // dtpAsOnDate
            // 
            this.dtpAsOnDate.BackColor = System.Drawing.Color.Transparent;
            this.dtpAsOnDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAsOnDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtpAsOnDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtpAsOnDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtpAsOnDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpAsOnDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtpAsOnDate.Checked = true;
            resources.ApplyResources(this.dtpAsOnDate, "dtpAsOnDate");
            this.dtpAsOnDate.DisbaleDateTimeFormat = true;
            this.dtpAsOnDate.DisbaleShortDateTimeFormat = false;
            this.dtpAsOnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAsOnDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpAsOnDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpAsOnDate.Name = "dtpAsOnDate";
            this.dtpAsOnDate.Value = new System.DateTime(2019, 5, 27, 12, 14, 23, 41);
            // 
            // lblAsOn
            // 
            resources.ApplyResources(this.lblAsOn, "lblAsOn");
            this.lblAsOn.Name = "lblAsOn";
            this.lblAsOn.RequiredField = false;
            // 
            // grpBranchwise
            // 
            this.grpBranchwise.BackColor = System.Drawing.Color.Transparent;
            this.grpBranchwise.Controls.Add(this.cmbDepotName);
            this.grpBranchwise.Controls.Add(this.lblDepotName);
            this.grpBranchwise.Controls.Add(this.lblBranchName);
            this.grpBranchwise.Controls.Add(this.cmbBranch);
            resources.ApplyResources(this.grpBranchwise, "grpBranchwise");
            this.grpBranchwise.Name = "grpBranchwise";
            this.grpBranchwise.TabStop = false;
            // 
            // cmbDepotName
            // 
            this.cmbDepotName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDepotName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDepotName.DropDownHeight = 300;
            this.cmbDepotName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbDepotName, "cmbDepotName");
            this.cmbDepotName.FormattingEnabled = true;
            this.cmbDepotName.Name = "cmbDepotName";
            // 
            // lblDepotName
            // 
            resources.ApplyResources(this.lblDepotName, "lblDepotName");
            this.lblDepotName.Name = "lblDepotName";
            this.lblDepotName.RequiredField = false;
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
            // grpGroupwise
            // 
            this.grpGroupwise.BackColor = System.Drawing.Color.Transparent;
            this.grpGroupwise.Controls.Add(this.lblGroup);
            this.grpGroupwise.Controls.Add(this.cmbProductGroup);
            resources.ApplyResources(this.grpGroupwise, "grpGroupwise");
            this.grpGroupwise.Name = "grpGroupwise";
            this.grpGroupwise.TabStop = false;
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
            resources.ApplyResources(this.lblUserField10, "lblUserField10");
            this.lblUserField10.Name = "lblUserField10";
            this.lblUserField10.RequiredField = false;
            // 
            // lblUserField9
            // 
            resources.ApplyResources(this.lblUserField9, "lblUserField9");
            this.lblUserField9.Name = "lblUserField9";
            this.lblUserField9.RequiredField = false;
            // 
            // lblUserField8
            // 
            resources.ApplyResources(this.lblUserField8, "lblUserField8");
            this.lblUserField8.Name = "lblUserField8";
            this.lblUserField8.RequiredField = false;
            // 
            // lblUserField7
            // 
            resources.ApplyResources(this.lblUserField7, "lblUserField7");
            this.lblUserField7.Name = "lblUserField7";
            this.lblUserField7.RequiredField = false;
            // 
            // lblUserField6
            // 
            resources.ApplyResources(this.lblUserField6, "lblUserField6");
            this.lblUserField6.Name = "lblUserField6";
            this.lblUserField6.RequiredField = false;
            // 
            // lblUserField5
            // 
            resources.ApplyResources(this.lblUserField5, "lblUserField5");
            this.lblUserField5.Name = "lblUserField5";
            this.lblUserField5.RequiredField = false;
            // 
            // lblUserField4
            // 
            resources.ApplyResources(this.lblUserField4, "lblUserField4");
            this.lblUserField4.Name = "lblUserField4";
            this.lblUserField4.RequiredField = false;
            // 
            // lblUserField3
            // 
            resources.ApplyResources(this.lblUserField3, "lblUserField3");
            this.lblUserField3.Name = "lblUserField3";
            this.lblUserField3.RequiredField = false;
            // 
            // lblUserField2
            // 
            resources.ApplyResources(this.lblUserField2, "lblUserField2");
            this.lblUserField2.Name = "lblUserField2";
            this.lblUserField2.RequiredField = false;
            // 
            // lblUserField1
            // 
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
            // atGroupBox1
            // 
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.atLabel1);
            this.atGroupBox1.Controls.Add(this.cmbsupplier);
            resources.ApplyResources(this.atGroupBox1, "atGroupBox1");
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.TabStop = false;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // cmbsupplier
            // 
            resources.ApplyResources(this.cmbsupplier, "cmbsupplier");
            this.cmbsupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbsupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbsupplier.DropDownHeight = 300;
            this.cmbsupplier.FormattingEnabled = true;
            this.cmbsupplier.Name = "cmbsupplier";
            // 
            // frmStockAndOrder
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.atGroupBox1);
            this.Controls.Add(this.grpUserFields);
            this.Controls.Add(this.grpGroupwise);
            this.Controls.Add(this.grpBranchwise);
            this.Controls.Add(this.grpAsOnDate);
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.grpProductwise);
            this.Name = "frmStockAndOrder";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmStockAndOrder_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmStockAndOrder_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmStockAndOrder_atValidate);
            this.Load += new System.EventHandler(this.frmStockAndOrder_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmStockAndOrder_KeyDown);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.grpProductwise, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.grpAsOnDate, 0);
            this.Controls.SetChildIndex(this.grpBranchwise, 0);
            this.Controls.SetChildIndex(this.grpGroupwise, 0);
            this.Controls.SetChildIndex(this.grpUserFields, 0);
            this.Controls.SetChildIndex(this.atGroupBox1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.grpProductwise.ResumeLayout(false);
            this.grpProductwise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.grpAsOnDate.ResumeLayout(false);
            this.grpAsOnDate.PerformLayout();
            this.grpBranchwise.ResumeLayout(false);
            this.grpBranchwise.PerformLayout();
            this.grpGroupwise.ResumeLayout(false);
            this.grpGroupwise.PerformLayout();
            this.grpUserFields.ResumeLayout(false);
            this.atGroupBox1.ResumeLayout(false);
            this.atGroupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atGroupBox grpProductwise;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.ComboBoxExt cmbProductGroup;
        private atACCFramework.UserControls.atRadioButton radProduct;
        private atACCFramework.UserControls.atRadioButton radProductGroup;
        private atACCFramework.UserControls.atRadioButton radAll;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel lblGroup;
        private atACCFramework.UserControls.atLabel lblProduct;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atGroupBox grpAsOnDate;
        private atACCFramework.UserControls.atDateTimePicker dtpAsOnDate;
        private atACCFramework.UserControls.atLabel lblAsOn;
        private atACCFramework.UserControls.atGroupBox grpBranchwise;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atGroupBox grpGroupwise;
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
        private atACCFramework.UserControls.ComboBoxExt cmbDepotName;
        private atACCFramework.UserControls.atLabel lblDepotName;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atCheckBox chkUserFieldwise;
        private System.Windows.Forms.Button btnSeperator3;
        private atACCFramework.UserControls.atGroupBox atGroupBox1;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.ComboBoxExt cmbsupplier;
    }
}