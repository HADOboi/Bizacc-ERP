namespace atACC.Payroll
{
    partial class LoanView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoanView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtBalance = new atACCFramework.UserControls.TextBoxExt();
            this.lblBalance = new atACCFramework.UserControls.atLabel();
            this.txtRepaid = new atACCFramework.UserControls.TextBoxExt();
            this.lblRepaid = new atACCFramework.UserControls.atLabel();
            this.txtTotalAmount = new atACCFramework.UserControls.TextBoxExt();
            this.lblTotalAmount = new atACCFramework.UserControls.atLabel();
            this.txtInterestAmount = new atACCFramework.UserControls.TextBoxExt();
            this.lblInterestAmount = new atACCFramework.UserControls.atLabel();
            this.lblInstallmentAmount = new atACCFramework.UserControls.atLabel();
            this.lblNoOfInstallment = new atACCFramework.UserControls.atLabel();
            this.txtNoOfInstallment = new atACCFramework.UserControls.TextBoxExt();
            this.lblInterestRate = new atACCFramework.UserControls.atLabel();
            this.lblAmount = new atACCFramework.UserControls.atLabel();
            this.txtAmount = new atACCFramework.UserControls.TextBoxExt();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.gvSlab = new atACCFramework.UserControls.atGridView();
            this.ColId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtInterestRate = new atACCFramework.UserControls.TextBoxExt();
            this.txtInstallmentAmount = new atACCFramework.UserControls.TextBoxExt();
            this.pnlCommon = new atACCFramework.UserControls.atPanel();
            this.lblRepaymentFrom = new atACCFramework.UserControls.atLabel();
            this.dtRepaymentFrom = new atACCFramework.UserControls.atDateTimePicker();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblPayment = new atACCFramework.UserControls.atLabel();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.lblInstallmentDetails = new atACCFramework.UserControls.atLabel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.grpPayment = new atACCFramework.UserControls.atGroupBox();
            this.lblPaymentAmount = new atACCFramework.UserControls.atLabel();
            this.lblPaymentMode = new atACCFramework.UserControls.atLabel();
            this.cmbPaymentMode = new atACCFramework.UserControls.ComboBoxExt();
            this.txtPaymentAmount = new atACCFramework.UserControls.TextBoxExt();
            this.cmbPaymentAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.lblPaymentAccount = new atACCFramework.UserControls.atLabel();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblCancelledStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvSlab)).BeginInit();
            this.pnlCommon.SuspendLayout();
            this.grpPayment.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.lblCancelledStatus);
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            this.panel1.Controls.SetChildIndex(this.lblCancelledStatus, 0);
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // txtBalance
            // 
            resources.ApplyResources(this.txtBalance, "txtBalance");
            this.txtBalance.BackColor = System.Drawing.SystemColors.Window;
            this.txtBalance.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtBalance, resources.GetString("txtBalance.Error"));
            this.txtBalance.Format = null;
            this.errProvider.SetIconAlignment(this.txtBalance, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtBalance.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtBalance, ((int)(resources.GetObject("txtBalance.IconPadding"))));
            this.txtBalance.isAllowNegative = false;
            this.txtBalance.isAllowSpecialChar = false;
            this.txtBalance.isNumbersOnly = false;
            this.txtBalance.isNumeric = true;
            this.txtBalance.isTouchable = false;
            this.txtBalance.Name = "txtBalance";
            this.txtBalance.ReadOnly = true;
            this.txtBalance.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtBalance.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBalance_KeyDown);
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
            // txtRepaid
            // 
            resources.ApplyResources(this.txtRepaid, "txtRepaid");
            this.txtRepaid.BackColor = System.Drawing.SystemColors.Window;
            this.txtRepaid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtRepaid, resources.GetString("txtRepaid.Error"));
            this.txtRepaid.Format = null;
            this.errProvider.SetIconAlignment(this.txtRepaid, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtRepaid.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtRepaid, ((int)(resources.GetObject("txtRepaid.IconPadding"))));
            this.txtRepaid.isAllowNegative = false;
            this.txtRepaid.isAllowSpecialChar = false;
            this.txtRepaid.isNumbersOnly = false;
            this.txtRepaid.isNumeric = true;
            this.txtRepaid.isTouchable = false;
            this.txtRepaid.Name = "txtRepaid";
            this.txtRepaid.ReadOnly = true;
            this.txtRepaid.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblRepaid
            // 
            resources.ApplyResources(this.lblRepaid, "lblRepaid");
            this.errProvider.SetError(this.lblRepaid, resources.GetString("lblRepaid.Error"));
            this.errProvider.SetIconAlignment(this.lblRepaid, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRepaid.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRepaid, ((int)(resources.GetObject("lblRepaid.IconPadding"))));
            this.lblRepaid.Name = "lblRepaid";
            this.lblRepaid.RequiredField = false;
            // 
            // txtTotalAmount
            // 
            resources.ApplyResources(this.txtTotalAmount, "txtTotalAmount");
            this.txtTotalAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtTotalAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtTotalAmount, resources.GetString("txtTotalAmount.Error"));
            this.txtTotalAmount.Format = null;
            this.errProvider.SetIconAlignment(this.txtTotalAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtTotalAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtTotalAmount, ((int)(resources.GetObject("txtTotalAmount.IconPadding"))));
            this.txtTotalAmount.isAllowNegative = false;
            this.txtTotalAmount.isAllowSpecialChar = false;
            this.txtTotalAmount.isNumbersOnly = false;
            this.txtTotalAmount.isNumeric = true;
            this.txtTotalAmount.isTouchable = false;
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblTotalAmount
            // 
            resources.ApplyResources(this.lblTotalAmount, "lblTotalAmount");
            this.errProvider.SetError(this.lblTotalAmount, resources.GetString("lblTotalAmount.Error"));
            this.errProvider.SetIconAlignment(this.lblTotalAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTotalAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTotalAmount, ((int)(resources.GetObject("lblTotalAmount.IconPadding"))));
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.RequiredField = false;
            // 
            // txtInterestAmount
            // 
            resources.ApplyResources(this.txtInterestAmount, "txtInterestAmount");
            this.txtInterestAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtInterestAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtInterestAmount, resources.GetString("txtInterestAmount.Error"));
            this.txtInterestAmount.Format = null;
            this.errProvider.SetIconAlignment(this.txtInterestAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtInterestAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtInterestAmount, ((int)(resources.GetObject("txtInterestAmount.IconPadding"))));
            this.txtInterestAmount.isAllowNegative = false;
            this.txtInterestAmount.isAllowSpecialChar = false;
            this.txtInterestAmount.isNumbersOnly = false;
            this.txtInterestAmount.isNumeric = true;
            this.txtInterestAmount.isTouchable = false;
            this.txtInterestAmount.Name = "txtInterestAmount";
            this.txtInterestAmount.ReadOnly = true;
            this.txtInterestAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblInterestAmount
            // 
            resources.ApplyResources(this.lblInterestAmount, "lblInterestAmount");
            this.errProvider.SetError(this.lblInterestAmount, resources.GetString("lblInterestAmount.Error"));
            this.errProvider.SetIconAlignment(this.lblInterestAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblInterestAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblInterestAmount, ((int)(resources.GetObject("lblInterestAmount.IconPadding"))));
            this.lblInterestAmount.Name = "lblInterestAmount";
            this.lblInterestAmount.RequiredField = false;
            // 
            // lblInstallmentAmount
            // 
            resources.ApplyResources(this.lblInstallmentAmount, "lblInstallmentAmount");
            this.errProvider.SetError(this.lblInstallmentAmount, resources.GetString("lblInstallmentAmount.Error"));
            this.errProvider.SetIconAlignment(this.lblInstallmentAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblInstallmentAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblInstallmentAmount, ((int)(resources.GetObject("lblInstallmentAmount.IconPadding"))));
            this.lblInstallmentAmount.Name = "lblInstallmentAmount";
            this.lblInstallmentAmount.RequiredField = false;
            // 
            // lblNoOfInstallment
            // 
            resources.ApplyResources(this.lblNoOfInstallment, "lblNoOfInstallment");
            this.errProvider.SetError(this.lblNoOfInstallment, resources.GetString("lblNoOfInstallment.Error"));
            this.errProvider.SetIconAlignment(this.lblNoOfInstallment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblNoOfInstallment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblNoOfInstallment, ((int)(resources.GetObject("lblNoOfInstallment.IconPadding"))));
            this.lblNoOfInstallment.Name = "lblNoOfInstallment";
            this.lblNoOfInstallment.RequiredField = false;
            // 
            // txtNoOfInstallment
            // 
            resources.ApplyResources(this.txtNoOfInstallment, "txtNoOfInstallment");
            this.txtNoOfInstallment.BackColor = System.Drawing.SystemColors.Window;
            this.txtNoOfInstallment.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtNoOfInstallment, resources.GetString("txtNoOfInstallment.Error"));
            this.txtNoOfInstallment.Format = null;
            this.errProvider.SetIconAlignment(this.txtNoOfInstallment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtNoOfInstallment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtNoOfInstallment, ((int)(resources.GetObject("txtNoOfInstallment.IconPadding"))));
            this.txtNoOfInstallment.isAllowNegative = false;
            this.txtNoOfInstallment.isAllowSpecialChar = false;
            this.txtNoOfInstallment.isNumbersOnly = false;
            this.txtNoOfInstallment.isNumeric = true;
            this.txtNoOfInstallment.isTouchable = false;
            this.txtNoOfInstallment.Name = "txtNoOfInstallment";
            this.txtNoOfInstallment.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtNoOfInstallment.TextChanged += new System.EventHandler(this.txtNoOfInstallment_TextChanged);
            // 
            // lblInterestRate
            // 
            resources.ApplyResources(this.lblInterestRate, "lblInterestRate");
            this.errProvider.SetError(this.lblInterestRate, resources.GetString("lblInterestRate.Error"));
            this.errProvider.SetIconAlignment(this.lblInterestRate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblInterestRate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblInterestRate, ((int)(resources.GetObject("lblInterestRate.IconPadding"))));
            this.lblInterestRate.Name = "lblInterestRate";
            this.lblInterestRate.RequiredField = false;
            // 
            // lblAmount
            // 
            resources.ApplyResources(this.lblAmount, "lblAmount");
            this.errProvider.SetError(this.lblAmount, resources.GetString("lblAmount.Error"));
            this.errProvider.SetIconAlignment(this.lblAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAmount, ((int)(resources.GetObject("lblAmount.IconPadding"))));
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.RequiredField = false;
            // 
            // txtAmount
            // 
            resources.ApplyResources(this.txtAmount, "txtAmount");
            this.txtAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtAmount, resources.GetString("txtAmount.Error"));
            this.txtAmount.Format = null;
            this.errProvider.SetIconAlignment(this.txtAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtAmount, ((int)(resources.GetObject("txtAmount.IconPadding"))));
            this.txtAmount.isAllowNegative = false;
            this.txtAmount.isAllowSpecialChar = false;
            this.txtAmount.isNumbersOnly = false;
            this.txtAmount.isNumeric = true;
            this.txtAmount.isTouchable = false;
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAmount.TextChanged += new System.EventHandler(this.txtNoOfInstallment_TextChanged);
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
            this.txtVoucherNo.Validated += new System.EventHandler(this.txtVoucherNo_Validated);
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
            // lblEmployee
            // 
            resources.ApplyResources(this.lblEmployee, "lblEmployee");
            this.errProvider.SetError(this.lblEmployee, resources.GetString("lblEmployee.Error"));
            this.errProvider.SetIconAlignment(this.lblEmployee, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmployee.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmployee, ((int)(resources.GetObject("lblEmployee.IconPadding"))));
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.RequiredField = false;
            // 
            // gvSlab
            // 
            resources.ApplyResources(this.gvSlab, "gvSlab");
            this.gvSlab.AllowUserToOrderColumns = true;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.gvSlab.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.gvSlab.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvSlab.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.gvSlab.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gvSlab.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColId,
            this.ColDate,
            this.ColAmount});
            this.gvSlab.EnableHeadersVisualStyles = false;
            this.gvSlab.EnterKeyNavigation = false;
            this.errProvider.SetError(this.gvSlab, resources.GetString("gvSlab.Error"));
            this.errProvider.SetIconAlignment(this.gvSlab, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("gvSlab.IconAlignment"))));
            this.errProvider.SetIconPadding(this.gvSlab, ((int)(resources.GetObject("gvSlab.IconPadding"))));
            this.gvSlab.LastKey = System.Windows.Forms.Keys.None;
            this.gvSlab.Name = "gvSlab";
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.gvSlab.RowsDefaultCellStyle = dataGridViewCellStyle9;
            this.gvSlab.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.gvSlab.TabStop = false;
            // 
            // ColId
            // 
            this.ColId.DataPropertyName = "Id";
            this.ColId.FillWeight = 13.16101F;
            resources.ApplyResources(this.ColId, "ColId");
            this.ColId.Name = "ColId";
            this.ColId.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColDate
            // 
            this.ColDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ColDate.DataPropertyName = "Date";
            this.ColDate.FillWeight = 657.868F;
            resources.ApplyResources(this.ColDate, "ColDate");
            this.ColDate.Name = "ColDate";
            this.ColDate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // ColAmount
            // 
            this.ColAmount.DataPropertyName = "Amount";
            resources.ApplyResources(this.ColAmount, "ColAmount");
            this.ColAmount.Name = "ColAmount";
            // 
            // txtInterestRate
            // 
            resources.ApplyResources(this.txtInterestRate, "txtInterestRate");
            this.txtInterestRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtInterestRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtInterestRate, resources.GetString("txtInterestRate.Error"));
            this.txtInterestRate.Format = null;
            this.errProvider.SetIconAlignment(this.txtInterestRate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtInterestRate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtInterestRate, ((int)(resources.GetObject("txtInterestRate.IconPadding"))));
            this.txtInterestRate.isAllowNegative = false;
            this.txtInterestRate.isAllowSpecialChar = false;
            this.txtInterestRate.isNumbersOnly = false;
            this.txtInterestRate.isNumeric = true;
            this.txtInterestRate.isTouchable = false;
            this.txtInterestRate.Name = "txtInterestRate";
            this.txtInterestRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtInterestRate.TextChanged += new System.EventHandler(this.txtNoOfInstallment_TextChanged);
            // 
            // txtInstallmentAmount
            // 
            resources.ApplyResources(this.txtInstallmentAmount, "txtInstallmentAmount");
            this.txtInstallmentAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtInstallmentAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtInstallmentAmount, resources.GetString("txtInstallmentAmount.Error"));
            this.txtInstallmentAmount.Format = null;
            this.errProvider.SetIconAlignment(this.txtInstallmentAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtInstallmentAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtInstallmentAmount, ((int)(resources.GetObject("txtInstallmentAmount.IconPadding"))));
            this.txtInstallmentAmount.isAllowNegative = false;
            this.txtInstallmentAmount.isAllowSpecialChar = false;
            this.txtInstallmentAmount.isNumbersOnly = false;
            this.txtInstallmentAmount.isNumeric = true;
            this.txtInstallmentAmount.isTouchable = false;
            this.txtInstallmentAmount.Name = "txtInstallmentAmount";
            this.txtInstallmentAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // pnlCommon
            // 
            resources.ApplyResources(this.pnlCommon, "pnlCommon");
            this.pnlCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon.Controls.Add(this.lblRepaymentFrom);
            this.pnlCommon.Controls.Add(this.dtRepaymentFrom);
            this.pnlCommon.Controls.Add(this.btnSeperator2);
            this.pnlCommon.Controls.Add(this.lblPayment);
            this.pnlCommon.Controls.Add(this.btnSeperator1);
            this.pnlCommon.Controls.Add(this.lblInstallmentDetails);
            this.pnlCommon.Controls.Add(this.txtName);
            this.pnlCommon.Controls.Add(this.lblMandatory3);
            this.pnlCommon.Controls.Add(this.txtInstallmentAmount);
            this.pnlCommon.Controls.Add(this.gvSlab);
            this.pnlCommon.Controls.Add(this.lblEmployee);
            this.pnlCommon.Controls.Add(this.txtAmount);
            this.pnlCommon.Controls.Add(this.lblAmount);
            this.pnlCommon.Controls.Add(this.txtBalance);
            this.pnlCommon.Controls.Add(this.txtInterestRate);
            this.pnlCommon.Controls.Add(this.lblBalance);
            this.pnlCommon.Controls.Add(this.lblInterestRate);
            this.pnlCommon.Controls.Add(this.txtRepaid);
            this.pnlCommon.Controls.Add(this.txtNoOfInstallment);
            this.pnlCommon.Controls.Add(this.lblRepaid);
            this.pnlCommon.Controls.Add(this.lblNoOfInstallment);
            this.pnlCommon.Controls.Add(this.txtTotalAmount);
            this.pnlCommon.Controls.Add(this.lblInstallmentAmount);
            this.pnlCommon.Controls.Add(this.lblTotalAmount);
            this.pnlCommon.Controls.Add(this.lblInterestAmount);
            this.pnlCommon.Controls.Add(this.txtInterestAmount);
            this.pnlCommon.Controls.Add(this.lblMandatory4);
            this.pnlCommon.Controls.Add(this.grpPayment);
            this.pnlCommon.Controls.Add(this.lblMandatory1);
            this.errProvider.SetError(this.pnlCommon, resources.GetString("pnlCommon.Error"));
            this.errProvider.SetIconAlignment(this.pnlCommon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlCommon.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlCommon, ((int)(resources.GetObject("pnlCommon.IconPadding"))));
            this.pnlCommon.Name = "pnlCommon";
            // 
            // lblRepaymentFrom
            // 
            resources.ApplyResources(this.lblRepaymentFrom, "lblRepaymentFrom");
            this.errProvider.SetError(this.lblRepaymentFrom, resources.GetString("lblRepaymentFrom.Error"));
            this.errProvider.SetIconAlignment(this.lblRepaymentFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRepaymentFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRepaymentFrom, ((int)(resources.GetObject("lblRepaymentFrom.IconPadding"))));
            this.lblRepaymentFrom.Name = "lblRepaymentFrom";
            this.lblRepaymentFrom.RequiredField = false;
            // 
            // dtRepaymentFrom
            // 
            resources.ApplyResources(this.dtRepaymentFrom, "dtRepaymentFrom");
            this.dtRepaymentFrom.BackColor = System.Drawing.Color.Transparent;
            this.dtRepaymentFrom.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtRepaymentFrom.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtRepaymentFrom.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtRepaymentFrom.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtRepaymentFrom.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtRepaymentFrom.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtRepaymentFrom.Checked = true;
            this.dtRepaymentFrom.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtRepaymentFrom, resources.GetString("dtRepaymentFrom.Error"));
            this.dtRepaymentFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtRepaymentFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtRepaymentFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtRepaymentFrom, ((int)(resources.GetObject("dtRepaymentFrom.IconPadding"))));
            this.dtRepaymentFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtRepaymentFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtRepaymentFrom.Name = "dtRepaymentFrom";
            this.dtRepaymentFrom.Value = new System.DateTime(2020, 11, 12, 14, 24, 46, 935);
            this.dtRepaymentFrom.ValueChanged += new System.EventHandler(this.txtNoOfInstallment_TextChanged);
            // 
            // btnSeperator2
            // 
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator2, resources.GetString("btnSeperator2.Error"));
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator2, ((int)(resources.GetObject("btnSeperator2.IconPadding"))));
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblPayment
            // 
            resources.ApplyResources(this.lblPayment, "lblPayment");
            this.errProvider.SetError(this.lblPayment, resources.GetString("lblPayment.Error"));
            this.errProvider.SetIconAlignment(this.lblPayment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPayment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblPayment, ((int)(resources.GetObject("lblPayment.IconPadding"))));
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.RequiredField = false;
            // 
            // btnSeperator1
            // 
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator1, resources.GetString("btnSeperator1.Error"));
            this.btnSeperator1.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator1, ((int)(resources.GetObject("btnSeperator1.IconPadding"))));
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // lblInstallmentDetails
            // 
            resources.ApplyResources(this.lblInstallmentDetails, "lblInstallmentDetails");
            this.errProvider.SetError(this.lblInstallmentDetails, resources.GetString("lblInstallmentDetails.Error"));
            this.errProvider.SetIconAlignment(this.lblInstallmentDetails, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblInstallmentDetails.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblInstallmentDetails, ((int)(resources.GetObject("lblInstallmentDetails.IconPadding"))));
            this.lblInstallmentDetails.Name = "lblInstallmentDetails";
            this.lblInstallmentDetails.RequiredField = false;
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtName, resources.GetString("txtName.Error"));
            this.txtName.Format = null;
            this.errProvider.SetIconAlignment(this.txtName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtName, ((int)(resources.GetObject("txtName.IconPadding"))));
            this.txtName.isAllowNegative = false;
            this.txtName.isAllowSpecialChar = false;
            this.txtName.isNumbersOnly = false;
            this.txtName.isNumeric = false;
            this.txtName.isTouchable = false;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtName_KeyPress);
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
            // lblMandatory4
            // 
            resources.ApplyResources(this.lblMandatory4, "lblMandatory4");
            this.errProvider.SetError(this.lblMandatory4, resources.GetString("lblMandatory4.Error"));
            this.lblMandatory4.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory4, ((int)(resources.GetObject("lblMandatory4.IconPadding"))));
            this.lblMandatory4.Name = "lblMandatory4";
            // 
            // grpPayment
            // 
            resources.ApplyResources(this.grpPayment, "grpPayment");
            this.grpPayment.BackColor = System.Drawing.Color.Transparent;
            this.grpPayment.Controls.Add(this.lblPaymentAmount);
            this.grpPayment.Controls.Add(this.lblPaymentMode);
            this.grpPayment.Controls.Add(this.cmbPaymentMode);
            this.grpPayment.Controls.Add(this.txtPaymentAmount);
            this.grpPayment.Controls.Add(this.cmbPaymentAccount);
            this.grpPayment.Controls.Add(this.lblPaymentAccount);
            this.errProvider.SetError(this.grpPayment, resources.GetString("grpPayment.Error"));
            this.errProvider.SetIconAlignment(this.grpPayment, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpPayment.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpPayment, ((int)(resources.GetObject("grpPayment.IconPadding"))));
            this.grpPayment.Name = "grpPayment";
            this.grpPayment.TabStop = false;
            // 
            // lblPaymentAmount
            // 
            resources.ApplyResources(this.lblPaymentAmount, "lblPaymentAmount");
            this.errProvider.SetError(this.lblPaymentAmount, resources.GetString("lblPaymentAmount.Error"));
            this.errProvider.SetIconAlignment(this.lblPaymentAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPaymentAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblPaymentAmount, ((int)(resources.GetObject("lblPaymentAmount.IconPadding"))));
            this.lblPaymentAmount.Name = "lblPaymentAmount";
            this.lblPaymentAmount.RequiredField = false;
            // 
            // lblPaymentMode
            // 
            resources.ApplyResources(this.lblPaymentMode, "lblPaymentMode");
            this.errProvider.SetError(this.lblPaymentMode, resources.GetString("lblPaymentMode.Error"));
            this.errProvider.SetIconAlignment(this.lblPaymentMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPaymentMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblPaymentMode, ((int)(resources.GetObject("lblPaymentMode.IconPadding"))));
            this.lblPaymentMode.Name = "lblPaymentMode";
            this.lblPaymentMode.RequiredField = false;
            // 
            // cmbPaymentMode
            // 
            resources.ApplyResources(this.cmbPaymentMode, "cmbPaymentMode");
            this.cmbPaymentMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPaymentMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPaymentMode.DropDownHeight = 300;
            this.cmbPaymentMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbPaymentMode, resources.GetString("cmbPaymentMode.Error"));
            this.cmbPaymentMode.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbPaymentMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbPaymentMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbPaymentMode, ((int)(resources.GetObject("cmbPaymentMode.IconPadding"))));
            this.cmbPaymentMode.Name = "cmbPaymentMode";
            this.cmbPaymentMode.SelectedValueChanged += new System.EventHandler(this.cmbPaymentMode_SelectedValueChanged);
            // 
            // txtPaymentAmount
            // 
            resources.ApplyResources(this.txtPaymentAmount, "txtPaymentAmount");
            this.txtPaymentAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtPaymentAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtPaymentAmount, resources.GetString("txtPaymentAmount.Error"));
            this.txtPaymentAmount.Format = null;
            this.errProvider.SetIconAlignment(this.txtPaymentAmount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtPaymentAmount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtPaymentAmount, ((int)(resources.GetObject("txtPaymentAmount.IconPadding"))));
            this.txtPaymentAmount.isAllowNegative = false;
            this.txtPaymentAmount.isAllowSpecialChar = true;
            this.txtPaymentAmount.isNumbersOnly = false;
            this.txtPaymentAmount.isNumeric = true;
            this.txtPaymentAmount.isTouchable = false;
            this.txtPaymentAmount.Name = "txtPaymentAmount";
            this.txtPaymentAmount.ReadOnly = true;
            this.txtPaymentAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbPaymentAccount
            // 
            resources.ApplyResources(this.cmbPaymentAccount, "cmbPaymentAccount");
            this.cmbPaymentAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPaymentAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPaymentAccount.DropDownHeight = 300;
            this.cmbPaymentAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbPaymentAccount, resources.GetString("cmbPaymentAccount.Error"));
            this.cmbPaymentAccount.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbPaymentAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbPaymentAccount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbPaymentAccount, ((int)(resources.GetObject("cmbPaymentAccount.IconPadding"))));
            this.cmbPaymentAccount.Name = "cmbPaymentAccount";
            // 
            // lblPaymentAccount
            // 
            resources.ApplyResources(this.lblPaymentAccount, "lblPaymentAccount");
            this.errProvider.SetError(this.lblPaymentAccount, resources.GetString("lblPaymentAccount.Error"));
            this.errProvider.SetIconAlignment(this.lblPaymentAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPaymentAccount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblPaymentAccount, ((int)(resources.GetObject("lblPaymentAccount.IconPadding"))));
            this.lblPaymentAccount.Name = "lblPaymentAccount";
            this.lblPaymentAccount.RequiredField = false;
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
            this.dtVoucherDate.Value = new System.DateTime(2020, 10, 9, 12, 21, 2, 204);
            this.dtVoucherDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtVoucherDate_KeyDown);
            // 
            // lblCancelledStatus
            // 
            resources.ApplyResources(this.lblCancelledStatus, "lblCancelledStatus");
            this.lblCancelledStatus.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.lblCancelledStatus, resources.GetString("lblCancelledStatus.Error"));
            this.lblCancelledStatus.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblCancelledStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCancelledStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCancelledStatus, ((int)(resources.GetObject("lblCancelledStatus.IconPadding"))));
            this.lblCancelledStatus.Name = "lblCancelledStatus";
            // 
            // LoanView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCommon);
            this.Name = "LoanView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.LoanView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.LoanView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.LoanView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.LoanView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.LoanView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.LoanView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.LoanView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.LoanView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.LoanView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.LoanView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.LoanView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.LoanView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlCommon, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvSlab)).EndInit();
            this.pnlCommon.ResumeLayout(false);
            this.pnlCommon.PerformLayout();
            this.grpPayment.ResumeLayout(false);
            this.grpPayment.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.TextBoxExt txtBalance;
        private atACCFramework.UserControls.atLabel lblBalance;
        private atACCFramework.UserControls.TextBoxExt txtRepaid;
        private atACCFramework.UserControls.atLabel lblRepaid;
        private atACCFramework.UserControls.TextBoxExt txtTotalAmount;
        private atACCFramework.UserControls.atLabel lblTotalAmount;
        private atACCFramework.UserControls.TextBoxExt txtInterestAmount;
        private atACCFramework.UserControls.atLabel lblInterestAmount;
        private atACCFramework.UserControls.atLabel lblInstallmentAmount;
        private atACCFramework.UserControls.atLabel lblNoOfInstallment;
        private atACCFramework.UserControls.TextBoxExt txtNoOfInstallment;
        private atACCFramework.UserControls.atLabel lblInterestRate;
        private atACCFramework.UserControls.atLabel lblAmount;
        private atACCFramework.UserControls.TextBoxExt txtAmount;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atLabel lblEmployee;
        public atACCFramework.UserControls.atGridView gvSlab;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColId;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColAmount;
        private atACCFramework.UserControls.TextBoxExt txtInterestRate;
        private atACCFramework.UserControls.TextBoxExt txtInstallmentAmount;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atPanel pnlCommon;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory4;
        private System.Windows.Forms.Label lblMandatory3;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.atGroupBox grpPayment;
        private atACCFramework.UserControls.atLabel lblPaymentAmount;
        private atACCFramework.UserControls.TextBoxExt txtPaymentAmount;
        private atACCFramework.UserControls.atLabel lblPaymentAccount;
        private atACCFramework.UserControls.ComboBoxExt cmbPaymentAccount;
        private atACCFramework.UserControls.atLabel lblPaymentMode;
        private atACCFramework.UserControls.ComboBoxExt cmbPaymentMode;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblPayment;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atLabel lblInstallmentDetails;
        private atACCFramework.UserControls.atLabel lblRepaymentFrom;
        private atACCFramework.UserControls.atDateTimePicker dtRepaymentFrom;
        private System.Windows.Forms.Label lblCancelledStatus;
    }
}