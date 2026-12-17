namespace atACC.CRM.Reports
{
    partial class frmSalesInvoiceReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSalesInvoiceReport));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.rbtAllType = new atACCFramework.UserControls.atRadioButton();
            this.rbtSales = new atACCFramework.UserControls.atRadioButton();
            this.button6 = new System.Windows.Forms.Button();
            this.rbtServiceSales = new atACCFramework.UserControls.atRadioButton();
            this.pnlReferenceBy = new atACCFramework.UserControls.atPanel();
            this.rbtAllReference = new atACCFramework.UserControls.atRadioButton();
            this.lblReferenceBy = new atACCFramework.UserControls.atLabel();
            this.button5 = new System.Windows.Forms.Button();
            this.rbtAgent = new atACCFramework.UserControls.atRadioButton();
            this.button3 = new System.Windows.Forms.Button();
            this.rbtParty = new atACCFramework.UserControls.atRadioButton();
            this.pnlCustomer = new atACCFramework.UserControls.atPanel();
            this.rbtAllCustomers = new atACCFramework.UserControls.atRadioButton();
            this.rbtNewCustomer = new atACCFramework.UserControls.atRadioButton();
            this.button4 = new System.Windows.Forms.Button();
            this.rbtExistingCustomer = new atACCFramework.UserControls.atRadioButton();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.button2 = new System.Windows.Forms.Button();
            this.rbtSummary = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.rbtDetail = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.pnlSummary = new atACCFramework.UserControls.atPanel();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbEmployee = new atACCFramework.UserControls.ComboBoxExt();
            this.txtDealName = new atACCFramework.UserControls.TextBoxExt();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.cmbDealSource = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDealSource = new atACCFramework.UserControls.atLabel();
            this.cmbDealMode = new atACCFramework.UserControls.ComboBoxExt();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.lblDealMode = new atACCFramework.UserControls.atLabel();
            this.cmbIndustryType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblReferenceParty = new atACCFramework.UserControls.atLabel();
            this.lblIndustryType = new atACCFramework.UserControls.atLabel();
            this.txtReferenceParty = new atACCFramework.UserControls.TextBoxExt();
            this.txtVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblAgent = new atACCFramework.UserControls.atLabel();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.cmbAgent = new atACCFramework.UserControls.ComboBoxExt();
            this.lblParty = new atACCFramework.UserControls.atLabel();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.txtProduct = new atACCFramework.UserControls.TextBoxExt();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblProductGroup = new atACCFramework.UserControls.atLabel();
            this.pnlDetailSection = new atACCFramework.UserControls.atPanel();
            this.lblServiceGroup = new atACCFramework.UserControls.atLabel();
            this.lblService = new atACCFramework.UserControls.atLabel();
            this.cmbServiceGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.txtService = new atACCFramework.UserControls.TextBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.atPanel1.SuspendLayout();
            this.pnlReferenceBy.SuspendLayout();
            this.pnlCustomer.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlSummary.SuspendLayout();
            this.pnlDetailSection.SuspendLayout();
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
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.atPanel1);
            this.pnlOptionalBar.Controls.Add(this.pnlReferenceBy);
            this.pnlOptionalBar.Controls.Add(this.pnlCustomer);
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.rbtAllType);
            this.atPanel1.Controls.Add(this.rbtSales);
            this.atPanel1.Controls.Add(this.button6);
            this.atPanel1.Controls.Add(this.rbtServiceSales);
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.Name = "atPanel1";
            // 
            // rbtAllType
            // 
            resources.ApplyResources(this.rbtAllType, "rbtAllType");
            this.rbtAllType.Checked = true;
            this.rbtAllType.Name = "rbtAllType";
            this.rbtAllType.TabStop = true;
            this.rbtAllType.UseVisualStyleBackColor = true;
            this.rbtAllType.CheckedChanged += new System.EventHandler(this.rbtAllType_CheckedChanged);
            // 
            // rbtSales
            // 
            resources.ApplyResources(this.rbtSales, "rbtSales");
            this.rbtSales.Name = "rbtSales";
            this.rbtSales.UseVisualStyleBackColor = true;
            this.rbtSales.CheckedChanged += new System.EventHandler(this.rbtSales_CheckedChanged);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.LightGray;
            this.button6.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button6, "button6");
            this.button6.Name = "button6";
            this.button6.UseVisualStyleBackColor = false;
            // 
            // rbtServiceSales
            // 
            resources.ApplyResources(this.rbtServiceSales, "rbtServiceSales");
            this.rbtServiceSales.Name = "rbtServiceSales";
            this.rbtServiceSales.UseVisualStyleBackColor = true;
            this.rbtServiceSales.CheckedChanged += new System.EventHandler(this.rbtServiceSales_CheckedChanged);
            // 
            // pnlReferenceBy
            // 
            this.pnlReferenceBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlReferenceBy.Controls.Add(this.rbtAllReference);
            this.pnlReferenceBy.Controls.Add(this.lblReferenceBy);
            this.pnlReferenceBy.Controls.Add(this.button5);
            this.pnlReferenceBy.Controls.Add(this.rbtAgent);
            this.pnlReferenceBy.Controls.Add(this.button3);
            this.pnlReferenceBy.Controls.Add(this.rbtParty);
            resources.ApplyResources(this.pnlReferenceBy, "pnlReferenceBy");
            this.pnlReferenceBy.Name = "pnlReferenceBy";
            // 
            // rbtAllReference
            // 
            resources.ApplyResources(this.rbtAllReference, "rbtAllReference");
            this.rbtAllReference.Checked = true;
            this.rbtAllReference.Name = "rbtAllReference";
            this.rbtAllReference.TabStop = true;
            this.rbtAllReference.UseVisualStyleBackColor = true;
            this.rbtAllReference.CheckedChanged += new System.EventHandler(this.radAllReference_CheckedChanged);
            // 
            // lblReferenceBy
            // 
            resources.ApplyResources(this.lblReferenceBy, "lblReferenceBy");
            this.lblReferenceBy.Name = "lblReferenceBy";
            this.lblReferenceBy.RequiredField = false;
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.LightGray;
            this.button5.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.button5.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button5, "button5");
            this.button5.Name = "button5";
            this.button5.UseVisualStyleBackColor = false;
            // 
            // rbtAgent
            // 
            resources.ApplyResources(this.rbtAgent, "rbtAgent");
            this.rbtAgent.Name = "rbtAgent";
            this.rbtAgent.UseVisualStyleBackColor = true;
            this.rbtAgent.CheckedChanged += new System.EventHandler(this.rbtAgent_CheckedChanged);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.LightGray;
            this.button3.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button3, "button3");
            this.button3.Name = "button3";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // rbtParty
            // 
            resources.ApplyResources(this.rbtParty, "rbtParty");
            this.rbtParty.Name = "rbtParty";
            this.rbtParty.UseVisualStyleBackColor = true;
            this.rbtParty.CheckedChanged += new System.EventHandler(this.rbtParty_CheckedChanged);
            // 
            // pnlCustomer
            // 
            this.pnlCustomer.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCustomer.Controls.Add(this.rbtAllCustomers);
            this.pnlCustomer.Controls.Add(this.rbtNewCustomer);
            this.pnlCustomer.Controls.Add(this.button4);
            this.pnlCustomer.Controls.Add(this.rbtExistingCustomer);
            resources.ApplyResources(this.pnlCustomer, "pnlCustomer");
            this.pnlCustomer.Name = "pnlCustomer";
            // 
            // rbtAllCustomers
            // 
            resources.ApplyResources(this.rbtAllCustomers, "rbtAllCustomers");
            this.rbtAllCustomers.Checked = true;
            this.rbtAllCustomers.Name = "rbtAllCustomers";
            this.rbtAllCustomers.TabStop = true;
            this.rbtAllCustomers.UseVisualStyleBackColor = true;
            this.rbtAllCustomers.CheckedChanged += new System.EventHandler(this.rbtAllCustomers_CheckedChanged);
            // 
            // rbtNewCustomer
            // 
            resources.ApplyResources(this.rbtNewCustomer, "rbtNewCustomer");
            this.rbtNewCustomer.Name = "rbtNewCustomer";
            this.rbtNewCustomer.UseVisualStyleBackColor = true;
            this.rbtNewCustomer.CheckedChanged += new System.EventHandler(this.rbtNewCustomer_CheckedChanged);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.LightGray;
            this.button4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button4, "button4");
            this.button4.Name = "button4";
            this.button4.UseVisualStyleBackColor = false;
            // 
            // rbtExistingCustomer
            // 
            resources.ApplyResources(this.rbtExistingCustomer, "rbtExistingCustomer");
            this.rbtExistingCustomer.Name = "rbtExistingCustomer";
            this.rbtExistingCustomer.UseVisualStyleBackColor = true;
            this.rbtExistingCustomer.CheckedChanged += new System.EventHandler(this.rbtExistingCustomer_CheckedChanged);
            // 
            // pnlFormatslist
            // 
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.lblReportFormat);
            this.pnlFormatslist.Controls.Add(this.button2);
            this.pnlFormatslist.Controls.Add(this.rbtSummary);
            this.pnlFormatslist.Controls.Add(this.button1);
            this.pnlFormatslist.Controls.Add(this.rbtDetail);
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LightGray;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.button2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button2, "button2");
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // rbtSummary
            // 
            resources.ApplyResources(this.rbtSummary, "rbtSummary");
            this.rbtSummary.Checked = true;
            this.rbtSummary.Name = "rbtSummary";
            this.rbtSummary.TabStop = true;
            this.rbtSummary.UseVisualStyleBackColor = true;
            this.rbtSummary.CheckedChanged += new System.EventHandler(this.rbtSummary_CheckedChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // rbtDetail
            // 
            resources.ApplyResources(this.rbtDetail, "rbtDetail");
            this.rbtDetail.Name = "rbtDetail";
            this.rbtDetail.UseVisualStyleBackColor = true;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.pnlSummary);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Name = "pnlMain";
            // 
            // pnlSummary
            // 
            this.pnlSummary.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSummary.Controls.Add(this.lblBranch);
            this.pnlSummary.Controls.Add(this.cmbBranch);
            this.pnlSummary.Controls.Add(this.cmbEmployee);
            this.pnlSummary.Controls.Add(this.txtDealName);
            this.pnlSummary.Controls.Add(this.lblName);
            this.pnlSummary.Controls.Add(this.cmbDealSource);
            this.pnlSummary.Controls.Add(this.lblDealSource);
            this.pnlSummary.Controls.Add(this.cmbDealMode);
            this.pnlSummary.Controls.Add(this.lblEmployee);
            this.pnlSummary.Controls.Add(this.lblDealMode);
            this.pnlSummary.Controls.Add(this.cmbIndustryType);
            this.pnlSummary.Controls.Add(this.lblReferenceParty);
            this.pnlSummary.Controls.Add(this.lblIndustryType);
            this.pnlSummary.Controls.Add(this.txtReferenceParty);
            this.pnlSummary.Controls.Add(this.txtVoucherNumber);
            this.pnlSummary.Controls.Add(this.lblAgent);
            this.pnlSummary.Controls.Add(this.lblVoucherNo);
            this.pnlSummary.Controls.Add(this.cmbAgent);
            this.pnlSummary.Controls.Add(this.lblParty);
            this.pnlSummary.Controls.Add(this.txtParty);
            resources.ApplyResources(this.pnlSummary, "pnlSummary");
            this.pnlSummary.Name = "pnlSummary";
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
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
            // cmbEmployee
            // 
            this.cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployee.DropDownHeight = 300;
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbEmployee, "cmbEmployee");
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Name = "cmbEmployee";
            // 
            // txtDealName
            // 
            this.txtDealName.BackColor = System.Drawing.SystemColors.Window;
            this.txtDealName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDealName.Format = null;
            this.txtDealName.isAllowNegative = false;
            this.txtDealName.isAllowSpecialChar = false;
            this.txtDealName.isNumbersOnly = false;
            this.txtDealName.isNumeric = false;
            this.txtDealName.isTouchable = false;
            resources.ApplyResources(this.txtDealName, "txtDealName");
            this.txtDealName.Name = "txtDealName";
            this.txtDealName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
            // 
            // cmbDealSource
            // 
            this.cmbDealSource.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDealSource.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDealSource.DropDownHeight = 300;
            this.cmbDealSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbDealSource, "cmbDealSource");
            this.cmbDealSource.FormattingEnabled = true;
            this.cmbDealSource.Name = "cmbDealSource";
            // 
            // lblDealSource
            // 
            resources.ApplyResources(this.lblDealSource, "lblDealSource");
            this.lblDealSource.Name = "lblDealSource";
            this.lblDealSource.RequiredField = false;
            // 
            // cmbDealMode
            // 
            this.cmbDealMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDealMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDealMode.DropDownHeight = 300;
            this.cmbDealMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbDealMode, "cmbDealMode");
            this.cmbDealMode.FormattingEnabled = true;
            this.cmbDealMode.Name = "cmbDealMode";
            // 
            // lblEmployee
            // 
            resources.ApplyResources(this.lblEmployee, "lblEmployee");
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.RequiredField = false;
            // 
            // lblDealMode
            // 
            resources.ApplyResources(this.lblDealMode, "lblDealMode");
            this.lblDealMode.Name = "lblDealMode";
            this.lblDealMode.RequiredField = false;
            // 
            // cmbIndustryType
            // 
            this.cmbIndustryType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbIndustryType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbIndustryType.DropDownHeight = 300;
            this.cmbIndustryType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbIndustryType, "cmbIndustryType");
            this.cmbIndustryType.FormattingEnabled = true;
            this.cmbIndustryType.Name = "cmbIndustryType";
            // 
            // lblReferenceParty
            // 
            resources.ApplyResources(this.lblReferenceParty, "lblReferenceParty");
            this.lblReferenceParty.Name = "lblReferenceParty";
            this.lblReferenceParty.RequiredField = false;
            // 
            // lblIndustryType
            // 
            resources.ApplyResources(this.lblIndustryType, "lblIndustryType");
            this.lblIndustryType.Name = "lblIndustryType";
            this.lblIndustryType.RequiredField = false;
            // 
            // txtReferenceParty
            // 
            this.txtReferenceParty.BackColor = System.Drawing.SystemColors.Window;
            this.txtReferenceParty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReferenceParty.Format = null;
            this.txtReferenceParty.isAllowNegative = false;
            this.txtReferenceParty.isAllowSpecialChar = false;
            this.txtReferenceParty.isNumbersOnly = false;
            this.txtReferenceParty.isNumeric = false;
            this.txtReferenceParty.isTouchable = false;
            resources.ApplyResources(this.txtReferenceParty, "txtReferenceParty");
            this.txtReferenceParty.Name = "txtReferenceParty";
            this.txtReferenceParty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtReferenceParty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtReferenceParty_KeyPress);
            // 
            // txtVoucherNumber
            // 
            this.txtVoucherNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVoucherNumber.Format = null;
            this.txtVoucherNumber.isAllowNegative = false;
            this.txtVoucherNumber.isAllowSpecialChar = false;
            this.txtVoucherNumber.isNumbersOnly = false;
            this.txtVoucherNumber.isNumeric = false;
            this.txtVoucherNumber.isTouchable = false;
            resources.ApplyResources(this.txtVoucherNumber, "txtVoucherNumber");
            this.txtVoucherNumber.Name = "txtVoucherNumber";
            this.txtVoucherNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAgent
            // 
            resources.ApplyResources(this.lblAgent, "lblAgent");
            this.lblAgent.Name = "lblAgent";
            this.lblAgent.RequiredField = false;
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // cmbAgent
            // 
            this.cmbAgent.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAgent.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAgent.DropDownHeight = 300;
            this.cmbAgent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbAgent, "cmbAgent");
            this.cmbAgent.FormattingEnabled = true;
            this.cmbAgent.Name = "cmbAgent";
            // 
            // lblParty
            // 
            resources.ApplyResources(this.lblParty, "lblParty");
            this.lblParty.Name = "lblParty";
            this.lblParty.RequiredField = false;
            // 
            // txtParty
            // 
            this.txtParty.BackColor = System.Drawing.SystemColors.Window;
            this.txtParty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtParty.Format = null;
            this.txtParty.isAllowNegative = false;
            this.txtParty.isAllowSpecialChar = false;
            this.txtParty.isNumbersOnly = false;
            this.txtParty.isNumeric = false;
            this.txtParty.isTouchable = false;
            resources.ApplyResources(this.txtParty, "txtParty");
            this.txtParty.Name = "txtParty";
            this.txtParty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtParty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtParty_KeyPress);
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
            // 
            // txtProduct
            // 
            this.txtProduct.BackColor = System.Drawing.SystemColors.Window;
            this.txtProduct.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProduct.Format = null;
            this.txtProduct.isAllowNegative = false;
            this.txtProduct.isAllowSpecialChar = false;
            this.txtProduct.isNumbersOnly = false;
            this.txtProduct.isNumeric = false;
            this.txtProduct.isTouchable = false;
            resources.ApplyResources(this.txtProduct, "txtProduct");
            this.txtProduct.Name = "txtProduct";
            this.txtProduct.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProduct.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProduct_KeyPress);
            // 
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            // 
            // cmbProductGroup
            // 
            this.cmbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProductGroup.DropDownHeight = 300;
            this.cmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbProductGroup, "cmbProductGroup");
            this.cmbProductGroup.FormattingEnabled = true;
            this.cmbProductGroup.Name = "cmbProductGroup";
            // 
            // lblProductGroup
            // 
            resources.ApplyResources(this.lblProductGroup, "lblProductGroup");
            this.lblProductGroup.Name = "lblProductGroup";
            this.lblProductGroup.RequiredField = false;
            // 
            // pnlDetailSection
            // 
            this.pnlDetailSection.BackColor = System.Drawing.SystemColors.Window;
            this.pnlDetailSection.Controls.Add(this.lblServiceGroup);
            this.pnlDetailSection.Controls.Add(this.lblService);
            this.pnlDetailSection.Controls.Add(this.cmbServiceGroup);
            this.pnlDetailSection.Controls.Add(this.txtService);
            this.pnlDetailSection.Controls.Add(this.cmbProductGroup);
            this.pnlDetailSection.Controls.Add(this.lblProductGroup);
            this.pnlDetailSection.Controls.Add(this.txtProduct);
            this.pnlDetailSection.Controls.Add(this.lblProductName);
            resources.ApplyResources(this.pnlDetailSection, "pnlDetailSection");
            this.pnlDetailSection.Name = "pnlDetailSection";
            // 
            // lblServiceGroup
            // 
            resources.ApplyResources(this.lblServiceGroup, "lblServiceGroup");
            this.lblServiceGroup.Name = "lblServiceGroup";
            this.lblServiceGroup.RequiredField = false;
            // 
            // lblService
            // 
            resources.ApplyResources(this.lblService, "lblService");
            this.lblService.Name = "lblService";
            this.lblService.RequiredField = false;
            // 
            // cmbServiceGroup
            // 
            this.cmbServiceGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbServiceGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbServiceGroup.DropDownHeight = 300;
            this.cmbServiceGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbServiceGroup, "cmbServiceGroup");
            this.cmbServiceGroup.FormattingEnabled = true;
            this.cmbServiceGroup.Name = "cmbServiceGroup";
            // 
            // txtService
            // 
            this.txtService.BackColor = System.Drawing.SystemColors.Window;
            this.txtService.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtService.Format = null;
            this.txtService.isAllowNegative = false;
            this.txtService.isAllowSpecialChar = false;
            this.txtService.isNumbersOnly = false;
            this.txtService.isNumeric = false;
            this.txtService.isTouchable = false;
            resources.ApplyResources(this.txtService, "txtService");
            this.txtService.Name = "txtService";
            this.txtService.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtService.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtService_KeyPress);
            // 
            // frmSalesInvoiceReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlDetailSection);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmSalesInvoiceReport";
            this.atPreviewClick += new atACC.CRM.UI.PreviewClickEventHandler(this.frmSalesInvoiceReport_atPreviewClick);
            this.atDesignClick += new atACC.CRM.UI.DesignClickEventHandler(this.frmSalesInvoiceReport_atDesignClick);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmSalesInvoiceReport_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmSalesInvoiceReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmSalesInvoiceReport_Load);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlDetailSection, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            this.pnlReferenceBy.ResumeLayout(false);
            this.pnlReferenceBy.PerformLayout();
            this.pnlCustomer.ResumeLayout(false);
            this.pnlCustomer.PerformLayout();
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            this.pnlDetailSection.ResumeLayout(false);
            this.pnlDetailSection.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlReferenceBy;
        private atACCFramework.UserControls.atRadioButton rbtAllReference;
        private atACCFramework.UserControls.atLabel lblReferenceBy;
        private System.Windows.Forms.Button button5;
        private atACCFramework.UserControls.atRadioButton rbtAgent;
        private System.Windows.Forms.Button button3;
        private atACCFramework.UserControls.atRadioButton rbtParty;
        private atACCFramework.UserControls.atPanel pnlCustomer;
        private atACCFramework.UserControls.atRadioButton rbtAllCustomers;
        private atACCFramework.UserControls.atRadioButton rbtNewCustomer;
        private System.Windows.Forms.Button button4;
        private atACCFramework.UserControls.atRadioButton rbtExistingCustomer;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private System.Windows.Forms.Button button2;
        private atACCFramework.UserControls.atRadioButton rbtSummary;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atRadioButton rbtDetail;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private atACCFramework.UserControls.atLabel lblParty;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNumber;
        private atACCFramework.UserControls.atLabel lblIndustryType;
        private atACCFramework.UserControls.ComboBoxExt cmbIndustryType;
        private atACCFramework.UserControls.atLabel lblDealMode;
        private atACCFramework.UserControls.ComboBoxExt cmbDealMode;
        private atACCFramework.UserControls.atLabel lblDealSource;
        private atACCFramework.UserControls.ComboBoxExt cmbDealSource;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.TextBoxExt txtDealName;
        private atACCFramework.UserControls.atLabel lblReferenceParty;
        private atACCFramework.UserControls.TextBoxExt txtReferenceParty;
        private atACCFramework.UserControls.atLabel lblAgent;
        private atACCFramework.UserControls.ComboBoxExt cmbAgent;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atRadioButton rbtAllType;
        private atACCFramework.UserControls.atRadioButton rbtSales;
        private System.Windows.Forms.Button button6;
        private atACCFramework.UserControls.atRadioButton rbtServiceSales;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployee;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.atPanel pnlSummary;
        private atACCFramework.UserControls.TextBoxExt txtProduct;
        private atACCFramework.UserControls.atLabel lblProductName;
        private atACCFramework.UserControls.ComboBoxExt cmbProductGroup;
        private atACCFramework.UserControls.atLabel lblProductGroup;
        private atACCFramework.UserControls.atPanel pnlDetailSection;
        private atACCFramework.UserControls.atLabel lblServiceGroup;
        private atACCFramework.UserControls.atLabel lblService;
        private atACCFramework.UserControls.ComboBoxExt cmbServiceGroup;
        private atACCFramework.UserControls.TextBoxExt txtService;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
    }
}