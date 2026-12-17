namespace atACC.ANI.Transactions
{
    partial class SalesReturnMappingView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalesReturnMappingView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.chkAllVouchers = new atACCFramework.UserControls.atCheckBox();
            this.txtFilterHDR = new atACCFramework.UserControls.TextBoxExt();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgVouchers = new atACCFramework.UserControls.atGridView();
            this.col_Vno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PartysName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_GrandTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Remarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.txtFilterDTL = new atACCFramework.UserControls.TextBoxExt();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.chkAll = new atACCFramework.UserControls.atCheckBox();
            this.dgProducts = new atACCFramework.UserControls.atGridView();
            this.col_PIVNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_pcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_pname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_FQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Unit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_NetAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_CurrentQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_CurrentFreeQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_CurrentUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_CurrentCF = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_productSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.bindHdr = new System.Windows.Forms.BindingSource(this.components);
            this.bindDtl = new System.Windows.Forms.BindingSource(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.rdDirect = new System.Windows.Forms.RadioButton();
            this.rdIndirect = new System.Windows.Forms.RadioButton();
            this.rdOpening = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgVouchers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProducts)).BeginInit();
            this.atPanel1.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.chkAllVouchers);
            this.splitContainer1.Panel1.Controls.Add(this.txtFilterHDR);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.dgVouchers);
            resources.ApplyResources(this.splitContainer1.Panel1, "splitContainer1.Panel1");
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.txtFilterDTL);
            this.splitContainer1.Panel2.Controls.Add(this.label3);
            this.splitContainer1.Panel2.Controls.Add(this.label4);
            this.splitContainer1.Panel2.Controls.Add(this.chkAll);
            this.splitContainer1.Panel2.Controls.Add(this.dgProducts);
            resources.ApplyResources(this.splitContainer1.Panel2, "splitContainer1.Panel2");
            // 
            // chkAllVouchers
            // 
            resources.ApplyResources(this.chkAllVouchers, "chkAllVouchers");
            this.chkAllVouchers.Name = "chkAllVouchers";
            this.chkAllVouchers.UseVisualStyleBackColor = true;
            this.chkAllVouchers.CheckedChanged += new System.EventHandler(this.chkAllVouchers_CheckedChanged);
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
            this.txtFilterHDR.isReverseSign = false;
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
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // dgVouchers
            // 
            this.dgVouchers.AllowUserToAddRows = false;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgVouchers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            resources.ApplyResources(this.dgVouchers, "dgVouchers");
            this.dgVouchers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVouchers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dgVouchers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgVouchers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Vno,
            this.col_VDate,
            this.col_PartysName,
            this.col_GrandTotal,
            this.col_Remarks,
            this.col_Select});
            this.dgVouchers.EnableHeadersVisualStyles = false;
            this.dgVouchers.EnterKeyNavigation = false;
            this.dgVouchers.LastKey = System.Windows.Forms.Keys.None;
            this.dgVouchers.Name = "dgVouchers";
            this.dgVouchers.sGridID = null;
            this.dgVouchers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgVouchers_CellContentClick);
            this.dgVouchers.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgVouchers_CellValueChanged);
            // 
            // col_Vno
            // 
            this.col_Vno.DataPropertyName = "VoucherNo";
            this.col_Vno.FillWeight = 61.40381F;
            resources.ApplyResources(this.col_Vno, "col_Vno");
            this.col_Vno.Name = "col_Vno";
            this.col_Vno.ReadOnly = true;
            // 
            // col_VDate
            // 
            this.col_VDate.DataPropertyName = "VoucherDate";
            this.col_VDate.FillWeight = 101.7711F;
            resources.ApplyResources(this.col_VDate, "col_VDate");
            this.col_VDate.Name = "col_VDate";
            this.col_VDate.ReadOnly = true;
            // 
            // col_PartysName
            // 
            this.col_PartysName.DataPropertyName = "PartysName";
            this.col_PartysName.FillWeight = 168.8268F;
            resources.ApplyResources(this.col_PartysName, "col_PartysName");
            this.col_PartysName.Name = "col_PartysName";
            this.col_PartysName.ReadOnly = true;
            // 
            // col_GrandTotal
            // 
            this.col_GrandTotal.DataPropertyName = "GrandTotal";
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_GrandTotal.DefaultCellStyle = dataGridViewCellStyle13;
            this.col_GrandTotal.FillWeight = 101.7711F;
            resources.ApplyResources(this.col_GrandTotal, "col_GrandTotal");
            this.col_GrandTotal.Name = "col_GrandTotal";
            this.col_GrandTotal.ReadOnly = true;
            // 
            // col_Remarks
            // 
            this.col_Remarks.DataPropertyName = "Remarks";
            this.col_Remarks.FillWeight = 101.7711F;
            resources.ApplyResources(this.col_Remarks, "col_Remarks");
            this.col_Remarks.Name = "col_Remarks";
            this.col_Remarks.ReadOnly = true;
            // 
            // col_Select
            // 
            this.col_Select.DataPropertyName = "Selected";
            this.col_Select.FillWeight = 60.9137F;
            resources.ApplyResources(this.col_Select, "col_Select");
            this.col_Select.Name = "col_Select";
            this.col_Select.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Select.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // txtFilterDTL
            // 
            this.txtFilterDTL.BackColor = System.Drawing.SystemColors.Window;
            this.txtFilterDTL.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterDTL.Format = null;
            this.txtFilterDTL.isAllowNegative = false;
            this.txtFilterDTL.isAllowSpecialChar = false;
            this.txtFilterDTL.isNumbersOnly = false;
            this.txtFilterDTL.isNumeric = false;
            this.txtFilterDTL.isReverseSign = false;
            this.txtFilterDTL.isTouchable = false;
            resources.ApplyResources(this.txtFilterDTL, "txtFilterDTL");
            this.txtFilterDTL.Name = "txtFilterDTL";
            this.txtFilterDTL.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtFilterDTL.TextChanged += new System.EventHandler(this.txtFilterDTL_TextChanged);
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // chkAll
            // 
            resources.ApplyResources(this.chkAll, "chkAll");
            this.chkAll.Name = "chkAll";
            this.chkAll.UseVisualStyleBackColor = true;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
            // 
            // dgProducts
            // 
            this.dgProducts.AllowUserToAddRows = false;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgProducts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle14;
            resources.ApplyResources(this.dgProducts, "dgProducts");
            this.dgProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle15.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle15;
            this.dgProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_PIVNo,
            this.col_pcode,
            this.col_pname,
            this.col_Qty,
            this.col_FQty,
            this.col_Unit,
            this.col_Rate,
            this.col_Amount,
            this.col_NetAmount,
            this.col_CurrentQty,
            this.col_CurrentFreeQty,
            this.col_CurrentUnit,
            this.col_CurrentCF,
            this.col_productSelect});
            this.dgProducts.EnableHeadersVisualStyles = false;
            this.dgProducts.EnterKeyNavigation = false;
            this.dgProducts.LastKey = System.Windows.Forms.Keys.None;
            this.dgProducts.Name = "dgProducts";
            this.dgProducts.sGridID = null;
            this.dgProducts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProducts_CellContentClick);
            this.dgProducts.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgProducts_CellMouseUp);
            this.dgProducts.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgProducts_CellValidating);
            this.dgProducts.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProducts_CellValueChanged);
            // 
            // col_PIVNo
            // 
            this.col_PIVNo.DataPropertyName = "VoucherNo";
            this.col_PIVNo.FillWeight = 68.88615F;
            resources.ApplyResources(this.col_PIVNo, "col_PIVNo");
            this.col_PIVNo.Name = "col_PIVNo";
            this.col_PIVNo.ReadOnly = true;
            // 
            // col_pcode
            // 
            this.col_pcode.DataPropertyName = "PCode";
            this.col_pcode.FillWeight = 80.4698F;
            resources.ApplyResources(this.col_pcode, "col_pcode");
            this.col_pcode.Name = "col_pcode";
            this.col_pcode.ReadOnly = true;
            // 
            // col_pname
            // 
            this.col_pname.DataPropertyName = "PName";
            this.col_pname.FillWeight = 167.7019F;
            resources.ApplyResources(this.col_pname, "col_pname");
            this.col_pname.Name = "col_pname";
            this.col_pname.ReadOnly = true;
            // 
            // col_Qty
            // 
            this.col_Qty.DataPropertyName = "Balance";
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_Qty.DefaultCellStyle = dataGridViewCellStyle16;
            this.col_Qty.FillWeight = 104.4773F;
            resources.ApplyResources(this.col_Qty, "col_Qty");
            this.col_Qty.Name = "col_Qty";
            this.col_Qty.ReadOnly = true;
            // 
            // col_FQty
            // 
            this.col_FQty.DataPropertyName = "FreeBalance";
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_FQty.DefaultCellStyle = dataGridViewCellStyle17;
            resources.ApplyResources(this.col_FQty, "col_FQty");
            this.col_FQty.Name = "col_FQty";
            // 
            // col_Unit
            // 
            this.col_Unit.DataPropertyName = "Unit";
            this.col_Unit.FillWeight = 84.4134F;
            resources.ApplyResources(this.col_Unit, "col_Unit");
            this.col_Unit.Name = "col_Unit";
            this.col_Unit.ReadOnly = true;
            // 
            // col_Rate
            // 
            this.col_Rate.DataPropertyName = "Rate";
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Rate.DefaultCellStyle = dataGridViewCellStyle18;
            this.col_Rate.FillWeight = 104.4773F;
            resources.ApplyResources(this.col_Rate, "col_Rate");
            this.col_Rate.Name = "col_Rate";
            this.col_Rate.ReadOnly = true;
            // 
            // col_Amount
            // 
            this.col_Amount.DataPropertyName = "Amount";
            this.col_Amount.FillWeight = 104.4773F;
            resources.ApplyResources(this.col_Amount, "col_Amount");
            this.col_Amount.Name = "col_Amount";
            this.col_Amount.ReadOnly = true;
            // 
            // col_NetAmount
            // 
            this.col_NetAmount.DataPropertyName = "NetAmount";
            this.col_NetAmount.FillWeight = 104.4773F;
            resources.ApplyResources(this.col_NetAmount, "col_NetAmount");
            this.col_NetAmount.Name = "col_NetAmount";
            this.col_NetAmount.ReadOnly = true;
            // 
            // col_CurrentQty
            // 
            this.col_CurrentQty.DataPropertyName = "CurrentReturnQty";
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_CurrentQty.DefaultCellStyle = dataGridViewCellStyle19;
            this.col_CurrentQty.FillWeight = 104.4773F;
            resources.ApplyResources(this.col_CurrentQty, "col_CurrentQty");
            this.col_CurrentQty.Name = "col_CurrentQty";
            // 
            // col_CurrentFreeQty
            // 
            this.col_CurrentFreeQty.DataPropertyName = "CurrentReturnFreeQty";
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_CurrentFreeQty.DefaultCellStyle = dataGridViewCellStyle20;
            resources.ApplyResources(this.col_CurrentFreeQty, "col_CurrentFreeQty");
            this.col_CurrentFreeQty.Name = "col_CurrentFreeQty";
            // 
            // col_CurrentUnit
            // 
            this.col_CurrentUnit.DataPropertyName = "CurrentReturnUnit";
            resources.ApplyResources(this.col_CurrentUnit, "col_CurrentUnit");
            this.col_CurrentUnit.Name = "col_CurrentUnit";
            this.col_CurrentUnit.ReadOnly = true;
            // 
            // col_CurrentCF
            // 
            this.col_CurrentCF.DataPropertyName = "CurrentReturnCF";
            resources.ApplyResources(this.col_CurrentCF, "col_CurrentCF");
            this.col_CurrentCF.Name = "col_CurrentCF";
            this.col_CurrentCF.ReadOnly = true;
            // 
            // col_productSelect
            // 
            this.col_productSelect.DataPropertyName = "Selected";
            this.col_productSelect.FillWeight = 76.14214F;
            resources.ApplyResources(this.col_productSelect, "col_productSelect");
            this.col_productSelect.Name = "col_productSelect";
            this.col_productSelect.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_productSelect.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // atPanel1
            // 
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.rdOpening);
            this.atPanel1.Controls.Add(this.rdIndirect);
            this.atPanel1.Controls.Add(this.rdDirect);
            this.atPanel1.Controls.Add(this.btnCancel);
            this.atPanel1.Controls.Add(this.btnOK);
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.ForeColor = System.Drawing.Color.White;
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
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // rdDirect
            // 
            resources.ApplyResources(this.rdDirect, "rdDirect");
            this.rdDirect.Checked = true;
            this.rdDirect.ForeColor = System.Drawing.Color.Black;
            this.rdDirect.Name = "rdDirect";
            this.rdDirect.TabStop = true;
            this.rdDirect.UseVisualStyleBackColor = true;
            this.rdDirect.Click += new System.EventHandler(this.rdDirect_Click);
            // 
            // rdIndirect
            // 
            resources.ApplyResources(this.rdIndirect, "rdIndirect");
            this.rdIndirect.ForeColor = System.Drawing.Color.Black;
            this.rdIndirect.Name = "rdIndirect";
            this.rdIndirect.UseVisualStyleBackColor = true;
            this.rdIndirect.Click += new System.EventHandler(this.rdDirect_Click);
            // 
            // rdOpening
            // 
            resources.ApplyResources(this.rdOpening, "rdOpening");
            this.rdOpening.ForeColor = System.Drawing.Color.Black;
            this.rdOpening.Name = "rdOpening";
            this.rdOpening.UseVisualStyleBackColor = true;
            this.rdOpening.Click += new System.EventHandler(this.rdDirect_Click);
            // 
            // SalesReturnMappingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.atPanel1);
            this.Name = "SalesReturnMappingView";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgVouchers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgProducts)).EndInit();
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindHdr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtl)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private atACCFramework.UserControls.atGridView dgVouchers;
        private atACCFramework.UserControls.atGridView dgProducts;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.BindingSource bindHdr;
        private System.Windows.Forms.BindingSource bindDtl;
        private atACCFramework.UserControls.atCheckBox chkAll;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.TextBoxExt txtFilterHDR;
        private atACCFramework.UserControls.TextBoxExt txtFilterDTL;
        private atACCFramework.UserControls.atCheckBox chkAllVouchers;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Vno;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PartysName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_GrandTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Remarks;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_Select;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PIVNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_pcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_pname;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_FQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Unit;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_NetAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CurrentQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CurrentFreeQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CurrentUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CurrentCF;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_productSelect;
        private System.Windows.Forms.RadioButton rdOpening;
        private System.Windows.Forms.RadioButton rdIndirect;
        private System.Windows.Forms.RadioButton rdDirect;
    }
}