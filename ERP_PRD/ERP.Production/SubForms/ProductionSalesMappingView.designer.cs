namespace atACC.Production.SubForms
{
    partial class ProductionSalesMappingView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductionSalesMappingView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.txtFilterHDR = new atACCFramework.UserControls.TextBoxExt();
            this.lblSearchCriteria = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.dgVouchers = new atACCFramework.UserControls.atGridView();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.bindHdr = new System.Windows.Forms.BindingSource(this.components);
            this.bindDtl = new System.Windows.Forms.BindingSource(this.components);
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.col_Vno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Party = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PartyMobile = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_GrandTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgVouchers)).BeginInit();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindHdr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtl)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            resources.ApplyResources(this.splitContainer1, "splitContainer1");
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.txtFilterHDR);
            this.splitContainer1.Panel1.Controls.Add(this.lblSearchCriteria);
            this.splitContainer1.Panel1.Controls.Add(this.lblSearch);
            this.splitContainer1.Panel1.Controls.Add(this.dgVouchers);
            resources.ApplyResources(this.splitContainer1.Panel1, "splitContainer1.Panel1");
            // 
            // splitContainer1.Panel2
            // 
            resources.ApplyResources(this.splitContainer1.Panel2, "splitContainer1.Panel2");
            this.splitContainer1.Panel2Collapsed = true;
            // 
            // txtFilterHDR
            // 
            this.txtFilterHDR.BackColor = System.Drawing.SystemColors.Window;
            this.txtFilterHDR.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterHDR.Format = null;
            this.txtFilterHDR.isAllowNegative = false;
            this.txtFilterHDR.isAllowSpecialChar = false;
            this.txtFilterHDR.isNumbersOnly = false;
            this.txtFilterHDR.isNumeric = false;
            this.txtFilterHDR.isTouchable = false;
            resources.ApplyResources(this.txtFilterHDR, "txtFilterHDR");
            this.txtFilterHDR.Name = "txtFilterHDR";
            this.txtFilterHDR.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtFilterHDR.TextChanged += new System.EventHandler(this.txtFilterHDR_TextChanged);
            // 
            // lblSearchCriteria
            // 
            resources.ApplyResources(this.lblSearchCriteria, "lblSearchCriteria");
            this.lblSearchCriteria.Name = "lblSearchCriteria";
            // 
            // lblSearch
            // 
            resources.ApplyResources(this.lblSearch, "lblSearch");
            this.lblSearch.Name = "lblSearch";
            // 
            // dgVouchers
            // 
            this.dgVouchers.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgVouchers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgVouchers, "dgVouchers");
            this.dgVouchers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVouchers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgVouchers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgVouchers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Vno,
            this.col_id,
            this.col_VDate,
            this.col_Party,
            this.col_PartyMobile,
            this.col_GrandTotal,
            this.col_Select});
            this.dgVouchers.EnableHeadersVisualStyles = false;
            this.dgVouchers.EnterKeyNavigation = false;
            this.dgVouchers.LastKey = System.Windows.Forms.Keys.None;
            this.dgVouchers.Name = "dgVouchers";
            this.dgVouchers.sGridID = null;
            this.dgVouchers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgVouchers_CellContentClick);
            this.dgVouchers.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgVouchers_CellValidating);
            this.dgVouchers.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgVouchers_CellValueChanged);
            this.dgVouchers.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgVouchers_MouseDoubleClick);
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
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
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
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
            // col_Vno
            // 
            this.col_Vno.DataPropertyName = "VoucherNo";
            this.col_Vno.FillWeight = 83.25471F;
            resources.ApplyResources(this.col_Vno, "col_Vno");
            this.col_Vno.Name = "col_Vno";
            this.col_Vno.ReadOnly = true;
            // 
            // col_id
            // 
            resources.ApplyResources(this.col_id, "col_id");
            this.col_id.Name = "col_id";
            // 
            // col_VDate
            // 
            this.col_VDate.DataPropertyName = "VoucherDate";
            this.col_VDate.FillWeight = 95.31653F;
            resources.ApplyResources(this.col_VDate, "col_VDate");
            this.col_VDate.Name = "col_VDate";
            this.col_VDate.ReadOnly = true;
            // 
            // col_Party
            // 
            this.col_Party.DataPropertyName = "Party";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.col_Party.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_Party.FillWeight = 99.13403F;
            resources.ApplyResources(this.col_Party, "col_Party");
            this.col_Party.Name = "col_Party";
            this.col_Party.ReadOnly = true;
            // 
            // col_PartyMobile
            // 
            this.col_PartyMobile.DataPropertyName = "PartyMobile";
            this.col_PartyMobile.FillWeight = 115.0305F;
            resources.ApplyResources(this.col_PartyMobile, "col_PartyMobile");
            this.col_PartyMobile.Name = "col_PartyMobile";
            this.col_PartyMobile.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_GrandTotal
            // 
            this.col_GrandTotal.DataPropertyName = "GrandTotal";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_GrandTotal.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.col_GrandTotal, "col_GrandTotal");
            this.col_GrandTotal.Name = "col_GrandTotal";
            this.col_GrandTotal.ReadOnly = true;
            // 
            // col_Select
            // 
            this.col_Select.DataPropertyName = "Selected";
            this.col_Select.FillWeight = 66.2143F;
            resources.ApplyResources(this.col_Select, "col_Select");
            this.col_Select.Name = "col_Select";
            // 
            // ProductionSalesMappingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.pnlFooter);
            this.Name = "ProductionSalesMappingView";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgVouchers)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindHdr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtl)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
		private atACCFramework.UserControls.atGridView dgVouchers;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.BindingSource bindHdr;
		private System.Windows.Forms.BindingSource bindDtl;
        private System.Windows.Forms.Label lblSearchCriteria;
        private System.Windows.Forms.Label lblSearch;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.TextBoxExt txtFilterHDR;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Vno;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Party;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PartyMobile;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_GrandTotal;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_Select;
    }
}