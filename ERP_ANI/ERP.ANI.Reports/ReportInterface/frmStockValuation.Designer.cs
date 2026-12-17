namespace atACC.ANI.Reports
{
    partial class frmStockValuation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStockValuation));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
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
            this.dtpAsOnDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblAsOn = new atACCFramework.UserControls.atLabel();
            this.pnlSearchCriteria = new atACCFramework.UserControls.atPanel();
            this.grpGroupwise = new atACCFramework.UserControls.atGroupBox();
            this.lblGroupName = new atACCFramework.UserControls.atLabel();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.grpProductwise = new atACCFramework.UserControls.atGroupBox();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.grpBranchwise = new atACCFramework.UserControls.atGroupBox();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.lblDepotName = new atACCFramework.UserControls.atLabel();
            this.cmbDepot = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtGroupwise = new atACCFramework.UserControls.atRadioButton();
            this.rbtProductwise = new atACCFramework.UserControls.atRadioButton();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.chkIgnoreZeroStock = new atACCFramework.UserControls.atCheckBox();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.chkUserFieldwise = new atACCFramework.UserControls.atCheckBox();
            this.btnSeperator3 = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpUserFields.SuspendLayout();
            this.atGroupBox1.SuspendLayout();
            this.pnlSearchCriteria.SuspendLayout();
            this.grpGroupwise.SuspendLayout();
            this.grpProductwise.SuspendLayout();
            this.grpBranchwise.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpUserFields);
            this.pnlMain.Controls.Add(this.atGroupBox1);
            this.pnlMain.Controls.Add(this.pnlSearchCriteria);
            this.pnlMain.Controls.Add(this.grpBranchwise);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpUserFields
            // 
            resources.ApplyResources(this.grpUserFields, "grpUserFields");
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
            this.errProvider.SetError(this.grpUserFields, resources.GetString("grpUserFields.Error"));
            this.errProvider.SetIconAlignment(this.grpUserFields, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpUserFields.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpUserFields, ((int)(resources.GetObject("grpUserFields.IconPadding"))));
            this.grpUserFields.Name = "grpUserFields";
            this.grpUserFields.TabStop = false;
            // 
            // lblUserField10
            // 
            resources.ApplyResources(this.lblUserField10, "lblUserField10");
            this.errProvider.SetError(this.lblUserField10, resources.GetString("lblUserField10.Error"));
            this.errProvider.SetIconAlignment(this.lblUserField10, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserField10.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserField10, ((int)(resources.GetObject("lblUserField10.IconPadding"))));
            this.lblUserField10.Name = "lblUserField10";
            this.lblUserField10.RequiredField = false;
            // 
            // lblUserField9
            // 
            resources.ApplyResources(this.lblUserField9, "lblUserField9");
            this.errProvider.SetError(this.lblUserField9, resources.GetString("lblUserField9.Error"));
            this.errProvider.SetIconAlignment(this.lblUserField9, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserField9.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserField9, ((int)(resources.GetObject("lblUserField9.IconPadding"))));
            this.lblUserField9.Name = "lblUserField9";
            this.lblUserField9.RequiredField = false;
            // 
            // lblUserField8
            // 
            resources.ApplyResources(this.lblUserField8, "lblUserField8");
            this.errProvider.SetError(this.lblUserField8, resources.GetString("lblUserField8.Error"));
            this.errProvider.SetIconAlignment(this.lblUserField8, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserField8.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserField8, ((int)(resources.GetObject("lblUserField8.IconPadding"))));
            this.lblUserField8.Name = "lblUserField8";
            this.lblUserField8.RequiredField = false;
            // 
            // lblUserField7
            // 
            resources.ApplyResources(this.lblUserField7, "lblUserField7");
            this.errProvider.SetError(this.lblUserField7, resources.GetString("lblUserField7.Error"));
            this.errProvider.SetIconAlignment(this.lblUserField7, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserField7.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserField7, ((int)(resources.GetObject("lblUserField7.IconPadding"))));
            this.lblUserField7.Name = "lblUserField7";
            this.lblUserField7.RequiredField = false;
            // 
            // lblUserField6
            // 
            resources.ApplyResources(this.lblUserField6, "lblUserField6");
            this.errProvider.SetError(this.lblUserField6, resources.GetString("lblUserField6.Error"));
            this.errProvider.SetIconAlignment(this.lblUserField6, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserField6.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserField6, ((int)(resources.GetObject("lblUserField6.IconPadding"))));
            this.lblUserField6.Name = "lblUserField6";
            this.lblUserField6.RequiredField = false;
            // 
            // lblUserField5
            // 
            resources.ApplyResources(this.lblUserField5, "lblUserField5");
            this.errProvider.SetError(this.lblUserField5, resources.GetString("lblUserField5.Error"));
            this.errProvider.SetIconAlignment(this.lblUserField5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserField5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserField5, ((int)(resources.GetObject("lblUserField5.IconPadding"))));
            this.lblUserField5.Name = "lblUserField5";
            this.lblUserField5.RequiredField = false;
            // 
            // lblUserField4
            // 
            resources.ApplyResources(this.lblUserField4, "lblUserField4");
            this.errProvider.SetError(this.lblUserField4, resources.GetString("lblUserField4.Error"));
            this.errProvider.SetIconAlignment(this.lblUserField4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserField4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserField4, ((int)(resources.GetObject("lblUserField4.IconPadding"))));
            this.lblUserField4.Name = "lblUserField4";
            this.lblUserField4.RequiredField = false;
            // 
            // lblUserField3
            // 
            resources.ApplyResources(this.lblUserField3, "lblUserField3");
            this.errProvider.SetError(this.lblUserField3, resources.GetString("lblUserField3.Error"));
            this.errProvider.SetIconAlignment(this.lblUserField3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserField3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserField3, ((int)(resources.GetObject("lblUserField3.IconPadding"))));
            this.lblUserField3.Name = "lblUserField3";
            this.lblUserField3.RequiredField = false;
            // 
            // lblUserField2
            // 
            resources.ApplyResources(this.lblUserField2, "lblUserField2");
            this.errProvider.SetError(this.lblUserField2, resources.GetString("lblUserField2.Error"));
            this.errProvider.SetIconAlignment(this.lblUserField2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserField2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserField2, ((int)(resources.GetObject("lblUserField2.IconPadding"))));
            this.lblUserField2.Name = "lblUserField2";
            this.lblUserField2.RequiredField = false;
            // 
            // lblUserField1
            // 
            resources.ApplyResources(this.lblUserField1, "lblUserField1");
            this.errProvider.SetError(this.lblUserField1, resources.GetString("lblUserField1.Error"));
            this.errProvider.SetIconAlignment(this.lblUserField1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUserField1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUserField1, ((int)(resources.GetObject("lblUserField1.IconPadding"))));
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
            this.errProvider.SetError(this.cmbUserField10, resources.GetString("cmbUserField10.Error"));
            this.cmbUserField10.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbUserField10, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbUserField10.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbUserField10, ((int)(resources.GetObject("cmbUserField10.IconPadding"))));
            this.cmbUserField10.Name = "cmbUserField10";
            // 
            // cmbUserField9
            // 
            resources.ApplyResources(this.cmbUserField9, "cmbUserField9");
            this.cmbUserField9.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField9.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField9.DropDownHeight = 300;
            this.cmbUserField9.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbUserField9, resources.GetString("cmbUserField9.Error"));
            this.cmbUserField9.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbUserField9, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbUserField9.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbUserField9, ((int)(resources.GetObject("cmbUserField9.IconPadding"))));
            this.cmbUserField9.Name = "cmbUserField9";
            // 
            // cmbUserField8
            // 
            resources.ApplyResources(this.cmbUserField8, "cmbUserField8");
            this.cmbUserField8.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField8.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField8.DropDownHeight = 300;
            this.cmbUserField8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbUserField8, resources.GetString("cmbUserField8.Error"));
            this.cmbUserField8.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbUserField8, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbUserField8.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbUserField8, ((int)(resources.GetObject("cmbUserField8.IconPadding"))));
            this.cmbUserField8.Name = "cmbUserField8";
            // 
            // cmbUserField7
            // 
            resources.ApplyResources(this.cmbUserField7, "cmbUserField7");
            this.cmbUserField7.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField7.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField7.DropDownHeight = 300;
            this.cmbUserField7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbUserField7, resources.GetString("cmbUserField7.Error"));
            this.cmbUserField7.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbUserField7, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbUserField7.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbUserField7, ((int)(resources.GetObject("cmbUserField7.IconPadding"))));
            this.cmbUserField7.Name = "cmbUserField7";
            // 
            // cmbUserField6
            // 
            resources.ApplyResources(this.cmbUserField6, "cmbUserField6");
            this.cmbUserField6.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField6.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField6.DropDownHeight = 300;
            this.cmbUserField6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbUserField6, resources.GetString("cmbUserField6.Error"));
            this.cmbUserField6.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbUserField6, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbUserField6.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbUserField6, ((int)(resources.GetObject("cmbUserField6.IconPadding"))));
            this.cmbUserField6.Name = "cmbUserField6";
            // 
            // cmbUserField5
            // 
            resources.ApplyResources(this.cmbUserField5, "cmbUserField5");
            this.cmbUserField5.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField5.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField5.DropDownHeight = 300;
            this.cmbUserField5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbUserField5, resources.GetString("cmbUserField5.Error"));
            this.cmbUserField5.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbUserField5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbUserField5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbUserField5, ((int)(resources.GetObject("cmbUserField5.IconPadding"))));
            this.cmbUserField5.Name = "cmbUserField5";
            // 
            // cmbUserField4
            // 
            resources.ApplyResources(this.cmbUserField4, "cmbUserField4");
            this.cmbUserField4.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField4.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField4.DropDownHeight = 300;
            this.cmbUserField4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbUserField4, resources.GetString("cmbUserField4.Error"));
            this.cmbUserField4.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbUserField4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbUserField4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbUserField4, ((int)(resources.GetObject("cmbUserField4.IconPadding"))));
            this.cmbUserField4.Name = "cmbUserField4";
            // 
            // cmbUserField3
            // 
            resources.ApplyResources(this.cmbUserField3, "cmbUserField3");
            this.cmbUserField3.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField3.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField3.DropDownHeight = 300;
            this.cmbUserField3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbUserField3, resources.GetString("cmbUserField3.Error"));
            this.cmbUserField3.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbUserField3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbUserField3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbUserField3, ((int)(resources.GetObject("cmbUserField3.IconPadding"))));
            this.cmbUserField3.Name = "cmbUserField3";
            // 
            // cmbUserField2
            // 
            resources.ApplyResources(this.cmbUserField2, "cmbUserField2");
            this.cmbUserField2.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField2.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField2.DropDownHeight = 300;
            this.cmbUserField2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbUserField2, resources.GetString("cmbUserField2.Error"));
            this.cmbUserField2.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbUserField2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbUserField2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbUserField2, ((int)(resources.GetObject("cmbUserField2.IconPadding"))));
            this.cmbUserField2.Name = "cmbUserField2";
            // 
            // cmbUserField1
            // 
            resources.ApplyResources(this.cmbUserField1, "cmbUserField1");
            this.cmbUserField1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUserField1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUserField1.DropDownHeight = 300;
            this.cmbUserField1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbUserField1, resources.GetString("cmbUserField1.Error"));
            this.cmbUserField1.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbUserField1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbUserField1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbUserField1, ((int)(resources.GetObject("cmbUserField1.IconPadding"))));
            this.cmbUserField1.Name = "cmbUserField1";
            // 
            // atGroupBox1
            // 
            resources.ApplyResources(this.atGroupBox1, "atGroupBox1");
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.dtpAsOnDate);
            this.atGroupBox1.Controls.Add(this.lblAsOn);
            this.errProvider.SetError(this.atGroupBox1, resources.GetString("atGroupBox1.Error"));
            this.errProvider.SetIconAlignment(this.atGroupBox1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atGroupBox1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atGroupBox1, ((int)(resources.GetObject("atGroupBox1.IconPadding"))));
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.TabStop = false;
            // 
            // dtpAsOnDate
            // 
            resources.ApplyResources(this.dtpAsOnDate, "dtpAsOnDate");
            this.dtpAsOnDate.BackColor = System.Drawing.Color.Transparent;
            this.dtpAsOnDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAsOnDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtpAsOnDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtpAsOnDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtpAsOnDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpAsOnDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtpAsOnDate.Checked = true;
            this.dtpAsOnDate.DisbaleDateTimeFormat = true;
            this.errProvider.SetError(this.dtpAsOnDate, resources.GetString("dtpAsOnDate.Error"));
            this.dtpAsOnDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtpAsOnDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtpAsOnDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtpAsOnDate, ((int)(resources.GetObject("dtpAsOnDate.IconPadding"))));
            this.dtpAsOnDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpAsOnDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpAsOnDate.Name = "dtpAsOnDate";
            this.dtpAsOnDate.Value = new System.DateTime(2019, 5, 27, 12, 14, 23, 41);
            // 
            // lblAsOn
            // 
            resources.ApplyResources(this.lblAsOn, "lblAsOn");
            this.errProvider.SetError(this.lblAsOn, resources.GetString("lblAsOn.Error"));
            this.errProvider.SetIconAlignment(this.lblAsOn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAsOn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAsOn, ((int)(resources.GetObject("lblAsOn.IconPadding"))));
            this.lblAsOn.Name = "lblAsOn";
            this.lblAsOn.RequiredField = false;
            // 
            // pnlSearchCriteria
            // 
            resources.ApplyResources(this.pnlSearchCriteria, "pnlSearchCriteria");
            this.pnlSearchCriteria.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchCriteria.Controls.Add(this.grpGroupwise);
            this.pnlSearchCriteria.Controls.Add(this.grpProductwise);
            this.errProvider.SetError(this.pnlSearchCriteria, resources.GetString("pnlSearchCriteria.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchCriteria, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchCriteria.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchCriteria, ((int)(resources.GetObject("pnlSearchCriteria.IconPadding"))));
            this.pnlSearchCriteria.Name = "pnlSearchCriteria";
            // 
            // grpGroupwise
            // 
            resources.ApplyResources(this.grpGroupwise, "grpGroupwise");
            this.grpGroupwise.BackColor = System.Drawing.Color.Transparent;
            this.grpGroupwise.Controls.Add(this.lblGroupName);
            this.grpGroupwise.Controls.Add(this.cmbProductGroup);
            this.errProvider.SetError(this.grpGroupwise, resources.GetString("grpGroupwise.Error"));
            this.errProvider.SetIconAlignment(this.grpGroupwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpGroupwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpGroupwise, ((int)(resources.GetObject("grpGroupwise.IconPadding"))));
            this.grpGroupwise.Name = "grpGroupwise";
            this.grpGroupwise.TabStop = false;
            // 
            // lblGroupName
            // 
            resources.ApplyResources(this.lblGroupName, "lblGroupName");
            this.errProvider.SetError(this.lblGroupName, resources.GetString("lblGroupName.Error"));
            this.errProvider.SetIconAlignment(this.lblGroupName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGroupName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblGroupName, ((int)(resources.GetObject("lblGroupName.IconPadding"))));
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
            this.errProvider.SetError(this.cmbProductGroup, resources.GetString("cmbProductGroup.Error"));
            this.cmbProductGroup.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbProductGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbProductGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbProductGroup, ((int)(resources.GetObject("cmbProductGroup.IconPadding"))));
            this.cmbProductGroup.Name = "cmbProductGroup";
            // 
            // grpProductwise
            // 
            resources.ApplyResources(this.grpProductwise, "grpProductwise");
            this.grpProductwise.BackColor = System.Drawing.Color.Transparent;
            this.grpProductwise.Controls.Add(this.lblProductName);
            this.grpProductwise.Controls.Add(this.txtProductName);
            this.errProvider.SetError(this.grpProductwise, resources.GetString("grpProductwise.Error"));
            this.errProvider.SetIconAlignment(this.grpProductwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpProductwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpProductwise, ((int)(resources.GetObject("grpProductwise.IconPadding"))));
            this.grpProductwise.Name = "grpProductwise";
            this.grpProductwise.TabStop = false;
            // 
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.errProvider.SetError(this.lblProductName, resources.GetString("lblProductName.Error"));
            this.errProvider.SetIconAlignment(this.lblProductName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblProductName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblProductName, ((int)(resources.GetObject("lblProductName.IconPadding"))));
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            // 
            // txtProductName
            // 
            resources.ApplyResources(this.txtProductName, "txtProductName");
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtProductName, resources.GetString("txtProductName.Error"));
            this.txtProductName.Format = null;
            this.errProvider.SetIconAlignment(this.txtProductName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtProductName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtProductName, ((int)(resources.GetObject("txtProductName.IconPadding"))));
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
            // grpBranchwise
            // 
            resources.ApplyResources(this.grpBranchwise, "grpBranchwise");
            this.grpBranchwise.BackColor = System.Drawing.Color.Transparent;
            this.grpBranchwise.Controls.Add(this.cmbBranch);
            this.grpBranchwise.Controls.Add(this.lblBranchName);
            this.grpBranchwise.Controls.Add(this.lblDepotName);
            this.grpBranchwise.Controls.Add(this.cmbDepot);
            this.errProvider.SetError(this.grpBranchwise, resources.GetString("grpBranchwise.Error"));
            this.errProvider.SetIconAlignment(this.grpBranchwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpBranchwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpBranchwise, ((int)(resources.GetObject("grpBranchwise.IconPadding"))));
            this.grpBranchwise.Name = "grpBranchwise";
            this.grpBranchwise.TabStop = false;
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
            // lblBranchName
            // 
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.errProvider.SetError(this.lblBranchName, resources.GetString("lblBranchName.Error"));
            this.errProvider.SetIconAlignment(this.lblBranchName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBranchName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBranchName, ((int)(resources.GetObject("lblBranchName.IconPadding"))));
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.RequiredField = false;
            // 
            // lblDepotName
            // 
            resources.ApplyResources(this.lblDepotName, "lblDepotName");
            this.errProvider.SetError(this.lblDepotName, resources.GetString("lblDepotName.Error"));
            this.errProvider.SetIconAlignment(this.lblDepotName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDepotName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDepotName, ((int)(resources.GetObject("lblDepotName.IconPadding"))));
            this.lblDepotName.Name = "lblDepotName";
            this.lblDepotName.RequiredField = false;
            // 
            // cmbDepot
            // 
            resources.ApplyResources(this.cmbDepot, "cmbDepot");
            this.cmbDepot.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDepot.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDepot.DropDownHeight = 300;
            this.cmbDepot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbDepot, resources.GetString("cmbDepot.Error"));
            this.cmbDepot.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDepot, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDepot.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbDepot, ((int)(resources.GetObject("cmbDepot.IconPadding"))));
            this.cmbDepot.Name = "cmbDepot";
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
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.errProvider.SetError(this.rbtAll, resources.GetString("rbtAll.Error"));
            this.errProvider.SetIconAlignment(this.rbtAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAll, ((int)(resources.GetObject("rbtAll.IconPadding"))));
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // rbtGroupwise
            // 
            resources.ApplyResources(this.rbtGroupwise, "rbtGroupwise");
            this.errProvider.SetError(this.rbtGroupwise, resources.GetString("rbtGroupwise.Error"));
            this.errProvider.SetIconAlignment(this.rbtGroupwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtGroupwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtGroupwise, ((int)(resources.GetObject("rbtGroupwise.IconPadding"))));
            this.rbtGroupwise.Name = "rbtGroupwise";
            this.rbtGroupwise.UseVisualStyleBackColor = true;
            this.rbtGroupwise.CheckedChanged += new System.EventHandler(this.rbtGroupwise_CheckedChanged);
            // 
            // rbtProductwise
            // 
            resources.ApplyResources(this.rbtProductwise, "rbtProductwise");
            this.rbtProductwise.Checked = true;
            this.errProvider.SetError(this.rbtProductwise, resources.GetString("rbtProductwise.Error"));
            this.errProvider.SetIconAlignment(this.rbtProductwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtProductwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtProductwise, ((int)(resources.GetObject("rbtProductwise.IconPadding"))));
            this.rbtProductwise.Name = "rbtProductwise";
            this.rbtProductwise.TabStop = true;
            this.rbtProductwise.UseVisualStyleBackColor = true;
            this.rbtProductwise.CheckedChanged += new System.EventHandler(this.rbtProductwise_CheckedChanged);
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
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.lblSearchBy);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchBylist
            // 
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.chkIgnoreZeroStock);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            this.pnlSearchBylist.Controls.Add(this.chkUserFieldwise);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator3);
            this.pnlSearchBylist.Controls.Add(this.rbtAll);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator2);
            this.pnlSearchBylist.Controls.Add(this.rbtGroupwise);
            this.pnlSearchBylist.Controls.Add(this.rbtProductwise);
            this.errProvider.SetError(this.pnlSearchBylist, resources.GetString("pnlSearchBylist.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBylist, ((int)(resources.GetObject("pnlSearchBylist.IconPadding"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // chkIgnoreZeroStock
            // 
            resources.ApplyResources(this.chkIgnoreZeroStock, "chkIgnoreZeroStock");
            this.errProvider.SetError(this.chkIgnoreZeroStock, resources.GetString("chkIgnoreZeroStock.Error"));
            this.errProvider.SetIconAlignment(this.chkIgnoreZeroStock, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkIgnoreZeroStock.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkIgnoreZeroStock, ((int)(resources.GetObject("chkIgnoreZeroStock.IconPadding"))));
            this.chkIgnoreZeroStock.Name = "chkIgnoreZeroStock";
            this.chkIgnoreZeroStock.UseVisualStyleBackColor = true;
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
            // chkUserFieldwise
            // 
            resources.ApplyResources(this.chkUserFieldwise, "chkUserFieldwise");
            this.errProvider.SetError(this.chkUserFieldwise, resources.GetString("chkUserFieldwise.Error"));
            this.errProvider.SetIconAlignment(this.chkUserFieldwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkUserFieldwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkUserFieldwise, ((int)(resources.GetObject("chkUserFieldwise.IconPadding"))));
            this.chkUserFieldwise.Name = "chkUserFieldwise";
            this.chkUserFieldwise.UseVisualStyleBackColor = true;
            this.chkUserFieldwise.CheckedChanged += new System.EventHandler(this.chkUserFieldwise_CheckedChanged);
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
            // frmStockValuation
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmStockValuation";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmStockValuation_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmStockValuation_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmStockValuation_atValidate);
            this.Load += new System.EventHandler(this.frmStockValuation_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmStockValuation_KeyDown);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpUserFields.ResumeLayout(false);
            this.atGroupBox1.ResumeLayout(false);
            this.atGroupBox1.PerformLayout();
            this.pnlSearchCriteria.ResumeLayout(false);
            this.grpGroupwise.ResumeLayout(false);
            this.grpGroupwise.PerformLayout();
            this.grpProductwise.ResumeLayout(false);
            this.grpProductwise.PerformLayout();
            this.grpBranchwise.ResumeLayout(false);
            this.grpBranchwise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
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
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtGroupwise;
        private atACCFramework.UserControls.atRadioButton rbtProductwise;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnSeperator0;
		private atACCFramework.UserControls.atGroupBox atGroupBox1;
		private atACCFramework.UserControls.atDateTimePicker dtpAsOnDate;
		private atACCFramework.UserControls.atLabel lblAsOn;
		private atACCFramework.UserControls.atLabel lblDepotName;
		private atACCFramework.UserControls.ComboBoxExt cmbDepot;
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
        private atACCFramework.UserControls.atCheckBox chkUserFieldwise;
        private System.Windows.Forms.Button btnSeperator3;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.atCheckBox chkIgnoreZeroStock;
    }
}