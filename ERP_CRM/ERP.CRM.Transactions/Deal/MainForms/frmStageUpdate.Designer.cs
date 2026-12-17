namespace atACC.CRM.Transactions
{
    partial class frmStageUpdate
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStageUpdate));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atDealInfo = new atACC.CRM.Transactions.User_Controls.atDealInfo();
            this.btnCreateNewFromStage = new atACCFramework.UserControls.atButton();
            this.btnCreateNewUpdatedBy = new atACCFramework.UserControls.atButton();
            this.btnCreateNewToStage = new atACCFramework.UserControls.atButton();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblDealVoucher = new atACCFramework.UserControls.atLabel();
            this.txtDealVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblCancelStatus = new System.Windows.Forms.Label();
            this.lblNote2 = new atACCFramework.UserControls.atLabel();
            this.txtNote2 = new atACCFramework.UserControls.TextBoxExt();
            this.txtNote1 = new atACCFramework.UserControls.TextBoxExt();
            this.cmbUpdatedBy = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbToStage = new atACCFramework.UserControls.ComboBoxExt();
            this.lblNote1 = new atACCFramework.UserControls.atLabel();
            this.lblUpdatedBy = new atACCFramework.UserControls.atLabel();
            this.lblToStage = new atACCFramework.UserControls.atLabel();
            this.lblFromStage = new atACCFramework.UserControls.atLabel();
            this.lblDealName = new atACCFramework.UserControls.atLabel();
            this.cmbFromStage = new atACCFramework.UserControls.ComboBoxExt();
            this.txtDealName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.atDealInfo);
            this.pnlMain.Controls.Add(this.btnCreateNewFromStage);
            this.pnlMain.Controls.Add(this.btnCreateNewUpdatedBy);
            this.pnlMain.Controls.Add(this.btnCreateNewToStage);
            this.pnlMain.Controls.Add(this.lblMandatory4);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblDealVoucher);
            this.pnlMain.Controls.Add(this.lblCancelStatus);
            this.pnlMain.Controls.Add(this.lblNote2);
            this.pnlMain.Controls.Add(this.cmbUpdatedBy);
            this.pnlMain.Controls.Add(this.cmbToStage);
            this.pnlMain.Controls.Add(this.lblNote1);
            this.pnlMain.Controls.Add(this.lblUpdatedBy);
            this.pnlMain.Controls.Add(this.lblToStage);
            this.pnlMain.Controls.Add(this.lblFromStage);
            this.pnlMain.Controls.Add(this.lblDealName);
            this.pnlMain.Controls.Add(this.cmbFromStage);
            this.pnlMain.Controls.Add(this.txtDealName);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblMandatory2);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Controls.Add(this.txtNote2);
            this.pnlMain.Controls.Add(this.txtNote1);
            this.pnlMain.Controls.Add(this.txtDealVoucherNo);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // atDealInfo
            // 
            resources.ApplyResources(this.atDealInfo, "atDealInfo");
            this.atDealInfo.DealMode = "..";
            this.atDealInfo.DealName = "Deal Name";
            this.atDealInfo.DealRating = 0;
            this.atDealInfo.DealSource = "..";
            this.atDealInfo.DealStage = "..";
            this.atDealInfo.DealStatus = "..";
            this.errProvider.SetError(this.atDealInfo, resources.GetString("atDealInfo.Error"));
            this.errProvider.SetIconAlignment(this.atDealInfo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atDealInfo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atDealInfo, ((int)(resources.GetObject("atDealInfo.IconPadding"))));
            this.atDealInfo.MobileNo = "..";
            this.atDealInfo.Name = "atDealInfo";
            // 
            // btnCreateNewFromStage
            // 
            resources.ApplyResources(this.btnCreateNewFromStage, "btnCreateNewFromStage");
            this.btnCreateNewFromStage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnCreateNewFromStage, resources.GetString("btnCreateNewFromStage.Error"));
            this.btnCreateNewFromStage.FlatAppearance.BorderSize = 0;
            this.btnCreateNewFromStage.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnCreateNewFromStage, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCreateNewFromStage.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnCreateNewFromStage, ((int)(resources.GetObject("btnCreateNewFromStage.IconPadding"))));
            this.btnCreateNewFromStage.Name = "btnCreateNewFromStage";
            this.btnCreateNewFromStage.TabStop = false;
            this.btnCreateNewFromStage.UseVisualStyleBackColor = false;
            this.btnCreateNewFromStage.Click += new System.EventHandler(this.btnCreateNewFromStage_Click);
            // 
            // btnCreateNewUpdatedBy
            // 
            resources.ApplyResources(this.btnCreateNewUpdatedBy, "btnCreateNewUpdatedBy");
            this.btnCreateNewUpdatedBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnCreateNewUpdatedBy, resources.GetString("btnCreateNewUpdatedBy.Error"));
            this.btnCreateNewUpdatedBy.FlatAppearance.BorderSize = 0;
            this.btnCreateNewUpdatedBy.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnCreateNewUpdatedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCreateNewUpdatedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnCreateNewUpdatedBy, ((int)(resources.GetObject("btnCreateNewUpdatedBy.IconPadding"))));
            this.btnCreateNewUpdatedBy.Name = "btnCreateNewUpdatedBy";
            this.btnCreateNewUpdatedBy.TabStop = false;
            this.btnCreateNewUpdatedBy.UseVisualStyleBackColor = false;
            this.btnCreateNewUpdatedBy.Click += new System.EventHandler(this.btnCreateNewUpdatedBy_Click);
            // 
            // btnCreateNewToStage
            // 
            resources.ApplyResources(this.btnCreateNewToStage, "btnCreateNewToStage");
            this.btnCreateNewToStage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnCreateNewToStage, resources.GetString("btnCreateNewToStage.Error"));
            this.btnCreateNewToStage.FlatAppearance.BorderSize = 0;
            this.btnCreateNewToStage.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnCreateNewToStage, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCreateNewToStage.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnCreateNewToStage, ((int)(resources.GetObject("btnCreateNewToStage.IconPadding"))));
            this.btnCreateNewToStage.Name = "btnCreateNewToStage";
            this.btnCreateNewToStage.TabStop = false;
            this.btnCreateNewToStage.UseVisualStyleBackColor = false;
            this.btnCreateNewToStage.Click += new System.EventHandler(this.btnCreateNewToStage_Click);
            // 
            // lblMandatory4
            // 
            resources.ApplyResources(this.lblMandatory4, "lblMandatory4");
            this.errProvider.SetError(this.lblMandatory4, resources.GetString("lblMandatory4.Error"));
            this.lblMandatory4.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory4, ((int)(resources.GetObject("lblMandatory4.IconPadding"))));
            this.lblMandatory4.Name = "lblMandatory4";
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
            this.txtCustomer.ReadOnly = true;
            this.txtCustomer.TabStop = false;
            this.txtCustomer.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblDealVoucher
            // 
            resources.ApplyResources(this.lblDealVoucher, "lblDealVoucher");
            this.errProvider.SetError(this.lblDealVoucher, resources.GetString("lblDealVoucher.Error"));
            this.errProvider.SetIconAlignment(this.lblDealVoucher, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDealVoucher.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDealVoucher, ((int)(resources.GetObject("lblDealVoucher.IconPadding"))));
            this.lblDealVoucher.Name = "lblDealVoucher";
            this.lblDealVoucher.RequiredField = false;
            // 
            // txtDealVoucherNo
            // 
            this.txtDealVoucherNo.AcceptsReturn = true;
            resources.ApplyResources(this.txtDealVoucherNo, "txtDealVoucherNo");
            this.txtDealVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtDealVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtDealVoucherNo, resources.GetString("txtDealVoucherNo.Error"));
            this.txtDealVoucherNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtDealVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDealVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtDealVoucherNo, ((int)(resources.GetObject("txtDealVoucherNo.IconPadding"))));
            this.txtDealVoucherNo.isAllowNegative = false;
            this.txtDealVoucherNo.isAllowSpecialChar = false;
            this.txtDealVoucherNo.isNumbersOnly = false;
            this.txtDealVoucherNo.isNumeric = false;
            this.txtDealVoucherNo.isTouchable = false;
            this.txtDealVoucherNo.Name = "txtDealVoucherNo";
            this.txtDealVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDealVoucherNo.Enter += new System.EventHandler(this.txtDealVoucherNo_Enter);
            this.txtDealVoucherNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDealVoucherNo_KeyPress);
            this.txtDealVoucherNo.Leave += new System.EventHandler(this.txtDealVoucherNo_Leave);
            this.txtDealVoucherNo.MouseEnter += new System.EventHandler(this.txtDealVoucherNo_MouseEnter);
            this.txtDealVoucherNo.MouseLeave += new System.EventHandler(this.txtDealVoucherNo_MouseLeave);
            // 
            // lblCancelStatus
            // 
            resources.ApplyResources(this.lblCancelStatus, "lblCancelStatus");
            this.lblCancelStatus.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.lblCancelStatus, resources.GetString("lblCancelStatus.Error"));
            this.lblCancelStatus.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblCancelStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCancelStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCancelStatus, ((int)(resources.GetObject("lblCancelStatus.IconPadding"))));
            this.lblCancelStatus.Name = "lblCancelStatus";
            // 
            // lblNote2
            // 
            resources.ApplyResources(this.lblNote2, "lblNote2");
            this.errProvider.SetError(this.lblNote2, resources.GetString("lblNote2.Error"));
            this.errProvider.SetIconAlignment(this.lblNote2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblNote2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblNote2, ((int)(resources.GetObject("lblNote2.IconPadding"))));
            this.lblNote2.Name = "lblNote2";
            this.lblNote2.RequiredField = false;
            // 
            // txtNote2
            // 
            resources.ApplyResources(this.txtNote2, "txtNote2");
            this.txtNote2.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtNote2, resources.GetString("txtNote2.Error"));
            this.txtNote2.Format = null;
            this.errProvider.SetIconAlignment(this.txtNote2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtNote2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtNote2, ((int)(resources.GetObject("txtNote2.IconPadding"))));
            this.txtNote2.isAllowNegative = false;
            this.txtNote2.isAllowSpecialChar = false;
            this.txtNote2.isNumbersOnly = false;
            this.txtNote2.isNumeric = false;
            this.txtNote2.isTouchable = false;
            this.txtNote2.Name = "txtNote2";
            this.txtNote2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtNote2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNote2_KeyDown);
            // 
            // txtNote1
            // 
            resources.ApplyResources(this.txtNote1, "txtNote1");
            this.txtNote1.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtNote1, resources.GetString("txtNote1.Error"));
            this.txtNote1.Format = null;
            this.errProvider.SetIconAlignment(this.txtNote1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtNote1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtNote1, ((int)(resources.GetObject("txtNote1.IconPadding"))));
            this.txtNote1.isAllowNegative = false;
            this.txtNote1.isAllowSpecialChar = false;
            this.txtNote1.isNumbersOnly = false;
            this.txtNote1.isNumeric = false;
            this.txtNote1.isTouchable = false;
            this.txtNote1.Name = "txtNote1";
            this.txtNote1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbUpdatedBy
            // 
            resources.ApplyResources(this.cmbUpdatedBy, "cmbUpdatedBy");
            this.cmbUpdatedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbUpdatedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbUpdatedBy.DropDownHeight = 300;
            this.cmbUpdatedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbUpdatedBy, resources.GetString("cmbUpdatedBy.Error"));
            this.cmbUpdatedBy.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbUpdatedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbUpdatedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbUpdatedBy, ((int)(resources.GetObject("cmbUpdatedBy.IconPadding"))));
            this.cmbUpdatedBy.Name = "cmbUpdatedBy";
            // 
            // cmbToStage
            // 
            resources.ApplyResources(this.cmbToStage, "cmbToStage");
            this.cmbToStage.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbToStage.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbToStage.DropDownHeight = 300;
            this.cmbToStage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbToStage, resources.GetString("cmbToStage.Error"));
            this.cmbToStage.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbToStage, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbToStage.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbToStage, ((int)(resources.GetObject("cmbToStage.IconPadding"))));
            this.cmbToStage.Name = "cmbToStage";
            // 
            // lblNote1
            // 
            resources.ApplyResources(this.lblNote1, "lblNote1");
            this.errProvider.SetError(this.lblNote1, resources.GetString("lblNote1.Error"));
            this.errProvider.SetIconAlignment(this.lblNote1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblNote1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblNote1, ((int)(resources.GetObject("lblNote1.IconPadding"))));
            this.lblNote1.Name = "lblNote1";
            this.lblNote1.RequiredField = false;
            // 
            // lblUpdatedBy
            // 
            resources.ApplyResources(this.lblUpdatedBy, "lblUpdatedBy");
            this.errProvider.SetError(this.lblUpdatedBy, resources.GetString("lblUpdatedBy.Error"));
            this.errProvider.SetIconAlignment(this.lblUpdatedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblUpdatedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblUpdatedBy, ((int)(resources.GetObject("lblUpdatedBy.IconPadding"))));
            this.lblUpdatedBy.Name = "lblUpdatedBy";
            this.lblUpdatedBy.RequiredField = false;
            // 
            // lblToStage
            // 
            resources.ApplyResources(this.lblToStage, "lblToStage");
            this.errProvider.SetError(this.lblToStage, resources.GetString("lblToStage.Error"));
            this.errProvider.SetIconAlignment(this.lblToStage, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblToStage.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblToStage, ((int)(resources.GetObject("lblToStage.IconPadding"))));
            this.lblToStage.Name = "lblToStage";
            this.lblToStage.RequiredField = false;
            // 
            // lblFromStage
            // 
            resources.ApplyResources(this.lblFromStage, "lblFromStage");
            this.errProvider.SetError(this.lblFromStage, resources.GetString("lblFromStage.Error"));
            this.errProvider.SetIconAlignment(this.lblFromStage, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblFromStage.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblFromStage, ((int)(resources.GetObject("lblFromStage.IconPadding"))));
            this.lblFromStage.Name = "lblFromStage";
            this.lblFromStage.RequiredField = false;
            // 
            // lblDealName
            // 
            resources.ApplyResources(this.lblDealName, "lblDealName");
            this.errProvider.SetError(this.lblDealName, resources.GetString("lblDealName.Error"));
            this.errProvider.SetIconAlignment(this.lblDealName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDealName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDealName, ((int)(resources.GetObject("lblDealName.IconPadding"))));
            this.lblDealName.Name = "lblDealName";
            this.lblDealName.RequiredField = false;
            // 
            // cmbFromStage
            // 
            resources.ApplyResources(this.cmbFromStage, "cmbFromStage");
            this.cmbFromStage.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFromStage.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFromStage.DropDownHeight = 300;
            this.cmbFromStage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbFromStage, resources.GetString("cmbFromStage.Error"));
            this.cmbFromStage.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbFromStage, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbFromStage.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbFromStage, ((int)(resources.GetObject("cmbFromStage.IconPadding"))));
            this.cmbFromStage.Name = "cmbFromStage";
            // 
            // txtDealName
            // 
            resources.ApplyResources(this.txtDealName, "txtDealName");
            this.txtDealName.BackColor = System.Drawing.SystemColors.Window;
            this.txtDealName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtDealName, resources.GetString("txtDealName.Error"));
            this.txtDealName.Format = null;
            this.errProvider.SetIconAlignment(this.txtDealName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDealName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtDealName, ((int)(resources.GetObject("txtDealName.IconPadding"))));
            this.txtDealName.isAllowNegative = false;
            this.txtDealName.isAllowSpecialChar = false;
            this.txtDealName.isNumbersOnly = false;
            this.txtDealName.isNumeric = false;
            this.txtDealName.isTouchable = false;
            this.txtDealName.Name = "txtDealName";
            this.txtDealName.ReadOnly = true;
            this.txtDealName.TabStop = false;
            this.txtDealName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.errProvider.SetError(this.lblMandatory2, resources.GetString("lblMandatory2.Error"));
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory2, ((int)(resources.GetObject("lblMandatory2.IconPadding"))));
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.errProvider.SetError(this.lblMandatory3, resources.GetString("lblMandatory3.Error"));
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory3, ((int)(resources.GetObject("lblMandatory3.IconPadding"))));
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // dtVoucherDate
            // 
            resources.ApplyResources(this.dtVoucherDate, "dtVoucherDate");
            this.dtVoucherDate.BackColor = System.Drawing.Color.Transparent;
            this.dtVoucherDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtVoucherDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtVoucherDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtVoucherDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtVoucherDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtVoucherDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtVoucherDate.Checked = true;
            this.dtVoucherDate.DisableCheckingFinancialPeriod = false;
            this.dtVoucherDate.DisbaleDateTimeFormat = false;
            this.dtVoucherDate.DisbaleShortDateTimeFormat = false;
            this.errProvider.SetError(this.dtVoucherDate, resources.GetString("dtVoucherDate.Error"));
            this.dtVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtVoucherDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtVoucherDate, ((int)(resources.GetObject("dtVoucherDate.IconPadding"))));
            this.dtVoucherDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtVoucherDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtVoucherDate.Name = "dtVoucherDate";
            this.dtVoucherDate.TabStop = false;
            this.dtVoucherDate.Value = new System.DateTime(2019, 5, 21, 10, 14, 19, 592);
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
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.txtVoucherNo.DataSource = null;
            this.errProvider.SetError(this.txtVoucherNo, resources.GetString("txtVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.txtVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtVoucherNo, ((int)(resources.GetObject("txtVoucherNo.IconPadding"))));
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.SelectedIndex = -1;
            this.txtVoucherNo.SelectedItem = null;
            this.txtVoucherNo.TabStop = false;
            // 
            // lblVoucherDate
            // 
            resources.ApplyResources(this.lblVoucherDate, "lblVoucherDate");
            this.errProvider.SetError(this.lblVoucherDate, resources.GetString("lblVoucherDate.Error"));
            this.errProvider.SetIconAlignment(this.lblVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblVoucherDate, ((int)(resources.GetObject("lblVoucherDate.IconPadding"))));
            this.lblVoucherDate.Name = "lblVoucherDate";
            this.lblVoucherDate.RequiredField = false;
            // 
            // frmStageUpdate
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmStageUpdate";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.frmUpdateStage_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmUpdateStage_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.frmUpdateStage_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.frmUpdateStage_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.frmStageUpdate_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.frmUpdateStage_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.frmUpdateStage_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.frmUpdateStage_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.frmUpdateStage_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmUpdateStage_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.frmUpdateStage_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.frmUpdateStage_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private User_Controls.atDealInfo atDealInfo;
        private atACCFramework.UserControls.atButton btnCreateNewFromStage;
        private atACCFramework.UserControls.atButton btnCreateNewUpdatedBy;
        private atACCFramework.UserControls.atButton btnCreateNewToStage;
        private System.Windows.Forms.Label lblMandatory4;
        private System.Windows.Forms.Label lblMandatory3;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atLabel lblDealVoucher;
        private atACCFramework.UserControls.TextBoxExt txtDealVoucherNo;
        private System.Windows.Forms.Label lblCancelStatus;
        private atACCFramework.UserControls.atLabel lblNote2;
        private atACCFramework.UserControls.TextBoxExt txtNote2;
        private atACCFramework.UserControls.TextBoxExt txtNote1;
        private atACCFramework.UserControls.ComboBoxExt cmbUpdatedBy;
        private atACCFramework.UserControls.ComboBoxExt cmbToStage;
        private atACCFramework.UserControls.atLabel lblNote1;
        private atACCFramework.UserControls.atLabel lblUpdatedBy;
        private atACCFramework.UserControls.atLabel lblToStage;
        private atACCFramework.UserControls.atLabel lblFromStage;
        private atACCFramework.UserControls.atLabel lblDealName;
        private atACCFramework.UserControls.ComboBoxExt cmbFromStage;
        private atACCFramework.UserControls.TextBoxExt txtDealName;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
    }
}