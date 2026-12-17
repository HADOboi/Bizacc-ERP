namespace atACC.ANI.Transactions
{
    partial class StockReceiveView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StockReceiveView));
            this.pnlHeader3 = new atACCFramework.UserControls.atPanel();
            this.btnNewEmployee = new atACCFramework.UserControls.atButton();
            this.btnStockTrans = new atACCFramework.UserControls.atButton();
            this.btnAdditional = new atACCFramework.UserControls.atButton();
            this.lblReceivedBy = new atACCFramework.UserControls.atLabel();
            this.cmbReceivedBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblToDepot = new atACCFramework.UserControls.atLabel();
            this.cmbToDepo = new atACCFramework.UserControls.ComboBoxExt();
            this.btnAnalysis = new atACCFramework.UserControls.atButton();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.lblFromDepot = new atACCFramework.UserControls.atLabel();
            this.cmbFromDepo = new atACCFramework.UserControls.ComboBoxExt();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.pnlProduct = new atACCFramework.UserControls.atPanel();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.col_slno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_BCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Product = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Batch = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Unit = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_MultiRate = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_UserType1 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_UserType2 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_UserType3 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_UserType4 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_ItemNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SalesRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlProductDetails = new atACCFramework.UserControls.atPanel();
            this.prdToolTip = new atACCFramework.UserControls.atProductDetails();
            this.pnltotals = new atACCFramework.UserControls.atPanel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblTotQty = new atACCFramework.UserControls.atNumericLabel();
            this.totqtycap = new atACCFramework.UserControls.atLabel();
            this.atGrpSetSalesRate = new atACCFramework.UserControls.atGroupBox();
            this.txtSalesRate = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.txtprofitperc = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.atlblTot = new atACCFramework.UserControls.atLabel();
            this.lblGrandTotal = new atACCFramework.UserControls.atNumericLabel();
            this.bindStockReceiveDTL = new System.Windows.Forms.BindingSource(this.components);
            this.depotWiseStockControl = new atACC.ANI.Transactions.SubForms.DepotWiseStockControl();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.pnlHeader3.SuspendLayout();
            this.pnlProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.pnlProductDetails.SuspendLayout();
            this.pnltotals.SuspendLayout();
            this.atGrpSetSalesRate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindStockReceiveDTL)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.atlblTot);
            this.panel1.Controls.Add(this.lblGrandTotal);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.SetChildIndex(this.lblGrandTotal, 0);
            this.panel1.Controls.SetChildIndex(this.atlblTot, 0);
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.txtVoucherNo);
            this.pnlHeader2.Controls.Add(this.dtVoucherDate);
            this.pnlHeader2.Controls.Add(this.lblVoucherNo);
            this.pnlHeader2.Controls.Add(this.lblVoucherDate);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // pnlHeader3
            // 
            resources.ApplyResources(this.pnlHeader3, "pnlHeader3");
            this.pnlHeader3.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeader3.Controls.Add(this.depotWiseStockControl);
            this.pnlHeader3.Controls.Add(this.btnNewEmployee);
            this.pnlHeader3.Controls.Add(this.btnStockTrans);
            this.pnlHeader3.Controls.Add(this.btnAdditional);
            this.pnlHeader3.Controls.Add(this.lblReceivedBy);
            this.pnlHeader3.Controls.Add(this.cmbReceivedBy);
            this.pnlHeader3.Controls.Add(this.lblToDepot);
            this.pnlHeader3.Controls.Add(this.cmbToDepo);
            this.pnlHeader3.Controls.Add(this.btnAnalysis);
            this.pnlHeader3.Controls.Add(this.txtRemarks);
            this.pnlHeader3.Controls.Add(this.lblRemarks);
            this.pnlHeader3.Controls.Add(this.lblFromDepot);
            this.pnlHeader3.Controls.Add(this.cmbFromDepo);
            this.pnlHeader3.Name = "pnlHeader3";
            // 
            // btnNewEmployee
            // 
            resources.ApplyResources(this.btnNewEmployee, "btnNewEmployee");
            this.btnNewEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewEmployee.FlatAppearance.BorderSize = 0;
            this.btnNewEmployee.ForeColor = System.Drawing.Color.White;
            this.btnNewEmployee.Name = "btnNewEmployee";
            this.btnNewEmployee.TabStop = false;
            this.btnNewEmployee.UseVisualStyleBackColor = false;
            // 
            // btnStockTrans
            // 
            resources.ApplyResources(this.btnStockTrans, "btnStockTrans");
            this.btnStockTrans.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnStockTrans.FlatAppearance.BorderSize = 0;
            this.btnStockTrans.ForeColor = System.Drawing.Color.White;
            this.btnStockTrans.Name = "btnStockTrans";
            this.btnStockTrans.TabStop = false;
            this.btnStockTrans.UseVisualStyleBackColor = false;
            this.btnStockTrans.Click += new System.EventHandler(this.btnStockTrans_Click);
            // 
            // btnAdditional
            // 
            resources.ApplyResources(this.btnAdditional, "btnAdditional");
            this.btnAdditional.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAdditional.FlatAppearance.BorderSize = 0;
            this.btnAdditional.ForeColor = System.Drawing.Color.White;
            this.btnAdditional.Name = "btnAdditional";
            this.btnAdditional.TabStop = false;
            this.btnAdditional.UseVisualStyleBackColor = false;
            this.btnAdditional.Click += new System.EventHandler(this.btnAdditional_Click);
            // 
            // lblReceivedBy
            // 
            resources.ApplyResources(this.lblReceivedBy, "lblReceivedBy");
            this.lblReceivedBy.Editable = false;
            this.lblReceivedBy.Edited = false;
            this.lblReceivedBy.Name = "lblReceivedBy";
            this.lblReceivedBy.RequiredField = false;
            // 
            // cmbReceivedBy
            // 
            resources.ApplyResources(this.cmbReceivedBy, "cmbReceivedBy");
            this.cmbReceivedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbReceivedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbReceivedBy.DropDownHeight = 300;
            this.cmbReceivedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReceivedBy.FormattingEnabled = true;
            this.cmbReceivedBy.Name = "cmbReceivedBy";
            // 
            // lblToDepot
            // 
            resources.ApplyResources(this.lblToDepot, "lblToDepot");
            this.lblToDepot.Editable = false;
            this.lblToDepot.Edited = false;
            this.lblToDepot.Name = "lblToDepot";
            this.lblToDepot.RequiredField = false;
            // 
            // cmbToDepo
            // 
            resources.ApplyResources(this.cmbToDepo, "cmbToDepo");
            this.cmbToDepo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbToDepo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbToDepo.DropDownHeight = 300;
            this.cmbToDepo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbToDepo.FormattingEnabled = true;
            this.cmbToDepo.Name = "cmbToDepo";
            this.cmbToDepo.SelectedIndexChanged += new System.EventHandler(this.CmbDepo_SelectedIndexChanged);
            // 
            // btnAnalysis
            // 
            resources.ApplyResources(this.btnAnalysis, "btnAnalysis");
            this.btnAnalysis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAnalysis.FlatAppearance.BorderSize = 0;
            this.btnAnalysis.ForeColor = System.Drawing.Color.White;
            this.btnAnalysis.Name = "btnAnalysis";
            this.btnAnalysis.TabStop = false;
            this.btnAnalysis.UseVisualStyleBackColor = false;
            this.btnAnalysis.Click += new System.EventHandler(this.btnAnalysis_Click);
            // 
            // txtRemarks
            // 
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRemarks.Format = null;
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isAllowSpecialChar = false;
            this.txtRemarks.isNumbersOnly = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isReverseSign = false;
            this.txtRemarks.isTouchable = false;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblRemarks
            // 
            resources.ApplyResources(this.lblRemarks, "lblRemarks");
            this.lblRemarks.Editable = false;
            this.lblRemarks.Edited = false;
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
            // 
            // lblFromDepot
            // 
            resources.ApplyResources(this.lblFromDepot, "lblFromDepot");
            this.lblFromDepot.Editable = false;
            this.lblFromDepot.Edited = false;
            this.lblFromDepot.Name = "lblFromDepot";
            this.lblFromDepot.RequiredField = false;
            // 
            // cmbFromDepo
            // 
            resources.ApplyResources(this.cmbFromDepo, "cmbFromDepo");
            this.cmbFromDepo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFromDepo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFromDepo.DropDownHeight = 300;
            this.cmbFromDepo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFromDepo.FormattingEnabled = true;
            this.cmbFromDepo.Name = "cmbFromDepo";
            // 
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.txtVoucherNo.DataSource = null;
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.SelectedIndex = -1;
            this.txtVoucherNo.SelectedItem = null;
            this.txtVoucherNo.TabStop = false;
            // 
            // lblVoucherDate
            // 
            resources.ApplyResources(this.lblVoucherDate, "lblVoucherDate");
            this.lblVoucherDate.Editable = false;
            this.lblVoucherDate.Edited = false;
            this.lblVoucherDate.Name = "lblVoucherDate";
            this.lblVoucherDate.RequiredField = false;
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.lblVoucherNo.Editable = false;
            this.lblVoucherNo.Edited = false;
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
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
            this.dtVoucherDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtVoucherDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtVoucherDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtVoucherDate.Name = "dtVoucherDate";
            this.dtVoucherDate.TabStop = false;
            this.dtVoucherDate.Value = new System.DateTime(2019, 5, 25, 14, 30, 12, 430);
            // 
            // pnlProduct
            // 
            resources.ApplyResources(this.pnlProduct, "pnlProduct");
            this.pnlProduct.BackColor = System.Drawing.SystemColors.Window;
            this.pnlProduct.Controls.Add(this.dgDetails);
            this.pnlProduct.Controls.Add(this.pnlProductDetails);
            this.pnlProduct.Name = "pnlProduct";
            // 
            // dgDetails
            // 
            this.dgDetails.AllowUserToAddRows = false;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_slno,
            this.col_BCode,
            this.col_Code,
            this.col_Product,
            this.col_ProductID,
            this.col_Batch,
            this.col_Unit,
            this.col_MultiRate,
            this.col_UserType1,
            this.col_UserType2,
            this.col_UserType3,
            this.col_UserType4,
            this.col_ItemNote,
            this.col_Qty,
            this.col_Rate,
            this.col_Amount,
            this.col_SalesRate});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            dataGridViewCellStyle14.NullValue = null;
            this.dgDetails.RowsDefaultCellStyle = dataGridViewCellStyle14;
            this.dgDetails.sGridID = null;
            this.dgDetails.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgDetails_CellBeginEdit);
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
            // col_Batch
            // 
            this.col_Batch.DataPropertyName = "FK_BatchID";
            this.col_Batch.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_Batch.FillWeight = 220.5764F;
            this.col_Batch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_Batch, "col_Batch");
            this.col_Batch.Name = "col_Batch";
            this.col_Batch.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_Unit
            // 
            this.col_Unit.DataPropertyName = "FK_UnitID";
            this.col_Unit.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_Unit.FillWeight = 120.5764F;
            this.col_Unit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_Unit, "col_Unit");
            this.col_Unit.Name = "col_Unit";
            this.col_Unit.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_MultiRate
            // 
            this.col_MultiRate.DataPropertyName = "FK_RateID";
            this.col_MultiRate.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_MultiRate.FillWeight = 136.5764F;
            this.col_MultiRate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_MultiRate, "col_MultiRate");
            this.col_MultiRate.Name = "col_MultiRate";
            // 
            // col_UserType1
            // 
            this.col_UserType1.DataPropertyName = "UserType1";
            this.col_UserType1.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_UserType1.FillWeight = 109.2612F;
            this.col_UserType1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_UserType1, "col_UserType1");
            this.col_UserType1.Name = "col_UserType1";
            // 
            // col_UserType2
            // 
            this.col_UserType2.DataPropertyName = "UserType2";
            this.col_UserType2.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_UserType2.FillWeight = 109.2612F;
            this.col_UserType2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_UserType2, "col_UserType2");
            this.col_UserType2.Name = "col_UserType2";
            this.col_UserType2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_UserType3
            // 
            this.col_UserType3.DataPropertyName = "UserType3";
            this.col_UserType3.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_UserType3.FillWeight = 109.2612F;
            this.col_UserType3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_UserType3, "col_UserType3");
            this.col_UserType3.Name = "col_UserType3";
            this.col_UserType3.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_UserType4
            // 
            this.col_UserType4.DataPropertyName = "UserType4";
            this.col_UserType4.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_UserType4.FillWeight = 109.2612F;
            this.col_UserType4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_UserType4, "col_UserType4");
            this.col_UserType4.Name = "col_UserType4";
            this.col_UserType4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // col_ItemNote
            // 
            this.col_ItemNote.DataPropertyName = "ItemNote";
            this.col_ItemNote.FillWeight = 91.05099F;
            resources.ApplyResources(this.col_ItemNote, "col_ItemNote");
            this.col_ItemNote.Name = "col_ItemNote";
            // 
            // col_Qty
            // 
            this.col_Qty.DataPropertyName = "Qty";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_Qty.DefaultCellStyle = dataGridViewCellStyle10;
            this.col_Qty.FillWeight = 91.05099F;
            resources.ApplyResources(this.col_Qty, "col_Qty");
            this.col_Qty.Name = "col_Qty";
            // 
            // col_Rate
            // 
            this.col_Rate.DataPropertyName = "Rate";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Rate.DefaultCellStyle = dataGridViewCellStyle11;
            this.col_Rate.FillWeight = 109.2612F;
            resources.ApplyResources(this.col_Rate, "col_Rate");
            this.col_Rate.Name = "col_Rate";
            // 
            // col_Amount
            // 
            this.col_Amount.DataPropertyName = "Amount";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Amount.DefaultCellStyle = dataGridViewCellStyle12;
            this.col_Amount.FillWeight = 109.2612F;
            resources.ApplyResources(this.col_Amount, "col_Amount");
            this.col_Amount.Name = "col_Amount";
            this.col_Amount.ReadOnly = true;
            // 
            // col_SalesRate
            // 
            this.col_SalesRate.DataPropertyName = "SalesRate";
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_SalesRate.DefaultCellStyle = dataGridViewCellStyle13;
            resources.ApplyResources(this.col_SalesRate, "col_SalesRate");
            this.col_SalesRate.Name = "col_SalesRate";
            // 
            // pnlProductDetails
            // 
            this.pnlProductDetails.BackColor = System.Drawing.SystemColors.Window;
            this.pnlProductDetails.Controls.Add(this.prdToolTip);
            resources.ApplyResources(this.pnlProductDetails, "pnlProductDetails");
            this.pnlProductDetails.Name = "pnlProductDetails";
            // 
            // prdToolTip
            // 
            this.prdToolTip.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.prdToolTip, "prdToolTip");
            this.prdToolTip.Name = "prdToolTip";
            // 
            // pnltotals
            // 
            resources.ApplyResources(this.pnltotals, "pnltotals");
            this.pnltotals.BackColor = System.Drawing.SystemColors.Window;
            this.pnltotals.Controls.Add(this.lblStatus);
            this.pnltotals.Controls.Add(this.lblTotQty);
            this.pnltotals.Controls.Add(this.totqtycap);
            this.pnltotals.Controls.Add(this.atGrpSetSalesRate);
            this.pnltotals.Name = "pnltotals";
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.ForeColor = System.Drawing.Color.Crimson;
            this.lblStatus.Name = "lblStatus";
            // 
            // lblTotQty
            // 
            resources.ApplyResources(this.lblTotQty, "lblTotQty");
            this.lblTotQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotQty.Editable = false;
            this.lblTotQty.Edited = false;
            this.lblTotQty.ForeColor = System.Drawing.Color.Black;
            this.lblTotQty.Format = "N2";
            this.lblTotQty.Name = "lblTotQty";
            this.lblTotQty.RequiredField = false;
            this.lblTotQty.UseCompatibleTextRendering = true;
            this.lblTotQty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // totqtycap
            // 
            resources.ApplyResources(this.totqtycap, "totqtycap");
            this.totqtycap.Editable = false;
            this.totqtycap.Edited = false;
            this.errProvider.SetIconAlignment(this.totqtycap, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("totqtycap.IconAlignment"))));
            this.totqtycap.Name = "totqtycap";
            this.totqtycap.RequiredField = false;
            // 
            // atGrpSetSalesRate
            // 
            resources.ApplyResources(this.atGrpSetSalesRate, "atGrpSetSalesRate");
            this.atGrpSetSalesRate.BackColor = System.Drawing.Color.Transparent;
            this.atGrpSetSalesRate.Controls.Add(this.txtSalesRate);
            this.atGrpSetSalesRate.Controls.Add(this.atLabel3);
            this.atGrpSetSalesRate.Controls.Add(this.txtprofitperc);
            this.atGrpSetSalesRate.Controls.Add(this.atLabel1);
            this.atGrpSetSalesRate.Name = "atGrpSetSalesRate";
            this.atGrpSetSalesRate.TabStop = false;
            // 
            // txtSalesRate
            // 
            this.txtSalesRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSalesRate.Format = null;
            this.txtSalesRate.isAllowNegative = false;
            this.txtSalesRate.isAllowSpecialChar = false;
            this.txtSalesRate.isNumbersOnly = false;
            this.txtSalesRate.isNumeric = true;
            this.txtSalesRate.isReverseSign = false;
            this.txtSalesRate.isTouchable = false;
            resources.ApplyResources(this.txtSalesRate, "txtSalesRate");
            this.txtSalesRate.Name = "txtSalesRate";
            this.txtSalesRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSalesRate.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSalesRate_KeyUp);
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Editable = false;
            this.atLabel3.Edited = false;
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // txtprofitperc
            // 
            this.txtprofitperc.BackColor = System.Drawing.SystemColors.Window;
            this.txtprofitperc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtprofitperc.Format = null;
            this.txtprofitperc.isAllowNegative = false;
            this.txtprofitperc.isAllowSpecialChar = false;
            this.txtprofitperc.isNumbersOnly = false;
            this.txtprofitperc.isNumeric = true;
            this.txtprofitperc.isReverseSign = false;
            this.txtprofitperc.isTouchable = false;
            resources.ApplyResources(this.txtprofitperc, "txtprofitperc");
            this.txtprofitperc.Name = "txtprofitperc";
            this.txtprofitperc.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtprofitperc.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtprofitperc_KeyUp);
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // atlblTot
            // 
            resources.ApplyResources(this.atlblTot, "atlblTot");
            this.atlblTot.Editable = false;
            this.atlblTot.Edited = false;
            this.atlblTot.Name = "atlblTot";
            this.atlblTot.RequiredField = false;
            // 
            // lblGrandTotal
            // 
            resources.ApplyResources(this.lblGrandTotal, "lblGrandTotal");
            this.lblGrandTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrandTotal.Editable = false;
            this.lblGrandTotal.Edited = false;
            this.lblGrandTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.lblGrandTotal.Format = "N2";
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.RequiredField = false;
            this.lblGrandTotal.UseCompatibleTextRendering = true;
            this.lblGrandTotal.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // bindStockReceiveDTL
            // 
            this.bindStockReceiveDTL.AllowNew = false;
            // 
            // depotWiseStockControl
            // 
            resources.ApplyResources(this.depotWiseStockControl, "depotWiseStockControl");
            this.depotWiseStockControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.depotWiseStockControl.Name = "depotWiseStockControl";
            // 
            // StockReceiveView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlHeader3);
            this.Controls.Add(this.pnlProduct);
            this.Controls.Add(this.pnltotals);
            this.Name = "StockReceiveView";
            this.ShowSettingsMenue = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.PurchaseInvoiceView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.PurchaseInvoiceView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.PurchaseInvoiceView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.PurchaseInvoiceView_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.StockReceiveView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.StockReceiveView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.PurchaseInvoiceView_atDelete);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.PurchaseInvoiceView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.PurchaseInvoiceView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.PurchaseInvoiceView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.PurchaseInvoiceView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.PurchaseInvoiceView_atBeforeSearch);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PurchaseInvoiceView_KeyDown);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnltotals, 0);
            this.Controls.SetChildIndex(this.pnlProduct, 0);
            this.Controls.SetChildIndex(this.pnlHeader3, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlHeader3.ResumeLayout(false);
            this.pnlHeader3.PerformLayout();
            this.pnlProduct.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.pnlProductDetails.ResumeLayout(false);
            this.pnltotals.ResumeLayout(false);
            this.pnltotals.PerformLayout();
            this.atGrpSetSalesRate.ResumeLayout(false);
            this.atGrpSetSalesRate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindStockReceiveDTL)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlHeader3;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.ComboBoxExt cmbFromDepo;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblFromDepot;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.atPanel pnlProduct;
        private atACCFramework.UserControls.atGridView dgDetails;

        private atACCFramework.UserControls.atPanel pnlProductDetails;
        private atACCFramework.UserControls.atProductDetails prdToolTip;
        private atACCFramework.UserControls.atPanel pnltotals;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.atNumericLabel lblTotQty;
        private atACCFramework.UserControls.atLabel totqtycap;
        private atACCFramework.UserControls.atLabel atlblTot;
        private atACCFramework.UserControls.atNumericLabel lblGrandTotal;
        private System.Windows.Forms.BindingSource bindStockReceiveDTL;
        private atACCFramework.UserControls.atButton btnAnalysis;
        private System.Windows.Forms.Label lblStatus;
		private atACCFramework.UserControls.atLabel lblToDepot;
		private atACCFramework.UserControls.ComboBoxExt cmbToDepo;
		private atACCFramework.UserControls.atLabel lblReceivedBy;
		private atACCFramework.UserControls.ComboBoxExt cmbReceivedBy;
		private atACCFramework.UserControls.atButton btnAdditional;
		private atACCFramework.UserControls.atButton btnStockTrans;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
        private atACCFramework.UserControls.atButton btnNewEmployee;
        private atACCFramework.UserControls.atGroupBox atGrpSetSalesRate;
        private atACCFramework.UserControls.TextBoxExt txtSalesRate;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.TextBoxExt txtprofitperc;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_slno;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_BCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Product;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ProductID;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Batch;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Unit;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_MultiRate;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_UserType1;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_UserType2;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_UserType3;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_UserType4;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ItemNote;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SalesRate;
        private SubForms.DepotWiseStockControl depotWiseStockControl;
    }
}