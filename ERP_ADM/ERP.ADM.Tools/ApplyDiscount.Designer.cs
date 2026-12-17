namespace atACC.ADM.Tools
{
    partial class ApplyDiscount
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ApplyDiscount));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpBasedOnRate = new atACCFramework.UserControls.atGroupBox();
            this.btnApplyRate = new atACCFramework.UserControls.atButton();
            this.rbtMRP = new atACCFramework.UserControls.atRadioButton();
            this.rbtSalesRate = new atACCFramework.UserControls.atRadioButton();
            this.rbtAllRates = new atACCFramework.UserControls.atRadioButton();
            this.lblSalesRateTo = new atACCFramework.UserControls.atLabel();
            this.lblSalesRateFrom = new atACCFramework.UserControls.atLabel();
            this.txtSalesRateTo = new atACCFramework.UserControls.TextBoxExt();
            this.txtSalesRateFrom = new atACCFramework.UserControls.TextBoxExt();
            this.pnlDiscount = new atACCFramework.UserControls.atPanel();
            this.btnApply = new atACCFramework.UserControls.atButton();
            this.lblEndDate = new atACCFramework.UserControls.atLabel();
            this.dtEndDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblStartDate = new atACCFramework.UserControls.atLabel();
            this.dtStartDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblDiscountAmount = new atACCFramework.UserControls.atLabel();
            this.txtDiscAmount = new atACCFramework.UserControls.TextBoxExt();
            this.lblDiscountPerc = new atACCFramework.UserControls.atLabel();
            this.txtDiscPercentage = new atACCFramework.UserControls.TextBoxExt();
            this.rbtPercentagewise = new atACCFramework.UserControls.atRadioButton();
            this.btnSelected2 = new atACCFramework.UserControls.atButton();
            this.rbtAmountwise = new atACCFramework.UserControls.atRadioButton();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.btnSelected = new atACCFramework.UserControls.atButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtGroupwise = new atACCFramework.UserControls.atRadioButton();
            this.grpProductwise = new atACCFramework.UserControls.atGroupBox();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblByProducts = new atACCFramework.UserControls.atLabel();
            this.grpGroupwise = new atACCFramework.UserControls.atGroupBox();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblProductGroup = new atACCFramework.UserControls.atLabel();
            this.rbtApplySubGroupInside = new atACCFramework.UserControls.atRadioButton();
            this.rbtApplySelectedGrp = new atACCFramework.UserControls.atRadioButton();
            this.rbtProductwise = new atACCFramework.UserControls.atRadioButton();
            this.dgMain = new atACCFramework.UserControls.atGridView();
            this.col_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Slno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ProductCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_DiscountPerc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_DiscountAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_StartDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.Col_EndDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.bndSearch = new System.Windows.Forms.BindingSource(this.components);
            this.bindApplyDiscount = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.grpBasedOnRate.SuspendLayout();
            this.pnlDiscount.SuspendLayout();
            this.grpProductwise.SuspendLayout();
            this.grpGroupwise.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bndSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindApplyDiscount)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpBasedOnRate);
            this.pnlMain.Controls.Add(this.pnlDiscount);
            this.pnlMain.Controls.Add(this.btnSeperator0);
            this.pnlMain.Controls.Add(this.btnSelected);
            this.pnlMain.Controls.Add(this.rbtAll);
            this.pnlMain.Controls.Add(this.rbtGroupwise);
            this.pnlMain.Controls.Add(this.grpProductwise);
            this.pnlMain.Controls.Add(this.btnSeperator2);
            this.pnlMain.Controls.Add(this.lblByProducts);
            this.pnlMain.Controls.Add(this.grpGroupwise);
            this.pnlMain.Controls.Add(this.rbtProductwise);
            this.pnlMain.Controls.Add(this.dgMain);
            this.pnlMain.Name = "pnlMain";
            // 
            // grpBasedOnRate
            // 
            this.grpBasedOnRate.BackColor = System.Drawing.Color.Transparent;
            this.grpBasedOnRate.Controls.Add(this.btnApplyRate);
            this.grpBasedOnRate.Controls.Add(this.rbtMRP);
            this.grpBasedOnRate.Controls.Add(this.rbtSalesRate);
            this.grpBasedOnRate.Controls.Add(this.rbtAllRates);
            this.grpBasedOnRate.Controls.Add(this.lblSalesRateTo);
            this.grpBasedOnRate.Controls.Add(this.lblSalesRateFrom);
            this.grpBasedOnRate.Controls.Add(this.txtSalesRateTo);
            this.grpBasedOnRate.Controls.Add(this.txtSalesRateFrom);
            resources.ApplyResources(this.grpBasedOnRate, "grpBasedOnRate");
            this.grpBasedOnRate.Name = "grpBasedOnRate";
            this.grpBasedOnRate.TabStop = false;
            // 
            // btnApplyRate
            // 
            this.btnApplyRate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnApplyRate.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnApplyRate, "btnApplyRate");
            this.btnApplyRate.ForeColor = System.Drawing.Color.White;
            this.btnApplyRate.Name = "btnApplyRate";
            this.btnApplyRate.UseVisualStyleBackColor = false;
            this.btnApplyRate.Click += new System.EventHandler(this.btnApplyRate_Click);
            // 
            // rbtMRP
            // 
            resources.ApplyResources(this.rbtMRP, "rbtMRP");
            this.rbtMRP.Name = "rbtMRP";
            this.rbtMRP.UseVisualStyleBackColor = true;
            this.rbtMRP.CheckedChanged += new System.EventHandler(this.rbtMRP_CheckedChanged);
            // 
            // rbtSalesRate
            // 
            resources.ApplyResources(this.rbtSalesRate, "rbtSalesRate");
            this.rbtSalesRate.Name = "rbtSalesRate";
            this.rbtSalesRate.UseVisualStyleBackColor = true;
            this.rbtSalesRate.CheckedChanged += new System.EventHandler(this.rbtSalesRate_CheckedChanged);
            // 
            // rbtAllRates
            // 
            resources.ApplyResources(this.rbtAllRates, "rbtAllRates");
            this.rbtAllRates.Checked = true;
            this.rbtAllRates.Name = "rbtAllRates";
            this.rbtAllRates.TabStop = true;
            this.rbtAllRates.UseVisualStyleBackColor = true;
            this.rbtAllRates.CheckedChanged += new System.EventHandler(this.rbtAllRates_CheckedChanged);
            // 
            // lblSalesRateTo
            // 
            resources.ApplyResources(this.lblSalesRateTo, "lblSalesRateTo");
            this.lblSalesRateTo.Name = "lblSalesRateTo";
            this.lblSalesRateTo.RequiredField = false;
            // 
            // lblSalesRateFrom
            // 
            resources.ApplyResources(this.lblSalesRateFrom, "lblSalesRateFrom");
            this.lblSalesRateFrom.Name = "lblSalesRateFrom";
            this.lblSalesRateFrom.RequiredField = false;
            // 
            // txtSalesRateTo
            // 
            this.txtSalesRateTo.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRateTo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSalesRateTo.Format = null;
            this.txtSalesRateTo.isAllowNegative = false;
            this.txtSalesRateTo.isAllowSpecialChar = false;
            this.txtSalesRateTo.isNumbersOnly = false;
            this.txtSalesRateTo.isNumeric = true;
            this.txtSalesRateTo.isTouchable = false;
            resources.ApplyResources(this.txtSalesRateTo, "txtSalesRateTo");
            this.txtSalesRateTo.Name = "txtSalesRateTo";
            this.txtSalesRateTo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtSalesRateFrom
            // 
            this.txtSalesRateFrom.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRateFrom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSalesRateFrom.Format = null;
            this.txtSalesRateFrom.isAllowNegative = false;
            this.txtSalesRateFrom.isAllowSpecialChar = false;
            this.txtSalesRateFrom.isNumbersOnly = false;
            this.txtSalesRateFrom.isNumeric = true;
            this.txtSalesRateFrom.isTouchable = false;
            resources.ApplyResources(this.txtSalesRateFrom, "txtSalesRateFrom");
            this.txtSalesRateFrom.Name = "txtSalesRateFrom";
            this.txtSalesRateFrom.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // pnlDiscount
            // 
            this.pnlDiscount.BackColor = System.Drawing.SystemColors.Window;
            this.pnlDiscount.Controls.Add(this.btnApply);
            this.pnlDiscount.Controls.Add(this.lblEndDate);
            this.pnlDiscount.Controls.Add(this.dtEndDate);
            this.pnlDiscount.Controls.Add(this.lblStartDate);
            this.pnlDiscount.Controls.Add(this.dtStartDate);
            this.pnlDiscount.Controls.Add(this.lblDiscountAmount);
            this.pnlDiscount.Controls.Add(this.txtDiscAmount);
            this.pnlDiscount.Controls.Add(this.lblDiscountPerc);
            this.pnlDiscount.Controls.Add(this.txtDiscPercentage);
            this.pnlDiscount.Controls.Add(this.rbtPercentagewise);
            this.pnlDiscount.Controls.Add(this.btnSelected2);
            this.pnlDiscount.Controls.Add(this.rbtAmountwise);
            resources.ApplyResources(this.pnlDiscount, "pnlDiscount");
            this.pnlDiscount.Name = "pnlDiscount";
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnApply.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnApply, "btnApply");
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.btnApply.Name = "btnApply";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // lblEndDate
            // 
            resources.ApplyResources(this.lblEndDate, "lblEndDate");
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.RequiredField = false;
            // 
            // dtEndDate
            // 
            this.dtEndDate.BackColor = System.Drawing.Color.Transparent;
            this.dtEndDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtEndDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtEndDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtEndDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtEndDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtEndDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtEndDate.Checked = true;
            resources.ApplyResources(this.dtEndDate, "dtEndDate");
            this.dtEndDate.DisbaleDateTimeFormat = false;
            this.dtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtEndDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtEndDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtEndDate.Name = "dtEndDate";
            this.dtEndDate.Value = new System.DateTime(2021, 4, 24, 11, 48, 13, 834);
            // 
            // lblStartDate
            // 
            resources.ApplyResources(this.lblStartDate, "lblStartDate");
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.RequiredField = false;
            // 
            // dtStartDate
            // 
            this.dtStartDate.BackColor = System.Drawing.Color.Transparent;
            this.dtStartDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtStartDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtStartDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtStartDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtStartDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtStartDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtStartDate.Checked = true;
            resources.ApplyResources(this.dtStartDate, "dtStartDate");
            this.dtStartDate.DisbaleDateTimeFormat = false;
            this.dtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtStartDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtStartDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtStartDate.Name = "dtStartDate";
            this.dtStartDate.Value = new System.DateTime(2021, 4, 24, 11, 48, 13, 834);
            // 
            // lblDiscountAmount
            // 
            resources.ApplyResources(this.lblDiscountAmount, "lblDiscountAmount");
            this.lblDiscountAmount.Name = "lblDiscountAmount";
            this.lblDiscountAmount.RequiredField = false;
            // 
            // txtDiscAmount
            // 
            this.txtDiscAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtDiscAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtDiscAmount, "txtDiscAmount");
            this.txtDiscAmount.Format = null;
            this.txtDiscAmount.isAllowNegative = false;
            this.txtDiscAmount.isAllowSpecialChar = false;
            this.txtDiscAmount.isNumbersOnly = true;
            this.txtDiscAmount.isNumeric = true;
            this.txtDiscAmount.isTouchable = false;
            this.txtDiscAmount.Name = "txtDiscAmount";
            this.txtDiscAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblDiscountPerc
            // 
            resources.ApplyResources(this.lblDiscountPerc, "lblDiscountPerc");
            this.lblDiscountPerc.Name = "lblDiscountPerc";
            this.lblDiscountPerc.RequiredField = false;
            // 
            // txtDiscPercentage
            // 
            this.txtDiscPercentage.BackColor = System.Drawing.SystemColors.Window;
            this.txtDiscPercentage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtDiscPercentage, "txtDiscPercentage");
            this.txtDiscPercentage.Format = null;
            this.txtDiscPercentage.isAllowNegative = false;
            this.txtDiscPercentage.isAllowSpecialChar = false;
            this.txtDiscPercentage.isNumbersOnly = true;
            this.txtDiscPercentage.isNumeric = true;
            this.txtDiscPercentage.isTouchable = false;
            this.txtDiscPercentage.Name = "txtDiscPercentage";
            this.txtDiscPercentage.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // rbtPercentagewise
            // 
            resources.ApplyResources(this.rbtPercentagewise, "rbtPercentagewise");
            this.rbtPercentagewise.Checked = true;
            this.rbtPercentagewise.Name = "rbtPercentagewise";
            this.rbtPercentagewise.TabStop = true;
            this.rbtPercentagewise.UseVisualStyleBackColor = true;
            this.rbtPercentagewise.CheckedChanged += new System.EventHandler(this.rbtPercentagewise_CheckedChanged);
            // 
            // btnSelected2
            // 
            this.btnSelected2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSelected2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSelected2, "btnSelected2");
            this.btnSelected2.Name = "btnSelected2";
            this.btnSelected2.UseVisualStyleBackColor = false;
            // 
            // rbtAmountwise
            // 
            resources.ApplyResources(this.rbtAmountwise, "rbtAmountwise");
            this.rbtAmountwise.Name = "rbtAmountwise";
            this.rbtAmountwise.UseVisualStyleBackColor = true;
            this.rbtAmountwise.CheckedChanged += new System.EventHandler(this.rbtAmountwise_CheckedChanged);
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // btnSelected
            // 
            this.btnSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSelected.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSelected, "btnSelected");
            this.btnSelected.Name = "btnSelected";
            this.btnSelected.UseVisualStyleBackColor = false;
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // rbtGroupwise
            // 
            resources.ApplyResources(this.rbtGroupwise, "rbtGroupwise");
            this.rbtGroupwise.Name = "rbtGroupwise";
            this.rbtGroupwise.UseVisualStyleBackColor = true;
            this.rbtGroupwise.CheckedChanged += new System.EventHandler(this.rbtGroupwise_CheckedChanged);
            // 
            // grpProductwise
            // 
            this.grpProductwise.BackColor = System.Drawing.Color.Transparent;
            this.grpProductwise.Controls.Add(this.txtProductName);
            this.grpProductwise.Controls.Add(this.lblProductName);
            resources.ApplyResources(this.grpProductwise, "grpProductwise");
            this.grpProductwise.Name = "grpProductwise";
            this.grpProductwise.TabStop = false;
            // 
            // txtProductName
            // 
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtProductName, "txtProductName");
            this.txtProductName.Format = null;
            this.txtProductName.isAllowNegative = false;
            this.txtProductName.isAllowSpecialChar = false;
            this.txtProductName.isNumbersOnly = false;
            this.txtProductName.isNumeric = false;
            this.txtProductName.isTouchable = false;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtProductName_KeyUp);
            // 
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblByProducts
            // 
            resources.ApplyResources(this.lblByProducts, "lblByProducts");
            this.lblByProducts.Name = "lblByProducts";
            this.lblByProducts.RequiredField = false;
            // 
            // grpGroupwise
            // 
            this.grpGroupwise.BackColor = System.Drawing.Color.Transparent;
            this.grpGroupwise.Controls.Add(this.cmbProductGroup);
            this.grpGroupwise.Controls.Add(this.lblProductGroup);
            this.grpGroupwise.Controls.Add(this.rbtApplySubGroupInside);
            this.grpGroupwise.Controls.Add(this.rbtApplySelectedGrp);
            resources.ApplyResources(this.grpGroupwise, "grpGroupwise");
            this.grpGroupwise.Name = "grpGroupwise";
            this.grpGroupwise.TabStop = false;
            // 
            // cmbProductGroup
            // 
            this.cmbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProductGroup.DropDownHeight = 300;
            this.cmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbProductGroup, "cmbProductGroup");
            this.cmbProductGroup.FormattingEnabled = true;
            this.cmbProductGroup.Name = "cmbProductGroup";
            this.cmbProductGroup.SelectedValueChanged += new System.EventHandler(this.cmbProductGroup_SelectedValueChanged);
            // 
            // lblProductGroup
            // 
            resources.ApplyResources(this.lblProductGroup, "lblProductGroup");
            this.lblProductGroup.Name = "lblProductGroup";
            this.lblProductGroup.RequiredField = false;
            // 
            // rbtApplySubGroupInside
            // 
            resources.ApplyResources(this.rbtApplySubGroupInside, "rbtApplySubGroupInside");
            this.rbtApplySubGroupInside.Name = "rbtApplySubGroupInside";
            this.rbtApplySubGroupInside.UseVisualStyleBackColor = true;
            this.rbtApplySubGroupInside.CheckedChanged += new System.EventHandler(this.rbtApplySubGroupInside_CheckedChanged);
            // 
            // rbtApplySelectedGrp
            // 
            resources.ApplyResources(this.rbtApplySelectedGrp, "rbtApplySelectedGrp");
            this.rbtApplySelectedGrp.Checked = true;
            this.rbtApplySelectedGrp.Name = "rbtApplySelectedGrp";
            this.rbtApplySelectedGrp.TabStop = true;
            this.rbtApplySelectedGrp.UseVisualStyleBackColor = true;
            this.rbtApplySelectedGrp.CheckedChanged += new System.EventHandler(this.rbtApplySelectedGrp_CheckedChanged);
            // 
            // rbtProductwise
            // 
            resources.ApplyResources(this.rbtProductwise, "rbtProductwise");
            this.rbtProductwise.Checked = true;
            this.rbtProductwise.Name = "rbtProductwise";
            this.rbtProductwise.TabStop = true;
            this.rbtProductwise.UseVisualStyleBackColor = true;
            this.rbtProductwise.CheckedChanged += new System.EventHandler(this.rbtProductwise_CheckedChanged);
            // 
            // dgMain
            // 
            this.dgMain.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgMain.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgMain.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.dgMain, "dgMain");
            this.dgMain.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Id,
            this.Col_Slno,
            this.col_ProductID,
            this.Col_ProductCode,
            this.Col_ProductName,
            this.Col_DiscountPerc,
            this.Col_DiscountAmount,
            this.Col_StartDate,
            this.Col_EndDate});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgMain.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgMain.EnableHeadersVisualStyles = false;
            this.dgMain.EnterKeyNavigation = false;
            this.dgMain.LastKey = System.Windows.Forms.Keys.None;
            this.dgMain.Name = "dgMain";
            this.dgMain.sGridID = null;
            this.dgMain.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgMain_CellEndEdit);
            // 
            // col_Id
            // 
            this.col_Id.DataPropertyName = "id";
            this.col_Id.Frozen = true;
            resources.ApplyResources(this.col_Id, "col_Id");
            this.col_Id.Name = "col_Id";
            // 
            // Col_Slno
            // 
            this.Col_Slno.Frozen = true;
            resources.ApplyResources(this.Col_Slno, "Col_Slno");
            this.Col_Slno.Name = "Col_Slno";
            this.Col_Slno.ReadOnly = true;
            // 
            // col_ProductID
            // 
            this.col_ProductID.DataPropertyName = "FK_ProductID";
            this.col_ProductID.Frozen = true;
            resources.ApplyResources(this.col_ProductID, "col_ProductID");
            this.col_ProductID.Name = "col_ProductID";
            this.col_ProductID.ReadOnly = true;
            // 
            // Col_ProductCode
            // 
            this.Col_ProductCode.DataPropertyName = "ProductCode";
            this.Col_ProductCode.Frozen = true;
            resources.ApplyResources(this.Col_ProductCode, "Col_ProductCode");
            this.Col_ProductCode.Name = "Col_ProductCode";
            this.Col_ProductCode.ReadOnly = true;
            // 
            // Col_ProductName
            // 
            this.Col_ProductName.DataPropertyName = "ProductName";
            this.Col_ProductName.Frozen = true;
            resources.ApplyResources(this.Col_ProductName, "Col_ProductName");
            this.Col_ProductName.Name = "Col_ProductName";
            // 
            // Col_DiscountPerc
            // 
            this.Col_DiscountPerc.DataPropertyName = "DiscountPercentage";
            this.Col_DiscountPerc.Frozen = true;
            resources.ApplyResources(this.Col_DiscountPerc, "Col_DiscountPerc");
            this.Col_DiscountPerc.Name = "Col_DiscountPerc";
            // 
            // Col_DiscountAmount
            // 
            this.Col_DiscountAmount.DataPropertyName = "DiscountAmount";
            this.Col_DiscountAmount.Frozen = true;
            resources.ApplyResources(this.Col_DiscountAmount, "Col_DiscountAmount");
            this.Col_DiscountAmount.Name = "Col_DiscountAmount";
            // 
            // Col_StartDate
            // 
            this.Col_StartDate.DataPropertyName = "StartDate";
            this.Col_StartDate.Frozen = true;
            resources.ApplyResources(this.Col_StartDate, "Col_StartDate");
            this.Col_StartDate.Name = "Col_StartDate";
            // 
            // Col_EndDate
            // 
            this.Col_EndDate.DataPropertyName = "EndDate";
            this.Col_EndDate.Frozen = true;
            resources.ApplyResources(this.Col_EndDate, "Col_EndDate");
            this.Col_EndDate.Name = "Col_EndDate";
            // 
            // ApplyDiscount
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "ApplyDiscount";
            this.NewRecord = true;
            this.atOkClick += new atACCFramework.BaseClasses.OKClickEventHandler(this.ApplyDiscount_atOkClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateOKClickHandler(this.ApplyDiscount_atValidate);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.ApplyDiscount_atInitialise);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.grpBasedOnRate.ResumeLayout(false);
            this.grpBasedOnRate.PerformLayout();
            this.pnlDiscount.ResumeLayout(false);
            this.pnlDiscount.PerformLayout();
            this.grpProductwise.ResumeLayout(false);
            this.grpProductwise.PerformLayout();
            this.grpGroupwise.ResumeLayout(false);
            this.grpGroupwise.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bndSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindApplyDiscount)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGridView dgMain;
        private atACCFramework.UserControls.atButton btnSelected;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtGroupwise;
        private atACCFramework.UserControls.atGroupBox grpProductwise;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atLabel lblProductName;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblByProducts;
        private atACCFramework.UserControls.atGroupBox grpGroupwise;
        private atACCFramework.UserControls.ComboBoxExt cmbProductGroup;
        private atACCFramework.UserControls.atLabel lblProductGroup;
        private atACCFramework.UserControls.atRadioButton rbtApplySubGroupInside;
        private atACCFramework.UserControls.atRadioButton rbtApplySelectedGrp;
        private atACCFramework.UserControls.atRadioButton rbtProductwise;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlDiscount;
        private atACCFramework.UserControls.atButton btnSelected2;
        private atACCFramework.UserControls.atRadioButton rbtPercentagewise;
        private atACCFramework.UserControls.atRadioButton rbtAmountwise;
        private atACCFramework.UserControls.TextBoxExt txtDiscPercentage;
        private atACCFramework.UserControls.atLabel lblDiscountAmount;
        private atACCFramework.UserControls.TextBoxExt txtDiscAmount;
        private atACCFramework.UserControls.atLabel lblDiscountPerc;
        private atACCFramework.UserControls.atLabel lblEndDate;
        private atACCFramework.UserControls.atDateTimePicker dtEndDate;
        private atACCFramework.UserControls.atLabel lblStartDate;
        private atACCFramework.UserControls.atDateTimePicker dtStartDate;
        private System.Windows.Forms.BindingSource bndSearch;
        private System.Windows.Forms.BindingSource bindApplyDiscount;
        private atACCFramework.UserControls.atButton btnApply;
        private atACCFramework.UserControls.atGroupBox grpBasedOnRate;
        private atACCFramework.UserControls.atLabel lblSalesRateTo;
        private atACCFramework.UserControls.atLabel lblSalesRateFrom;
        private atACCFramework.UserControls.TextBoxExt txtSalesRateTo;
        private atACCFramework.UserControls.TextBoxExt txtSalesRateFrom;
        private atACCFramework.UserControls.atRadioButton rbtMRP;
        private atACCFramework.UserControls.atRadioButton rbtSalesRate;
        private atACCFramework.UserControls.atRadioButton rbtAllRates;
        private atACCFramework.UserControls.atButton btnApplyRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Slno;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ProductID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ProductCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_DiscountPerc;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_DiscountAmount;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn Col_StartDate;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn Col_EndDate;
    }
}