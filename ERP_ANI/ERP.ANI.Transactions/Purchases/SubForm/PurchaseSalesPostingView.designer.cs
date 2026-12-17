namespace atACC.ANI.Transactions
{
    partial class PurchaseSalesPostingView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PurchaseSalesPostingView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.lblTotal = new atACCFramework.UserControls.atNumericLabel();
            this.grosscap = new atACCFramework.UserControls.atLabel();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.bindHdr = new System.Windows.Forms.BindingSource(this.components);
            this.bindDtl = new System.Windows.Forms.BindingSource(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlGrid = new atACCFramework.UserControls.atPanel();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblCashSupplier = new atACCFramework.UserControls.atLabel();
            this.chkallparty = new System.Windows.Forms.CheckBox();
            this.btnShow = new atACCFramework.UserControls.atButton();
            this.cmbParty = new atACCFramework.UserControls.ComboBoxExt();
            this.col_VoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VoucherDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Supplier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Product = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_AccountID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_AccountName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_MultiQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.atPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindHdr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtl)).BeginInit();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.lblTotal);
            this.atPanel1.Controls.Add(this.grosscap);
            this.atPanel1.Controls.Add(this.lblStatus);
            this.atPanel1.Controls.Add(this.btnCancel);
            this.atPanel1.Controls.Add(this.btnOK);
            this.atPanel1.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.Name = "atPanel1";
            // 
            // lblTotal
            // 
            resources.ApplyResources(this.lblTotal, "lblTotal");
            this.lblTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotal.ForeColor = System.Drawing.Color.Black;
            this.lblTotal.Format = "N2";
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.RequiredField = false;
            this.lblTotal.UseCompatibleTextRendering = true;
            this.lblTotal.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // grosscap
            // 
            resources.ApplyResources(this.grosscap, "grosscap");
            this.grosscap.ForeColor = System.Drawing.SystemColors.ControlText;
            this.grosscap.Name = "grosscap";
            this.grosscap.RequiredField = false;
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.ForeColor = System.Drawing.Color.Red;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // bindHdr
            // 
            this.bindHdr.AllowNew = false;
            // 
            // bindDtl
            // 
            this.bindDtl.AllowNew = false;
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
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
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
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
            this.col_Supplier,
            this.col_Product,
            this.col_AccountID,
            this.col_AccountName,
            this.col_Qty,
            this.col_MultiQty,
            this.col_Rate,
            this.col_Amount,
            this.col_id});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.sGridID = null;
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.Controls.Add(this.txtVoucherNo);
            this.pnlHeader.Controls.Add(this.lblCashSupplier);
            this.pnlHeader.Controls.Add(this.chkallparty);
            this.pnlHeader.Controls.Add(this.btnShow);
            this.pnlHeader.Controls.Add(this.cmbParty);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // txtVoucherNo
            // 
            this.txtVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.txtVoucherNo.DataSource = null;
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.SelectedIndex = -1;
            this.txtVoucherNo.SelectedItem = null;
            this.txtVoucherNo.TabStop = false;
            // 
            // lblCashSupplier
            // 
            resources.ApplyResources(this.lblCashSupplier, "lblCashSupplier");
            this.lblCashSupplier.Name = "lblCashSupplier";
            this.lblCashSupplier.RequiredField = false;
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
            // cmbParty
            // 
            resources.ApplyResources(this.cmbParty, "cmbParty");
            this.cmbParty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbParty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbParty.DropDownHeight = 300;
            this.cmbParty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbParty.FormattingEnabled = true;
            this.cmbParty.Name = "cmbParty";
            // 
            // col_VoucherNo
            // 
            this.col_VoucherNo.DataPropertyName = "VoucherNo";
            this.col_VoucherNo.FillWeight = 70F;
            resources.ApplyResources(this.col_VoucherNo, "col_VoucherNo");
            this.col_VoucherNo.Name = "col_VoucherNo";
            // 
            // col_VoucherDate
            // 
            this.col_VoucherDate.DataPropertyName = "VoucherDate";
            resources.ApplyResources(this.col_VoucherDate, "col_VoucherDate");
            this.col_VoucherDate.Name = "col_VoucherDate";
            // 
            // col_Supplier
            // 
            this.col_Supplier.DataPropertyName = "Supplier";
            resources.ApplyResources(this.col_Supplier, "col_Supplier");
            this.col_Supplier.Name = "col_Supplier";
            // 
            // col_Product
            // 
            this.col_Product.DataPropertyName = "ProductName";
            this.col_Product.FillWeight = 139.9955F;
            resources.ApplyResources(this.col_Product, "col_Product");
            this.col_Product.Name = "col_Product";
            this.col_Product.ReadOnly = true;
            // 
            // col_AccountID
            // 
            this.col_AccountID.DataPropertyName = "FK_AccountID";
            this.col_AccountID.FillWeight = 76.14214F;
            resources.ApplyResources(this.col_AccountID, "col_AccountID");
            this.col_AccountID.Name = "col_AccountID";
            this.col_AccountID.ReadOnly = true;
            // 
            // col_AccountName
            // 
            this.col_AccountName.DataPropertyName = "AccountName";
            resources.ApplyResources(this.col_AccountName, "col_AccountName");
            this.col_AccountName.Name = "col_AccountName";
            this.col_AccountName.ReadOnly = true;
            // 
            // col_Qty
            // 
            this.col_Qty.DataPropertyName = "Qty";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_Qty.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_Qty.FillWeight = 50F;
            resources.ApplyResources(this.col_Qty, "col_Qty");
            this.col_Qty.Name = "col_Qty";
            this.col_Qty.ReadOnly = true;
            // 
            // col_MultiQty
            // 
            this.col_MultiQty.DataPropertyName = "MultiQty";
            resources.ApplyResources(this.col_MultiQty, "col_MultiQty");
            this.col_MultiQty.Name = "col_MultiQty";
            // 
            // col_Rate
            // 
            this.col_Rate.DataPropertyName = "Rate";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Rate.DefaultCellStyle = dataGridViewCellStyle4;
            this.col_Rate.FillWeight = 50F;
            resources.ApplyResources(this.col_Rate, "col_Rate");
            this.col_Rate.Name = "col_Rate";
            this.col_Rate.ReadOnly = true;
            // 
            // col_Amount
            // 
            this.col_Amount.DataPropertyName = "Amount";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Amount.DefaultCellStyle = dataGridViewCellStyle5;
            this.col_Amount.FillWeight = 50F;
            resources.ApplyResources(this.col_Amount, "col_Amount");
            this.col_Amount.Name = "col_Amount";
            // 
            // col_id
            // 
            this.col_id.DataPropertyName = "id";
            resources.ApplyResources(this.col_id, "col_id");
            this.col_id.Name = "col_id";
            this.col_id.ReadOnly = true;
            // 
            // PurchaseSalesPostingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.atPanel1);
            this.Name = "PurchaseSalesPostingView";
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindHdr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtl)).EndInit();
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.BindingSource bindHdr;
        private System.Windows.Forms.BindingSource bindDtl;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlGrid;
        private atACCFramework.UserControls.atGridView dgDetails;
        private System.Windows.Forms.Panel pnlHeader;
        private atACCFramework.UserControls.atLabel lblCashSupplier;
        private System.Windows.Forms.CheckBox chkallparty;
        private atACCFramework.UserControls.atButton btnShow;
        private atACCFramework.UserControls.ComboBoxExt cmbParty;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.atNumericLabel lblTotal;
        private atACCFramework.UserControls.atLabel grosscap;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Supplier;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Product;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_AccountID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_AccountName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_MultiQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_id;
    }
}