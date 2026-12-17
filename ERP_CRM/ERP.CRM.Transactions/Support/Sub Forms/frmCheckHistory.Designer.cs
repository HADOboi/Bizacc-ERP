namespace atACC.CRM.Transactions
{
    partial class frmCheckHistory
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckHistory));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.TabCheckHistory = new atACCFramework.UserControls.atTabControl();
            this.tabSupport = new System.Windows.Forms.TabPage();
            this.btnSupportShow = new atACCFramework.UserControls.atButton();
            this.lblSupportRemarks = new atACCFramework.UserControls.atLabel();
            this.txtSupportRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.lblSupportProduct = new atACCFramework.UserControls.atLabel();
            this.txtSupportProduct = new atACCFramework.UserControls.TextBoxExt();
            this.txtSupportParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblSupportParty = new atACCFramework.UserControls.atLabel();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.dgSupportDetails = new atACCFramework.UserControls.atGridView();
            this.tabWarranty = new System.Windows.Forms.TabPage();
            this.btnWarrantyShow = new atACCFramework.UserControls.atButton();
            this.lblSerialNo2 = new atACCFramework.UserControls.atLabel();
            this.lblSerialNo1 = new atACCFramework.UserControls.atLabel();
            this.txtSerialNo2 = new atACCFramework.UserControls.TextBoxExt();
            this.txtSerialNo1 = new atACCFramework.UserControls.TextBoxExt();
            this.lblService = new atACCFramework.UserControls.atLabel();
            this.txtWarrantyService = new atACCFramework.UserControls.TextBoxExt();
            this.lblWarrantyItemNote = new atACCFramework.UserControls.atLabel();
            this.txtWarrantyItemNote = new atACCFramework.UserControls.TextBoxExt();
            this.lblWarrantyProduct = new atACCFramework.UserControls.atLabel();
            this.txtWarrantyProduct = new atACCFramework.UserControls.TextBoxExt();
            this.txtWarrantyParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblWarrantyParty = new atACCFramework.UserControls.atLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.dgWarrantyDetails = new atACCFramework.UserControls.atGridView();
            this.col_Warrantyid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_WarrantyTransactionType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_WarrantyVoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_WarrantyVoucherDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_WarrantyProductOrService = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_WarrantyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_WarrantySerialNo1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_WarrantySerialNo2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_WarrantyItemNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_WarrantyStartDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.Col_WarrantyEndDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.rbtSupport = new atACCFramework.UserControls.atRadioButton();
            this.rbtWarranty = new atACCFramework.UserControls.atRadioButton();
            this.btnSelected = new atACCFramework.UserControls.atGradientPanel();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.Col_Supportid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SupportVoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SupportVoucherDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SupportTokenNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SupportParty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SupportReportedPerson = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SupportStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SupportClosingDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.TabCheckHistory.SuspendLayout();
            this.tabSupport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgSupportDetails)).BeginInit();
            this.tabWarranty.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgWarrantyDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.Controls.Add(this.btnSelected);
            this.pnlHeader.Controls.Add(this.rbtWarranty);
            this.pnlHeader.Controls.Add(this.rbtSupport);
            this.errProvider.SetError(this.pnlHeader, resources.GetString("pnlHeader.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader, ((int)(resources.GetObject("pnlHeader.IconPadding"))));
            this.pnlHeader.Controls.SetChildIndex(this.btnClose, 0);
            this.pnlHeader.Controls.SetChildIndex(this.btnSeperator0, 0);
            this.pnlHeader.Controls.SetChildIndex(this.rbtSupport, 0);
            this.pnlHeader.Controls.SetChildIndex(this.rbtWarranty, 0);
            this.pnlHeader.Controls.SetChildIndex(this.btnSelected, 0);
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.errProvider.SetError(this.btnSeperator0, resources.GetString("btnSeperator0.Error"));
            this.btnSeperator0.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator0, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator0.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator0, ((int)(resources.GetObject("btnSeperator0.IconPadding"))));
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.errProvider.SetError(this.btnClose, resources.GetString("btnClose.Error"));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.btnClose, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnClose.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnClose, ((int)(resources.GetObject("btnClose.IconPadding"))));
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.TabCheckHistory);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // TabCheckHistory
            // 
            resources.ApplyResources(this.TabCheckHistory, "TabCheckHistory");
            this.TabCheckHistory.Controls.Add(this.tabSupport);
            this.TabCheckHistory.Controls.Add(this.tabWarranty);
            this.errProvider.SetError(this.TabCheckHistory, resources.GetString("TabCheckHistory.Error"));
            this.errProvider.SetIconAlignment(this.TabCheckHistory, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("TabCheckHistory.IconAlignment"))));
            this.errProvider.SetIconPadding(this.TabCheckHistory, ((int)(resources.GetObject("TabCheckHistory.IconPadding"))));
            this.TabCheckHistory.Name = "TabCheckHistory";
            this.TabCheckHistory.SelectedIndex = 0;
            // 
            // tabSupport
            // 
            resources.ApplyResources(this.tabSupport, "tabSupport");
            this.tabSupport.BackColor = System.Drawing.SystemColors.Window;
            this.tabSupport.Controls.Add(this.btnSupportShow);
            this.tabSupport.Controls.Add(this.lblSupportRemarks);
            this.tabSupport.Controls.Add(this.txtSupportRemarks);
            this.tabSupport.Controls.Add(this.lblSupportProduct);
            this.tabSupport.Controls.Add(this.txtSupportProduct);
            this.tabSupport.Controls.Add(this.txtSupportParty);
            this.tabSupport.Controls.Add(this.lblSupportParty);
            this.tabSupport.Controls.Add(this.lblMandatory1);
            this.tabSupport.Controls.Add(this.dgSupportDetails);
            this.errProvider.SetError(this.tabSupport, resources.GetString("tabSupport.Error"));
            this.errProvider.SetIconAlignment(this.tabSupport, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("tabSupport.IconAlignment"))));
            this.errProvider.SetIconPadding(this.tabSupport, ((int)(resources.GetObject("tabSupport.IconPadding"))));
            this.tabSupport.Name = "tabSupport";
            // 
            // btnSupportShow
            // 
            resources.ApplyResources(this.btnSupportShow, "btnSupportShow");
            this.btnSupportShow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnSupportShow, resources.GetString("btnSupportShow.Error"));
            this.btnSupportShow.FlatAppearance.BorderSize = 0;
            this.btnSupportShow.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnSupportShow, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSupportShow.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSupportShow, ((int)(resources.GetObject("btnSupportShow.IconPadding"))));
            this.btnSupportShow.Name = "btnSupportShow";
            this.btnSupportShow.UseVisualStyleBackColor = false;
            this.btnSupportShow.Click += new System.EventHandler(this.btnSupportShow_Click);
            // 
            // lblSupportRemarks
            // 
            resources.ApplyResources(this.lblSupportRemarks, "lblSupportRemarks");
            this.errProvider.SetError(this.lblSupportRemarks, resources.GetString("lblSupportRemarks.Error"));
            this.errProvider.SetIconAlignment(this.lblSupportRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSupportRemarks.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSupportRemarks, ((int)(resources.GetObject("lblSupportRemarks.IconPadding"))));
            this.lblSupportRemarks.Name = "lblSupportRemarks";
            this.lblSupportRemarks.RequiredField = false;
            // 
            // txtSupportRemarks
            // 
            resources.ApplyResources(this.txtSupportRemarks, "txtSupportRemarks");
            this.txtSupportRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtSupportRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtSupportRemarks, resources.GetString("txtSupportRemarks.Error"));
            this.txtSupportRemarks.Format = null;
            this.errProvider.SetIconAlignment(this.txtSupportRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSupportRemarks.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSupportRemarks, ((int)(resources.GetObject("txtSupportRemarks.IconPadding"))));
            this.txtSupportRemarks.isAllowNegative = false;
            this.txtSupportRemarks.isAllowSpecialChar = false;
            this.txtSupportRemarks.isNumbersOnly = false;
            this.txtSupportRemarks.isNumeric = false;
            this.txtSupportRemarks.isTouchable = false;
            this.txtSupportRemarks.Name = "txtSupportRemarks";
            this.txtSupportRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblSupportProduct
            // 
            resources.ApplyResources(this.lblSupportProduct, "lblSupportProduct");
            this.errProvider.SetError(this.lblSupportProduct, resources.GetString("lblSupportProduct.Error"));
            this.errProvider.SetIconAlignment(this.lblSupportProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSupportProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSupportProduct, ((int)(resources.GetObject("lblSupportProduct.IconPadding"))));
            this.lblSupportProduct.Name = "lblSupportProduct";
            this.lblSupportProduct.RequiredField = false;
            // 
            // txtSupportProduct
            // 
            resources.ApplyResources(this.txtSupportProduct, "txtSupportProduct");
            this.txtSupportProduct.BackColor = System.Drawing.SystemColors.Window;
            this.txtSupportProduct.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtSupportProduct, resources.GetString("txtSupportProduct.Error"));
            this.txtSupportProduct.Format = null;
            this.errProvider.SetIconAlignment(this.txtSupportProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSupportProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSupportProduct, ((int)(resources.GetObject("txtSupportProduct.IconPadding"))));
            this.txtSupportProduct.isAllowNegative = false;
            this.txtSupportProduct.isAllowSpecialChar = false;
            this.txtSupportProduct.isNumbersOnly = false;
            this.txtSupportProduct.isNumeric = false;
            this.txtSupportProduct.isTouchable = false;
            this.txtSupportProduct.Name = "txtSupportProduct";
            this.txtSupportProduct.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSupportProduct.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSupportProduct_KeyPress);
            // 
            // txtSupportParty
            // 
            resources.ApplyResources(this.txtSupportParty, "txtSupportParty");
            this.txtSupportParty.BackColor = System.Drawing.SystemColors.Window;
            this.txtSupportParty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtSupportParty, resources.GetString("txtSupportParty.Error"));
            this.txtSupportParty.Format = null;
            this.errProvider.SetIconAlignment(this.txtSupportParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSupportParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSupportParty, ((int)(resources.GetObject("txtSupportParty.IconPadding"))));
            this.txtSupportParty.isAllowNegative = false;
            this.txtSupportParty.isAllowSpecialChar = false;
            this.txtSupportParty.isNumbersOnly = false;
            this.txtSupportParty.isNumeric = false;
            this.txtSupportParty.isTouchable = false;
            this.txtSupportParty.Name = "txtSupportParty";
            this.txtSupportParty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSupportParty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSupportParty_KeyPress);
            // 
            // lblSupportParty
            // 
            resources.ApplyResources(this.lblSupportParty, "lblSupportParty");
            this.errProvider.SetError(this.lblSupportParty, resources.GetString("lblSupportParty.Error"));
            this.errProvider.SetIconAlignment(this.lblSupportParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSupportParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSupportParty, ((int)(resources.GetObject("lblSupportParty.IconPadding"))));
            this.lblSupportParty.Name = "lblSupportParty";
            this.lblSupportParty.RequiredField = false;
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.errProvider.SetError(this.lblMandatory1, resources.GetString("lblMandatory1.Error"));
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory1, ((int)(resources.GetObject("lblMandatory1.IconPadding"))));
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // dgSupportDetails
            // 
            resources.ApplyResources(this.dgSupportDetails, "dgSupportDetails");
            this.dgSupportDetails.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgSupportDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgSupportDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgSupportDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_Supportid,
            this.Col_SupportVoucherNo,
            this.Col_SupportVoucherDate,
            this.Col_SupportTokenNumber,
            this.Col_SupportParty,
            this.Col_SupportReportedPerson,
            this.Col_SupportStatus,
            this.Col_SupportClosingDate});
            this.dgSupportDetails.EnableHeadersVisualStyles = false;
            this.dgSupportDetails.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgSupportDetails, resources.GetString("dgSupportDetails.Error"));
            this.errProvider.SetIconAlignment(this.dgSupportDetails, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgSupportDetails.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgSupportDetails, ((int)(resources.GetObject("dgSupportDetails.IconPadding"))));
            this.dgSupportDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgSupportDetails.Name = "dgSupportDetails";
            this.dgSupportDetails.sGridID = null;
            // 
            // tabWarranty
            // 
            resources.ApplyResources(this.tabWarranty, "tabWarranty");
            this.tabWarranty.BackColor = System.Drawing.SystemColors.Window;
            this.tabWarranty.Controls.Add(this.btnWarrantyShow);
            this.tabWarranty.Controls.Add(this.lblSerialNo2);
            this.tabWarranty.Controls.Add(this.lblSerialNo1);
            this.tabWarranty.Controls.Add(this.txtSerialNo2);
            this.tabWarranty.Controls.Add(this.txtSerialNo1);
            this.tabWarranty.Controls.Add(this.lblService);
            this.tabWarranty.Controls.Add(this.txtWarrantyService);
            this.tabWarranty.Controls.Add(this.lblWarrantyItemNote);
            this.tabWarranty.Controls.Add(this.txtWarrantyItemNote);
            this.tabWarranty.Controls.Add(this.lblWarrantyProduct);
            this.tabWarranty.Controls.Add(this.txtWarrantyProduct);
            this.tabWarranty.Controls.Add(this.txtWarrantyParty);
            this.tabWarranty.Controls.Add(this.lblWarrantyParty);
            this.tabWarranty.Controls.Add(this.label1);
            this.tabWarranty.Controls.Add(this.dgWarrantyDetails);
            this.errProvider.SetError(this.tabWarranty, resources.GetString("tabWarranty.Error"));
            this.errProvider.SetIconAlignment(this.tabWarranty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("tabWarranty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.tabWarranty, ((int)(resources.GetObject("tabWarranty.IconPadding"))));
            this.tabWarranty.Name = "tabWarranty";
            // 
            // btnWarrantyShow
            // 
            resources.ApplyResources(this.btnWarrantyShow, "btnWarrantyShow");
            this.btnWarrantyShow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnWarrantyShow, resources.GetString("btnWarrantyShow.Error"));
            this.btnWarrantyShow.FlatAppearance.BorderSize = 0;
            this.btnWarrantyShow.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnWarrantyShow, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnWarrantyShow.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnWarrantyShow, ((int)(resources.GetObject("btnWarrantyShow.IconPadding"))));
            this.btnWarrantyShow.Name = "btnWarrantyShow";
            this.btnWarrantyShow.UseVisualStyleBackColor = false;
            this.btnWarrantyShow.Click += new System.EventHandler(this.btnWarrantyShow_Click);
            // 
            // lblSerialNo2
            // 
            resources.ApplyResources(this.lblSerialNo2, "lblSerialNo2");
            this.errProvider.SetError(this.lblSerialNo2, resources.GetString("lblSerialNo2.Error"));
            this.errProvider.SetIconAlignment(this.lblSerialNo2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSerialNo2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSerialNo2, ((int)(resources.GetObject("lblSerialNo2.IconPadding"))));
            this.lblSerialNo2.Name = "lblSerialNo2";
            this.lblSerialNo2.RequiredField = false;
            // 
            // lblSerialNo1
            // 
            resources.ApplyResources(this.lblSerialNo1, "lblSerialNo1");
            this.errProvider.SetError(this.lblSerialNo1, resources.GetString("lblSerialNo1.Error"));
            this.errProvider.SetIconAlignment(this.lblSerialNo1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSerialNo1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSerialNo1, ((int)(resources.GetObject("lblSerialNo1.IconPadding"))));
            this.lblSerialNo1.Name = "lblSerialNo1";
            this.lblSerialNo1.RequiredField = false;
            // 
            // txtSerialNo2
            // 
            resources.ApplyResources(this.txtSerialNo2, "txtSerialNo2");
            this.txtSerialNo2.BackColor = System.Drawing.SystemColors.Window;
            this.txtSerialNo2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtSerialNo2, resources.GetString("txtSerialNo2.Error"));
            this.txtSerialNo2.Format = null;
            this.errProvider.SetIconAlignment(this.txtSerialNo2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSerialNo2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSerialNo2, ((int)(resources.GetObject("txtSerialNo2.IconPadding"))));
            this.txtSerialNo2.isAllowNegative = false;
            this.txtSerialNo2.isAllowSpecialChar = false;
            this.txtSerialNo2.isNumbersOnly = false;
            this.txtSerialNo2.isNumeric = false;
            this.txtSerialNo2.isTouchable = false;
            this.txtSerialNo2.Name = "txtSerialNo2";
            this.txtSerialNo2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtSerialNo1
            // 
            resources.ApplyResources(this.txtSerialNo1, "txtSerialNo1");
            this.txtSerialNo1.BackColor = System.Drawing.SystemColors.Window;
            this.txtSerialNo1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtSerialNo1, resources.GetString("txtSerialNo1.Error"));
            this.txtSerialNo1.Format = null;
            this.errProvider.SetIconAlignment(this.txtSerialNo1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSerialNo1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSerialNo1, ((int)(resources.GetObject("txtSerialNo1.IconPadding"))));
            this.txtSerialNo1.isAllowNegative = false;
            this.txtSerialNo1.isAllowSpecialChar = false;
            this.txtSerialNo1.isNumbersOnly = false;
            this.txtSerialNo1.isNumeric = false;
            this.txtSerialNo1.isTouchable = false;
            this.txtSerialNo1.Name = "txtSerialNo1";
            this.txtSerialNo1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // txtWarrantyService
            // 
            resources.ApplyResources(this.txtWarrantyService, "txtWarrantyService");
            this.txtWarrantyService.BackColor = System.Drawing.SystemColors.Window;
            this.txtWarrantyService.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtWarrantyService, resources.GetString("txtWarrantyService.Error"));
            this.txtWarrantyService.Format = null;
            this.errProvider.SetIconAlignment(this.txtWarrantyService, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtWarrantyService.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtWarrantyService, ((int)(resources.GetObject("txtWarrantyService.IconPadding"))));
            this.txtWarrantyService.isAllowNegative = false;
            this.txtWarrantyService.isAllowSpecialChar = false;
            this.txtWarrantyService.isNumbersOnly = false;
            this.txtWarrantyService.isNumeric = false;
            this.txtWarrantyService.isTouchable = false;
            this.txtWarrantyService.Name = "txtWarrantyService";
            this.txtWarrantyService.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtWarrantyService.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtWarrantyService_KeyPress);
            // 
            // lblWarrantyItemNote
            // 
            resources.ApplyResources(this.lblWarrantyItemNote, "lblWarrantyItemNote");
            this.errProvider.SetError(this.lblWarrantyItemNote, resources.GetString("lblWarrantyItemNote.Error"));
            this.errProvider.SetIconAlignment(this.lblWarrantyItemNote, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblWarrantyItemNote.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblWarrantyItemNote, ((int)(resources.GetObject("lblWarrantyItemNote.IconPadding"))));
            this.lblWarrantyItemNote.Name = "lblWarrantyItemNote";
            this.lblWarrantyItemNote.RequiredField = false;
            // 
            // txtWarrantyItemNote
            // 
            resources.ApplyResources(this.txtWarrantyItemNote, "txtWarrantyItemNote");
            this.txtWarrantyItemNote.BackColor = System.Drawing.SystemColors.Window;
            this.txtWarrantyItemNote.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtWarrantyItemNote, resources.GetString("txtWarrantyItemNote.Error"));
            this.txtWarrantyItemNote.Format = null;
            this.errProvider.SetIconAlignment(this.txtWarrantyItemNote, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtWarrantyItemNote.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtWarrantyItemNote, ((int)(resources.GetObject("txtWarrantyItemNote.IconPadding"))));
            this.txtWarrantyItemNote.isAllowNegative = false;
            this.txtWarrantyItemNote.isAllowSpecialChar = false;
            this.txtWarrantyItemNote.isNumbersOnly = false;
            this.txtWarrantyItemNote.isNumeric = false;
            this.txtWarrantyItemNote.isTouchable = false;
            this.txtWarrantyItemNote.Name = "txtWarrantyItemNote";
            this.txtWarrantyItemNote.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblWarrantyProduct
            // 
            resources.ApplyResources(this.lblWarrantyProduct, "lblWarrantyProduct");
            this.errProvider.SetError(this.lblWarrantyProduct, resources.GetString("lblWarrantyProduct.Error"));
            this.errProvider.SetIconAlignment(this.lblWarrantyProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblWarrantyProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblWarrantyProduct, ((int)(resources.GetObject("lblWarrantyProduct.IconPadding"))));
            this.lblWarrantyProduct.Name = "lblWarrantyProduct";
            this.lblWarrantyProduct.RequiredField = false;
            // 
            // txtWarrantyProduct
            // 
            resources.ApplyResources(this.txtWarrantyProduct, "txtWarrantyProduct");
            this.txtWarrantyProduct.BackColor = System.Drawing.SystemColors.Window;
            this.txtWarrantyProduct.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtWarrantyProduct, resources.GetString("txtWarrantyProduct.Error"));
            this.txtWarrantyProduct.Format = null;
            this.errProvider.SetIconAlignment(this.txtWarrantyProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtWarrantyProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtWarrantyProduct, ((int)(resources.GetObject("txtWarrantyProduct.IconPadding"))));
            this.txtWarrantyProduct.isAllowNegative = false;
            this.txtWarrantyProduct.isAllowSpecialChar = false;
            this.txtWarrantyProduct.isNumbersOnly = false;
            this.txtWarrantyProduct.isNumeric = false;
            this.txtWarrantyProduct.isTouchable = false;
            this.txtWarrantyProduct.Name = "txtWarrantyProduct";
            this.txtWarrantyProduct.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtWarrantyProduct.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtWarrantyProduct_KeyPress);
            // 
            // txtWarrantyParty
            // 
            resources.ApplyResources(this.txtWarrantyParty, "txtWarrantyParty");
            this.txtWarrantyParty.BackColor = System.Drawing.SystemColors.Window;
            this.txtWarrantyParty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtWarrantyParty, resources.GetString("txtWarrantyParty.Error"));
            this.txtWarrantyParty.Format = null;
            this.errProvider.SetIconAlignment(this.txtWarrantyParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtWarrantyParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtWarrantyParty, ((int)(resources.GetObject("txtWarrantyParty.IconPadding"))));
            this.txtWarrantyParty.isAllowNegative = false;
            this.txtWarrantyParty.isAllowSpecialChar = false;
            this.txtWarrantyParty.isNumbersOnly = false;
            this.txtWarrantyParty.isNumeric = false;
            this.txtWarrantyParty.isTouchable = false;
            this.txtWarrantyParty.Name = "txtWarrantyParty";
            this.txtWarrantyParty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtWarrantyParty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtWarrantyParty_KeyPress);
            // 
            // lblWarrantyParty
            // 
            resources.ApplyResources(this.lblWarrantyParty, "lblWarrantyParty");
            this.errProvider.SetError(this.lblWarrantyParty, resources.GetString("lblWarrantyParty.Error"));
            this.errProvider.SetIconAlignment(this.lblWarrantyParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblWarrantyParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblWarrantyParty, ((int)(resources.GetObject("lblWarrantyParty.IconPadding"))));
            this.lblWarrantyParty.Name = "lblWarrantyParty";
            this.lblWarrantyParty.RequiredField = false;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errProvider.SetError(this.label1, resources.GetString("label1.Error"));
            this.label1.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
            // 
            // dgWarrantyDetails
            // 
            resources.ApplyResources(this.dgWarrantyDetails, "dgWarrantyDetails");
            this.dgWarrantyDetails.AllowUserToOrderColumns = true;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgWarrantyDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgWarrantyDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgWarrantyDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Warrantyid,
            this.Col_WarrantyTransactionType,
            this.Col_WarrantyVoucherNo,
            this.Col_WarrantyVoucherDate,
            this.Col_WarrantyProductOrService,
            this.Col_WarrantyName,
            this.Col_WarrantySerialNo1,
            this.Col_WarrantySerialNo2,
            this.Col_WarrantyItemNote,
            this.Col_WarrantyStartDate,
            this.Col_WarrantyEndDate});
            this.dgWarrantyDetails.EnableHeadersVisualStyles = false;
            this.dgWarrantyDetails.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgWarrantyDetails, resources.GetString("dgWarrantyDetails.Error"));
            this.errProvider.SetIconAlignment(this.dgWarrantyDetails, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgWarrantyDetails.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgWarrantyDetails, ((int)(resources.GetObject("dgWarrantyDetails.IconPadding"))));
            this.dgWarrantyDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgWarrantyDetails.Name = "dgWarrantyDetails";
            this.dgWarrantyDetails.sGridID = null;
            // 
            // col_Warrantyid
            // 
            this.col_Warrantyid.DataPropertyName = "id";
            resources.ApplyResources(this.col_Warrantyid, "col_Warrantyid");
            this.col_Warrantyid.Name = "col_Warrantyid";
            this.col_Warrantyid.ReadOnly = true;
            // 
            // Col_WarrantyTransactionType
            // 
            this.Col_WarrantyTransactionType.DataPropertyName = "TransactionType";
            resources.ApplyResources(this.Col_WarrantyTransactionType, "Col_WarrantyTransactionType");
            this.Col_WarrantyTransactionType.Name = "Col_WarrantyTransactionType";
            this.Col_WarrantyTransactionType.ReadOnly = true;
            // 
            // Col_WarrantyVoucherNo
            // 
            this.Col_WarrantyVoucherNo.DataPropertyName = "VoucherNo";
            resources.ApplyResources(this.Col_WarrantyVoucherNo, "Col_WarrantyVoucherNo");
            this.Col_WarrantyVoucherNo.Name = "Col_WarrantyVoucherNo";
            this.Col_WarrantyVoucherNo.ReadOnly = true;
            // 
            // Col_WarrantyVoucherDate
            // 
            this.Col_WarrantyVoucherDate.DataPropertyName = "VoucherDate";
            resources.ApplyResources(this.Col_WarrantyVoucherDate, "Col_WarrantyVoucherDate");
            this.Col_WarrantyVoucherDate.Name = "Col_WarrantyVoucherDate";
            this.Col_WarrantyVoucherDate.ReadOnly = true;
            // 
            // Col_WarrantyProductOrService
            // 
            this.Col_WarrantyProductOrService.DataPropertyName = "ProductOrService";
            resources.ApplyResources(this.Col_WarrantyProductOrService, "Col_WarrantyProductOrService");
            this.Col_WarrantyProductOrService.Name = "Col_WarrantyProductOrService";
            this.Col_WarrantyProductOrService.ReadOnly = true;
            // 
            // Col_WarrantyName
            // 
            this.Col_WarrantyName.DataPropertyName = "Name";
            resources.ApplyResources(this.Col_WarrantyName, "Col_WarrantyName");
            this.Col_WarrantyName.Name = "Col_WarrantyName";
            this.Col_WarrantyName.ReadOnly = true;
            // 
            // Col_WarrantySerialNo1
            // 
            this.Col_WarrantySerialNo1.DataPropertyName = "SerialNo1";
            resources.ApplyResources(this.Col_WarrantySerialNo1, "Col_WarrantySerialNo1");
            this.Col_WarrantySerialNo1.Name = "Col_WarrantySerialNo1";
            this.Col_WarrantySerialNo1.ReadOnly = true;
            // 
            // Col_WarrantySerialNo2
            // 
            this.Col_WarrantySerialNo2.DataPropertyName = "SerialNo2";
            resources.ApplyResources(this.Col_WarrantySerialNo2, "Col_WarrantySerialNo2");
            this.Col_WarrantySerialNo2.Name = "Col_WarrantySerialNo2";
            this.Col_WarrantySerialNo2.ReadOnly = true;
            // 
            // Col_WarrantyItemNote
            // 
            this.Col_WarrantyItemNote.DataPropertyName = "ItemNote";
            resources.ApplyResources(this.Col_WarrantyItemNote, "Col_WarrantyItemNote");
            this.Col_WarrantyItemNote.Name = "Col_WarrantyItemNote";
            this.Col_WarrantyItemNote.ReadOnly = true;
            // 
            // Col_WarrantyStartDate
            // 
            this.Col_WarrantyStartDate.DataPropertyName = "WarrantyStartDate";
            resources.ApplyResources(this.Col_WarrantyStartDate, "Col_WarrantyStartDate");
            this.Col_WarrantyStartDate.Name = "Col_WarrantyStartDate";
            this.Col_WarrantyStartDate.ReadOnly = true;
            this.Col_WarrantyStartDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_WarrantyStartDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Col_WarrantyEndDate
            // 
            this.Col_WarrantyEndDate.DataPropertyName = "WarrantyEndDate";
            resources.ApplyResources(this.Col_WarrantyEndDate, "Col_WarrantyEndDate");
            this.Col_WarrantyEndDate.Name = "Col_WarrantyEndDate";
            this.Col_WarrantyEndDate.ReadOnly = true;
            // 
            // rbtSupport
            // 
            resources.ApplyResources(this.rbtSupport, "rbtSupport");
            this.rbtSupport.Checked = true;
            this.errProvider.SetError(this.rbtSupport, resources.GetString("rbtSupport.Error"));
            this.errProvider.SetIconAlignment(this.rbtSupport, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtSupport.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtSupport, ((int)(resources.GetObject("rbtSupport.IconPadding"))));
            this.rbtSupport.Name = "rbtSupport";
            this.rbtSupport.TabStop = true;
            this.rbtSupport.UseVisualStyleBackColor = true;
            this.rbtSupport.CheckedChanged += new System.EventHandler(this.rbtSupport_CheckedChanged);
            // 
            // rbtWarranty
            // 
            resources.ApplyResources(this.rbtWarranty, "rbtWarranty");
            this.errProvider.SetError(this.rbtWarranty, resources.GetString("rbtWarranty.Error"));
            this.errProvider.SetIconAlignment(this.rbtWarranty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtWarranty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtWarranty, ((int)(resources.GetObject("rbtWarranty.IconPadding"))));
            this.rbtWarranty.Name = "rbtWarranty";
            this.rbtWarranty.UseVisualStyleBackColor = true;
            this.rbtWarranty.CheckedChanged += new System.EventHandler(this.rbtWarranty_CheckedChanged);
            // 
            // btnSelected
            // 
            resources.ApplyResources(this.btnSelected, "btnSelected");
            this.btnSelected.AllowMultiSelect = false;
            this.btnSelected.Angle = 110F;
            this.btnSelected.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSelected.BottomColor = System.Drawing.Color.MediumSpringGreen;
            this.errProvider.SetError(this.btnSelected, resources.GetString("btnSelected.Error"));
            this.errProvider.SetIconAlignment(this.btnSelected, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSelected.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSelected, ((int)(resources.GetObject("btnSelected.IconPadding"))));
            this.btnSelected.Name = "btnSelected";
            this.btnSelected.Selected = false;
            this.btnSelected.TextAdjestmentHeight = 0;
            this.btnSelected.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSelected.TopColor = System.Drawing.Color.DodgerBlue;
            // 
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // Col_Supportid
            // 
            this.Col_Supportid.DataPropertyName = "id";
            resources.ApplyResources(this.Col_Supportid, "Col_Supportid");
            this.Col_Supportid.Name = "Col_Supportid";
            this.Col_Supportid.ReadOnly = true;
            // 
            // Col_SupportVoucherNo
            // 
            this.Col_SupportVoucherNo.DataPropertyName = "VoucherNo";
            resources.ApplyResources(this.Col_SupportVoucherNo, "Col_SupportVoucherNo");
            this.Col_SupportVoucherNo.Name = "Col_SupportVoucherNo";
            this.Col_SupportVoucherNo.ReadOnly = true;
            // 
            // Col_SupportVoucherDate
            // 
            this.Col_SupportVoucherDate.DataPropertyName = "VoucherDate";
            resources.ApplyResources(this.Col_SupportVoucherDate, "Col_SupportVoucherDate");
            this.Col_SupportVoucherDate.Name = "Col_SupportVoucherDate";
            this.Col_SupportVoucherDate.ReadOnly = true;
            // 
            // Col_SupportTokenNumber
            // 
            this.Col_SupportTokenNumber.DataPropertyName = "TokenNumber";
            resources.ApplyResources(this.Col_SupportTokenNumber, "Col_SupportTokenNumber");
            this.Col_SupportTokenNumber.Name = "Col_SupportTokenNumber";
            this.Col_SupportTokenNumber.ReadOnly = true;
            // 
            // Col_SupportParty
            // 
            this.Col_SupportParty.DataPropertyName = "Party";
            resources.ApplyResources(this.Col_SupportParty, "Col_SupportParty");
            this.Col_SupportParty.Name = "Col_SupportParty";
            this.Col_SupportParty.ReadOnly = true;
            // 
            // Col_SupportReportedPerson
            // 
            this.Col_SupportReportedPerson.DataPropertyName = "ReportedPerson";
            resources.ApplyResources(this.Col_SupportReportedPerson, "Col_SupportReportedPerson");
            this.Col_SupportReportedPerson.Name = "Col_SupportReportedPerson";
            this.Col_SupportReportedPerson.ReadOnly = true;
            // 
            // Col_SupportStatus
            // 
            this.Col_SupportStatus.DataPropertyName = "Status";
            resources.ApplyResources(this.Col_SupportStatus, "Col_SupportStatus");
            this.Col_SupportStatus.Name = "Col_SupportStatus";
            this.Col_SupportStatus.ReadOnly = true;
            // 
            // Col_SupportClosingDate
            // 
            this.Col_SupportClosingDate.DataPropertyName = "ClosingDate";
            resources.ApplyResources(this.Col_SupportClosingDate, "Col_SupportClosingDate");
            this.Col_SupportClosingDate.Name = "Col_SupportClosingDate";
            this.Col_SupportClosingDate.ReadOnly = true;
            this.Col_SupportClosingDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_SupportClosingDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // frmCheckHistory
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmCheckHistory";
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.TabCheckHistory.ResumeLayout(false);
            this.tabSupport.ResumeLayout(false);
            this.tabSupport.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgSupportDetails)).EndInit();
            this.tabWarranty.ResumeLayout(false);
            this.tabWarranty.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgWarrantyDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGradientPanel btnSelected;
        private atACCFramework.UserControls.atRadioButton rbtWarranty;
        private atACCFramework.UserControls.atRadioButton rbtSupport;
        private atACCFramework.UserControls.atTabControl TabCheckHistory;
        private System.Windows.Forms.TabPage tabSupport;
        private System.Windows.Forms.TabPage tabWarranty;
        private atACCFramework.UserControls.atGridView dgSupportDetails;
        private atACCFramework.UserControls.TextBoxExt txtSupportParty;
        private atACCFramework.UserControls.atLabel lblSupportParty;
        private System.Windows.Forms.Label lblMandatory1;
        private atACCFramework.UserControls.atLabel lblSupportProduct;
        private atACCFramework.UserControls.TextBoxExt txtSupportProduct;
        private atACCFramework.UserControls.atLabel lblSupportRemarks;
        private atACCFramework.UserControls.TextBoxExt txtSupportRemarks;
        private atACCFramework.UserControls.atLabel lblWarrantyItemNote;
        private atACCFramework.UserControls.TextBoxExt txtWarrantyItemNote;
        private atACCFramework.UserControls.atLabel lblWarrantyProduct;
        private atACCFramework.UserControls.TextBoxExt txtWarrantyProduct;
        private atACCFramework.UserControls.TextBoxExt txtWarrantyParty;
        private atACCFramework.UserControls.atLabel lblWarrantyParty;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atGridView dgWarrantyDetails;
        private atACCFramework.UserControls.atLabel lblService;
        private atACCFramework.UserControls.TextBoxExt txtWarrantyService;
        private atACCFramework.UserControls.atLabel lblSerialNo2;
        private atACCFramework.UserControls.atLabel lblSerialNo1;
        private atACCFramework.UserControls.TextBoxExt txtSerialNo2;
        private atACCFramework.UserControls.TextBoxExt txtSerialNo1;
        private atACCFramework.UserControls.atButton btnSupportShow;
        private atACCFramework.UserControls.atButton btnWarrantyShow;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Warrantyid;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_WarrantyTransactionType;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_WarrantyVoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_WarrantyVoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_WarrantyProductOrService;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_WarrantyName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_WarrantySerialNo1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_WarrantySerialNo2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_WarrantyItemNote;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn Col_WarrantyStartDate;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn Col_WarrantyEndDate;
        private System.Windows.Forms.ErrorProvider errProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Supportid;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SupportVoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SupportVoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SupportTokenNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SupportParty;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SupportReportedPerson;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SupportStatus;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn Col_SupportClosingDate;
    }
}