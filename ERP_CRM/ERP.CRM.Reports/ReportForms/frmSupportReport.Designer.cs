namespace atACC.CRM.Reports
{
    partial class frmSupportReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSupportReport));
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlReferenceBy = new atACCFramework.UserControls.atPanel();
            this.lblTo = new atACCFramework.UserControls.atLabel();
            this.lblFrom = new atACCFramework.UserControls.atLabel();
            this.txtTo = new atACCFramework.UserControls.TextBoxExt();
            this.txtFrom = new atACCFramework.UserControls.TextBoxExt();
            this.lblDaysTaken = new atACCFramework.UserControls.atLabel();
            this.button5 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.pnlCustomer = new atACCFramework.UserControls.atPanel();
            this.rbtAllPayType = new atACCFramework.UserControls.atRadioButton();
            this.rbtPayment = new atACCFramework.UserControls.atRadioButton();
            this.button4 = new System.Windows.Forms.Button();
            this.rbtNoPayment = new atACCFramework.UserControls.atRadioButton();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.button2 = new System.Windows.Forms.Button();
            this.rbtRegisteredDate = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.rbtVoucherDate = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblProductGroup = new atACCFramework.UserControls.atLabel();
            this.txtProduct = new atACCFramework.UserControls.TextBoxExt();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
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
            this.lblPotential = new atACCFramework.UserControls.atLabel();
            this.cmbPotential = new atACCFramework.UserControls.ComboBoxExt();
            this.lblResponse = new atACCFramework.UserControls.atLabel();
            this.cmbResponse = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSupportMode = new atACCFramework.UserControls.atLabel();
            this.cmbSupportMode = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSupportStage = new atACCFramework.UserControls.atLabel();
            this.cmbSupportStage = new atACCFramework.UserControls.ComboBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlReferenceBy.SuspendLayout();
            this.pnlCustomer.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
            this.pnlMain.SuspendLayout();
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
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlReferenceBy);
            this.pnlOptionalBar.Controls.Add(this.pnlCustomer);
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlReferenceBy
            // 
            this.pnlReferenceBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlReferenceBy.Controls.Add(this.lblTo);
            this.pnlReferenceBy.Controls.Add(this.lblFrom);
            this.pnlReferenceBy.Controls.Add(this.txtTo);
            this.pnlReferenceBy.Controls.Add(this.txtFrom);
            this.pnlReferenceBy.Controls.Add(this.lblDaysTaken);
            this.pnlReferenceBy.Controls.Add(this.button5);
            this.pnlReferenceBy.Controls.Add(this.button3);
            resources.ApplyResources(this.pnlReferenceBy, "pnlReferenceBy");
            this.pnlReferenceBy.Name = "pnlReferenceBy";
            // 
            // lblTo
            // 
            resources.ApplyResources(this.lblTo, "lblTo");
            this.lblTo.Name = "lblTo";
            this.lblTo.RequiredField = false;
            // 
            // lblFrom
            // 
            resources.ApplyResources(this.lblFrom, "lblFrom");
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.RequiredField = false;
            // 
            // txtTo
            // 
            this.txtTo.BackColor = System.Drawing.SystemColors.Window;
            this.txtTo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTo.Format = null;
            this.txtTo.isAllowNegative = false;
            this.txtTo.isAllowSpecialChar = false;
            this.txtTo.isNumbersOnly = true;
            this.txtTo.isNumeric = true;
            this.txtTo.isTouchable = false;
            resources.ApplyResources(this.txtTo, "txtTo");
            this.txtTo.Name = "txtTo";
            this.txtTo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtFrom
            // 
            this.txtFrom.BackColor = System.Drawing.SystemColors.Window;
            this.txtFrom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFrom.Format = null;
            this.txtFrom.isAllowNegative = false;
            this.txtFrom.isAllowSpecialChar = false;
            this.txtFrom.isNumbersOnly = true;
            this.txtFrom.isNumeric = true;
            this.txtFrom.isTouchable = false;
            resources.ApplyResources(this.txtFrom, "txtFrom");
            this.txtFrom.Name = "txtFrom";
            this.txtFrom.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblDaysTaken
            // 
            resources.ApplyResources(this.lblDaysTaken, "lblDaysTaken");
            this.lblDaysTaken.Name = "lblDaysTaken";
            this.lblDaysTaken.RequiredField = false;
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
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.LightGray;
            this.button3.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button3, "button3");
            this.button3.Name = "button3";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // pnlCustomer
            // 
            this.pnlCustomer.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCustomer.Controls.Add(this.rbtAllPayType);
            this.pnlCustomer.Controls.Add(this.rbtPayment);
            this.pnlCustomer.Controls.Add(this.button4);
            this.pnlCustomer.Controls.Add(this.rbtNoPayment);
            resources.ApplyResources(this.pnlCustomer, "pnlCustomer");
            this.pnlCustomer.Name = "pnlCustomer";
            // 
            // rbtAllPayType
            // 
            resources.ApplyResources(this.rbtAllPayType, "rbtAllPayType");
            this.rbtAllPayType.Checked = true;
            this.rbtAllPayType.Name = "rbtAllPayType";
            this.rbtAllPayType.TabStop = true;
            this.rbtAllPayType.UseVisualStyleBackColor = true;
            // 
            // rbtPayment
            // 
            resources.ApplyResources(this.rbtPayment, "rbtPayment");
            this.rbtPayment.Name = "rbtPayment";
            this.rbtPayment.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.LightGray;
            this.button4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button4, "button4");
            this.button4.Name = "button4";
            this.button4.UseVisualStyleBackColor = false;
            // 
            // rbtNoPayment
            // 
            resources.ApplyResources(this.rbtNoPayment, "rbtNoPayment");
            this.rbtNoPayment.Name = "rbtNoPayment";
            this.rbtNoPayment.UseVisualStyleBackColor = true;
            // 
            // pnlFormatslist
            // 
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.lblSearchBy);
            this.pnlFormatslist.Controls.Add(this.button2);
            this.pnlFormatslist.Controls.Add(this.rbtRegisteredDate);
            this.pnlFormatslist.Controls.Add(this.button1);
            this.pnlFormatslist.Controls.Add(this.rbtVoucherDate);
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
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
            // rbtRegisteredDate
            // 
            resources.ApplyResources(this.rbtRegisteredDate, "rbtRegisteredDate");
            this.rbtRegisteredDate.Checked = true;
            this.rbtRegisteredDate.Name = "rbtRegisteredDate";
            this.rbtRegisteredDate.TabStop = true;
            this.rbtRegisteredDate.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // rbtVoucherDate
            // 
            resources.ApplyResources(this.rbtVoucherDate, "rbtVoucherDate");
            this.rbtVoucherDate.Name = "rbtVoucherDate";
            this.rbtVoucherDate.UseVisualStyleBackColor = true;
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.cmbProductGroup);
            this.pnlMain.Controls.Add(this.lblProductGroup);
            this.pnlMain.Controls.Add(this.txtProduct);
            this.pnlMain.Controls.Add(this.lblProductName);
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
            this.pnlMain.Controls.Add(this.lblPotential);
            this.pnlMain.Controls.Add(this.cmbPotential);
            this.pnlMain.Controls.Add(this.lblResponse);
            this.pnlMain.Controls.Add(this.cmbResponse);
            this.pnlMain.Controls.Add(this.lblSupportMode);
            this.pnlMain.Controls.Add(this.cmbSupportMode);
            this.pnlMain.Controls.Add(this.lblSupportStage);
            this.pnlMain.Controls.Add(this.cmbSupportStage);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.pnlMain.Name = "pnlMain";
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
            // lblTypeOfSupport
            // 
            resources.ApplyResources(this.lblTypeOfSupport, "lblTypeOfSupport");
            this.lblTypeOfSupport.Name = "lblTypeOfSupport";
            this.lblTypeOfSupport.RequiredField = false;
            // 
            // cmbTypeOfSupport
            // 
            this.cmbTypeOfSupport.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTypeOfSupport.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTypeOfSupport.DropDownHeight = 300;
            this.cmbTypeOfSupport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbTypeOfSupport, "cmbTypeOfSupport");
            this.cmbTypeOfSupport.FormattingEnabled = true;
            this.cmbTypeOfSupport.Name = "cmbTypeOfSupport";
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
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
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Name = "cmbBranch";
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
            // lblParty
            // 
            resources.ApplyResources(this.lblParty, "lblParty");
            this.lblParty.Name = "lblParty";
            this.lblParty.RequiredField = false;
            // 
            // lblHandledOrClosedBy
            // 
            resources.ApplyResources(this.lblHandledOrClosedBy, "lblHandledOrClosedBy");
            this.lblHandledOrClosedBy.Name = "lblHandledOrClosedBy";
            this.lblHandledOrClosedBy.RequiredField = false;
            // 
            // cmbHandledOrClosedBy
            // 
            this.cmbHandledOrClosedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbHandledOrClosedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbHandledOrClosedBy.DropDownHeight = 300;
            this.cmbHandledOrClosedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbHandledOrClosedBy, "cmbHandledOrClosedBy");
            this.cmbHandledOrClosedBy.FormattingEnabled = true;
            this.cmbHandledOrClosedBy.Name = "cmbHandledOrClosedBy";
            // 
            // lblRegisteredBy
            // 
            resources.ApplyResources(this.lblRegisteredBy, "lblRegisteredBy");
            this.lblRegisteredBy.Name = "lblRegisteredBy";
            this.lblRegisteredBy.RequiredField = false;
            // 
            // cmbRegisteredBy
            // 
            this.cmbRegisteredBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRegisteredBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRegisteredBy.DropDownHeight = 300;
            this.cmbRegisteredBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbRegisteredBy, "cmbRegisteredBy");
            this.cmbRegisteredBy.FormattingEnabled = true;
            this.cmbRegisteredBy.Name = "cmbRegisteredBy";
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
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
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // cmbStatus
            // 
            this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStatus.DropDownHeight = 300;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbStatus, "cmbStatus");
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Name = "cmbStatus";
            // 
            // lblPotential
            // 
            resources.ApplyResources(this.lblPotential, "lblPotential");
            this.lblPotential.Name = "lblPotential";
            this.lblPotential.RequiredField = false;
            // 
            // cmbPotential
            // 
            this.cmbPotential.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPotential.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPotential.DropDownHeight = 300;
            this.cmbPotential.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbPotential, "cmbPotential");
            this.cmbPotential.FormattingEnabled = true;
            this.cmbPotential.Name = "cmbPotential";
            // 
            // lblResponse
            // 
            resources.ApplyResources(this.lblResponse, "lblResponse");
            this.lblResponse.Name = "lblResponse";
            this.lblResponse.RequiredField = false;
            // 
            // cmbResponse
            // 
            this.cmbResponse.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbResponse.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbResponse.DropDownHeight = 300;
            this.cmbResponse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbResponse, "cmbResponse");
            this.cmbResponse.FormattingEnabled = true;
            this.cmbResponse.Name = "cmbResponse";
            // 
            // lblSupportMode
            // 
            resources.ApplyResources(this.lblSupportMode, "lblSupportMode");
            this.lblSupportMode.Name = "lblSupportMode";
            this.lblSupportMode.RequiredField = false;
            // 
            // cmbSupportMode
            // 
            this.cmbSupportMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSupportMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSupportMode.DropDownHeight = 300;
            this.cmbSupportMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbSupportMode, "cmbSupportMode");
            this.cmbSupportMode.FormattingEnabled = true;
            this.cmbSupportMode.Name = "cmbSupportMode";
            // 
            // lblSupportStage
            // 
            resources.ApplyResources(this.lblSupportStage, "lblSupportStage");
            this.lblSupportStage.Name = "lblSupportStage";
            this.lblSupportStage.RequiredField = false;
            // 
            // cmbSupportStage
            // 
            this.cmbSupportStage.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSupportStage.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSupportStage.DropDownHeight = 300;
            this.cmbSupportStage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbSupportStage, "cmbSupportStage");
            this.cmbSupportStage.FormattingEnabled = true;
            this.cmbSupportStage.Name = "cmbSupportStage";
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
            // 
            // frmSupportReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmSupportReport";
            this.atPreviewClick += new atACC.CRM.UI.PreviewClickEventHandler(this.frmSupportReport_atPreviewClick);
            this.atDesignClick += new atACC.CRM.UI.DesignClickEventHandler(this.frmSupportReport_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmSupportReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmSupportReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlReferenceBy.ResumeLayout(false);
            this.pnlReferenceBy.PerformLayout();
            this.pnlCustomer.ResumeLayout(false);
            this.pnlCustomer.PerformLayout();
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
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblPotential;
        private atACCFramework.UserControls.ComboBoxExt cmbPotential;
        private atACCFramework.UserControls.atLabel lblResponse;
        private atACCFramework.UserControls.ComboBoxExt cmbResponse;
        private atACCFramework.UserControls.atLabel lblSupportMode;
        private atACCFramework.UserControls.ComboBoxExt cmbSupportMode;
        private atACCFramework.UserControls.atLabel lblSupportStage;
        private atACCFramework.UserControls.ComboBoxExt cmbSupportStage;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atLabel lblTypeOfSupport;
        private atACCFramework.UserControls.ComboBoxExt cmbTypeOfSupport;
        private atACCFramework.UserControls.atPanel pnlCustomer;
        private atACCFramework.UserControls.atRadioButton rbtAllPayType;
        private atACCFramework.UserControls.atRadioButton rbtPayment;
        private System.Windows.Forms.Button button4;
        private atACCFramework.UserControls.atRadioButton rbtNoPayment;
        private atACCFramework.UserControls.atPanel pnlReferenceBy;
        private atACCFramework.UserControls.atLabel lblTo;
        private atACCFramework.UserControls.atLabel lblFrom;
        private atACCFramework.UserControls.TextBoxExt txtTo;
        private atACCFramework.UserControls.TextBoxExt txtFrom;
        private atACCFramework.UserControls.atLabel lblDaysTaken;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button3;
        private atACCFramework.UserControls.ComboBoxExt cmbProductGroup;
        private atACCFramework.UserControls.atLabel lblProductGroup;
        private atACCFramework.UserControls.TextBoxExt txtProduct;
        private atACCFramework.UserControls.atLabel lblProductName;
    }
}