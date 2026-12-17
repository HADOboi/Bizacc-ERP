namespace atACC.CRM.Reports
{
    partial class frmWarrantyRenewalReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmWarrantyRenewalReport));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblRenewedBy = new atACCFramework.UserControls.atLabel();
            this.cmbRenewedBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblServiceGroup = new atACCFramework.UserControls.atLabel();
            this.cmbServiceGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblService = new atACCFramework.UserControls.atLabel();
            this.lblProductGroup = new atACCFramework.UserControls.atLabel();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.txtService = new atACCFramework.UserControls.TextBoxExt();
            this.lblProduct = new atACCFramework.UserControls.atLabel();
            this.txtProduct = new atACCFramework.UserControls.TextBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblParty = new atACCFramework.UserControls.atLabel();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.button2 = new System.Windows.Forms.Button();
            this.rbtProduct = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.rbtService = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblRenewedBy);
            this.pnlMain.Controls.Add(this.cmbRenewedBy);
            this.pnlMain.Controls.Add(this.lblServiceGroup);
            this.pnlMain.Controls.Add(this.cmbServiceGroup);
            this.pnlMain.Controls.Add(this.lblService);
            this.pnlMain.Controls.Add(this.lblProductGroup);
            this.pnlMain.Controls.Add(this.cmbProductGroup);
            this.pnlMain.Controls.Add(this.txtService);
            this.pnlMain.Controls.Add(this.lblProduct);
            this.pnlMain.Controls.Add(this.txtProduct);
            this.pnlMain.Controls.Add(this.lblBranch);
            this.pnlMain.Controls.Add(this.cmbBranch);
            this.pnlMain.Controls.Add(this.txtParty);
            this.pnlMain.Controls.Add(this.lblParty);
            this.pnlMain.Controls.Add(this.lblVoucherNo);
            this.pnlMain.Controls.Add(this.txtVoucherNumber);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // lblRenewedBy
            // 
            resources.ApplyResources(this.lblRenewedBy, "lblRenewedBy");
            this.errProvider.SetError(this.lblRenewedBy, resources.GetString("lblRenewedBy.Error"));
            this.errProvider.SetIconAlignment(this.lblRenewedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRenewedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRenewedBy, ((int)(resources.GetObject("lblRenewedBy.IconPadding"))));
            this.lblRenewedBy.Name = "lblRenewedBy";
            this.lblRenewedBy.RequiredField = false;
            // 
            // cmbRenewedBy
            // 
            resources.ApplyResources(this.cmbRenewedBy, "cmbRenewedBy");
            this.cmbRenewedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRenewedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRenewedBy.DropDownHeight = 300;
            this.cmbRenewedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbRenewedBy, resources.GetString("cmbRenewedBy.Error"));
            this.cmbRenewedBy.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbRenewedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbRenewedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbRenewedBy, ((int)(resources.GetObject("cmbRenewedBy.IconPadding"))));
            this.cmbRenewedBy.Name = "cmbRenewedBy";
            // 
            // lblServiceGroup
            // 
            resources.ApplyResources(this.lblServiceGroup, "lblServiceGroup");
            this.errProvider.SetError(this.lblServiceGroup, resources.GetString("lblServiceGroup.Error"));
            this.errProvider.SetIconAlignment(this.lblServiceGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblServiceGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblServiceGroup, ((int)(resources.GetObject("lblServiceGroup.IconPadding"))));
            this.lblServiceGroup.Name = "lblServiceGroup";
            this.lblServiceGroup.RequiredField = false;
            // 
            // cmbServiceGroup
            // 
            resources.ApplyResources(this.cmbServiceGroup, "cmbServiceGroup");
            this.cmbServiceGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbServiceGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbServiceGroup.DropDownHeight = 300;
            this.cmbServiceGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbServiceGroup, resources.GetString("cmbServiceGroup.Error"));
            this.cmbServiceGroup.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbServiceGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbServiceGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbServiceGroup, ((int)(resources.GetObject("cmbServiceGroup.IconPadding"))));
            this.cmbServiceGroup.Name = "cmbServiceGroup";
            // 
            // lblService
            // 
            resources.ApplyResources(this.lblService, "lblService");
            this.errProvider.SetError(this.lblService, resources.GetString("lblService.Error"));
            this.errProvider.SetIconAlignment(this.lblService, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblService.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblService, ((int)(resources.GetObject("lblService.IconPadding"))));
            this.lblService.Name = "lblService";
            this.lblService.RequiredField = false;
            // 
            // lblProductGroup
            // 
            resources.ApplyResources(this.lblProductGroup, "lblProductGroup");
            this.errProvider.SetError(this.lblProductGroup, resources.GetString("lblProductGroup.Error"));
            this.errProvider.SetIconAlignment(this.lblProductGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblProductGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblProductGroup, ((int)(resources.GetObject("lblProductGroup.IconPadding"))));
            this.lblProductGroup.Name = "lblProductGroup";
            this.lblProductGroup.RequiredField = false;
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
            // txtService
            // 
            resources.ApplyResources(this.txtService, "txtService");
            this.txtService.BackColor = System.Drawing.SystemColors.Window;
            this.txtService.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtService, resources.GetString("txtService.Error"));
            this.txtService.Format = null;
            this.errProvider.SetIconAlignment(this.txtService, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtService.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtService, ((int)(resources.GetObject("txtService.IconPadding"))));
            this.txtService.isAllowNegative = false;
            this.txtService.isAllowSpecialChar = false;
            this.txtService.isNumbersOnly = false;
            this.txtService.isNumeric = false;
            this.txtService.isTouchable = false;
            this.txtService.Name = "txtService";
            this.txtService.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtService.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtService_KeyPress);
            // 
            // lblProduct
            // 
            resources.ApplyResources(this.lblProduct, "lblProduct");
            this.errProvider.SetError(this.lblProduct, resources.GetString("lblProduct.Error"));
            this.errProvider.SetIconAlignment(this.lblProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblProduct, ((int)(resources.GetObject("lblProduct.IconPadding"))));
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.RequiredField = false;
            // 
            // txtProduct
            // 
            resources.ApplyResources(this.txtProduct, "txtProduct");
            this.txtProduct.BackColor = System.Drawing.SystemColors.Window;
            this.txtProduct.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtProduct, resources.GetString("txtProduct.Error"));
            this.txtProduct.Format = null;
            this.errProvider.SetIconAlignment(this.txtProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtProduct, ((int)(resources.GetObject("txtProduct.IconPadding"))));
            this.txtProduct.isAllowNegative = false;
            this.txtProduct.isAllowSpecialChar = false;
            this.txtProduct.isNumbersOnly = false;
            this.txtProduct.isNumeric = false;
            this.txtProduct.isTouchable = false;
            this.txtProduct.Name = "txtProduct";
            this.txtProduct.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProduct.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProduct_KeyPress);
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
            this.pnlFormatslist.Controls.Add(this.rbtAll);
            this.pnlFormatslist.Controls.Add(this.lblSearchBy);
            this.pnlFormatslist.Controls.Add(this.button2);
            this.pnlFormatslist.Controls.Add(this.rbtProduct);
            this.pnlFormatslist.Controls.Add(this.button1);
            this.pnlFormatslist.Controls.Add(this.rbtService);
            this.errProvider.SetError(this.pnlFormatslist, resources.GetString("pnlFormatslist.Error"));
            this.errProvider.SetIconAlignment(this.pnlFormatslist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlFormatslist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlFormatslist, ((int)(resources.GetObject("pnlFormatslist.IconPadding"))));
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.errProvider.SetError(this.rbtAll, resources.GetString("rbtAll.Error"));
            this.errProvider.SetIconAlignment(this.rbtAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAll, ((int)(resources.GetObject("rbtAll.IconPadding"))));
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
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
            // rbtProduct
            // 
            resources.ApplyResources(this.rbtProduct, "rbtProduct");
            this.errProvider.SetError(this.rbtProduct, resources.GetString("rbtProduct.Error"));
            this.errProvider.SetIconAlignment(this.rbtProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtProduct, ((int)(resources.GetObject("rbtProduct.IconPadding"))));
            this.rbtProduct.Name = "rbtProduct";
            this.rbtProduct.UseVisualStyleBackColor = true;
            this.rbtProduct.CheckedChanged += new System.EventHandler(this.rbtProduct_CheckedChanged);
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
            // rbtService
            // 
            resources.ApplyResources(this.rbtService, "rbtService");
            this.errProvider.SetError(this.rbtService, resources.GetString("rbtService.Error"));
            this.errProvider.SetIconAlignment(this.rbtService, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtService.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtService, ((int)(resources.GetObject("rbtService.IconPadding"))));
            this.rbtService.Name = "rbtService";
            this.rbtService.UseVisualStyleBackColor = true;
            this.rbtService.CheckedChanged += new System.EventHandler(this.rbtService_CheckedChanged);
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
            // frmWarrantyRenewalReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmWarrantyRenewalReport";
            this.atPreviewClick += new atACC.CRM.UI.PreviewClickEventHandler(this.frmWarrantyRenewalReport_atPreviewClick);
            this.atDesignClick += new atACC.CRM.UI.DesignClickEventHandler(this.frmWarrantyRenewalReport_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmWarrantyRenewalReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmWarrantyRenewalReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblServiceGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbServiceGroup;
        private atACCFramework.UserControls.atLabel lblService;
        private atACCFramework.UserControls.atLabel lblProductGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbProductGroup;
        private atACCFramework.UserControls.TextBoxExt txtService;
        private atACCFramework.UserControls.atLabel lblProduct;
        private atACCFramework.UserControls.TextBoxExt txtProduct;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private atACCFramework.UserControls.atLabel lblParty;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNumber;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button button2;
        private atACCFramework.UserControls.atRadioButton rbtProduct;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atRadioButton rbtService;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel lblRenewedBy;
        private atACCFramework.UserControls.ComboBoxExt cmbRenewedBy;
    }
}