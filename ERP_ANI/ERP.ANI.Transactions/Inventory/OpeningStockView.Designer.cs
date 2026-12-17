namespace atACC.ANI.Transactions
{
    partial class OpeningStockView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OpeningStockView));
            this.pnlHeader = new atACCFramework.UserControls.atPanel();
            this.depotWiseStockControl = new atACC.ANI.Transactions.SubForms.DepotWiseStockControl();
            this.btnAnalysis = new atACCFramework.UserControls.atButton();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.CmbDepo = new atACCFramework.UserControls.ComboBoxExt();
            this.lblDepot = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.atUpDown();
            this.atlblVDate = new atACCFramework.UserControls.atLabel();
            this.dtVoucherDate = new atACCFramework.UserControls.atDateTimePicker();
            this.atlblVNo = new atACCFramework.UserControls.atLabel();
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
            this.pnlProgress = new atACCFramework.UserControls.atPanel();
            this.lblPercentage = new System.Windows.Forms.Label();
            this.pbar = new System.Windows.Forms.ProgressBar();
            this.lblTotQty = new atACCFramework.UserControls.atNumericLabel();
            this.totqtycap = new atACCFramework.UserControls.atLabel();
            this.atGrpSetSalesRate = new atACCFramework.UserControls.atGroupBox();
            this.txtSalesRate = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.txtprofitperc = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.atlblTot = new atACCFramework.UserControls.atLabel();
            this.lblGrandTotal = new atACCFramework.UserControls.atNumericLabel();
            this.bindOpeningStockDTL = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.pnlProductDetails.SuspendLayout();
            this.pnltotals.SuspendLayout();
            this.pnlProgress.SuspendLayout();
            this.atGrpSetSalesRate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindOpeningStockDTL)).BeginInit();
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
            this.pnlHeader2.Controls.Add(this.atlblVNo);
            this.pnlHeader2.Controls.Add(this.atlblVDate);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeader.Controls.Add(this.depotWiseStockControl);
            this.pnlHeader.Controls.Add(this.btnAnalysis);
            this.pnlHeader.Controls.Add(this.txtRemarks);
            this.pnlHeader.Controls.Add(this.lblRemarks);
            this.pnlHeader.Controls.Add(this.CmbDepo);
            this.pnlHeader.Controls.Add(this.lblDepot);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // depotWiseStockControl
            // 
            resources.ApplyResources(this.depotWiseStockControl, "depotWiseStockControl");
            this.depotWiseStockControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.depotWiseStockControl.Name = "depotWiseStockControl";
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
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
            // 
            // CmbDepo
            // 
            resources.ApplyResources(this.CmbDepo, "CmbDepo");
            this.CmbDepo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbDepo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbDepo.DropDownHeight = 300;
            this.CmbDepo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbDepo.FormattingEnabled = true;
            this.CmbDepo.Name = "CmbDepo";
            this.CmbDepo.SelectedIndexChanged += new System.EventHandler(this.CmbDepo_SelectedIndexChanged);
            // 
            // lblDepot
            // 
            resources.ApplyResources(this.lblDepot, "lblDepot");
            this.lblDepot.Name = "lblDepot";
            this.lblDepot.RequiredField = false;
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
            // atlblVDate
            // 
            resources.ApplyResources(this.atlblVDate, "atlblVDate");
            this.atlblVDate.Name = "atlblVDate";
            this.atlblVDate.RequiredField = false;
            // 
            // dtVoucherDate
            // 
            resources.ApplyResources(this.dtVoucherDate, "dtVoucherDate");
            this.dtVoucherDate.BackColor = System.Drawing.Color.Transparent;
            this.dtVoucherDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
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
            this.dtVoucherDate.Value = new System.DateTime(2019, 5, 25, 10, 7, 6, 604);
            // 
            // atlblVNo
            // 
            resources.ApplyResources(this.atlblVNo, "atlblVNo");
            this.atlblVNo.Name = "atlblVNo";
            this.atlblVNo.RequiredField = false;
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
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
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
            dataGridViewCellStyle7.NullValue = null;
            this.dgDetails.RowsDefaultCellStyle = dataGridViewCellStyle7;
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
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_Qty.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_Qty.FillWeight = 91.05099F;
            resources.ApplyResources(this.col_Qty, "col_Qty");
            this.col_Qty.Name = "col_Qty";
            // 
            // col_Rate
            // 
            this.col_Rate.DataPropertyName = "Rate";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Rate.DefaultCellStyle = dataGridViewCellStyle4;
            this.col_Rate.FillWeight = 109.2612F;
            resources.ApplyResources(this.col_Rate, "col_Rate");
            this.col_Rate.Name = "col_Rate";
            // 
            // col_Amount
            // 
            this.col_Amount.DataPropertyName = "Amount";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Amount.DefaultCellStyle = dataGridViewCellStyle5;
            this.col_Amount.FillWeight = 109.2612F;
            resources.ApplyResources(this.col_Amount, "col_Amount");
            this.col_Amount.Name = "col_Amount";
            this.col_Amount.ReadOnly = true;
            // 
            // col_SalesRate
            // 
            this.col_SalesRate.DataPropertyName = "SalesRate";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_SalesRate.DefaultCellStyle = dataGridViewCellStyle6;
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
            this.pnltotals.Controls.Add(this.pnlProgress);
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
            // pnlProgress
            // 
            this.pnlProgress.BackColor = System.Drawing.SystemColors.Window;
            this.pnlProgress.Controls.Add(this.lblPercentage);
            this.pnlProgress.Controls.Add(this.pbar);
            resources.ApplyResources(this.pnlProgress, "pnlProgress");
            this.pnlProgress.Name = "pnlProgress";
            // 
            // lblPercentage
            // 
            resources.ApplyResources(this.lblPercentage, "lblPercentage");
            this.lblPercentage.Name = "lblPercentage";
            // 
            // pbar
            // 
            resources.ApplyResources(this.pbar, "pbar");
            this.pbar.Name = "pbar";
            // 
            // lblTotQty
            // 
            resources.ApplyResources(this.lblTotQty, "lblTotQty");
            this.lblTotQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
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
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // atlblTot
            // 
            resources.ApplyResources(this.atlblTot, "atlblTot");
            this.atlblTot.Name = "atlblTot";
            this.atlblTot.RequiredField = false;
            // 
            // lblGrandTotal
            // 
            resources.ApplyResources(this.lblGrandTotal, "lblGrandTotal");
            this.lblGrandTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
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
            // OpeningStockView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlProduct);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnltotals);
            this.Name = "OpeningStockView";
            this.ShowSettingsMenue = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.PurchaseInvoiceView_atSaveClick);
            this.atBarcodePrint += new atACCFramework.BaseClasses.BarcodePrintEventHandler(this.OpeningStockView_atBarcodePrint);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.PurchaseInvoiceView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.PurchaseInvoiceView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.PurchaseInvoiceView_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.OpeningStockView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.OpeningStockView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.PurchaseInvoiceView_atDelete);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.PurchaseInvoiceView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.PurchaseInvoiceView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.PurchaseInvoiceView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.PurchaseInvoiceView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.PurchaseInvoiceView_atBeforeSearch);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PurchaseInvoiceView_KeyDown);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnltotals, 0);
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.Controls.SetChildIndex(this.pnlProduct, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlProduct.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.pnlProductDetails.ResumeLayout(false);
            this.pnltotals.ResumeLayout(false);
            this.pnltotals.PerformLayout();
            this.pnlProgress.ResumeLayout(false);
            this.pnlProgress.PerformLayout();
            this.atGrpSetSalesRate.ResumeLayout(false);
            this.atGrpSetSalesRate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindOpeningStockDTL)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlHeader;
        private atACCFramework.UserControls.atLabel atlblVDate;
        private atACCFramework.UserControls.ComboBoxExt CmbDepo;
        private atACCFramework.UserControls.atDateTimePicker dtVoucherDate;
        private atACCFramework.UserControls.atLabel lblDepot;
        private atACCFramework.UserControls.atLabel atlblVNo;
        private atACCFramework.UserControls.atPanel pnlProduct;
        private atACCFramework.UserControls.atGridView dgDetails;

        private atACCFramework.UserControls.atPanel pnlProductDetails;
        private atACCFramework.UserControls.atProductDetails prdToolTip;
        private atACCFramework.UserControls.atPanel pnltotals;
        private atACCFramework.UserControls.atGroupBox atGrpSetSalesRate;
        private atACCFramework.UserControls.TextBoxExt txtSalesRate;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.TextBoxExt txtprofitperc;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.atNumericLabel lblTotQty;
        private atACCFramework.UserControls.atLabel totqtycap;
        private atACCFramework.UserControls.atLabel atlblTot;
        private atACCFramework.UserControls.atNumericLabel lblGrandTotal;
        private System.Windows.Forms.BindingSource bindOpeningStockDTL;
        private atACCFramework.UserControls.atButton btnAnalysis;
        private System.Windows.Forms.Label lblStatus;
        private atACCFramework.UserControls.atPanel pnlProgress;
        private System.Windows.Forms.ProgressBar pbar;
        private System.Windows.Forms.Label lblPercentage;
        private atACCFramework.UserControls.atUpDown txtVoucherNo;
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