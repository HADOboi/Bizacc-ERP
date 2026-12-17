namespace atACC.ANI.Transactions
{
    partial class PurchaseSalesDataValidationView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PurchaseSalesDataValidationView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.bindHdr = new System.Windows.Forms.BindingSource(this.components);
            this.bindDtl = new System.Windows.Forms.BindingSource(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.atPanel2 = new atACCFramework.UserControls.atPanel();
            this.dgRateDiff = new atACCFramework.UserControls.atGridView();
            this.dgQtyDiff = new atACCFramework.UserControls.atGridView();
            this.col_SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Product = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PurchaseQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SalesQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Party = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SalesQty2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PurchaseRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Commission = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SalesRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.atPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindHdr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtl)).BeginInit();
            this.atPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgRateDiff)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgQtyDiff)).BeginInit();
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
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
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
            // atPanel2
            // 
            this.atPanel2.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel2.Controls.Add(this.dgRateDiff);
            this.atPanel2.Controls.Add(this.dgQtyDiff);
            this.atPanel2.Controls.Add(this.label2);
            this.atPanel2.Controls.Add(this.label1);
            this.atPanel2.ForeColor = System.Drawing.Color.White;
            resources.ApplyResources(this.atPanel2, "atPanel2");
            this.atPanel2.Name = "atPanel2";
            // 
            // dgRateDiff
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgRateDiff.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgRateDiff, "dgRateDiff");
            this.dgRateDiff.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgRateDiff.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgRateDiff.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgRateDiff.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.col_Party,
            this.col_SalesQty2,
            this.col_PurchaseRate,
            this.col_Commission,
            this.col_SalesRate});
            this.dgRateDiff.EnableHeadersVisualStyles = false;
            this.dgRateDiff.EnterKeyNavigation = false;
            this.dgRateDiff.LastKey = System.Windows.Forms.Keys.None;
            this.dgRateDiff.Name = "dgRateDiff";
            this.dgRateDiff.RowHeadersVisible = false;
            this.dgRateDiff.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.dgRateDiff.sGridID = null;
            // 
            // dgQtyDiff
            // 
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgQtyDiff.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            resources.ApplyResources(this.dgQtyDiff, "dgQtyDiff");
            this.dgQtyDiff.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgQtyDiff.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgQtyDiff.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgQtyDiff.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_SlNo,
            this.col_Code,
            this.col_Product,
            this.col_PurchaseQty,
            this.col_SalesQty});
            this.dgQtyDiff.EnableHeadersVisualStyles = false;
            this.dgQtyDiff.EnterKeyNavigation = false;
            this.dgQtyDiff.LastKey = System.Windows.Forms.Keys.None;
            this.dgQtyDiff.Name = "dgQtyDiff";
            this.dgQtyDiff.RowHeadersVisible = false;
            this.dgQtyDiff.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.dgQtyDiff.sGridID = null;
            // 
            // col_SlNo
            // 
            this.col_SlNo.DataPropertyName = "SlNo";
            this.col_SlNo.FillWeight = 29.06688F;
            resources.ApplyResources(this.col_SlNo, "col_SlNo");
            this.col_SlNo.Name = "col_SlNo";
            this.col_SlNo.ReadOnly = true;
            // 
            // col_Code
            // 
            this.col_Code.DataPropertyName = "Code";
            this.col_Code.FillWeight = 50F;
            resources.ApplyResources(this.col_Code, "col_Code");
            this.col_Code.Name = "col_Code";
            this.col_Code.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_Product
            // 
            this.col_Product.DataPropertyName = "Product";
            this.col_Product.FillWeight = 200F;
            resources.ApplyResources(this.col_Product, "col_Product");
            this.col_Product.Name = "col_Product";
            this.col_Product.ReadOnly = true;
            // 
            // col_PurchaseQty
            // 
            this.col_PurchaseQty.DataPropertyName = "PurchaseQty";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_PurchaseQty.DefaultCellStyle = dataGridViewCellStyle9;
            this.col_PurchaseQty.FillWeight = 70F;
            resources.ApplyResources(this.col_PurchaseQty, "col_PurchaseQty");
            this.col_PurchaseQty.Name = "col_PurchaseQty";
            // 
            // col_SalesQty
            // 
            this.col_SalesQty.DataPropertyName = "SalesQty";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_SalesQty.DefaultCellStyle = dataGridViewCellStyle10;
            this.col_SalesQty.FillWeight = 70F;
            resources.ApplyResources(this.col_SalesQty, "col_SalesQty");
            this.col_SalesQty.Name = "col_SalesQty";
            this.col_SalesQty.ReadOnly = true;
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Name = "label1";
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "SlNo";
            this.dataGridViewTextBoxColumn1.FillWeight = 29.06688F;
            resources.ApplyResources(this.dataGridViewTextBoxColumn1, "dataGridViewTextBoxColumn1");
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Code";
            this.dataGridViewTextBoxColumn2.FillWeight = 50F;
            resources.ApplyResources(this.dataGridViewTextBoxColumn2, "dataGridViewTextBoxColumn2");
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Product";
            this.dataGridViewTextBoxColumn3.FillWeight = 150F;
            resources.ApplyResources(this.dataGridViewTextBoxColumn3, "dataGridViewTextBoxColumn3");
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // col_Party
            // 
            this.col_Party.DataPropertyName = "Party";
            resources.ApplyResources(this.col_Party, "col_Party");
            this.col_Party.Name = "col_Party";
            // 
            // col_SalesQty2
            // 
            this.col_SalesQty2.DataPropertyName = "SalesQty";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_SalesQty2.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_SalesQty2.FillWeight = 50F;
            resources.ApplyResources(this.col_SalesQty2, "col_SalesQty2");
            this.col_SalesQty2.Name = "col_SalesQty2";
            // 
            // col_PurchaseRate
            // 
            this.col_PurchaseRate.DataPropertyName = "PurchaseRate";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_PurchaseRate.DefaultCellStyle = dataGridViewCellStyle4;
            this.col_PurchaseRate.FillWeight = 58.13375F;
            resources.ApplyResources(this.col_PurchaseRate, "col_PurchaseRate");
            this.col_PurchaseRate.Name = "col_PurchaseRate";
            // 
            // col_Commission
            // 
            this.col_Commission.DataPropertyName = "Commission";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Commission.DefaultCellStyle = dataGridViewCellStyle5;
            this.col_Commission.FillWeight = 50F;
            resources.ApplyResources(this.col_Commission, "col_Commission");
            this.col_Commission.Name = "col_Commission";
            // 
            // col_SalesRate
            // 
            this.col_SalesRate.DataPropertyName = "SalesRate";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_SalesRate.DefaultCellStyle = dataGridViewCellStyle6;
            this.col_SalesRate.FillWeight = 59.16336F;
            resources.ApplyResources(this.col_SalesRate, "col_SalesRate");
            this.col_SalesRate.Name = "col_SalesRate";
            this.col_SalesRate.ReadOnly = true;
            // 
            // PurchaseSalesDataValidationView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.atPanel2);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.atPanel1);
            this.Name = "PurchaseSalesDataValidationView";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PurchaseSalesDataValidationView_KeyDown);
            this.atPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindHdr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtl)).EndInit();
            this.atPanel2.ResumeLayout(false);
            this.atPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgRateDiff)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgQtyDiff)).EndInit();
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
        private atACCFramework.UserControls.atPanel atPanel2;
        private atACCFramework.UserControls.atGridView dgQtyDiff;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atGridView dgRateDiff;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Product;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PurchaseQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SalesQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Party;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SalesQty2;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PurchaseRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Commission;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SalesRate;
    }
}