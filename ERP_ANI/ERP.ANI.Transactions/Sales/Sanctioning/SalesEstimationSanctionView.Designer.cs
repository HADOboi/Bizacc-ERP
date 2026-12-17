namespace atACC.ANI.Transactions
{
    partial class SalesEstimationSanctionView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalesEstimationSanctionView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.chkallparty = new System.Windows.Forms.CheckBox();
            this.cmbParty = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCashParty = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.imgSearch = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chkSelectAll = new System.Windows.Forms.CheckBox();
            this.btnShow = new atACCFramework.UserControls.atButton();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.dtTo = new atACCFramework.UserControls.atDateTimePicker();
            this.dtFrom = new atACCFramework.UserControls.atDateTimePicker();
            this.pnlGrid = new atACCFramework.UserControls.atPanel();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.col_VoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VoucherDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_CashorParty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PartyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VoucherAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Sanctioned = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.col_CurrentUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_CurrentStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SanctionStatus = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bindDtl = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgSearch)).BeginInit();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtl)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.Controls.Add(this.chkallparty);
            this.pnlHeader.Controls.Add(this.cmbParty);
            this.pnlHeader.Controls.Add(this.lblCashParty);
            this.pnlHeader.Controls.Add(this.txtVoucherNo);
            this.pnlHeader.Controls.Add(this.imgSearch);
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Controls.Add(this.chkSelectAll);
            this.pnlHeader.Controls.Add(this.btnShow);
            this.pnlHeader.Controls.Add(this.atLabel1);
            this.pnlHeader.Controls.Add(this.dtTo);
            this.pnlHeader.Controls.Add(this.dtFrom);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // chkallparty
            // 
            resources.ApplyResources(this.chkallparty, "chkallparty");
            this.chkallparty.Checked = true;
            this.chkallparty.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkallparty.Name = "chkallparty";
            this.chkallparty.UseVisualStyleBackColor = true;
            this.chkallparty.CheckedChanged += new System.EventHandler(this.chkallparty_CheckedChanged);
            // 
            // cmbParty
            // 
            resources.ApplyResources(this.cmbParty, "cmbParty");
            this.cmbParty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbParty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbParty.DropDownHeight = 300;
            this.cmbParty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbParty.DropDownWidth = 210;
            this.cmbParty.FormattingEnabled = true;
            this.cmbParty.Name = "cmbParty";
            // 
            // lblCashParty
            // 
            resources.ApplyResources(this.lblCashParty, "lblCashParty");
            this.lblCashParty.Editable = false;
            this.lblCashParty.Edited = false;
            this.lblCashParty.Name = "lblCashParty";
            this.lblCashParty.RequiredField = false;
            // 
            // txtVoucherNo
            // 
            this.txtVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVoucherNo.Format = null;
            this.txtVoucherNo.isAllowNegative = false;
            this.txtVoucherNo.isAllowSpecialChar = false;
            this.txtVoucherNo.isNumbersOnly = false;
            this.txtVoucherNo.isNumeric = false;
            this.txtVoucherNo.isReverseSign = false;
            this.txtVoucherNo.isTouchable = false;
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtVoucherNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVoucherNo_KeyDown);
            // 
            // imgSearch
            // 
            resources.ApplyResources(this.imgSearch, "imgSearch");
            this.imgSearch.Name = "imgSearch";
            this.imgSearch.TabStop = false;
            this.imgSearch.Click += new System.EventHandler(this.imgSearch_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // chkSelectAll
            // 
            resources.ApplyResources(this.chkSelectAll, "chkSelectAll");
            this.chkSelectAll.Name = "chkSelectAll";
            this.chkSelectAll.UseVisualStyleBackColor = true;
            this.chkSelectAll.CheckedChanged += new System.EventHandler(this.chkSelectAll_CheckedChanged);
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnShow.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnShow, "btnShow");
            this.btnShow.ForeColor = System.Drawing.Color.White;
            this.btnShow.Name = "btnShow";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // dtTo
            // 
            this.dtTo.BackColor = System.Drawing.Color.Transparent;
            this.dtTo.CalendarFont = new System.Drawing.Font("Open Sans", 8.25F);
            this.dtTo.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtTo.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtTo.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtTo.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtTo.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtTo.Checked = true;
            resources.ApplyResources(this.dtTo, "dtTo");
            this.dtTo.DisableCheckingFinancialPeriod = false;
            this.dtTo.DisbaleDateTimeFormat = false;
            this.dtTo.DisbaleShortDateTimeFormat = false;
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtTo.Name = "dtTo";
            this.dtTo.Value = new System.DateTime(2019, 10, 7, 11, 55, 10, 875);
            // 
            // dtFrom
            // 
            this.dtFrom.BackColor = System.Drawing.Color.Transparent;
            this.dtFrom.CalendarFont = new System.Drawing.Font("Open Sans", 8.25F);
            this.dtFrom.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtFrom.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtFrom.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtFrom.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtFrom.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtFrom.Checked = true;
            resources.ApplyResources(this.dtFrom, "dtFrom");
            this.dtFrom.DisableCheckingFinancialPeriod = false;
            this.dtFrom.DisbaleDateTimeFormat = false;
            this.dtFrom.DisbaleShortDateTimeFormat = false;
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Value = new System.DateTime(2019, 10, 7, 11, 55, 10, 875);
            // 
            // pnlGrid
            // 
            resources.ApplyResources(this.pnlGrid, "pnlGrid");
            this.pnlGrid.BackColor = System.Drawing.SystemColors.Window;
            this.pnlGrid.Controls.Add(this.dgDetails);
            this.pnlGrid.Name = "pnlGrid";
            // 
            // dgDetails
            // 
            this.dgDetails.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_VoucherNo,
            this.col_VoucherDate,
            this.col_CashorParty,
            this.col_PartyName,
            this.col_VoucherAmount,
            this.col_Sanctioned,
            this.col_CurrentUser,
            this.col_CurrentStatus,
            this.col_SanctionStatus,
            this.col_id});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgDetails.sGridID = null;
            this.dgDetails.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgDetails_MouseDoubleClick);
            // 
            // col_VoucherNo
            // 
            this.col_VoucherNo.DataPropertyName = "VoucherNo";
            this.col_VoucherNo.FillWeight = 78.6851F;
            resources.ApplyResources(this.col_VoucherNo, "col_VoucherNo");
            this.col_VoucherNo.Name = "col_VoucherNo";
            this.col_VoucherNo.ReadOnly = true;
            // 
            // col_VoucherDate
            // 
            this.col_VoucherDate.DataPropertyName = "VoucherDate";
            this.col_VoucherDate.FillWeight = 76.14214F;
            resources.ApplyResources(this.col_VoucherDate, "col_VoucherDate");
            this.col_VoucherDate.Name = "col_VoucherDate";
            this.col_VoucherDate.ReadOnly = true;
            // 
            // col_CashorParty
            // 
            this.col_CashorParty.DataPropertyName = "Party";
            this.col_CashorParty.FillWeight = 139.9955F;
            resources.ApplyResources(this.col_CashorParty, "col_CashorParty");
            this.col_CashorParty.Name = "col_CashorParty";
            this.col_CashorParty.ReadOnly = true;
            // 
            // col_PartyName
            // 
            this.col_PartyName.DataPropertyName = "PartyName";
            this.col_PartyName.FillWeight = 139.9955F;
            resources.ApplyResources(this.col_PartyName, "col_PartyName");
            this.col_PartyName.Name = "col_PartyName";
            this.col_PartyName.ReadOnly = true;
            // 
            // col_VoucherAmount
            // 
            this.col_VoucherAmount.DataPropertyName = "DcVoucherAmount";
            this.col_VoucherAmount.FillWeight = 114.2553F;
            resources.ApplyResources(this.col_VoucherAmount, "col_VoucherAmount");
            this.col_VoucherAmount.Name = "col_VoucherAmount";
            this.col_VoucherAmount.ReadOnly = true;
            // 
            // col_Sanctioned
            // 
            this.col_Sanctioned.DataPropertyName = "Sanctioned";
            this.col_Sanctioned.FillWeight = 50.92649F;
            resources.ApplyResources(this.col_Sanctioned, "col_Sanctioned");
            this.col_Sanctioned.Name = "col_Sanctioned";
            // 
            // col_CurrentUser
            // 
            this.col_CurrentUser.DataPropertyName = "CurrentUser";
            resources.ApplyResources(this.col_CurrentUser, "col_CurrentUser");
            this.col_CurrentUser.Name = "col_CurrentUser";
            // 
            // col_CurrentStatus
            // 
            this.col_CurrentStatus.DataPropertyName = "CurrentStatusName";
            resources.ApplyResources(this.col_CurrentStatus, "col_CurrentStatus");
            this.col_CurrentStatus.Name = "col_CurrentStatus";
            // 
            // col_SanctionStatus
            // 
            this.col_SanctionStatus.DataPropertyName = "NewStatus";
            this.col_SanctionStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_SanctionStatus, "col_SanctionStatus");
            this.col_SanctionStatus.Name = "col_SanctionStatus";
            // 
            // col_id
            // 
            this.col_id.DataPropertyName = "Id";
            resources.ApplyResources(this.col_id, "col_id");
            this.col_id.Name = "col_id";
            this.col_id.ReadOnly = true;
            // 
            // bindDtl
            // 
            this.bindDtl.AllowNew = false;
            // 
            // SalesEstimationSanctionView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlHeader);
            this.Name = "SalesEstimationSanctionView";
            this.NewRecord = true;
            this.atOkClick += new atACCFramework.BaseClasses.OKClickEventHandler(this.PurchaseInvoiceSanctionView_atOkClick);
            this.atCancelClick += new atACCFramework.BaseClasses.CancelClickEventHandler(this.PurchaseInvoiceSanctionView_atCancelClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.PurchaseInvoiceSanctionView_atInitialise);
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.Controls.SetChildIndex(this.pnlGrid, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgSearch)).EndInit();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtl)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atDateTimePicker dtTo;
        private atACCFramework.UserControls.atDateTimePicker dtFrom;
        private atACCFramework.UserControls.atButton btnShow;
        private atACCFramework.UserControls.atPanel pnlGrid;
        private atACCFramework.UserControls.atGridView dgDetails;
        private System.Windows.Forms.BindingSource bindDtl;
        private System.Windows.Forms.CheckBox chkSelectAll;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox imgSearch;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
        private System.Windows.Forms.CheckBox chkallparty;
        private atACCFramework.UserControls.ComboBoxExt cmbParty;
        private atACCFramework.UserControls.atLabel lblCashParty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CashorParty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PartyName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherAmount;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_Sanctioned;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CurrentUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CurrentStatus;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_SanctionStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_id;
    }
}