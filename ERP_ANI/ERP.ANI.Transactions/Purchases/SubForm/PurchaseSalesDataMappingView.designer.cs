namespace atACC.ANI.Transactions
{
    partial class PurchaseSalesDataMappingView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PurchaseSalesDataMappingView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.atPanel2 = new atACCFramework.UserControls.atPanel();
            this.txtAmount = new atACCFramework.UserControls.TextBoxExt();
            this.label4 = new System.Windows.Forms.Label();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.col_SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Customer = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Commission = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_MultiQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRate = new atACCFramework.UserControls.TextBoxExt();
            this.label3 = new System.Windows.Forms.Label();
            this.txtUnit = new atACCFramework.UserControls.TextBoxExt();
            this.txtQty = new atACCFramework.UserControls.TextBoxExt();
            this.label2 = new System.Windows.Forms.Label();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.label1 = new System.Windows.Forms.Label();
            this.atPanel3 = new atACCFramework.UserControls.atPanel();
            this.lblTotalQty = new atACCFramework.UserControls.atNumericLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.lblTotal = new atACCFramework.UserControls.atNumericLabel();
            this.grosscap = new atACCFramework.UserControls.atLabel();
            this.lblProfit = new atACCFramework.UserControls.atNumericLabel();
            this.totDiscCap = new atACCFramework.UserControls.atLabel();
            this.bindDetails = new System.Windows.Forms.BindingSource(this.components);
            this.atPanel1.SuspendLayout();
            this.atPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.atPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.btnCancel);
            this.atPanel1.Controls.Add(this.btnOK);
            this.atPanel1.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.Name = "atPanel1";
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
            // atPanel2
            // 
            this.atPanel2.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel2.Controls.Add(this.txtAmount);
            this.atPanel2.Controls.Add(this.label4);
            this.atPanel2.Controls.Add(this.dgDetails);
            this.atPanel2.Controls.Add(this.txtRate);
            this.atPanel2.Controls.Add(this.label3);
            this.atPanel2.Controls.Add(this.txtUnit);
            this.atPanel2.Controls.Add(this.txtQty);
            this.atPanel2.Controls.Add(this.label2);
            this.atPanel2.Controls.Add(this.txtProductName);
            this.atPanel2.Controls.Add(this.label1);
            this.atPanel2.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.atPanel2, "atPanel2");
            this.atPanel2.Name = "atPanel2";
            // 
            // txtAmount
            // 
            this.txtAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmount.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txtAmount.Format = null;
            this.txtAmount.isAllowNegative = false;
            this.txtAmount.isAllowSpecialChar = false;
            this.txtAmount.isNumbersOnly = false;
            this.txtAmount.isNumeric = true;
            this.txtAmount.isTouchable = false;
            resources.ApplyResources(this.txtAmount, "txtAmount");
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.ReadOnly = true;
            this.txtAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label4.Name = "label4";
            // 
            // dgDetails
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_SlNo,
            this.col_Customer,
            this.col_Commission,
            this.col_MultiQty,
            this.col_Qty,
            this.col_Rate,
            this.col_Amount});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.dgDetails.sGridID = null;
            this.dgDetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellEndEdit);
            this.dgDetails.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgDetails_EditingControlShowing);
            this.dgDetails.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgDetails_RowsAdded);
            this.dgDetails.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgDetails_RowsRemoved);
            // 
            // col_SlNo
            // 
            this.col_SlNo.FillWeight = 29.06688F;
            resources.ApplyResources(this.col_SlNo, "col_SlNo");
            this.col_SlNo.Name = "col_SlNo";
            this.col_SlNo.ReadOnly = true;
            // 
            // col_Customer
            // 
            this.col_Customer.DataPropertyName = "FK_AccountID";
            this.col_Customer.FillWeight = 116.2675F;
            this.col_Customer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_Customer, "col_Customer");
            this.col_Customer.Name = "col_Customer";
            this.col_Customer.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Customer.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_Commission
            // 
            this.col_Commission.DataPropertyName = "Commission";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_Commission.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_Commission.FillWeight = 50F;
            resources.ApplyResources(this.col_Commission, "col_Commission");
            this.col_Commission.Name = "col_Commission";
            this.col_Commission.ReadOnly = true;
            // 
            // col_MultiQty
            // 
            this.col_MultiQty.DataPropertyName = "MultiQty";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_MultiQty.DefaultCellStyle = dataGridViewCellStyle4;
            this.col_MultiQty.FillWeight = 60F;
            resources.ApplyResources(this.col_MultiQty, "col_MultiQty");
            this.col_MultiQty.Name = "col_MultiQty";
            // 
            // col_Qty
            // 
            this.col_Qty.DataPropertyName = "Qty";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_Qty.DefaultCellStyle = dataGridViewCellStyle5;
            this.col_Qty.FillWeight = 58.13375F;
            resources.ApplyResources(this.col_Qty, "col_Qty");
            this.col_Qty.Name = "col_Qty";
            this.col_Qty.ReadOnly = true;
            // 
            // col_Rate
            // 
            this.col_Rate.DataPropertyName = "Rate";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Rate.DefaultCellStyle = dataGridViewCellStyle6;
            this.col_Rate.FillWeight = 59.16336F;
            resources.ApplyResources(this.col_Rate, "col_Rate");
            this.col_Rate.Name = "col_Rate";
            // 
            // col_Amount
            // 
            this.col_Amount.DataPropertyName = "Amount";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Amount.DefaultCellStyle = dataGridViewCellStyle7;
            this.col_Amount.FillWeight = 59.16336F;
            resources.ApplyResources(this.col_Amount, "col_Amount");
            this.col_Amount.Name = "col_Amount";
            this.col_Amount.ReadOnly = true;
            // 
            // txtRate
            // 
            this.txtRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRate.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txtRate.Format = null;
            this.txtRate.isAllowNegative = false;
            this.txtRate.isAllowSpecialChar = false;
            this.txtRate.isNumbersOnly = false;
            this.txtRate.isNumeric = true;
            this.txtRate.isTouchable = false;
            resources.ApplyResources(this.txtRate, "txtRate");
            this.txtRate.Name = "txtRate";
            this.txtRate.ReadOnly = true;
            this.txtRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label3.Name = "label3";
            // 
            // txtUnit
            // 
            this.txtUnit.BackColor = System.Drawing.SystemColors.Window;
            this.txtUnit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUnit.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txtUnit.Format = null;
            this.txtUnit.isAllowNegative = false;
            this.txtUnit.isAllowSpecialChar = false;
            this.txtUnit.isNumbersOnly = false;
            this.txtUnit.isNumeric = false;
            this.txtUnit.isTouchable = false;
            resources.ApplyResources(this.txtUnit, "txtUnit");
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.ReadOnly = true;
            this.txtUnit.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtQty
            // 
            this.txtQty.BackColor = System.Drawing.SystemColors.Window;
            this.txtQty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtQty.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txtQty.Format = null;
            this.txtQty.isAllowNegative = false;
            this.txtQty.isAllowSpecialChar = false;
            this.txtQty.isNumbersOnly = false;
            this.txtQty.isNumeric = true;
            this.txtQty.isTouchable = false;
            resources.ApplyResources(this.txtQty, "txtQty");
            this.txtQty.Name = "txtQty";
            this.txtQty.ReadOnly = true;
            this.txtQty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Name = "label2";
            // 
            // txtProductName
            // 
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProductName.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txtProductName.Format = null;
            this.txtProductName.isAllowNegative = false;
            this.txtProductName.isAllowSpecialChar = false;
            this.txtProductName.isNumbersOnly = false;
            this.txtProductName.isNumeric = false;
            this.txtProductName.isTouchable = false;
            resources.ApplyResources(this.txtProductName, "txtProductName");
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.ReadOnly = true;
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Name = "label1";
            // 
            // atPanel3
            // 
            this.atPanel3.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel3.Controls.Add(this.lblTotalQty);
            this.atPanel3.Controls.Add(this.atLabel1);
            this.atPanel3.Controls.Add(this.lblTotal);
            this.atPanel3.Controls.Add(this.grosscap);
            this.atPanel3.Controls.Add(this.lblProfit);
            this.atPanel3.Controls.Add(this.totDiscCap);
            this.atPanel3.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.atPanel3, "atPanel3");
            this.atPanel3.Name = "atPanel3";
            // 
            // lblTotalQty
            // 
            resources.ApplyResources(this.lblTotalQty, "lblTotalQty");
            this.lblTotalQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalQty.ForeColor = System.Drawing.Color.Black;
            this.lblTotalQty.Format = "N2";
            this.lblTotalQty.Name = "lblTotalQty";
            this.lblTotalQty.RequiredField = false;
            this.lblTotalQty.UseCompatibleTextRendering = true;
            this.lblTotalQty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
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
            // lblProfit
            // 
            resources.ApplyResources(this.lblProfit, "lblProfit");
            this.lblProfit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblProfit.ForeColor = System.Drawing.Color.Black;
            this.lblProfit.Format = "N2";
            this.lblProfit.Name = "lblProfit";
            this.lblProfit.RequiredField = false;
            this.lblProfit.UseCompatibleTextRendering = true;
            this.lblProfit.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // totDiscCap
            // 
            resources.ApplyResources(this.totDiscCap, "totDiscCap");
            this.totDiscCap.ForeColor = System.Drawing.SystemColors.ControlText;
            this.totDiscCap.Name = "totDiscCap";
            this.totDiscCap.RequiredField = false;
            // 
            // bindDetails
            // 
            this.bindDetails.AllowNew = true;
            // 
            // PurchaseSalesDataMappingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.atPanel3);
            this.Controls.Add(this.atPanel2);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.atPanel1);
            this.KeyPreview = true;
            this.Name = "PurchaseSalesDataMappingView";
            this.Shown += new System.EventHandler(this.PurchaseSalesDataMappingView_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PurchaseSalesDataMappingView_KeyDown);
            this.atPanel1.ResumeLayout(false);
            this.atPanel2.ResumeLayout(false);
            this.atPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.atPanel3.ResumeLayout(false);
            this.atPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.BindingSource bindDetails;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel atPanel2;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.TextBoxExt txtRate;
        private System.Windows.Forms.Label label3;
        private atACCFramework.UserControls.TextBoxExt txtUnit;
        private atACCFramework.UserControls.TextBoxExt txtQty;
        private System.Windows.Forms.Label label2;
        private atACCFramework.UserControls.atGridView dgDetails;
        private atACCFramework.UserControls.TextBoxExt txtAmount;
        private System.Windows.Forms.Label label4;
        private atACCFramework.UserControls.atPanel atPanel3;
        private atACCFramework.UserControls.atNumericLabel lblTotal;
        private atACCFramework.UserControls.atLabel grosscap;
        private atACCFramework.UserControls.atNumericLabel lblProfit;
        private atACCFramework.UserControls.atLabel totDiscCap;
        private atACCFramework.UserControls.atNumericLabel lblTotalQty;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SlNo;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Customer;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Commission;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_MultiQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Amount;
    }
}