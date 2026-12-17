namespace atACC.ServiceManagement
{
    partial class FrmServiceDispatch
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmServiceDispatch));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle31 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle32 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle33 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle34 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle35 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle39 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle40 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle41 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle42 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle43 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle44 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle45 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle36 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle37 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle38 = new System.Windows.Forms.DataGridViewCellStyle();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.dgJobCardDetails = new atACCFramework.UserControls.atGridView();
            this.cmbJobCardNo = new atACCFramework.UserControls.ComboBoxExt();
            this.lblJobCardNo = new atACCFramework.UserControls.atLabel();
            this.pnlGridContain = new atACCFramework.UserControls.atPanel();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.dgSalesInvoice = new atACCFramework.UserControls.atGridView();
            this.dgServiceInvoice = new atACCFramework.UserControls.atGridView();
            this.lblTotalQty = new atACCFramework.UserControls.atNumericLabel();
            this.totqtycap = new atACCFramework.UserControls.atLabel();
            this.atlblTot = new atACCFramework.UserControls.atLabel();
            this.lblGrandTotal = new atACCFramework.UserControls.atNumericLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.txtAdvance = new atACCFramework.UserControls.atNumericLabel();
            this.lblAdvance = new atACCFramework.UserControls.atLabel();
            this.txtTotal = new atACCFramework.UserControls.atNumericLabel();
            this.lblTotalPayment = new atACCFramework.UserControls.atLabel();
            this.txtBalance = new atACCFramework.UserControls.atNumericLabel();
            this.lblBalance = new atACCFramework.UserControls.atLabel();
            this.lblTotalInsuranceAmt = new atACCFramework.UserControls.atLabel();
            this.txtTotalSalesAmount = new atACCFramework.UserControls.atNumericLabel();
            this.lblTotalSalesAmt = new atACCFramework.UserControls.atLabel();
            this.txtTotalServiceAmount = new atACCFramework.UserControls.atNumericLabel();
            this.lblTotalServiceAmt = new atACCFramework.UserControls.atLabel();
            this.lblSalesInvoice = new atACCFramework.UserControls.atLabel();
            this.lblServiceInvoice = new atACCFramework.UserControls.atLabel();
            this.lblTotalInsuranceAmount = new atACCFramework.UserControls.atNumericLabel();
            this.btnPayments = new atACCFramework.UserControls.atButton();
            this.txtCurrentPayment = new atACCFramework.UserControls.TextBoxNormal();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.cmbServiceMan = new atACCFramework.UserControls.ComboBoxExt();
            this.lblServiceWarrentyEndDate = new atACCFramework.UserControls.atLabel();
            this.dtpWarrentyDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblDispatchedBy = new atACCFramework.UserControls.atLabel();
            this.lblNextServiceDate = new atACCFramework.UserControls.atLabel();
            this.dtpNextServiceDate = new atACCFramework.UserControls.atDateTimePicker();
            this.bindServiceDepDetails = new System.Windows.Forms.BindingSource(this.components);
            this.bindDispatchDTL = new System.Windows.Forms.BindingSource(this.components);
            this.pnlInvoices = new atACCFramework.UserControls.atPanel();
            this.col_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Dep_slno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_DepartmentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ServiceMan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ServiceStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_FK_ServiceDepartmentDTLID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SaleSlno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_FK_SalesInvoiceHDRID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColGrandTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Colid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColFK_ServiceDepartmentDTLID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ServiceSlno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColFK_ServiceInvoiceHDRID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColVNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_GrandTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_slno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_BCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Product = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_InsuranceName = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_InsurancePercentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_InsuranceAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_NetAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_FK_DispatchID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.atPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgJobCardDetails)).BeginInit();
            this.pnlGridContain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgSalesInvoice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgServiceInvoice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindServiceDepDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDispatchDTL)).BeginInit();
            this.pnlInvoices.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.atlblTot);
            this.panel1.Controls.Add(this.lblGrandTotal);
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            this.panel1.Controls.SetChildIndex(this.lblGrandTotal, 0);
            this.panel1.Controls.SetChildIndex(this.atlblTot, 0);
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // atPanel1
            // 
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.dgJobCardDetails);
            this.atPanel1.Controls.Add(this.cmbJobCardNo);
            this.atPanel1.Controls.Add(this.lblJobCardNo);
            this.errProvider.SetError(this.atPanel1, resources.GetString("atPanel1.Error"));
            this.errProvider.SetIconAlignment(this.atPanel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel1, ((int)(resources.GetObject("atPanel1.IconPadding"))));
            this.atPanel1.Name = "atPanel1";
            // 
            // dgJobCardDetails
            // 
            resources.ApplyResources(this.dgJobCardDetails, "dgJobCardDetails");
            this.dgJobCardDetails.AllowUserToOrderColumns = true;
            dataGridViewCellStyle31.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle31.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgJobCardDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle31;
            this.dgJobCardDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle32.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle32.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle32.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle32.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle32.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle32.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgJobCardDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle32;
            this.dgJobCardDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgJobCardDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_id,
            this.col_Dep_slno,
            this.col_DepartmentName,
            this.col_ServiceMan,
            this.col_ServiceStatus});
            this.dgJobCardDetails.EnableHeadersVisualStyles = false;
            this.dgJobCardDetails.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgJobCardDetails, resources.GetString("dgJobCardDetails.Error"));
            this.errProvider.SetIconAlignment(this.dgJobCardDetails, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgJobCardDetails.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgJobCardDetails, ((int)(resources.GetObject("dgJobCardDetails.IconPadding"))));
            this.dgJobCardDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgJobCardDetails.Name = "dgJobCardDetails";
            dataGridViewCellStyle33.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgJobCardDetails.RowsDefaultCellStyle = dataGridViewCellStyle33;
            this.dgJobCardDetails.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgJobCardDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgJobCardDetails.sGridID = null;
            this.dgJobCardDetails.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgJobCardDetails_CellDoubleClick);
            // 
            // cmbJobCardNo
            // 
            resources.ApplyResources(this.cmbJobCardNo, "cmbJobCardNo");
            this.cmbJobCardNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbJobCardNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbJobCardNo.BackColor = System.Drawing.SystemColors.Window;
            this.cmbJobCardNo.DropDownHeight = 300;
            this.cmbJobCardNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbJobCardNo, resources.GetString("cmbJobCardNo.Error"));
            this.cmbJobCardNo.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbJobCardNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbJobCardNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbJobCardNo, ((int)(resources.GetObject("cmbJobCardNo.IconPadding"))));
            this.cmbJobCardNo.Name = "cmbJobCardNo";
            this.cmbJobCardNo.SelectedIndexChanged += new System.EventHandler(this.cmbJobCardNo_SelectedIndexChanged);
            this.cmbJobCardNo.Validating += new System.ComponentModel.CancelEventHandler(this.cmbJobCardNo_Validating);
            this.cmbJobCardNo.Validated += new System.EventHandler(this.cmbJobCardNo_Validated);
            // 
            // lblJobCardNo
            // 
            resources.ApplyResources(this.lblJobCardNo, "lblJobCardNo");
            this.errProvider.SetError(this.lblJobCardNo, resources.GetString("lblJobCardNo.Error"));
            this.errProvider.SetIconAlignment(this.lblJobCardNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblJobCardNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblJobCardNo, ((int)(resources.GetObject("lblJobCardNo.IconPadding"))));
            this.lblJobCardNo.Name = "lblJobCardNo";
            this.lblJobCardNo.RequiredField = false;
            // 
            // pnlGridContain
            // 
            resources.ApplyResources(this.pnlGridContain, "pnlGridContain");
            this.pnlGridContain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlGridContain.Controls.Add(this.dgDetails);
            this.errProvider.SetError(this.pnlGridContain, resources.GetString("pnlGridContain.Error"));
            this.errProvider.SetIconAlignment(this.pnlGridContain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlGridContain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlGridContain, ((int)(resources.GetObject("pnlGridContain.IconPadding"))));
            this.pnlGridContain.Name = "pnlGridContain";
            // 
            // dgDetails
            // 
            resources.ApplyResources(this.dgDetails, "dgDetails");
            dataGridViewCellStyle34.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle34.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle34;
            this.dgDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle35.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle35.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle35.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle35.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle35.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle35.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle35;
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_slno,
            this.col_BCode,
            this.col_Code,
            this.col_Product,
            this.col_ProductID,
            this.col_Qty,
            this.col_Rate,
            this.col_Amount,
            this.col_InsuranceName,
            this.col_InsurancePercentage,
            this.col_InsuranceAmount,
            this.Col_NetAmount,
            this.col_FK_DispatchID});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgDetails, resources.GetString("dgDetails.Error"));
            this.errProvider.SetIconAlignment(this.dgDetails, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgDetails.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgDetails, ((int)(resources.GetObject("dgDetails.IconPadding"))));
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            dataGridViewCellStyle39.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle39.NullValue = null;
            this.dgDetails.RowsDefaultCellStyle = dataGridViewCellStyle39;
            this.dgDetails.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgDetails.sGridID = null;
            this.dgDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellEndEdit);
            this.dgDetails.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellEnter);
            this.dgDetails.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellLeave);
            this.dgDetails.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgDetails_CellValidating);
            this.dgDetails.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgDetails_DataError);
            this.dgDetails.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgDetails_EditingControlShowing);
            this.dgDetails.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgDetails_RowsAdded);
            this.dgDetails.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgDetails_RowsRemoved);
            this.dgDetails.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgDetails_KeyDown);
            // 
            // dgSalesInvoice
            // 
            resources.ApplyResources(this.dgSalesInvoice, "dgSalesInvoice");
            this.dgSalesInvoice.AllowUserToOrderColumns = true;
            dataGridViewCellStyle40.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle40.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgSalesInvoice.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle40;
            this.dgSalesInvoice.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle41.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle41.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle41.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle41.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle41.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle41.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle41.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgSalesInvoice.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle41;
            this.dgSalesInvoice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgSalesInvoice.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.col_FK_ServiceDepartmentDTLID,
            this.col_SaleSlno,
            this.col_FK_SalesInvoiceHDRID,
            this.col_VNo,
            this.ColGrandTotal});
            this.dgSalesInvoice.EnableHeadersVisualStyles = false;
            this.dgSalesInvoice.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgSalesInvoice, resources.GetString("dgSalesInvoice.Error"));
            this.errProvider.SetIconAlignment(this.dgSalesInvoice, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgSalesInvoice.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgSalesInvoice, ((int)(resources.GetObject("dgSalesInvoice.IconPadding"))));
            this.dgSalesInvoice.LastKey = System.Windows.Forms.Keys.None;
            this.dgSalesInvoice.Name = "dgSalesInvoice";
            dataGridViewCellStyle42.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgSalesInvoice.RowsDefaultCellStyle = dataGridViewCellStyle42;
            this.dgSalesInvoice.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgSalesInvoice.sGridID = null;
            // 
            // dgServiceInvoice
            // 
            resources.ApplyResources(this.dgServiceInvoice, "dgServiceInvoice");
            this.dgServiceInvoice.AllowUserToOrderColumns = true;
            dataGridViewCellStyle43.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle43.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgServiceInvoice.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle43;
            this.dgServiceInvoice.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle44.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle44.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle44.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle44.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle44.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle44.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle44.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgServiceInvoice.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle44;
            this.dgServiceInvoice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgServiceInvoice.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Colid,
            this.ColFK_ServiceDepartmentDTLID,
            this.Col_ServiceSlno,
            this.ColFK_ServiceInvoiceHDRID,
            this.ColVNo,
            this.Col_GrandTotal});
            this.dgServiceInvoice.EnableHeadersVisualStyles = false;
            this.dgServiceInvoice.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgServiceInvoice, resources.GetString("dgServiceInvoice.Error"));
            this.errProvider.SetIconAlignment(this.dgServiceInvoice, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgServiceInvoice.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgServiceInvoice, ((int)(resources.GetObject("dgServiceInvoice.IconPadding"))));
            this.dgServiceInvoice.LastKey = System.Windows.Forms.Keys.None;
            this.dgServiceInvoice.Name = "dgServiceInvoice";
            dataGridViewCellStyle45.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgServiceInvoice.RowsDefaultCellStyle = dataGridViewCellStyle45;
            this.dgServiceInvoice.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgServiceInvoice.sGridID = null;
            // 
            // lblTotalQty
            // 
            resources.ApplyResources(this.lblTotalQty, "lblTotalQty");
            this.lblTotalQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.lblTotalQty, resources.GetString("lblTotalQty.Error"));
            this.lblTotalQty.ForeColor = System.Drawing.Color.Black;
            this.lblTotalQty.Format = "N2";
            this.errProvider.SetIconAlignment(this.lblTotalQty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTotalQty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTotalQty, ((int)(resources.GetObject("lblTotalQty.IconPadding"))));
            this.lblTotalQty.Name = "lblTotalQty";
            this.lblTotalQty.RequiredField = false;
            this.lblTotalQty.UseCompatibleTextRendering = true;
            this.lblTotalQty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // totqtycap
            // 
            resources.ApplyResources(this.totqtycap, "totqtycap");
            this.errProvider.SetError(this.totqtycap, resources.GetString("totqtycap.Error"));
            this.errProvider.SetIconAlignment(this.totqtycap, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("totqtycap.IconAlignment"))));
            this.errProvider.SetIconPadding(this.totqtycap, ((int)(resources.GetObject("totqtycap.IconPadding"))));
            this.totqtycap.Name = "totqtycap";
            this.totqtycap.RequiredField = false;
            // 
            // atlblTot
            // 
            resources.ApplyResources(this.atlblTot, "atlblTot");
            this.errProvider.SetError(this.atlblTot, resources.GetString("atlblTot.Error"));
            this.errProvider.SetIconAlignment(this.atlblTot, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atlblTot.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atlblTot, ((int)(resources.GetObject("atlblTot.IconPadding"))));
            this.atlblTot.Name = "atlblTot";
            this.atlblTot.RequiredField = false;
            // 
            // lblGrandTotal
            // 
            resources.ApplyResources(this.lblGrandTotal, "lblGrandTotal");
            this.lblGrandTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.lblGrandTotal, resources.GetString("lblGrandTotal.Error"));
            this.lblGrandTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.lblGrandTotal.Format = "N2";
            this.errProvider.SetIconAlignment(this.lblGrandTotal, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGrandTotal.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblGrandTotal, ((int)(resources.GetObject("lblGrandTotal.IconPadding"))));
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.RequiredField = false;
            this.lblGrandTotal.UseCompatibleTextRendering = true;
            this.lblGrandTotal.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            this.txtVoucherNo.Load += new System.EventHandler(this.txtVoucherNo_Load);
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
            this.dtVoucherDate.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtVoucherDate, resources.GetString("dtVoucherDate.Error"));
            this.dtVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtVoucherDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtVoucherDate, ((int)(resources.GetObject("dtVoucherDate.IconPadding"))));
            this.dtVoucherDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtVoucherDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtVoucherDate.Name = "dtVoucherDate";
            this.dtVoucherDate.TabStop = false;
            this.dtVoucherDate.Value = new System.DateTime(2019, 5, 25, 14, 30, 12, 430);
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
            // lblVoucherDate
            // 
            resources.ApplyResources(this.lblVoucherDate, "lblVoucherDate");
            this.errProvider.SetError(this.lblVoucherDate, resources.GetString("lblVoucherDate.Error"));
            this.errProvider.SetIconAlignment(this.lblVoucherDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblVoucherDate, ((int)(resources.GetObject("lblVoucherDate.IconPadding"))));
            this.lblVoucherDate.Name = "lblVoucherDate";
            this.lblVoucherDate.RequiredField = false;
            // 
            // txtAdvance
            // 
            resources.ApplyResources(this.txtAdvance, "txtAdvance");
            this.txtAdvance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.txtAdvance, resources.GetString("txtAdvance.Error"));
            this.txtAdvance.ForeColor = System.Drawing.Color.Black;
            this.txtAdvance.Format = "N2";
            this.errProvider.SetIconAlignment(this.txtAdvance, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtAdvance.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtAdvance, ((int)(resources.GetObject("txtAdvance.IconPadding"))));
            this.txtAdvance.Name = "txtAdvance";
            this.txtAdvance.RequiredField = false;
            this.txtAdvance.UseCompatibleTextRendering = true;
            this.txtAdvance.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAdvance
            // 
            resources.ApplyResources(this.lblAdvance, "lblAdvance");
            this.errProvider.SetError(this.lblAdvance, resources.GetString("lblAdvance.Error"));
            this.errProvider.SetIconAlignment(this.lblAdvance, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAdvance.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAdvance, ((int)(resources.GetObject("lblAdvance.IconPadding"))));
            this.lblAdvance.Name = "lblAdvance";
            this.lblAdvance.RequiredField = false;
            // 
            // txtTotal
            // 
            resources.ApplyResources(this.txtTotal, "txtTotal");
            this.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.txtTotal, resources.GetString("txtTotal.Error"));
            this.txtTotal.ForeColor = System.Drawing.Color.Black;
            this.txtTotal.Format = "N2";
            this.errProvider.SetIconAlignment(this.txtTotal, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtTotal.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtTotal, ((int)(resources.GetObject("txtTotal.IconPadding"))));
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.RequiredField = false;
            this.txtTotal.UseCompatibleTextRendering = true;
            this.txtTotal.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblTotalPayment
            // 
            resources.ApplyResources(this.lblTotalPayment, "lblTotalPayment");
            this.errProvider.SetError(this.lblTotalPayment, resources.GetString("lblTotalPayment.Error"));
            this.errProvider.SetIconAlignment(this.lblTotalPayment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTotalPayment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTotalPayment, ((int)(resources.GetObject("lblTotalPayment.IconPadding"))));
            this.lblTotalPayment.Name = "lblTotalPayment";
            this.lblTotalPayment.RequiredField = false;
            // 
            // txtBalance
            // 
            resources.ApplyResources(this.txtBalance, "txtBalance");
            this.txtBalance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.txtBalance, resources.GetString("txtBalance.Error"));
            this.txtBalance.ForeColor = System.Drawing.Color.Black;
            this.txtBalance.Format = "N2";
            this.errProvider.SetIconAlignment(this.txtBalance, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtBalance.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtBalance, ((int)(resources.GetObject("txtBalance.IconPadding"))));
            this.txtBalance.Name = "txtBalance";
            this.txtBalance.RequiredField = false;
            this.txtBalance.UseCompatibleTextRendering = true;
            this.txtBalance.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBalance
            // 
            resources.ApplyResources(this.lblBalance, "lblBalance");
            this.errProvider.SetError(this.lblBalance, resources.GetString("lblBalance.Error"));
            this.errProvider.SetIconAlignment(this.lblBalance, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBalance.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBalance, ((int)(resources.GetObject("lblBalance.IconPadding"))));
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.RequiredField = false;
            // 
            // lblTotalInsuranceAmt
            // 
            resources.ApplyResources(this.lblTotalInsuranceAmt, "lblTotalInsuranceAmt");
            this.errProvider.SetError(this.lblTotalInsuranceAmt, resources.GetString("lblTotalInsuranceAmt.Error"));
            this.errProvider.SetIconAlignment(this.lblTotalInsuranceAmt, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTotalInsuranceAmt.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTotalInsuranceAmt, ((int)(resources.GetObject("lblTotalInsuranceAmt.IconPadding"))));
            this.lblTotalInsuranceAmt.Name = "lblTotalInsuranceAmt";
            this.lblTotalInsuranceAmt.RequiredField = false;
            // 
            // txtTotalSalesAmount
            // 
            resources.ApplyResources(this.txtTotalSalesAmount, "txtTotalSalesAmount");
            this.txtTotalSalesAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.txtTotalSalesAmount, resources.GetString("txtTotalSalesAmount.Error"));
            this.txtTotalSalesAmount.ForeColor = System.Drawing.Color.Black;
            this.txtTotalSalesAmount.Format = "N2";
            this.errProvider.SetIconAlignment(this.txtTotalSalesAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtTotalSalesAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtTotalSalesAmount, ((int)(resources.GetObject("txtTotalSalesAmount.IconPadding"))));
            this.txtTotalSalesAmount.Name = "txtTotalSalesAmount";
            this.txtTotalSalesAmount.RequiredField = false;
            this.txtTotalSalesAmount.UseCompatibleTextRendering = true;
            this.txtTotalSalesAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblTotalSalesAmt
            // 
            resources.ApplyResources(this.lblTotalSalesAmt, "lblTotalSalesAmt");
            this.errProvider.SetError(this.lblTotalSalesAmt, resources.GetString("lblTotalSalesAmt.Error"));
            this.errProvider.SetIconAlignment(this.lblTotalSalesAmt, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTotalSalesAmt.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTotalSalesAmt, ((int)(resources.GetObject("lblTotalSalesAmt.IconPadding"))));
            this.lblTotalSalesAmt.Name = "lblTotalSalesAmt";
            this.lblTotalSalesAmt.RequiredField = false;
            // 
            // txtTotalServiceAmount
            // 
            resources.ApplyResources(this.txtTotalServiceAmount, "txtTotalServiceAmount");
            this.txtTotalServiceAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.txtTotalServiceAmount, resources.GetString("txtTotalServiceAmount.Error"));
            this.txtTotalServiceAmount.ForeColor = System.Drawing.Color.Black;
            this.txtTotalServiceAmount.Format = "N2";
            this.errProvider.SetIconAlignment(this.txtTotalServiceAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtTotalServiceAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtTotalServiceAmount, ((int)(resources.GetObject("txtTotalServiceAmount.IconPadding"))));
            this.txtTotalServiceAmount.Name = "txtTotalServiceAmount";
            this.txtTotalServiceAmount.RequiredField = false;
            this.txtTotalServiceAmount.UseCompatibleTextRendering = true;
            this.txtTotalServiceAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblTotalServiceAmt
            // 
            resources.ApplyResources(this.lblTotalServiceAmt, "lblTotalServiceAmt");
            this.errProvider.SetError(this.lblTotalServiceAmt, resources.GetString("lblTotalServiceAmt.Error"));
            this.errProvider.SetIconAlignment(this.lblTotalServiceAmt, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTotalServiceAmt.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTotalServiceAmt, ((int)(resources.GetObject("lblTotalServiceAmt.IconPadding"))));
            this.lblTotalServiceAmt.Name = "lblTotalServiceAmt";
            this.lblTotalServiceAmt.RequiredField = false;
            // 
            // lblSalesInvoice
            // 
            resources.ApplyResources(this.lblSalesInvoice, "lblSalesInvoice");
            this.errProvider.SetError(this.lblSalesInvoice, resources.GetString("lblSalesInvoice.Error"));
            this.errProvider.SetIconAlignment(this.lblSalesInvoice, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSalesInvoice.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSalesInvoice, ((int)(resources.GetObject("lblSalesInvoice.IconPadding"))));
            this.lblSalesInvoice.Name = "lblSalesInvoice";
            this.lblSalesInvoice.RequiredField = false;
            // 
            // lblServiceInvoice
            // 
            resources.ApplyResources(this.lblServiceInvoice, "lblServiceInvoice");
            this.errProvider.SetError(this.lblServiceInvoice, resources.GetString("lblServiceInvoice.Error"));
            this.errProvider.SetIconAlignment(this.lblServiceInvoice, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblServiceInvoice.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblServiceInvoice, ((int)(resources.GetObject("lblServiceInvoice.IconPadding"))));
            this.lblServiceInvoice.Name = "lblServiceInvoice";
            this.lblServiceInvoice.RequiredField = false;
            // 
            // lblTotalInsuranceAmount
            // 
            resources.ApplyResources(this.lblTotalInsuranceAmount, "lblTotalInsuranceAmount");
            this.lblTotalInsuranceAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.lblTotalInsuranceAmount, resources.GetString("lblTotalInsuranceAmount.Error"));
            this.lblTotalInsuranceAmount.ForeColor = System.Drawing.Color.Black;
            this.lblTotalInsuranceAmount.Format = "N2";
            this.errProvider.SetIconAlignment(this.lblTotalInsuranceAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTotalInsuranceAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTotalInsuranceAmount, ((int)(resources.GetObject("lblTotalInsuranceAmount.IconPadding"))));
            this.lblTotalInsuranceAmount.Name = "lblTotalInsuranceAmount";
            this.lblTotalInsuranceAmount.RequiredField = false;
            this.lblTotalInsuranceAmount.UseCompatibleTextRendering = true;
            this.lblTotalInsuranceAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnPayments
            // 
            resources.ApplyResources(this.btnPayments, "btnPayments");
            this.btnPayments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnPayments, resources.GetString("btnPayments.Error"));
            this.btnPayments.FlatAppearance.BorderSize = 0;
            this.btnPayments.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnPayments, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnPayments.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnPayments, ((int)(resources.GetObject("btnPayments.IconPadding"))));
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.TabStop = false;
            this.btnPayments.UseVisualStyleBackColor = false;
            this.btnPayments.Click += new System.EventHandler(this.btnPayments_Click);
            // 
            // txtCurrentPayment
            // 
            resources.ApplyResources(this.txtCurrentPayment, "txtCurrentPayment");
            this.txtCurrentPayment.BackColor = System.Drawing.SystemColors.Window;
            this.txtCurrentPayment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.txtCurrentPayment, resources.GetString("txtCurrentPayment.Error"));
            this.txtCurrentPayment.Format = null;
            this.errProvider.SetIconAlignment(this.txtCurrentPayment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCurrentPayment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCurrentPayment, ((int)(resources.GetObject("txtCurrentPayment.IconPadding"))));
            this.txtCurrentPayment.isAllowNegative = true;
            this.txtCurrentPayment.isAllowSpecialChar = false;
            this.txtCurrentPayment.isNumeric = true;
            this.txtCurrentPayment.isTouchable = false;
            this.txtCurrentPayment.Name = "txtCurrentPayment";
            this.txtCurrentPayment.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // btnSeperator2
            // 
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.errProvider.SetError(this.btnSeperator2, resources.GetString("btnSeperator2.Error"));
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.errProvider.SetIconAlignment(this.btnSeperator2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator2, ((int)(resources.GetObject("btnSeperator2.IconPadding"))));
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = true;
            // 
            // cmbServiceMan
            // 
            resources.ApplyResources(this.cmbServiceMan, "cmbServiceMan");
            this.cmbServiceMan.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbServiceMan.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbServiceMan.DropDownHeight = 300;
            this.cmbServiceMan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbServiceMan, resources.GetString("cmbServiceMan.Error"));
            this.cmbServiceMan.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbServiceMan, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbServiceMan.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbServiceMan, ((int)(resources.GetObject("cmbServiceMan.IconPadding"))));
            this.cmbServiceMan.Name = "cmbServiceMan";
            // 
            // lblServiceWarrentyEndDate
            // 
            resources.ApplyResources(this.lblServiceWarrentyEndDate, "lblServiceWarrentyEndDate");
            this.errProvider.SetError(this.lblServiceWarrentyEndDate, resources.GetString("lblServiceWarrentyEndDate.Error"));
            this.errProvider.SetIconAlignment(this.lblServiceWarrentyEndDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblServiceWarrentyEndDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblServiceWarrentyEndDate, ((int)(resources.GetObject("lblServiceWarrentyEndDate.IconPadding"))));
            this.lblServiceWarrentyEndDate.Name = "lblServiceWarrentyEndDate";
            this.lblServiceWarrentyEndDate.RequiredField = false;
            // 
            // dtpWarrentyDate
            // 
            resources.ApplyResources(this.dtpWarrentyDate, "dtpWarrentyDate");
            this.dtpWarrentyDate.BackColor = System.Drawing.Color.Transparent;
            this.dtpWarrentyDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpWarrentyDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtpWarrentyDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtpWarrentyDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtpWarrentyDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpWarrentyDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtpWarrentyDate.Checked = true;
            this.dtpWarrentyDate.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtpWarrentyDate, resources.GetString("dtpWarrentyDate.Error"));
            this.dtpWarrentyDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtpWarrentyDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtpWarrentyDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtpWarrentyDate, ((int)(resources.GetObject("dtpWarrentyDate.IconPadding"))));
            this.dtpWarrentyDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpWarrentyDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpWarrentyDate.Name = "dtpWarrentyDate";
            this.dtpWarrentyDate.Value = new System.DateTime(2019, 8, 21, 10, 25, 26, 853);
            // 
            // lblDispatchedBy
            // 
            resources.ApplyResources(this.lblDispatchedBy, "lblDispatchedBy");
            this.errProvider.SetError(this.lblDispatchedBy, resources.GetString("lblDispatchedBy.Error"));
            this.errProvider.SetIconAlignment(this.lblDispatchedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDispatchedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDispatchedBy, ((int)(resources.GetObject("lblDispatchedBy.IconPadding"))));
            this.lblDispatchedBy.Name = "lblDispatchedBy";
            this.lblDispatchedBy.RequiredField = false;
            // 
            // lblNextServiceDate
            // 
            resources.ApplyResources(this.lblNextServiceDate, "lblNextServiceDate");
            this.errProvider.SetError(this.lblNextServiceDate, resources.GetString("lblNextServiceDate.Error"));
            this.errProvider.SetIconAlignment(this.lblNextServiceDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblNextServiceDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblNextServiceDate, ((int)(resources.GetObject("lblNextServiceDate.IconPadding"))));
            this.lblNextServiceDate.Name = "lblNextServiceDate";
            this.lblNextServiceDate.RequiredField = false;
            // 
            // dtpNextServiceDate
            // 
            resources.ApplyResources(this.dtpNextServiceDate, "dtpNextServiceDate");
            this.dtpNextServiceDate.BackColor = System.Drawing.Color.Transparent;
            this.dtpNextServiceDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNextServiceDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtpNextServiceDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtpNextServiceDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtpNextServiceDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpNextServiceDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtpNextServiceDate.Checked = true;
            this.dtpNextServiceDate.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtpNextServiceDate, resources.GetString("dtpNextServiceDate.Error"));
            this.dtpNextServiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtpNextServiceDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtpNextServiceDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtpNextServiceDate, ((int)(resources.GetObject("dtpNextServiceDate.IconPadding"))));
            this.dtpNextServiceDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpNextServiceDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpNextServiceDate.Name = "dtpNextServiceDate";
            this.dtpNextServiceDate.Value = new System.DateTime(2019, 8, 21, 10, 25, 26, 853);
            // 
            // pnlInvoices
            // 
            resources.ApplyResources(this.pnlInvoices, "pnlInvoices");
            this.pnlInvoices.BackColor = System.Drawing.SystemColors.Window;
            this.pnlInvoices.Controls.Add(this.dgServiceInvoice);
            this.pnlInvoices.Controls.Add(this.dgSalesInvoice);
            this.pnlInvoices.Controls.Add(this.lblSalesInvoice);
            this.pnlInvoices.Controls.Add(this.lblServiceInvoice);
            this.errProvider.SetError(this.pnlInvoices, resources.GetString("pnlInvoices.Error"));
            this.errProvider.SetIconAlignment(this.pnlInvoices, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlInvoices.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlInvoices, ((int)(resources.GetObject("pnlInvoices.IconPadding"))));
            this.pnlInvoices.Name = "pnlInvoices";
            // 
            // col_id
            // 
            this.col_id.DataPropertyName = "FK_DepartmentID";
            this.col_id.FillWeight = 64.81799F;
            resources.ApplyResources(this.col_id, "col_id");
            this.col_id.Name = "col_id";
            this.col_id.ReadOnly = true;
            this.col_id.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // col_Dep_slno
            // 
            this.col_Dep_slno.DataPropertyName = "slno";
            this.col_Dep_slno.FillWeight = 101.5228F;
            resources.ApplyResources(this.col_Dep_slno, "col_Dep_slno");
            this.col_Dep_slno.Name = "col_Dep_slno";
            this.col_Dep_slno.ReadOnly = true;
            // 
            // col_DepartmentName
            // 
            this.col_DepartmentName.DataPropertyName = "DepartmentName";
            this.col_DepartmentName.FillWeight = 99.49239F;
            resources.ApplyResources(this.col_DepartmentName, "col_DepartmentName");
            this.col_DepartmentName.Name = "col_DepartmentName";
            this.col_DepartmentName.ReadOnly = true;
            // 
            // col_ServiceMan
            // 
            this.col_ServiceMan.DataPropertyName = "Name";
            this.col_ServiceMan.FillWeight = 99.49239F;
            resources.ApplyResources(this.col_ServiceMan, "col_ServiceMan");
            this.col_ServiceMan.Name = "col_ServiceMan";
            this.col_ServiceMan.ReadOnly = true;
            // 
            // col_ServiceStatus
            // 
            this.col_ServiceStatus.DataPropertyName = "ServiceStatus";
            this.col_ServiceStatus.FillWeight = 99.49239F;
            resources.ApplyResources(this.col_ServiceStatus, "col_ServiceStatus");
            this.col_ServiceStatus.Name = "col_ServiceStatus";
            this.col_ServiceStatus.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "id";
            this.dataGridViewTextBoxColumn1.FillWeight = 64.81799F;
            resources.ApplyResources(this.dataGridViewTextBoxColumn1, "dataGridViewTextBoxColumn1");
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // col_FK_ServiceDepartmentDTLID
            // 
            this.col_FK_ServiceDepartmentDTLID.DataPropertyName = "FK_ServiceDepartmentDTLID";
            resources.ApplyResources(this.col_FK_ServiceDepartmentDTLID, "col_FK_ServiceDepartmentDTLID");
            this.col_FK_ServiceDepartmentDTLID.Name = "col_FK_ServiceDepartmentDTLID";
            this.col_FK_ServiceDepartmentDTLID.ReadOnly = true;
            // 
            // col_SaleSlno
            // 
            this.col_SaleSlno.DataPropertyName = "slno";
            resources.ApplyResources(this.col_SaleSlno, "col_SaleSlno");
            this.col_SaleSlno.Name = "col_SaleSlno";
            this.col_SaleSlno.ReadOnly = true;
            // 
            // col_FK_SalesInvoiceHDRID
            // 
            this.col_FK_SalesInvoiceHDRID.DataPropertyName = "FK_SalesInvoiceHDRID";
            resources.ApplyResources(this.col_FK_SalesInvoiceHDRID, "col_FK_SalesInvoiceHDRID");
            this.col_FK_SalesInvoiceHDRID.Name = "col_FK_SalesInvoiceHDRID";
            this.col_FK_SalesInvoiceHDRID.ReadOnly = true;
            // 
            // col_VNo
            // 
            this.col_VNo.DataPropertyName = "VoucherNo";
            resources.ApplyResources(this.col_VNo, "col_VNo");
            this.col_VNo.Name = "col_VNo";
            this.col_VNo.ReadOnly = true;
            // 
            // ColGrandTotal
            // 
            this.ColGrandTotal.DataPropertyName = "GrandTotal";
            resources.ApplyResources(this.ColGrandTotal, "ColGrandTotal");
            this.ColGrandTotal.Name = "ColGrandTotal";
            this.ColGrandTotal.ReadOnly = true;
            // 
            // Colid
            // 
            this.Colid.DataPropertyName = "id";
            resources.ApplyResources(this.Colid, "Colid");
            this.Colid.Name = "Colid";
            // 
            // ColFK_ServiceDepartmentDTLID
            // 
            this.ColFK_ServiceDepartmentDTLID.DataPropertyName = "FK_ServiceDepartmentDTLID";
            resources.ApplyResources(this.ColFK_ServiceDepartmentDTLID, "ColFK_ServiceDepartmentDTLID");
            this.ColFK_ServiceDepartmentDTLID.Name = "ColFK_ServiceDepartmentDTLID";
            this.ColFK_ServiceDepartmentDTLID.ReadOnly = true;
            // 
            // Col_ServiceSlno
            // 
            this.Col_ServiceSlno.DataPropertyName = "slno";
            resources.ApplyResources(this.Col_ServiceSlno, "Col_ServiceSlno");
            this.Col_ServiceSlno.Name = "Col_ServiceSlno";
            this.Col_ServiceSlno.ReadOnly = true;
            // 
            // ColFK_ServiceInvoiceHDRID
            // 
            this.ColFK_ServiceInvoiceHDRID.DataPropertyName = "FK_ServiceInvoiceHDRID";
            resources.ApplyResources(this.ColFK_ServiceInvoiceHDRID, "ColFK_ServiceInvoiceHDRID");
            this.ColFK_ServiceInvoiceHDRID.Name = "ColFK_ServiceInvoiceHDRID";
            this.ColFK_ServiceInvoiceHDRID.ReadOnly = true;
            // 
            // ColVNo
            // 
            this.ColVNo.DataPropertyName = "VoucherNo";
            resources.ApplyResources(this.ColVNo, "ColVNo");
            this.ColVNo.Name = "ColVNo";
            this.ColVNo.ReadOnly = true;
            // 
            // Col_GrandTotal
            // 
            this.Col_GrandTotal.DataPropertyName = "GrandTotal";
            resources.ApplyResources(this.Col_GrandTotal, "Col_GrandTotal");
            this.Col_GrandTotal.Name = "Col_GrandTotal";
            this.Col_GrandTotal.ReadOnly = true;
            // 
            // col_slno
            // 
            this.col_slno.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.col_slno.DataPropertyName = "SlNo";
            this.col_slno.FillWeight = 111.905F;
            resources.ApplyResources(this.col_slno, "col_slno");
            this.col_slno.Name = "col_slno";
            this.col_slno.ReadOnly = true;
            // 
            // col_BCode
            // 
            this.col_BCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.col_BCode.DataPropertyName = "FK_ProductRateID";
            this.col_BCode.FillWeight = 143.5238F;
            resources.ApplyResources(this.col_BCode, "col_BCode");
            this.col_BCode.Name = "col_BCode";
            this.col_BCode.ReadOnly = true;
            // 
            // col_Code
            // 
            this.col_Code.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.col_Code.DataPropertyName = "ProductCode";
            this.col_Code.FillWeight = 95.68391F;
            resources.ApplyResources(this.col_Code, "col_Code");
            this.col_Code.Name = "col_Code";
            this.col_Code.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_Product
            // 
            this.col_Product.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.col_Product.DataPropertyName = "ProductName";
            this.col_Product.FillWeight = 286.4355F;
            resources.ApplyResources(this.col_Product, "col_Product");
            this.col_Product.Name = "col_Product";
            this.col_Product.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Product.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // col_ProductID
            // 
            this.col_ProductID.DataPropertyName = "FK_ProductID";
            resources.ApplyResources(this.col_ProductID, "col_ProductID");
            this.col_ProductID.Name = "col_ProductID";
            this.col_ProductID.ReadOnly = true;
            // 
            // col_Qty
            // 
            this.col_Qty.DataPropertyName = "Qty";
            dataGridViewCellStyle36.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_Qty.DefaultCellStyle = dataGridViewCellStyle36;
            this.col_Qty.FillWeight = 91.05099F;
            resources.ApplyResources(this.col_Qty, "col_Qty");
            this.col_Qty.Name = "col_Qty";
            // 
            // col_Rate
            // 
            this.col_Rate.DataPropertyName = "Rate";
            dataGridViewCellStyle37.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Rate.DefaultCellStyle = dataGridViewCellStyle37;
            this.col_Rate.FillWeight = 109.2612F;
            resources.ApplyResources(this.col_Rate, "col_Rate");
            this.col_Rate.Name = "col_Rate";
            // 
            // col_Amount
            // 
            this.col_Amount.DataPropertyName = "Amount";
            dataGridViewCellStyle38.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Amount.DefaultCellStyle = dataGridViewCellStyle38;
            this.col_Amount.FillWeight = 109.2612F;
            resources.ApplyResources(this.col_Amount, "col_Amount");
            this.col_Amount.Name = "col_Amount";
            this.col_Amount.ReadOnly = true;
            // 
            // col_InsuranceName
            // 
            this.col_InsuranceName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.col_InsuranceName.DataPropertyName = "FK_ServiceInsuranceID";
            this.col_InsuranceName.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_InsuranceName.FillWeight = 220.5764F;
            this.col_InsuranceName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_InsuranceName, "col_InsuranceName");
            this.col_InsuranceName.Name = "col_InsuranceName";
            this.col_InsuranceName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_InsurancePercentage
            // 
            this.col_InsurancePercentage.DataPropertyName = "InsurancePercentage";
            resources.ApplyResources(this.col_InsurancePercentage, "col_InsurancePercentage");
            this.col_InsurancePercentage.Name = "col_InsurancePercentage";
            // 
            // col_InsuranceAmount
            // 
            this.col_InsuranceAmount.DataPropertyName = "InsuranceAmount";
            resources.ApplyResources(this.col_InsuranceAmount, "col_InsuranceAmount");
            this.col_InsuranceAmount.Name = "col_InsuranceAmount";
            // 
            // Col_NetAmount
            // 
            this.Col_NetAmount.DataPropertyName = "NetAmount";
            resources.ApplyResources(this.Col_NetAmount, "Col_NetAmount");
            this.Col_NetAmount.Name = "Col_NetAmount";
            // 
            // col_FK_DispatchID
            // 
            this.col_FK_DispatchID.DataPropertyName = "FK_DispatchID";
            resources.ApplyResources(this.col_FK_DispatchID, "col_FK_DispatchID");
            this.col_FK_DispatchID.Name = "col_FK_DispatchID";
            // 
            // FrmServiceDispatch
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblNextServiceDate);
            this.Controls.Add(this.dtpNextServiceDate);
            this.Controls.Add(this.lblDispatchedBy);
            this.Controls.Add(this.lblServiceWarrentyEndDate);
            this.Controls.Add(this.dtpWarrentyDate);
            this.Controls.Add(this.btnPayments);
            this.Controls.Add(this.cmbServiceMan);
            this.Controls.Add(this.btnSeperator2);
            this.Controls.Add(this.txtCurrentPayment);
            this.Controls.Add(this.lblTotalInsuranceAmount);
            this.Controls.Add(this.txtTotalSalesAmount);
            this.Controls.Add(this.lblTotalSalesAmt);
            this.Controls.Add(this.txtTotalServiceAmount);
            this.Controls.Add(this.lblTotalServiceAmt);
            this.Controls.Add(this.lblTotalInsuranceAmt);
            this.Controls.Add(this.txtBalance);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.lblTotalPayment);
            this.Controls.Add(this.txtAdvance);
            this.Controls.Add(this.lblAdvance);
            this.Controls.Add(this.lblTotalQty);
            this.Controls.Add(this.totqtycap);
            this.Controls.Add(this.pnlGridContain);
            this.Controls.Add(this.atPanel1);
            this.Controls.Add(this.pnlInvoices);
            this.Name = "FrmServiceDispatch";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.ServiceDispatchView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.FrmServiceDispatch_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.FrmServiceDispatch_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.ServiceDispatch_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.ServiceDispatchView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.ServiceDispatchView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.ServiceDispatchView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.ServiceDispatch_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.ServiceDispatchView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.ServiceDispatchView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.FrmServiceDispatch_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.ServiceDispatchView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.ServiceDispatchView_atBeforeSearch);
            this.Shown += new System.EventHandler(this.FrmServiceDispatch_Shown);
            this.Controls.SetChildIndex(this.pnlInvoices, 0);
            this.Controls.SetChildIndex(this.atPanel1, 0);
            this.Controls.SetChildIndex(this.pnlGridContain, 0);
            this.Controls.SetChildIndex(this.totqtycap, 0);
            this.Controls.SetChildIndex(this.lblTotalQty, 0);
            this.Controls.SetChildIndex(this.lblAdvance, 0);
            this.Controls.SetChildIndex(this.txtAdvance, 0);
            this.Controls.SetChildIndex(this.lblTotalPayment, 0);
            this.Controls.SetChildIndex(this.txtTotal, 0);
            this.Controls.SetChildIndex(this.lblBalance, 0);
            this.Controls.SetChildIndex(this.txtBalance, 0);
            this.Controls.SetChildIndex(this.lblTotalInsuranceAmt, 0);
            this.Controls.SetChildIndex(this.lblTotalServiceAmt, 0);
            this.Controls.SetChildIndex(this.txtTotalServiceAmount, 0);
            this.Controls.SetChildIndex(this.lblTotalSalesAmt, 0);
            this.Controls.SetChildIndex(this.txtTotalSalesAmount, 0);
            this.Controls.SetChildIndex(this.lblTotalInsuranceAmount, 0);
            this.Controls.SetChildIndex(this.txtCurrentPayment, 0);
            this.Controls.SetChildIndex(this.btnSeperator2, 0);
            this.Controls.SetChildIndex(this.cmbServiceMan, 0);
            this.Controls.SetChildIndex(this.btnPayments, 0);
            this.Controls.SetChildIndex(this.dtpWarrentyDate, 0);
            this.Controls.SetChildIndex(this.lblServiceWarrentyEndDate, 0);
            this.Controls.SetChildIndex(this.lblDispatchedBy, 0);
            this.Controls.SetChildIndex(this.dtpNextServiceDate, 0);
            this.Controls.SetChildIndex(this.lblNextServiceDate, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgJobCardDetails)).EndInit();
            this.pnlGridContain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgSalesInvoice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgServiceInvoice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindServiceDepDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDispatchDTL)).EndInit();
            this.pnlInvoices.ResumeLayout(false);
            this.pnlInvoices.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atLabel lblJobCardNo;
        private atACCFramework.UserControls.ComboBoxExt cmbJobCardNo;
        private atACCFramework.UserControls.atGridView dgJobCardDetails;
        private System.Windows.Forms.BindingSource bindServiceDepDetails;
        private atACCFramework.UserControls.atPanel pnlGridContain;
        private atACCFramework.UserControls.atGridView dgSalesInvoice;
        private atACCFramework.UserControls.atGridView dgServiceInvoice;
        private atACCFramework.UserControls.atGridView dgDetails;
        private atACCFramework.UserControls.atLabel atlblTot;
        private atACCFramework.UserControls.atNumericLabel lblGrandTotal;
        private atACCFramework.UserControls.atNumericLabel lblTotalQty;
        private atACCFramework.UserControls.atLabel totqtycap;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.atNumericLabel txtAdvance;
        private atACCFramework.UserControls.atLabel lblAdvance;
        private atACCFramework.UserControls.atNumericLabel txtTotal;
        private atACCFramework.UserControls.atLabel lblTotalPayment;
        private atACCFramework.UserControls.atNumericLabel txtBalance;
        private atACCFramework.UserControls.atLabel lblBalance;
        private atACCFramework.UserControls.atLabel lblTotalInsuranceAmt;
        private atACCFramework.UserControls.atNumericLabel txtTotalSalesAmount;
        private atACCFramework.UserControls.atLabel lblTotalSalesAmt;
        private atACCFramework.UserControls.atNumericLabel txtTotalServiceAmount;
        private atACCFramework.UserControls.atLabel lblTotalServiceAmt;
        private atACCFramework.UserControls.atLabel lblSalesInvoice;
        private atACCFramework.UserControls.atLabel lblServiceInvoice;
        private System.Windows.Forms.BindingSource bindDispatchDTL;
        private atACCFramework.UserControls.atNumericLabel lblTotalInsuranceAmount;
        private atACCFramework.UserControls.atButton btnPayments;
        private atACCFramework.UserControls.TextBoxNormal txtCurrentPayment;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.ComboBoxExt cmbServiceMan;
        private atACCFramework.UserControls.atLabel lblServiceWarrentyEndDate;
        private atACCFramework.UserControls.atDateTimePicker dtpWarrentyDate;
        private atACCFramework.UserControls.atLabel lblDispatchedBy;
        private atACCFramework.UserControls.atLabel lblNextServiceDate;
        private atACCFramework.UserControls.atDateTimePicker dtpNextServiceDate;
        private atACCFramework.UserControls.atPanel pnlInvoices;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Dep_slno;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_DepartmentName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ServiceMan;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ServiceStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_slno;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_BCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Product;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ProductID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Amount;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_InsuranceName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_InsurancePercentage;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_InsuranceAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_NetAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_FK_DispatchID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_FK_ServiceDepartmentDTLID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SaleSlno;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_FK_SalesInvoiceHDRID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColGrandTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn Colid;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFK_ServiceDepartmentDTLID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ServiceSlno;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColFK_ServiceInvoiceHDRID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColVNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_GrandTotal;
    }
}