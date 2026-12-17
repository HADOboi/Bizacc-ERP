namespace atACC.ANI.Transactions
{
    partial class MaterialReceiptSanctionView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MaterialReceiptSanctionView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.cmbParty = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCashSupplier = new atACCFramework.UserControls.atLabel();
            this.chkallparty = new System.Windows.Forms.CheckBox();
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
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.Controls.Add(this.cmbParty);
            this.pnlHeader.Controls.Add(this.lblCashSupplier);
            this.pnlHeader.Controls.Add(this.chkallparty);
            this.pnlHeader.Controls.Add(this.txtVoucherNo);
            this.pnlHeader.Controls.Add(this.imgSearch);
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Controls.Add(this.chkSelectAll);
            this.pnlHeader.Controls.Add(this.btnShow);
            this.pnlHeader.Controls.Add(this.atLabel1);
            this.pnlHeader.Controls.Add(this.dtTo);
            this.pnlHeader.Controls.Add(this.dtFrom);
            this.errProvider.SetError(this.pnlHeader, resources.GetString("pnlHeader.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader, ((int)(resources.GetObject("pnlHeader.IconPadding"))));
            this.pnlHeader.Name = "pnlHeader";
            // 
            // cmbParty
            // 
            resources.ApplyResources(this.cmbParty, "cmbParty");
            this.cmbParty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbParty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbParty.DropDownHeight = 300;
            this.cmbParty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbParty, resources.GetString("cmbParty.Error"));
            this.cmbParty.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbParty, ((int)(resources.GetObject("cmbParty.IconPadding"))));
            this.cmbParty.Name = "cmbParty";
            // 
            // lblCashSupplier
            // 
            resources.ApplyResources(this.lblCashSupplier, "lblCashSupplier");
            this.errProvider.SetError(this.lblCashSupplier, resources.GetString("lblCashSupplier.Error"));
            this.errProvider.SetIconAlignment(this.lblCashSupplier, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCashSupplier.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCashSupplier, ((int)(resources.GetObject("lblCashSupplier.IconPadding"))));
            this.lblCashSupplier.Name = "lblCashSupplier";
            this.lblCashSupplier.RequiredField = false;
            // 
            // chkallparty
            // 
            resources.ApplyResources(this.chkallparty, "chkallparty");
            this.chkallparty.Checked = true;
            this.chkallparty.CheckState = System.Windows.Forms.CheckState.Checked;
            this.errProvider.SetError(this.chkallparty, resources.GetString("chkallparty.Error"));
            this.errProvider.SetIconAlignment(this.chkallparty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkallparty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkallparty, ((int)(resources.GetObject("chkallparty.IconPadding"))));
            this.chkallparty.Name = "chkallparty";
            this.chkallparty.UseVisualStyleBackColor = true;
            this.chkallparty.CheckedChanged += new System.EventHandler(this.chkallparty_CheckedChanged);
            // 
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtVoucherNo, resources.GetString("txtVoucherNo.Error"));
            this.txtVoucherNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtVoucherNo, ((int)(resources.GetObject("txtVoucherNo.IconPadding"))));
            this.txtVoucherNo.isAllowNegative = false;
            this.txtVoucherNo.isAllowSpecialChar = false;
            this.txtVoucherNo.isNumbersOnly = false;
            this.txtVoucherNo.isNumeric = false;
            this.txtVoucherNo.isTouchable = false;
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
            this.errProvider.SetError(this.imgSearch, resources.GetString("imgSearch.Error"));
            this.errProvider.SetIconAlignment(this.imgSearch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("imgSearch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.imgSearch, ((int)(resources.GetObject("imgSearch.IconPadding"))));
            this.imgSearch.Name = "imgSearch";
            this.imgSearch.TabStop = false;
            this.imgSearch.Click += new System.EventHandler(this.imgSearch_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errProvider.SetError(this.label1, resources.GetString("label1.Error"));
            this.errProvider.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
            // 
            // chkSelectAll
            // 
            resources.ApplyResources(this.chkSelectAll, "chkSelectAll");
            this.errProvider.SetError(this.chkSelectAll, resources.GetString("chkSelectAll.Error"));
            this.errProvider.SetIconAlignment(this.chkSelectAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkSelectAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkSelectAll, ((int)(resources.GetObject("chkSelectAll.IconPadding"))));
            this.chkSelectAll.Name = "chkSelectAll";
            this.chkSelectAll.UseVisualStyleBackColor = true;
            this.chkSelectAll.CheckedChanged += new System.EventHandler(this.chkSelectAll_CheckedChanged);
            // 
            // btnShow
            // 
            resources.ApplyResources(this.btnShow, "btnShow");
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnShow, resources.GetString("btnShow.Error"));
            this.btnShow.FlatAppearance.BorderSize = 0;
            this.btnShow.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnShow, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnShow.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnShow, ((int)(resources.GetObject("btnShow.IconPadding"))));
            this.btnShow.Name = "btnShow";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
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
            // dtTo
            // 
            resources.ApplyResources(this.dtTo, "dtTo");
            this.dtTo.BackColor = System.Drawing.Color.Transparent;
            this.dtTo.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtTo.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtTo.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtTo.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtTo.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtTo.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtTo.Checked = true;
            this.dtTo.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtTo, resources.GetString("dtTo.Error"));
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtTo, ((int)(resources.GetObject("dtTo.IconPadding"))));
            this.dtTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtTo.Name = "dtTo";
            this.dtTo.Value = new System.DateTime(2019, 6, 21, 10, 33, 41, 47);
            // 
            // dtFrom
            // 
            resources.ApplyResources(this.dtFrom, "dtFrom");
            this.dtFrom.BackColor = System.Drawing.Color.Transparent;
            this.dtFrom.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtFrom.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtFrom.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtFrom.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtFrom.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtFrom.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtFrom.Checked = true;
            this.dtFrom.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtFrom, resources.GetString("dtFrom.Error"));
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtFrom, ((int)(resources.GetObject("dtFrom.IconPadding"))));
            this.dtFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Value = new System.DateTime(2019, 6, 21, 10, 33, 41, 49);
            // 
            // pnlGrid
            // 
            resources.ApplyResources(this.pnlGrid, "pnlGrid");
            this.pnlGrid.BackColor = System.Drawing.SystemColors.Window;
            this.pnlGrid.Controls.Add(this.dgDetails);
            this.errProvider.SetError(this.pnlGrid, resources.GetString("pnlGrid.Error"));
            this.errProvider.SetIconAlignment(this.pnlGrid, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlGrid.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlGrid, ((int)(resources.GetObject("pnlGrid.IconPadding"))));
            this.pnlGrid.Name = "pnlGrid";
            // 
            // dgDetails
            // 
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.AllowUserToAddRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_VoucherNo,
            this.col_VoucherDate,
            this.col_CashorParty,
            this.col_PartyName,
            this.col_VoucherAmount,
            this.col_Sanctioned,
            this.col_id});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgDetails, resources.GetString("dgDetails.Error"));
            this.errProvider.SetIconAlignment(this.dgDetails, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgDetails.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgDetails, ((int)(resources.GetObject("dgDetails.IconPadding"))));
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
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
            // MaterialReceiptSanctionView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlHeader);
            this.Name = "MaterialReceiptSanctionView";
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
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CashorParty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PartyName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherAmount;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_Sanctioned;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_id;
        private System.Windows.Forms.CheckBox chkSelectAll;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox imgSearch;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
        private System.Windows.Forms.CheckBox chkallparty;
        private atACCFramework.UserControls.ComboBoxExt cmbParty;
        private atACCFramework.UserControls.atLabel lblCashSupplier;
    }
}