namespace atACC.CRM.Reports
{
    partial class frmSupportHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSupportHistory));
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.button2 = new System.Windows.Forms.Button();
            this.rbtRegisteredDate = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.rbtVoucherDate = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblTypeOfSupport = new atACCFramework.UserControls.atLabel();
            this.cmbTypeOfSupport = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblParty = new atACCFramework.UserControls.atLabel();
            this.lblHandledOrClosedBy = new atACCFramework.UserControls.atLabel();
            this.cmbHandledOrClosedBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblRegisteredBy = new atACCFramework.UserControls.atLabel();
            this.cmbRegisteredBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSupportMode = new atACCFramework.UserControls.atLabel();
            this.cmbSupportMode = new atACCFramework.UserControls.ComboBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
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
            this.pnlHeader2.Controls.Add(this.lblHeading);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlFormatslist
            // 
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.lblSearchBy);
            this.pnlFormatslist.Controls.Add(this.button2);
            this.pnlFormatslist.Controls.Add(this.rbtRegisteredDate);
            this.pnlFormatslist.Controls.Add(this.button1);
            this.pnlFormatslist.Controls.Add(this.rbtVoucherDate);
            this.errProvider.SetError(this.pnlFormatslist, resources.GetString("pnlFormatslist.Error"));
            this.errProvider.SetIconAlignment(this.pnlFormatslist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlFormatslist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlFormatslist, ((int)(resources.GetObject("pnlFormatslist.IconPadding"))));
            this.pnlFormatslist.Name = "pnlFormatslist";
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
            // button2
            // 
            resources.ApplyResources(this.button2, "button2");
            this.button2.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.button2, resources.GetString("button2.Error"));
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.button2.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.button2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("button2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.button2, ((int)(resources.GetObject("button2.IconPadding"))));
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // rbtRegisteredDate
            // 
            resources.ApplyResources(this.rbtRegisteredDate, "rbtRegisteredDate");
            this.rbtRegisteredDate.Checked = true;
            this.errProvider.SetError(this.rbtRegisteredDate, resources.GetString("rbtRegisteredDate.Error"));
            this.errProvider.SetIconAlignment(this.rbtRegisteredDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtRegisteredDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtRegisteredDate, ((int)(resources.GetObject("rbtRegisteredDate.IconPadding"))));
            this.rbtRegisteredDate.Name = "rbtRegisteredDate";
            this.rbtRegisteredDate.TabStop = true;
            this.rbtRegisteredDate.UseVisualStyleBackColor = true;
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
            // rbtVoucherDate
            // 
            resources.ApplyResources(this.rbtVoucherDate, "rbtVoucherDate");
            this.errProvider.SetError(this.rbtVoucherDate, resources.GetString("rbtVoucherDate.Error"));
            this.errProvider.SetIconAlignment(this.rbtVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtVoucherDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtVoucherDate, ((int)(resources.GetObject("rbtVoucherDate.IconPadding"))));
            this.rbtVoucherDate.Name = "rbtVoucherDate";
            this.rbtVoucherDate.UseVisualStyleBackColor = true;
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
            this.pnlMain.Controls.Add(this.lblTypeOfSupport);
            this.pnlMain.Controls.Add(this.cmbTypeOfSupport);
            this.pnlMain.Controls.Add(this.lblBranch);
            this.pnlMain.Controls.Add(this.cmbBranch);
            this.pnlMain.Controls.Add(this.txtParty);
            this.pnlMain.Controls.Add(this.lblParty);
            this.pnlMain.Controls.Add(this.lblHandledOrClosedBy);
            this.pnlMain.Controls.Add(this.cmbHandledOrClosedBy);
            this.pnlMain.Controls.Add(this.lblRegisteredBy);
            this.pnlMain.Controls.Add(this.cmbRegisteredBy);
            this.pnlMain.Controls.Add(this.lblVoucherNo);
            this.pnlMain.Controls.Add(this.txtVoucherNumber);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.lblSupportMode);
            this.pnlMain.Controls.Add(this.cmbSupportMode);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // lblTypeOfSupport
            // 
            resources.ApplyResources(this.lblTypeOfSupport, "lblTypeOfSupport");
            this.errProvider.SetError(this.lblTypeOfSupport, resources.GetString("lblTypeOfSupport.Error"));
            this.errProvider.SetIconAlignment(this.lblTypeOfSupport, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTypeOfSupport.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTypeOfSupport, ((int)(resources.GetObject("lblTypeOfSupport.IconPadding"))));
            this.lblTypeOfSupport.Name = "lblTypeOfSupport";
            this.lblTypeOfSupport.RequiredField = false;
            // 
            // cmbTypeOfSupport
            // 
            resources.ApplyResources(this.cmbTypeOfSupport, "cmbTypeOfSupport");
            this.cmbTypeOfSupport.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTypeOfSupport.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTypeOfSupport.DropDownHeight = 300;
            this.cmbTypeOfSupport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbTypeOfSupport, resources.GetString("cmbTypeOfSupport.Error"));
            this.cmbTypeOfSupport.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbTypeOfSupport, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbTypeOfSupport.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbTypeOfSupport, ((int)(resources.GetObject("cmbTypeOfSupport.IconPadding"))));
            this.cmbTypeOfSupport.Name = "cmbTypeOfSupport";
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
            // txtParty
            // 
            resources.ApplyResources(this.txtParty, "txtParty");
            this.txtParty.BackColor = System.Drawing.SystemColors.Window;
            this.txtParty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtParty, resources.GetString("txtParty.Error"));
            this.txtParty.Format = null;
            this.errProvider.SetIconAlignment(this.txtParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtParty, ((int)(resources.GetObject("txtParty.IconPadding"))));
            this.txtParty.isAllowNegative = false;
            this.txtParty.isAllowSpecialChar = false;
            this.txtParty.isNumbersOnly = false;
            this.txtParty.isNumeric = false;
            this.txtParty.isTouchable = false;
            this.txtParty.Name = "txtParty";
            this.txtParty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtParty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtParty_KeyPress);
            // 
            // lblParty
            // 
            resources.ApplyResources(this.lblParty, "lblParty");
            this.errProvider.SetError(this.lblParty, resources.GetString("lblParty.Error"));
            this.errProvider.SetIconAlignment(this.lblParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblParty, ((int)(resources.GetObject("lblParty.IconPadding"))));
            this.lblParty.Name = "lblParty";
            this.lblParty.RequiredField = false;
            // 
            // lblHandledOrClosedBy
            // 
            resources.ApplyResources(this.lblHandledOrClosedBy, "lblHandledOrClosedBy");
            this.errProvider.SetError(this.lblHandledOrClosedBy, resources.GetString("lblHandledOrClosedBy.Error"));
            this.errProvider.SetIconAlignment(this.lblHandledOrClosedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHandledOrClosedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHandledOrClosedBy, ((int)(resources.GetObject("lblHandledOrClosedBy.IconPadding"))));
            this.lblHandledOrClosedBy.Name = "lblHandledOrClosedBy";
            this.lblHandledOrClosedBy.RequiredField = false;
            // 
            // cmbHandledOrClosedBy
            // 
            resources.ApplyResources(this.cmbHandledOrClosedBy, "cmbHandledOrClosedBy");
            this.cmbHandledOrClosedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbHandledOrClosedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbHandledOrClosedBy.DropDownHeight = 300;
            this.cmbHandledOrClosedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbHandledOrClosedBy, resources.GetString("cmbHandledOrClosedBy.Error"));
            this.cmbHandledOrClosedBy.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbHandledOrClosedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbHandledOrClosedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbHandledOrClosedBy, ((int)(resources.GetObject("cmbHandledOrClosedBy.IconPadding"))));
            this.cmbHandledOrClosedBy.Name = "cmbHandledOrClosedBy";
            // 
            // lblRegisteredBy
            // 
            resources.ApplyResources(this.lblRegisteredBy, "lblRegisteredBy");
            this.errProvider.SetError(this.lblRegisteredBy, resources.GetString("lblRegisteredBy.Error"));
            this.errProvider.SetIconAlignment(this.lblRegisteredBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRegisteredBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRegisteredBy, ((int)(resources.GetObject("lblRegisteredBy.IconPadding"))));
            this.lblRegisteredBy.Name = "lblRegisteredBy";
            this.lblRegisteredBy.RequiredField = false;
            // 
            // cmbRegisteredBy
            // 
            resources.ApplyResources(this.cmbRegisteredBy, "cmbRegisteredBy");
            this.cmbRegisteredBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRegisteredBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRegisteredBy.DropDownHeight = 300;
            this.cmbRegisteredBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbRegisteredBy, resources.GetString("cmbRegisteredBy.Error"));
            this.cmbRegisteredBy.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbRegisteredBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbRegisteredBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbRegisteredBy, ((int)(resources.GetObject("cmbRegisteredBy.IconPadding"))));
            this.cmbRegisteredBy.Name = "cmbRegisteredBy";
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.errProvider.SetError(this.lblVoucherNo, resources.GetString("lblVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.lblVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblVoucherNo, ((int)(resources.GetObject("lblVoucherNo.IconPadding"))));
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // txtVoucherNumber
            // 
            resources.ApplyResources(this.txtVoucherNumber, "txtVoucherNumber");
            this.txtVoucherNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtVoucherNumber, resources.GetString("txtVoucherNumber.Error"));
            this.txtVoucherNumber.Format = null;
            this.errProvider.SetIconAlignment(this.txtVoucherNumber, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtVoucherNumber.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtVoucherNumber, ((int)(resources.GetObject("txtVoucherNumber.IconPadding"))));
            this.txtVoucherNumber.isAllowNegative = false;
            this.txtVoucherNumber.isAllowSpecialChar = false;
            this.txtVoucherNumber.isNumbersOnly = false;
            this.txtVoucherNumber.isNumeric = false;
            this.txtVoucherNumber.isTouchable = false;
            this.txtVoucherNumber.Name = "txtVoucherNumber";
            this.txtVoucherNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // lblSupportMode
            // 
            resources.ApplyResources(this.lblSupportMode, "lblSupportMode");
            this.errProvider.SetError(this.lblSupportMode, resources.GetString("lblSupportMode.Error"));
            this.errProvider.SetIconAlignment(this.lblSupportMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSupportMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSupportMode, ((int)(resources.GetObject("lblSupportMode.IconPadding"))));
            this.lblSupportMode.Name = "lblSupportMode";
            this.lblSupportMode.RequiredField = false;
            // 
            // cmbSupportMode
            // 
            resources.ApplyResources(this.cmbSupportMode, "cmbSupportMode");
            this.cmbSupportMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSupportMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSupportMode.DropDownHeight = 300;
            this.cmbSupportMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbSupportMode, resources.GetString("cmbSupportMode.Error"));
            this.cmbSupportMode.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbSupportMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbSupportMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbSupportMode, ((int)(resources.GetObject("cmbSupportMode.IconPadding"))));
            this.cmbSupportMode.Name = "cmbSupportMode";
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.ucrDatePicker, resources.GetString("ucrDatePicker.Error"));
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            this.errProvider.SetIconAlignment(this.ucrDatePicker, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucrDatePicker.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ucrDatePicker, ((int)(resources.GetObject("ucrDatePicker.IconPadding"))));
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
            // 
            // frmSupportHistory
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmSupportHistory";
            this.atPreviewClick += new atACC.CRM.UI.PreviewClickEventHandler(this.frmSupportHistory_atPreviewClick);
            this.atDesignClick += new atACC.CRM.UI.DesignClickEventHandler(this.frmSupportHistory_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmSupportHistory_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmSupportHistory_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button button2;
        private atACCFramework.UserControls.atRadioButton rbtRegisteredDate;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atRadioButton rbtVoucherDate;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblTypeOfSupport;
        private atACCFramework.UserControls.ComboBoxExt cmbTypeOfSupport;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private atACCFramework.UserControls.atLabel lblParty;
        private atACCFramework.UserControls.atLabel lblHandledOrClosedBy;
        private atACCFramework.UserControls.ComboBoxExt cmbHandledOrClosedBy;
        private atACCFramework.UserControls.atLabel lblRegisteredBy;
        private atACCFramework.UserControls.ComboBoxExt cmbRegisteredBy;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNumber;
        private atACCFramework.UserControls.atLabel lblSupportMode;
        private atACCFramework.UserControls.ComboBoxExt cmbSupportMode;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
    }
}