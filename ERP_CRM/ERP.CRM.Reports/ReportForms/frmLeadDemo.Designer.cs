namespace atACC.CRM.Reports
{
    partial class frmLeadDemo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLeadDemo));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.button5 = new System.Windows.Forms.Button();
            this.rbtVoucherDate = new atACCFramework.UserControls.atRadioButton();
            this.button4 = new System.Windows.Forms.Button();
            this.rbtDemoDate = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbDemoMode = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbAssignedTo = new atACCFramework.UserControls.ComboBoxExt();
            this.lblLeadVoucher = new atACCFramework.UserControls.atLabel();
            this.txtLeadVoucher = new atACCFramework.UserControls.TextBoxExt();
            this.lblEmail = new atACCFramework.UserControls.atLabel();
            this.lblReceipent = new atACCFramework.UserControls.atLabel();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbAssignedBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCC = new atACCFramework.UserControls.atLabel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.atPanel1.SuspendLayout();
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
            this.pnlOptionalBar.Controls.Add(this.atPanel1);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // atPanel1
            // 
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.lblSearchBy);
            this.atPanel1.Controls.Add(this.button5);
            this.atPanel1.Controls.Add(this.rbtVoucherDate);
            this.atPanel1.Controls.Add(this.button4);
            this.atPanel1.Controls.Add(this.rbtDemoDate);
            this.errProvider.SetError(this.atPanel1, resources.GetString("atPanel1.Error"));
            this.errProvider.SetIconAlignment(this.atPanel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel1, ((int)(resources.GetObject("atPanel1.IconPadding"))));
            this.atPanel1.Name = "atPanel1";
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
            // button5
            // 
            resources.ApplyResources(this.button5, "button5");
            this.button5.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.button5, resources.GetString("button5.Error"));
            this.button5.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.button5.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.button5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("button5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.button5, ((int)(resources.GetObject("button5.IconPadding"))));
            this.button5.Name = "button5";
            this.button5.UseVisualStyleBackColor = false;
            // 
            // rbtVoucherDate
            // 
            resources.ApplyResources(this.rbtVoucherDate, "rbtVoucherDate");
            this.rbtVoucherDate.Checked = true;
            this.errProvider.SetError(this.rbtVoucherDate, resources.GetString("rbtVoucherDate.Error"));
            this.errProvider.SetIconAlignment(this.rbtVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtVoucherDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtVoucherDate, ((int)(resources.GetObject("rbtVoucherDate.IconPadding"))));
            this.rbtVoucherDate.Name = "rbtVoucherDate";
            this.rbtVoucherDate.TabStop = true;
            this.rbtVoucherDate.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            resources.ApplyResources(this.button4, "button4");
            this.button4.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.button4, resources.GetString("button4.Error"));
            this.button4.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.button4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("button4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.button4, ((int)(resources.GetObject("button4.IconPadding"))));
            this.button4.Name = "button4";
            this.button4.UseVisualStyleBackColor = false;
            // 
            // rbtDemoDate
            // 
            resources.ApplyResources(this.rbtDemoDate, "rbtDemoDate");
            this.errProvider.SetError(this.rbtDemoDate, resources.GetString("rbtDemoDate.Error"));
            this.errProvider.SetIconAlignment(this.rbtDemoDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtDemoDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtDemoDate, ((int)(resources.GetObject("rbtDemoDate.IconPadding"))));
            this.rbtDemoDate.Name = "rbtDemoDate";
            this.rbtDemoDate.UseVisualStyleBackColor = true;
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
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblBranch);
            this.pnlMain.Controls.Add(this.cmbDemoMode);
            this.pnlMain.Controls.Add(this.cmbBranch);
            this.pnlMain.Controls.Add(this.cmbAssignedTo);
            this.pnlMain.Controls.Add(this.lblLeadVoucher);
            this.pnlMain.Controls.Add(this.txtLeadVoucher);
            this.pnlMain.Controls.Add(this.lblEmail);
            this.pnlMain.Controls.Add(this.lblReceipent);
            this.pnlMain.Controls.Add(this.lblVoucherNo);
            this.pnlMain.Controls.Add(this.txtVoucherNumber);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.cmbAssignedBy);
            this.pnlMain.Controls.Add(this.lblCC);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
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
            // cmbDemoMode
            // 
            resources.ApplyResources(this.cmbDemoMode, "cmbDemoMode");
            this.cmbDemoMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDemoMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDemoMode.DropDownHeight = 300;
            this.cmbDemoMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbDemoMode, resources.GetString("cmbDemoMode.Error"));
            this.cmbDemoMode.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDemoMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDemoMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbDemoMode, ((int)(resources.GetObject("cmbDemoMode.IconPadding"))));
            this.cmbDemoMode.Name = "cmbDemoMode";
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
            // cmbAssignedTo
            // 
            resources.ApplyResources(this.cmbAssignedTo, "cmbAssignedTo");
            this.cmbAssignedTo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAssignedTo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAssignedTo.DropDownHeight = 300;
            this.cmbAssignedTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAssignedTo, resources.GetString("cmbAssignedTo.Error"));
            this.cmbAssignedTo.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAssignedTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAssignedTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAssignedTo, ((int)(resources.GetObject("cmbAssignedTo.IconPadding"))));
            this.cmbAssignedTo.Name = "cmbAssignedTo";
            // 
            // lblLeadVoucher
            // 
            resources.ApplyResources(this.lblLeadVoucher, "lblLeadVoucher");
            this.errProvider.SetError(this.lblLeadVoucher, resources.GetString("lblLeadVoucher.Error"));
            this.errProvider.SetIconAlignment(this.lblLeadVoucher, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLeadVoucher.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblLeadVoucher, ((int)(resources.GetObject("lblLeadVoucher.IconPadding"))));
            this.lblLeadVoucher.Name = "lblLeadVoucher";
            this.lblLeadVoucher.RequiredField = false;
            // 
            // txtLeadVoucher
            // 
            resources.ApplyResources(this.txtLeadVoucher, "txtLeadVoucher");
            this.txtLeadVoucher.BackColor = System.Drawing.SystemColors.Window;
            this.txtLeadVoucher.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtLeadVoucher, resources.GetString("txtLeadVoucher.Error"));
            this.txtLeadVoucher.Format = null;
            this.errProvider.SetIconAlignment(this.txtLeadVoucher, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtLeadVoucher.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtLeadVoucher, ((int)(resources.GetObject("txtLeadVoucher.IconPadding"))));
            this.txtLeadVoucher.isAllowNegative = false;
            this.txtLeadVoucher.isAllowSpecialChar = false;
            this.txtLeadVoucher.isNumbersOnly = false;
            this.txtLeadVoucher.isNumeric = false;
            this.txtLeadVoucher.isTouchable = false;
            this.txtLeadVoucher.Name = "txtLeadVoucher";
            this.txtLeadVoucher.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLeadVoucher.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLeadVoucher_KeyPress);
            // 
            // lblEmail
            // 
            resources.ApplyResources(this.lblEmail, "lblEmail");
            this.errProvider.SetError(this.lblEmail, resources.GetString("lblEmail.Error"));
            this.errProvider.SetIconAlignment(this.lblEmail, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmail.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmail, ((int)(resources.GetObject("lblEmail.IconPadding"))));
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.RequiredField = false;
            // 
            // lblReceipent
            // 
            resources.ApplyResources(this.lblReceipent, "lblReceipent");
            this.errProvider.SetError(this.lblReceipent, resources.GetString("lblReceipent.Error"));
            this.errProvider.SetIconAlignment(this.lblReceipent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblReceipent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblReceipent, ((int)(resources.GetObject("lblReceipent.IconPadding"))));
            this.lblReceipent.Name = "lblReceipent";
            this.lblReceipent.RequiredField = false;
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
            // lblCustomer
            // 
            resources.ApplyResources(this.lblCustomer, "lblCustomer");
            this.errProvider.SetError(this.lblCustomer, resources.GetString("lblCustomer.Error"));
            this.errProvider.SetIconAlignment(this.lblCustomer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCustomer.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCustomer, ((int)(resources.GetObject("lblCustomer.IconPadding"))));
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.RequiredField = false;
            // 
            // txtCustomer
            // 
            resources.ApplyResources(this.txtCustomer, "txtCustomer");
            this.txtCustomer.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtCustomer, resources.GetString("txtCustomer.Error"));
            this.txtCustomer.Format = null;
            this.errProvider.SetIconAlignment(this.txtCustomer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCustomer.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCustomer, ((int)(resources.GetObject("txtCustomer.IconPadding"))));
            this.txtCustomer.isAllowNegative = false;
            this.txtCustomer.isAllowSpecialChar = false;
            this.txtCustomer.isNumbersOnly = false;
            this.txtCustomer.isNumeric = false;
            this.txtCustomer.isTouchable = false;
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.Value = new decimal(new int[] {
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
            // cmbAssignedBy
            // 
            resources.ApplyResources(this.cmbAssignedBy, "cmbAssignedBy");
            this.cmbAssignedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAssignedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAssignedBy.DropDownHeight = 300;
            this.cmbAssignedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAssignedBy, resources.GetString("cmbAssignedBy.Error"));
            this.cmbAssignedBy.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAssignedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAssignedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAssignedBy, ((int)(resources.GetObject("cmbAssignedBy.IconPadding"))));
            this.cmbAssignedBy.Name = "cmbAssignedBy";
            // 
            // lblCC
            // 
            resources.ApplyResources(this.lblCC, "lblCC");
            this.errProvider.SetError(this.lblCC, resources.GetString("lblCC.Error"));
            this.errProvider.SetIconAlignment(this.lblCC, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCC.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCC, ((int)(resources.GetObject("lblCC.IconPadding"))));
            this.lblCC.Name = "lblCC";
            this.lblCC.RequiredField = false;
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
            // frmLeadDemo
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmLeadDemo";
            this.atPreviewClick += new atACC.CRM.UI.PreviewClickEventHandler(this.frmLeadDemo_atPreviewClick);
            this.atDesignClick += new atACC.CRM.UI.DesignClickEventHandler(this.frmLeadDemo_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmLeadDemo_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmLeadDemo_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private System.Windows.Forms.Button button5;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atRadioButton rbtVoucherDate;
        private System.Windows.Forms.Button button4;
        private atACCFramework.UserControls.atRadioButton rbtDemoDate;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblEmail;
        private atACCFramework.UserControls.atLabel lblReceipent;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNumber;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbAssignedBy;
        private atACCFramework.UserControls.atLabel lblCC;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atLabel lblLeadVoucher;
        private atACCFramework.UserControls.TextBoxExt txtLeadVoucher;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.ComboBoxExt cmbAssignedTo;
        private atACCFramework.UserControls.ComboBoxExt cmbDemoMode;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
    }
}