namespace atACC.CRM.Transactions
{
    partial class frmWarrantyRenewal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmWarrantyRenewal));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.btnNewReneweddBy = new atACCFramework.UserControls.atButton();
            this.lblRegisteredBy = new atACCFramework.UserControls.atLabel();
            this.cmbRenewedBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCancelStatus = new System.Windows.Forms.Label();
            this.lblPaymentCap = new atACCFramework.UserControls.atLabel();
            this.lblTotalPaymentValue = new atACCFramework.UserControls.atNumericLabel();
            this.dgWarrantyDeatils = new atACCFramework.UserControls.atGridView();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblParty = new atACCFramework.UserControls.atLabel();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.btnPayment = new atACCFramework.UserControls.atButton();
            this.bindWarrantyRenewalDTL = new System.Windows.Forms.BindingSource(this.components);
            this.Col_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_FK_WarrantyRenewalHDRID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ProductOrService = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_FK_ProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_FK_ServiceID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ItemNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SerialNo1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SerialNo2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_StartDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.Col_EndDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgWarrantyDeatils)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindWarrantyRenewalDTL)).BeginInit();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.btnPayment);
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            this.panel1.Controls.SetChildIndex(this.btnPayment, 0);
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
            this.pnlMain.Controls.Add(this.btnNewReneweddBy);
            this.pnlMain.Controls.Add(this.lblRegisteredBy);
            this.pnlMain.Controls.Add(this.cmbRenewedBy);
            this.pnlMain.Controls.Add(this.lblCancelStatus);
            this.pnlMain.Controls.Add(this.lblPaymentCap);
            this.pnlMain.Controls.Add(this.lblTotalPaymentValue);
            this.pnlMain.Controls.Add(this.dgWarrantyDeatils);
            this.pnlMain.Controls.Add(this.txtParty);
            this.pnlMain.Controls.Add(this.lblParty);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblRemarks);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // btnNewReneweddBy
            // 
            resources.ApplyResources(this.btnNewReneweddBy, "btnNewReneweddBy");
            this.btnNewReneweddBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnNewReneweddBy, resources.GetString("btnNewReneweddBy.Error"));
            this.btnNewReneweddBy.FlatAppearance.BorderSize = 0;
            this.btnNewReneweddBy.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnNewReneweddBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnNewReneweddBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnNewReneweddBy, ((int)(resources.GetObject("btnNewReneweddBy.IconPadding"))));
            this.btnNewReneweddBy.Name = "btnNewReneweddBy";
            this.btnNewReneweddBy.TabStop = false;
            this.btnNewReneweddBy.UseVisualStyleBackColor = false;
            this.btnNewReneweddBy.Click += new System.EventHandler(this.btnNewReneweddBy_Click);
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
            // lblPaymentCap
            // 
            resources.ApplyResources(this.lblPaymentCap, "lblPaymentCap");
            this.errProvider.SetError(this.lblPaymentCap, resources.GetString("lblPaymentCap.Error"));
            this.errProvider.SetIconAlignment(this.lblPaymentCap, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPaymentCap.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblPaymentCap, ((int)(resources.GetObject("lblPaymentCap.IconPadding"))));
            this.lblPaymentCap.Name = "lblPaymentCap";
            this.lblPaymentCap.RequiredField = false;
            // 
            // lblTotalPaymentValue
            // 
            resources.ApplyResources(this.lblTotalPaymentValue, "lblTotalPaymentValue");
            this.lblTotalPaymentValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.lblTotalPaymentValue, resources.GetString("lblTotalPaymentValue.Error"));
            this.lblTotalPaymentValue.ForeColor = System.Drawing.Color.Black;
            this.lblTotalPaymentValue.Format = "N2";
            this.errProvider.SetIconAlignment(this.lblTotalPaymentValue, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTotalPaymentValue.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTotalPaymentValue, ((int)(resources.GetObject("lblTotalPaymentValue.IconPadding"))));
            this.lblTotalPaymentValue.Name = "lblTotalPaymentValue";
            this.lblTotalPaymentValue.RequiredField = false;
            this.lblTotalPaymentValue.UseCompatibleTextRendering = true;
            this.lblTotalPaymentValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // dgWarrantyDeatils
            // 
            resources.ApplyResources(this.dgWarrantyDeatils, "dgWarrantyDeatils");
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgWarrantyDeatils.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgWarrantyDeatils.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgWarrantyDeatils.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_id,
            this.col_SlNo,
            this.Col_FK_WarrantyRenewalHDRID,
            this.col_ProductOrService,
            this.Col_FK_ProductID,
            this.Col_FK_ServiceID,
            this.Col_Name,
            this.Col_ItemNote,
            this.Col_SerialNo1,
            this.Col_SerialNo2,
            this.Col_StartDate,
            this.Col_EndDate});
            this.dgWarrantyDeatils.EnableHeadersVisualStyles = false;
            this.dgWarrantyDeatils.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgWarrantyDeatils, resources.GetString("dgWarrantyDeatils.Error"));
            this.errProvider.SetIconAlignment(this.dgWarrantyDeatils, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgWarrantyDeatils.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgWarrantyDeatils, ((int)(resources.GetObject("dgWarrantyDeatils.IconPadding"))));
            this.dgWarrantyDeatils.LastKey = System.Windows.Forms.Keys.None;
            this.dgWarrantyDeatils.Name = "dgWarrantyDeatils";
            this.dgWarrantyDeatils.sGridID = null;
            this.dgWarrantyDeatils.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgWarrantyDeatils_CellEnter);
            this.dgWarrantyDeatils.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgWarrantyDeatils_CellValidating);
            this.dgWarrantyDeatils.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgWarrantyDeatils_DataError);
            this.dgWarrantyDeatils.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgWarrantyDeatils_EditingControlShowing);
            this.dgWarrantyDeatils.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgWarrantyDeatils_RowsAdded);
            this.dgWarrantyDeatils.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgWarrantyDeatils_RowsRemoved);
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
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.errProvider.SetError(this.lblMandatory1, resources.GetString("lblMandatory1.Error"));
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory1, ((int)(resources.GetObject("lblMandatory1.IconPadding"))));
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblRemarks
            // 
            resources.ApplyResources(this.lblRemarks, "lblRemarks");
            this.errProvider.SetError(this.lblRemarks, resources.GetString("lblRemarks.Error"));
            this.errProvider.SetIconAlignment(this.lblRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRemarks.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRemarks, ((int)(resources.GetObject("lblRemarks.IconPadding"))));
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
            // 
            // txtRemarks
            // 
            this.txtRemarks.AcceptsReturn = true;
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtRemarks, resources.GetString("txtRemarks.Error"));
            this.txtRemarks.Format = null;
            this.errProvider.SetIconAlignment(this.txtRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtRemarks.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtRemarks, ((int)(resources.GetObject("txtRemarks.IconPadding"))));
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isAllowSpecialChar = false;
            this.txtRemarks.isNumbersOnly = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isTouchable = false;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnPayment
            // 
            resources.ApplyResources(this.btnPayment, "btnPayment");
            this.btnPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnPayment, resources.GetString("btnPayment.Error"));
            this.btnPayment.FlatAppearance.BorderSize = 0;
            this.btnPayment.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnPayment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnPayment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnPayment, ((int)(resources.GetObject("btnPayment.IconPadding"))));
            this.btnPayment.Name = "btnPayment";
            this.btnPayment.TabStop = false;
            this.btnPayment.UseVisualStyleBackColor = false;
            this.btnPayment.Click += new System.EventHandler(this.btnPayment_Click);
            // 
            // Col_id
            // 
            this.Col_id.DataPropertyName = "id";
            resources.ApplyResources(this.Col_id, "Col_id");
            this.Col_id.Name = "Col_id";
            // 
            // col_SlNo
            // 
            this.col_SlNo.DataPropertyName = "SlNo";
            resources.ApplyResources(this.col_SlNo, "col_SlNo");
            this.col_SlNo.Name = "col_SlNo";
            this.col_SlNo.ReadOnly = true;
            // 
            // Col_FK_WarrantyRenewalHDRID
            // 
            this.Col_FK_WarrantyRenewalHDRID.DataPropertyName = "FK_WarrantyRenewalHDRID";
            resources.ApplyResources(this.Col_FK_WarrantyRenewalHDRID, "Col_FK_WarrantyRenewalHDRID");
            this.Col_FK_WarrantyRenewalHDRID.Name = "Col_FK_WarrantyRenewalHDRID";
            // 
            // col_ProductOrService
            // 
            this.col_ProductOrService.DataPropertyName = "ProductOrServiceType";
            this.col_ProductOrService.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_ProductOrService.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_ProductOrService, "col_ProductOrService");
            this.col_ProductOrService.Name = "col_ProductOrService";
            // 
            // Col_FK_ProductID
            // 
            this.Col_FK_ProductID.DataPropertyName = "FK_ProductID";
            resources.ApplyResources(this.Col_FK_ProductID, "Col_FK_ProductID");
            this.Col_FK_ProductID.Name = "Col_FK_ProductID";
            // 
            // Col_FK_ServiceID
            // 
            this.Col_FK_ServiceID.DataPropertyName = "FK_ServiceID";
            resources.ApplyResources(this.Col_FK_ServiceID, "Col_FK_ServiceID");
            this.Col_FK_ServiceID.Name = "Col_FK_ServiceID";
            // 
            // Col_Name
            // 
            this.Col_Name.DataPropertyName = "Name";
            resources.ApplyResources(this.Col_Name, "Col_Name");
            this.Col_Name.Name = "Col_Name";
            // 
            // Col_ItemNote
            // 
            this.Col_ItemNote.DataPropertyName = "ItemNote";
            resources.ApplyResources(this.Col_ItemNote, "Col_ItemNote");
            this.Col_ItemNote.Name = "Col_ItemNote";
            // 
            // Col_SerialNo1
            // 
            this.Col_SerialNo1.DataPropertyName = "SerialNo1";
            resources.ApplyResources(this.Col_SerialNo1, "Col_SerialNo1");
            this.Col_SerialNo1.Name = "Col_SerialNo1";
            // 
            // Col_SerialNo2
            // 
            this.Col_SerialNo2.DataPropertyName = "SerialNo2";
            resources.ApplyResources(this.Col_SerialNo2, "Col_SerialNo2");
            this.Col_SerialNo2.Name = "Col_SerialNo2";
            // 
            // Col_StartDate
            // 
            this.Col_StartDate.DataPropertyName = "StartDate";
            resources.ApplyResources(this.Col_StartDate, "Col_StartDate");
            this.Col_StartDate.Name = "Col_StartDate";
            // 
            // Col_EndDate
            // 
            this.Col_EndDate.DataPropertyName = "EndDate";
            resources.ApplyResources(this.Col_EndDate, "Col_EndDate");
            this.Col_EndDate.Name = "Col_EndDate";
            // 
            // frmWarrantyRenewal
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmWarrantyRenewal";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.frmWarrantyRenewal_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmWarrantyRenewal_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.frmWarrantyRenewal_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.frmWarrantyRenewal_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.frmWarrantyRenewal_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.frmWarrantyRenewal_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.frmWarrantyRenewal_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.frmWarrantyRenewal_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.frmWarrantyRenewal_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmWarrantyRenewal_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.frmWarrantyRenewal_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.frmWarrantyRenewal_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.frmWarrantyRenewal_atBeforeSearch);
            this.Load += new System.EventHandler(this.frmWarrantyRenewal_Load);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgWarrantyDeatils)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindWarrantyRenewalDTL)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private atACCFramework.UserControls.atLabel lblParty;
        private System.Windows.Forms.Label lblMandatory1;
        private atACCFramework.UserControls.atGridView dgWarrantyDeatils;
        private atACCFramework.UserControls.atButton btnPayment;
        private atACCFramework.UserControls.atLabel lblPaymentCap;
        private atACCFramework.UserControls.atNumericLabel lblTotalPaymentValue;
        private System.Windows.Forms.BindingSource bindWarrantyRenewalDTL;
        private System.Windows.Forms.Label lblCancelStatus;
        private atACCFramework.UserControls.atButton btnNewReneweddBy;
        private atACCFramework.UserControls.atLabel lblRegisteredBy;
        private atACCFramework.UserControls.ComboBoxExt cmbRenewedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_FK_WarrantyRenewalHDRID;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_ProductOrService;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_FK_ProductID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_FK_ServiceID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ItemNote;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SerialNo1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SerialNo2;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn Col_StartDate;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn Col_EndDate;
    }
}