namespace atACC.ServiceManagement
{
    partial class FrmServiceDepartmentReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmServiceDepartmentReport));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            this.lblDamageType = new atACCFramework.UserControls.atLabel();
            this.lblRepairCondition = new atACCFramework.UserControls.atLabel();
            this.cmbDamageType = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbRepairCondition = new atACCFramework.UserControls.ComboBoxExt();
            this.lblComplaint = new atACCFramework.UserControls.atLabel();
            this.cmbComplaint = new atACCFramework.UserControls.ComboBoxExt();
            this.lblProduct = new atACCFramework.UserControls.atLabel();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblMobile = new atACCFramework.UserControls.atLabel();
            this.txtPhoneNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblCashOrParty = new atACCFramework.UserControls.atLabel();
            this.cmbCashOrParty = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.lblServiceman = new System.Windows.Forms.Label();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.cmbServiceman = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbDepartment = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbJobCard = new atACCFramework.UserControls.ComboBoxExt();
            this.lblJobCard = new atACCFramework.UserControls.atLabel();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.cmbCustomer = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBy = new atACCFramework.UserControls.atPanel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.rbtDetailed = new atACCFramework.UserControls.atRadioButton();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.rbtSummarised = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpCommon.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBy.SuspendLayout();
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
            this.pnlHeader2.Controls.Add(this.lblHead);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpCommon);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpCommon
            // 
            resources.ApplyResources(this.grpCommon, "grpCommon");
            this.grpCommon.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon.Controls.Add(this.lblDamageType);
            this.grpCommon.Controls.Add(this.lblRepairCondition);
            this.grpCommon.Controls.Add(this.cmbDamageType);
            this.grpCommon.Controls.Add(this.cmbRepairCondition);
            this.grpCommon.Controls.Add(this.lblComplaint);
            this.grpCommon.Controls.Add(this.cmbComplaint);
            this.grpCommon.Controls.Add(this.lblProduct);
            this.grpCommon.Controls.Add(this.txtProductName);
            this.grpCommon.Controls.Add(this.lblStatus);
            this.grpCommon.Controls.Add(this.cmbStatus);
            this.grpCommon.Controls.Add(this.lblMobile);
            this.grpCommon.Controls.Add(this.txtPhoneNumber);
            this.grpCommon.Controls.Add(this.lblCashOrParty);
            this.grpCommon.Controls.Add(this.cmbCashOrParty);
            this.grpCommon.Controls.Add(this.lblBranch);
            this.grpCommon.Controls.Add(this.lblServiceman);
            this.grpCommon.Controls.Add(this.cmbBranchName);
            this.grpCommon.Controls.Add(this.lblDepartment);
            this.grpCommon.Controls.Add(this.cmbServiceman);
            this.grpCommon.Controls.Add(this.cmbDepartment);
            this.grpCommon.Controls.Add(this.cmbJobCard);
            this.grpCommon.Controls.Add(this.lblJobCard);
            this.grpCommon.Controls.Add(this.lblCustomer);
            this.grpCommon.Controls.Add(this.cmbCustomer);
            this.errProvider.SetError(this.grpCommon, resources.GetString("grpCommon.Error"));
            this.errProvider.SetIconAlignment(this.grpCommon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpCommon.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpCommon, ((int)(resources.GetObject("grpCommon.IconPadding"))));
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.TabStop = false;
            // 
            // lblDamageType
            // 
            resources.ApplyResources(this.lblDamageType, "lblDamageType");
            this.errProvider.SetError(this.lblDamageType, resources.GetString("lblDamageType.Error"));
            this.errProvider.SetIconAlignment(this.lblDamageType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDamageType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDamageType, ((int)(resources.GetObject("lblDamageType.IconPadding"))));
            this.lblDamageType.Name = "lblDamageType";
            this.lblDamageType.RequiredField = false;
            // 
            // lblRepairCondition
            // 
            resources.ApplyResources(this.lblRepairCondition, "lblRepairCondition");
            this.errProvider.SetError(this.lblRepairCondition, resources.GetString("lblRepairCondition.Error"));
            this.errProvider.SetIconAlignment(this.lblRepairCondition, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRepairCondition.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRepairCondition, ((int)(resources.GetObject("lblRepairCondition.IconPadding"))));
            this.lblRepairCondition.Name = "lblRepairCondition";
            this.lblRepairCondition.RequiredField = false;
            // 
            // cmbDamageType
            // 
            resources.ApplyResources(this.cmbDamageType, "cmbDamageType");
            this.cmbDamageType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDamageType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDamageType.DropDownHeight = 300;
            this.cmbDamageType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbDamageType, resources.GetString("cmbDamageType.Error"));
            this.cmbDamageType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDamageType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDamageType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbDamageType, ((int)(resources.GetObject("cmbDamageType.IconPadding"))));
            this.cmbDamageType.Name = "cmbDamageType";
            // 
            // cmbRepairCondition
            // 
            resources.ApplyResources(this.cmbRepairCondition, "cmbRepairCondition");
            this.cmbRepairCondition.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRepairCondition.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRepairCondition.DropDownHeight = 300;
            this.cmbRepairCondition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbRepairCondition, resources.GetString("cmbRepairCondition.Error"));
            this.cmbRepairCondition.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbRepairCondition, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbRepairCondition.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbRepairCondition, ((int)(resources.GetObject("cmbRepairCondition.IconPadding"))));
            this.cmbRepairCondition.Name = "cmbRepairCondition";
            // 
            // lblComplaint
            // 
            resources.ApplyResources(this.lblComplaint, "lblComplaint");
            this.errProvider.SetError(this.lblComplaint, resources.GetString("lblComplaint.Error"));
            this.errProvider.SetIconAlignment(this.lblComplaint, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblComplaint.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblComplaint, ((int)(resources.GetObject("lblComplaint.IconPadding"))));
            this.lblComplaint.Name = "lblComplaint";
            this.lblComplaint.RequiredField = false;
            // 
            // cmbComplaint
            // 
            resources.ApplyResources(this.cmbComplaint, "cmbComplaint");
            this.cmbComplaint.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbComplaint.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbComplaint.DropDownHeight = 300;
            this.cmbComplaint.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbComplaint, resources.GetString("cmbComplaint.Error"));
            this.cmbComplaint.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbComplaint, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbComplaint.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbComplaint, ((int)(resources.GetObject("cmbComplaint.IconPadding"))));
            this.cmbComplaint.Name = "cmbComplaint";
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
            this.txtProductName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductName_KeyPress);
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.errProvider.SetError(this.lblStatus, resources.GetString("lblStatus.Error"));
            this.errProvider.SetIconAlignment(this.lblStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblStatus, ((int)(resources.GetObject("lblStatus.IconPadding"))));
            this.lblStatus.Name = "lblStatus";
            // 
            // cmbStatus
            // 
            resources.ApplyResources(this.cmbStatus, "cmbStatus");
            this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStatus.BackColor = System.Drawing.SystemColors.Window;
            this.cmbStatus.DropDownHeight = 300;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbStatus, resources.GetString("cmbStatus.Error"));
            this.cmbStatus.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbStatus, ((int)(resources.GetObject("cmbStatus.IconPadding"))));
            this.cmbStatus.Name = "cmbStatus";
            // 
            // lblMobile
            // 
            resources.ApplyResources(this.lblMobile, "lblMobile");
            this.errProvider.SetError(this.lblMobile, resources.GetString("lblMobile.Error"));
            this.errProvider.SetIconAlignment(this.lblMobile, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMobile.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMobile, ((int)(resources.GetObject("lblMobile.IconPadding"))));
            this.lblMobile.Name = "lblMobile";
            this.lblMobile.RequiredField = false;
            // 
            // txtPhoneNumber
            // 
            resources.ApplyResources(this.txtPhoneNumber, "txtPhoneNumber");
            this.txtPhoneNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtPhoneNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtPhoneNumber, resources.GetString("txtPhoneNumber.Error"));
            this.txtPhoneNumber.Format = null;
            this.errProvider.SetIconAlignment(this.txtPhoneNumber, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtPhoneNumber.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtPhoneNumber, ((int)(resources.GetObject("txtPhoneNumber.IconPadding"))));
            this.txtPhoneNumber.isAllowNegative = false;
            this.txtPhoneNumber.isAllowSpecialChar = false;
            this.txtPhoneNumber.isNumbersOnly = false;
            this.txtPhoneNumber.isNumeric = false;
            this.txtPhoneNumber.isTouchable = false;
            this.txtPhoneNumber.Name = "txtPhoneNumber";
            this.txtPhoneNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCashOrParty
            // 
            resources.ApplyResources(this.lblCashOrParty, "lblCashOrParty");
            this.errProvider.SetError(this.lblCashOrParty, resources.GetString("lblCashOrParty.Error"));
            this.errProvider.SetIconAlignment(this.lblCashOrParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCashOrParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCashOrParty, ((int)(resources.GetObject("lblCashOrParty.IconPadding"))));
            this.lblCashOrParty.Name = "lblCashOrParty";
            this.lblCashOrParty.RequiredField = false;
            // 
            // cmbCashOrParty
            // 
            resources.ApplyResources(this.cmbCashOrParty, "cmbCashOrParty");
            this.cmbCashOrParty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCashOrParty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCashOrParty.DropDownHeight = 300;
            this.cmbCashOrParty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbCashOrParty, resources.GetString("cmbCashOrParty.Error"));
            this.cmbCashOrParty.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbCashOrParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCashOrParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbCashOrParty, ((int)(resources.GetObject("cmbCashOrParty.IconPadding"))));
            this.cmbCashOrParty.Name = "cmbCashOrParty";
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
            // lblServiceman
            // 
            resources.ApplyResources(this.lblServiceman, "lblServiceman");
            this.errProvider.SetError(this.lblServiceman, resources.GetString("lblServiceman.Error"));
            this.errProvider.SetIconAlignment(this.lblServiceman, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblServiceman.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblServiceman, ((int)(resources.GetObject("lblServiceman.IconPadding"))));
            this.lblServiceman.Name = "lblServiceman";
            // 
            // cmbBranchName
            // 
            resources.ApplyResources(this.cmbBranchName, "cmbBranchName");
            this.cmbBranchName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranchName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranchName.BackColor = System.Drawing.Color.White;
            this.cmbBranchName.DropDownHeight = 300;
            this.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBranchName, resources.GetString("cmbBranchName.Error"));
            this.cmbBranchName.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBranchName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBranchName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBranchName, ((int)(resources.GetObject("cmbBranchName.IconPadding"))));
            this.cmbBranchName.Name = "cmbBranchName";
            // 
            // lblDepartment
            // 
            resources.ApplyResources(this.lblDepartment, "lblDepartment");
            this.errProvider.SetError(this.lblDepartment, resources.GetString("lblDepartment.Error"));
            this.errProvider.SetIconAlignment(this.lblDepartment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDepartment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDepartment, ((int)(resources.GetObject("lblDepartment.IconPadding"))));
            this.lblDepartment.Name = "lblDepartment";
            // 
            // cmbServiceman
            // 
            resources.ApplyResources(this.cmbServiceman, "cmbServiceman");
            this.cmbServiceman.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbServiceman.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbServiceman.BackColor = System.Drawing.SystemColors.Window;
            this.cmbServiceman.DropDownHeight = 300;
            this.cmbServiceman.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbServiceman, resources.GetString("cmbServiceman.Error"));
            this.cmbServiceman.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbServiceman, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbServiceman.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbServiceman, ((int)(resources.GetObject("cmbServiceman.IconPadding"))));
            this.cmbServiceman.Name = "cmbServiceman";
            // 
            // cmbDepartment
            // 
            resources.ApplyResources(this.cmbDepartment, "cmbDepartment");
            this.cmbDepartment.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDepartment.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDepartment.BackColor = System.Drawing.SystemColors.Window;
            this.cmbDepartment.DropDownHeight = 300;
            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbDepartment, resources.GetString("cmbDepartment.Error"));
            this.cmbDepartment.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbDepartment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbDepartment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbDepartment, ((int)(resources.GetObject("cmbDepartment.IconPadding"))));
            this.cmbDepartment.Name = "cmbDepartment";
            // 
            // cmbJobCard
            // 
            resources.ApplyResources(this.cmbJobCard, "cmbJobCard");
            this.cmbJobCard.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbJobCard.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbJobCard.BackColor = System.Drawing.SystemColors.Window;
            this.cmbJobCard.DropDownHeight = 300;
            this.cmbJobCard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbJobCard, resources.GetString("cmbJobCard.Error"));
            this.cmbJobCard.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbJobCard, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbJobCard.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbJobCard, ((int)(resources.GetObject("cmbJobCard.IconPadding"))));
            this.cmbJobCard.Name = "cmbJobCard";
            // 
            // lblJobCard
            // 
            resources.ApplyResources(this.lblJobCard, "lblJobCard");
            this.errProvider.SetError(this.lblJobCard, resources.GetString("lblJobCard.Error"));
            this.errProvider.SetIconAlignment(this.lblJobCard, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblJobCard.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblJobCard, ((int)(resources.GetObject("lblJobCard.IconPadding"))));
            this.lblJobCard.Name = "lblJobCard";
            this.lblJobCard.RequiredField = false;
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
            // cmbCustomer
            // 
            resources.ApplyResources(this.cmbCustomer, "cmbCustomer");
            this.cmbCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCustomer.DropDownHeight = 300;
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbCustomer, resources.GetString("cmbCustomer.Error"));
            this.cmbCustomer.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbCustomer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCustomer.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbCustomer, ((int)(resources.GetObject("cmbCustomer.IconPadding"))));
            this.cmbCustomer.Name = "cmbCustomer";
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBy);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchBy
            // 
            resources.ApplyResources(this.pnlSearchBy, "pnlSearchBy");
            this.pnlSearchBy.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBy.Controls.Add(this.btnSeperator4);
            this.pnlSearchBy.Controls.Add(this.rbtDetailed);
            this.pnlSearchBy.Controls.Add(this.atLabel1);
            this.pnlSearchBy.Controls.Add(this.rbtSummarised);
            this.pnlSearchBy.Controls.Add(this.button1);
            this.errProvider.SetError(this.pnlSearchBy, resources.GetString("pnlSearchBy.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBy, ((int)(resources.GetObject("pnlSearchBy.IconPadding"))));
            this.pnlSearchBy.Name = "pnlSearchBy";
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
            // rbtDetailed
            // 
            resources.ApplyResources(this.rbtDetailed, "rbtDetailed");
            this.errProvider.SetError(this.rbtDetailed, resources.GetString("rbtDetailed.Error"));
            this.errProvider.SetIconAlignment(this.rbtDetailed, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtDetailed.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtDetailed, ((int)(resources.GetObject("rbtDetailed.IconPadding"))));
            this.rbtDetailed.Name = "rbtDetailed";
            this.rbtDetailed.UseVisualStyleBackColor = true;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errProvider.SetError(this.atLabel1, resources.GetString("atLabel1.Error"));
            this.errProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel1, ((int)(resources.GetObject("atLabel1.IconPadding"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // rbtSummarised
            // 
            resources.ApplyResources(this.rbtSummarised, "rbtSummarised");
            this.rbtSummarised.Checked = true;
            this.errProvider.SetError(this.rbtSummarised, resources.GetString("rbtSummarised.Error"));
            this.errProvider.SetIconAlignment(this.rbtSummarised, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtSummarised.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtSummarised, ((int)(resources.GetObject("rbtSummarised.IconPadding"))));
            this.rbtSummarised.Name = "rbtSummarised";
            this.rbtSummarised.TabStop = true;
            this.rbtSummarised.UseVisualStyleBackColor = true;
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
            // lblHead
            // 
            resources.ApplyResources(this.lblHead, "lblHead");
            this.errProvider.SetError(this.lblHead, resources.GetString("lblHead.Error"));
            this.errProvider.SetIconAlignment(this.lblHead, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHead.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHead, ((int)(resources.GetObject("lblHead.IconPadding"))));
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            // 
            // FrmServiceDepartmentReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "FrmServiceDepartmentReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.FrmServiceDepartmentReport_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.FrmCheckListServiceDepartmentView_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.FrmServiceDepartmentReport_atValidate);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmSalesReport_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckListServiceDepartment_atHyperLinkClick);
            this.Load += new System.EventHandler(this.FrmServiceDepartmentReport_Load);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBy.ResumeLayout(false);
            this.pnlSearchBy.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.ComboBoxExt cmbDepartment;
        private System.Windows.Forms.Label lblDepartment;
        private atACCFramework.UserControls.ComboBoxExt cmbCustomer;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.ComboBoxExt cmbJobCard;
        private atACCFramework.UserControls.atLabel lblJobCard;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlSearchBy;
        private atACCFramework.UserControls.atRadioButton rbtDetailed;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atGroupBox grpCommon;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.ComboBoxExt cmbServiceman;
        private System.Windows.Forms.Label lblServiceman;
        private atACCFramework.UserControls.atLabel lblHead;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private atACCFramework.UserControls.atLabel lblCashOrParty;
        private atACCFramework.UserControls.ComboBoxExt cmbCashOrParty;
        private atACCFramework.UserControls.atLabel lblMobile;
        private atACCFramework.UserControls.TextBoxExt txtPhoneNumber;
        private System.Windows.Forms.Label lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblDamageType;
        private atACCFramework.UserControls.atLabel lblRepairCondition;
        private atACCFramework.UserControls.ComboBoxExt cmbDamageType;
        private atACCFramework.UserControls.ComboBoxExt cmbRepairCondition;
        private atACCFramework.UserControls.atLabel lblComplaint;
        private atACCFramework.UserControls.ComboBoxExt cmbComplaint;
        private atACCFramework.UserControls.atLabel lblProduct;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
    }
}