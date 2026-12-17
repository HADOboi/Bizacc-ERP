namespace atACC.CRM.Transactions
{
    partial class frmAdvancePayment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAdvancePayment));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.btnNewParty = new atACCFramework.UserControls.atButton();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.atDealInfo = new atACC.CRM.Transactions.User_Controls.atDealInfo();
            this.dgPayment = new atACCFramework.UserControls.atGridView();
            this.lblParty = new atACCFramework.UserControls.atLabel();
            this.lblCancelStatus = new System.Windows.Forms.Label();
            this.btnCreateAssignedTo = new atACCFramework.UserControls.atButton();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblDealVoucher = new atACCFramework.UserControls.atLabel();
            this.txtDealVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.txtComments = new atACCFramework.UserControls.TextBoxExt();
            this.cmbCashier = new atACCFramework.UserControls.ComboBoxExt();
            this.lblComments = new atACCFramework.UserControls.atLabel();
            this.lblAssignedTo = new atACCFramework.UserControls.atLabel();
            this.lblDealName = new atACCFramework.UserControls.atLabel();
            this.txtDealName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalPayment = new atACCFramework.UserControls.atNumericLabel();
            this.atlblTot = new atACCFramework.UserControls.atLabel();
            this.bindPayment = new System.Windows.Forms.BindingSource(this.components);
            this.colMode = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colAccount = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colInstrumentStatus = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colInstrumentNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colInstrumentDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPayment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindPayment)).BeginInit();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.lblTotalPayment);
            this.panel1.Controls.Add(this.atlblTot);
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            this.panel1.Controls.SetChildIndex(this.atlblTot, 0);
            this.panel1.Controls.SetChildIndex(this.lblTotalPayment, 0);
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.btnNewParty);
            this.pnlMain.Controls.Add(this.txtParty);
            this.pnlMain.Controls.Add(this.atDealInfo);
            this.pnlMain.Controls.Add(this.dgPayment);
            this.pnlMain.Controls.Add(this.lblParty);
            this.pnlMain.Controls.Add(this.lblCancelStatus);
            this.pnlMain.Controls.Add(this.btnCreateAssignedTo);
            this.pnlMain.Controls.Add(this.lblMandatory4);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblDealVoucher);
            this.pnlMain.Controls.Add(this.txtDealVoucherNo);
            this.pnlMain.Controls.Add(this.txtComments);
            this.pnlMain.Controls.Add(this.cmbCashier);
            this.pnlMain.Controls.Add(this.lblComments);
            this.pnlMain.Controls.Add(this.lblAssignedTo);
            this.pnlMain.Controls.Add(this.lblDealName);
            this.pnlMain.Controls.Add(this.txtDealName);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.label1);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // btnNewParty
            // 
            resources.ApplyResources(this.btnNewParty, "btnNewParty");
            this.btnNewParty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnNewParty, resources.GetString("btnNewParty.Error"));
            this.btnNewParty.FlatAppearance.BorderSize = 0;
            this.btnNewParty.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnNewParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnNewParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnNewParty, ((int)(resources.GetObject("btnNewParty.IconPadding"))));
            this.btnNewParty.Name = "btnNewParty";
            this.btnNewParty.TabStop = false;
            this.btnNewParty.UseVisualStyleBackColor = false;
            this.btnNewParty.Click += new System.EventHandler(this.btnNewParty_Click);
            // 
            // txtParty
            // 
            this.txtParty.AcceptsReturn = true;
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
            this.txtParty.ReadOnly = true;
            this.txtParty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // dgPayment
            // 
            resources.ApplyResources(this.dgPayment, "dgPayment");
            this.dgPayment.AllowUserToOrderColumns = true;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgPayment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgPayment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgPayment.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMode,
            this.colAccount,
            this.colInstrumentStatus,
            this.colInstrumentNo,
            this.colCardType,
            this.colInstrumentDate,
            this.colAmount});
            this.dgPayment.EnableHeadersVisualStyles = false;
            this.dgPayment.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgPayment, resources.GetString("dgPayment.Error"));
            this.errProvider.SetIconAlignment(this.dgPayment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgPayment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgPayment, ((int)(resources.GetObject("dgPayment.IconPadding"))));
            this.dgPayment.LastKey = System.Windows.Forms.Keys.None;
            this.dgPayment.Name = "dgPayment";
            this.dgPayment.sGridID = null;
            this.dgPayment.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgPayment_CellBeginEdit);
            this.dgPayment.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgPayment_CellEndEdit);
            this.dgPayment.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgPayment_CellValidating);
            this.dgPayment.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgPayment_DataError);
            this.dgPayment.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgPayment_EditingControlShowing);
            this.dgPayment.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgPayment_RowsRemoved);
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
            // btnCreateAssignedTo
            // 
            resources.ApplyResources(this.btnCreateAssignedTo, "btnCreateAssignedTo");
            this.btnCreateAssignedTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnCreateAssignedTo, resources.GetString("btnCreateAssignedTo.Error"));
            this.btnCreateAssignedTo.FlatAppearance.BorderSize = 0;
            this.btnCreateAssignedTo.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnCreateAssignedTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCreateAssignedTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnCreateAssignedTo, ((int)(resources.GetObject("btnCreateAssignedTo.IconPadding"))));
            this.btnCreateAssignedTo.Name = "btnCreateAssignedTo";
            this.btnCreateAssignedTo.TabStop = false;
            this.btnCreateAssignedTo.Tag = "";
            this.btnCreateAssignedTo.UseVisualStyleBackColor = false;
            this.btnCreateAssignedTo.Click += new System.EventHandler(this.btnCreateAssignedTo_Click);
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
            // txtComments
            // 
            resources.ApplyResources(this.txtComments, "txtComments");
            this.txtComments.BackColor = System.Drawing.SystemColors.Window;
            this.txtComments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtComments, resources.GetString("txtComments.Error"));
            this.txtComments.Format = null;
            this.errProvider.SetIconAlignment(this.txtComments, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtComments.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtComments, ((int)(resources.GetObject("txtComments.IconPadding"))));
            this.txtComments.isAllowNegative = false;
            this.txtComments.isAllowSpecialChar = false;
            this.txtComments.isNumbersOnly = false;
            this.txtComments.isNumeric = false;
            this.txtComments.isTouchable = false;
            this.txtComments.Name = "txtComments";
            this.txtComments.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtComments.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtComments_KeyDown);
            // 
            // cmbCashier
            // 
            resources.ApplyResources(this.cmbCashier, "cmbCashier");
            this.cmbCashier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCashier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCashier.DropDownHeight = 300;
            this.cmbCashier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbCashier, resources.GetString("cmbCashier.Error"));
            this.cmbCashier.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbCashier, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCashier.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbCashier, ((int)(resources.GetObject("cmbCashier.IconPadding"))));
            this.cmbCashier.Name = "cmbCashier";
            // 
            // lblComments
            // 
            resources.ApplyResources(this.lblComments, "lblComments");
            this.errProvider.SetError(this.lblComments, resources.GetString("lblComments.Error"));
            this.errProvider.SetIconAlignment(this.lblComments, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblComments.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblComments, ((int)(resources.GetObject("lblComments.IconPadding"))));
            this.lblComments.Name = "lblComments";
            this.lblComments.RequiredField = false;
            // 
            // lblAssignedTo
            // 
            resources.ApplyResources(this.lblAssignedTo, "lblAssignedTo");
            this.errProvider.SetError(this.lblAssignedTo, resources.GetString("lblAssignedTo.Error"));
            this.errProvider.SetIconAlignment(this.lblAssignedTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAssignedTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAssignedTo, ((int)(resources.GetObject("lblAssignedTo.IconPadding"))));
            this.lblAssignedTo.Name = "lblAssignedTo";
            this.lblAssignedTo.RequiredField = false;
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
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errProvider.SetError(this.label1, resources.GetString("label1.Error"));
            this.label1.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
            // 
            // lblTotalPayment
            // 
            resources.ApplyResources(this.lblTotalPayment, "lblTotalPayment");
            this.lblTotalPayment.BackColor = System.Drawing.SystemColors.Window;
            this.lblTotalPayment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.lblTotalPayment, resources.GetString("lblTotalPayment.Error"));
            this.lblTotalPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.lblTotalPayment.Format = "N2";
            this.errProvider.SetIconAlignment(this.lblTotalPayment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTotalPayment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTotalPayment, ((int)(resources.GetObject("lblTotalPayment.IconPadding"))));
            this.lblTotalPayment.Name = "lblTotalPayment";
            this.lblTotalPayment.RequiredField = false;
            this.lblTotalPayment.UseCompatibleTextRendering = true;
            this.lblTotalPayment.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atlblTot
            // 
            resources.ApplyResources(this.atlblTot, "atlblTot");
            this.atlblTot.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.atlblTot, resources.GetString("atlblTot.Error"));
            this.errProvider.SetIconAlignment(this.atlblTot, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atlblTot.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atlblTot, ((int)(resources.GetObject("atlblTot.IconPadding"))));
            this.atlblTot.Name = "atlblTot";
            this.atlblTot.RequiredField = false;
            // 
            // colMode
            // 
            this.colMode.DataPropertyName = "FK_MVInstrumentTypeID";
            this.colMode.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colMode.FillWeight = 29.23353F;
            this.colMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colMode, "colMode");
            this.colMode.Name = "colMode";
            // 
            // colAccount
            // 
            this.colAccount.DataPropertyName = "FK_AccountID";
            this.colAccount.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colAccount.FillWeight = 259.3085F;
            this.colAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colAccount, "colAccount");
            this.colAccount.Name = "colAccount";
            this.colAccount.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colAccount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colInstrumentStatus
            // 
            this.colInstrumentStatus.DataPropertyName = "FK_MasterTypeID";
            this.colInstrumentStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colInstrumentStatus, "colInstrumentStatus");
            this.colInstrumentStatus.Name = "colInstrumentStatus";
            // 
            // colInstrumentNo
            // 
            this.colInstrumentNo.DataPropertyName = "InstrumentNo";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colInstrumentNo.DefaultCellStyle = dataGridViewCellStyle11;
            this.colInstrumentNo.FillWeight = 0.0222787F;
            resources.ApplyResources(this.colInstrumentNo, "colInstrumentNo");
            this.colInstrumentNo.Name = "colInstrumentNo";
            this.colInstrumentNo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colInstrumentNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCardType
            // 
            this.colCardType.DataPropertyName = "FK_MVCardType";
            this.colCardType.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colCardType.FillWeight = 0.0222787F;
            this.colCardType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colCardType, "colCardType");
            this.colCardType.Name = "colCardType";
            // 
            // colInstrumentDate
            // 
            this.colInstrumentDate.DataPropertyName = "InstrumentDate";
            resources.ApplyResources(this.colInstrumentDate, "colInstrumentDate");
            this.colInstrumentDate.Name = "colInstrumentDate";
            this.colInstrumentDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colInstrumentDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colAmount
            // 
            this.colAmount.DataPropertyName = "Payment";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAmount.DefaultCellStyle = dataGridViewCellStyle12;
            this.colAmount.FillWeight = 0.0222787F;
            resources.ApplyResources(this.colAmount, "colAmount");
            this.colAmount.Name = "colAmount";
            // 
            // frmAdvancePayment
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmAdvancePayment";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.frmAdvancePayment_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmAdvancePayment_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.frmAdvancePayment_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.frmAdvancePayment_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.frmAdvancePayment_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.frmAdvancePayment_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.frmAdvancePayment_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.frmAdvancePayment_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.frmAdvancePayment_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmAdvancePayment_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.frmAdvancePayment_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.frmAdvancePayment_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.frmAdvancePayment_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPayment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindPayment)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private System.Windows.Forms.Label lblCancelStatus;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblParty;
        private User_Controls.atDealInfo atDealInfo;
        private atACCFramework.UserControls.atButton btnCreateAssignedTo;
        private System.Windows.Forms.Label lblMandatory4;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atLabel lblDealVoucher;
        private atACCFramework.UserControls.TextBoxExt txtDealVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtComments;
        private atACCFramework.UserControls.ComboBoxExt cmbCashier;
        private atACCFramework.UserControls.atLabel lblComments;
        private atACCFramework.UserControls.atLabel lblAssignedTo;
        private atACCFramework.UserControls.atLabel lblDealName;
        private atACCFramework.UserControls.TextBoxExt txtDealName;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atNumericLabel lblTotalPayment;
        private atACCFramework.UserControls.atLabel atlblTot;
        private atACCFramework.UserControls.atGridView dgPayment;
        private System.Windows.Forms.BindingSource bindPayment;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private atACCFramework.UserControls.atButton btnNewParty;
        private System.Windows.Forms.DataGridViewComboBoxColumn colMode;
        private System.Windows.Forms.DataGridViewComboBoxColumn colAccount;
        private System.Windows.Forms.DataGridViewComboBoxColumn colInstrumentStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInstrumentNo;
        private System.Windows.Forms.DataGridViewComboBoxColumn colCardType;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn colInstrumentDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
    }
}