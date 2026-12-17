namespace atACC.Payroll
{
    partial class EmployeeSalaryView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmployeeSalaryView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dtWithEffectFrom = new atACCFramework.UserControls.atDateTimePicker();
            this.txtAnnualCTC = new atACCFramework.UserControls.TextBoxExt();
            this.lblWithEffectFrom = new atACCFramework.UserControls.atLabel();
            this.lblAnnualCTC = new atACCFramework.UserControls.atLabel();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.gvEarnings = new atACCFramework.UserControls.atGridView();
            this.ColSalaryComponentEr = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Expression = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gvDeductions = new atACCFramework.UserControls.atGridView();
            this.ColSalaryComponentDed = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bsEarnings = new System.Windows.Forms.BindingSource(this.components);
            this.bsDeductions = new System.Windows.Forms.BindingSource(this.components);
            this.cmbSalaryComponent = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSalaryComponent = new atACCFramework.UserControls.atLabel();
            this.cmbComponentType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSalaryComponentType = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            this.atPanel3 = new atACCFramework.UserControls.atPanel();
            this.cmbSalaryFrequency = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSalaryFrequency = new atACCFramework.UserControls.atLabel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.btnAdd = new atACCFramework.UserControls.atButton();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblDeduction = new atACCFramework.UserControls.atLabel();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.lblEarning = new atACCFramework.UserControls.atLabel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvEarnings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDeductions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsEarnings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsDeductions)).BeginInit();
            this.atPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // dtWithEffectFrom
            // 
            resources.ApplyResources(this.dtWithEffectFrom, "dtWithEffectFrom");
            this.dtWithEffectFrom.BackColor = System.Drawing.Color.Transparent;
            this.dtWithEffectFrom.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtWithEffectFrom.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtWithEffectFrom.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtWithEffectFrom.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtWithEffectFrom.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtWithEffectFrom.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtWithEffectFrom.Checked = true;
            this.dtWithEffectFrom.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtWithEffectFrom, resources.GetString("dtWithEffectFrom.Error"));
            this.dtWithEffectFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtWithEffectFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtWithEffectFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtWithEffectFrom, ((int)(resources.GetObject("dtWithEffectFrom.IconPadding"))));
            this.dtWithEffectFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtWithEffectFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtWithEffectFrom.Name = "dtWithEffectFrom";
            this.dtWithEffectFrom.Value = new System.DateTime(2020, 1, 23, 7, 15, 15, 393);
            // 
            // txtAnnualCTC
            // 
            resources.ApplyResources(this.txtAnnualCTC, "txtAnnualCTC");
            this.txtAnnualCTC.BackColor = System.Drawing.SystemColors.Window;
            this.txtAnnualCTC.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtAnnualCTC, resources.GetString("txtAnnualCTC.Error"));
            this.txtAnnualCTC.Format = null;
            this.errProvider.SetIconAlignment(this.txtAnnualCTC, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtAnnualCTC.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtAnnualCTC, ((int)(resources.GetObject("txtAnnualCTC.IconPadding"))));
            this.txtAnnualCTC.isAllowNegative = false;
            this.txtAnnualCTC.isAllowSpecialChar = false;
            this.txtAnnualCTC.isNumbersOnly = false;
            this.txtAnnualCTC.isNumeric = true;
            this.txtAnnualCTC.isTouchable = false;
            this.txtAnnualCTC.Name = "txtAnnualCTC";
            this.txtAnnualCTC.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblWithEffectFrom
            // 
            resources.ApplyResources(this.lblWithEffectFrom, "lblWithEffectFrom");
            this.errProvider.SetError(this.lblWithEffectFrom, resources.GetString("lblWithEffectFrom.Error"));
            this.errProvider.SetIconAlignment(this.lblWithEffectFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblWithEffectFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblWithEffectFrom, ((int)(resources.GetObject("lblWithEffectFrom.IconPadding"))));
            this.lblWithEffectFrom.Name = "lblWithEffectFrom";
            this.lblWithEffectFrom.RequiredField = false;
            // 
            // lblAnnualCTC
            // 
            resources.ApplyResources(this.lblAnnualCTC, "lblAnnualCTC");
            this.errProvider.SetError(this.lblAnnualCTC, resources.GetString("lblAnnualCTC.Error"));
            this.errProvider.SetIconAlignment(this.lblAnnualCTC, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAnnualCTC.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAnnualCTC, ((int)(resources.GetObject("lblAnnualCTC.IconPadding"))));
            this.lblAnnualCTC.Name = "lblAnnualCTC";
            this.lblAnnualCTC.RequiredField = false;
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
            // gvEarnings
            // 
            resources.ApplyResources(this.gvEarnings, "gvEarnings");
            this.gvEarnings.AllowUserToOrderColumns = true;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.gvEarnings.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            this.gvEarnings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvEarnings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.gvEarnings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gvEarnings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColSalaryComponentEr,
            this.Expression});
            this.gvEarnings.EnableHeadersVisualStyles = false;
            this.gvEarnings.EnterKeyNavigation = false;
            this.errProvider.SetError(this.gvEarnings, resources.GetString("gvEarnings.Error"));
            this.errProvider.SetIconAlignment(this.gvEarnings, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("gvEarnings.IconAlignment"))));
            this.errProvider.SetIconPadding(this.gvEarnings, ((int)(resources.GetObject("gvEarnings.IconPadding"))));
            this.gvEarnings.LastKey = System.Windows.Forms.Keys.None;
            this.gvEarnings.Name = "gvEarnings";
            // 
            // ColSalaryComponentEr
            // 
            this.ColSalaryComponentEr.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            resources.ApplyResources(this.ColSalaryComponentEr, "ColSalaryComponentEr");
            this.ColSalaryComponentEr.Name = "ColSalaryComponentEr";
            this.ColSalaryComponentEr.ReadOnly = true;
            this.ColSalaryComponentEr.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColSalaryComponentEr.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Expression
            // 
            this.Expression.DataPropertyName = "Expression";
            resources.ApplyResources(this.Expression, "Expression");
            this.Expression.Name = "Expression";
            // 
            // gvDeductions
            // 
            resources.ApplyResources(this.gvDeductions, "gvDeductions");
            this.gvDeductions.AllowUserToOrderColumns = true;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.gvDeductions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.gvDeductions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvDeductions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.gvDeductions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gvDeductions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColSalaryComponentDed,
            this.dataGridViewTextBoxColumn2});
            this.gvDeductions.EnableHeadersVisualStyles = false;
            this.gvDeductions.EnterKeyNavigation = false;
            this.errProvider.SetError(this.gvDeductions, resources.GetString("gvDeductions.Error"));
            this.errProvider.SetIconAlignment(this.gvDeductions, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("gvDeductions.IconAlignment"))));
            this.errProvider.SetIconPadding(this.gvDeductions, ((int)(resources.GetObject("gvDeductions.IconPadding"))));
            this.gvDeductions.LastKey = System.Windows.Forms.Keys.None;
            this.gvDeductions.Name = "gvDeductions";
            // 
            // ColSalaryComponentDed
            // 
            this.ColSalaryComponentDed.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            resources.ApplyResources(this.ColSalaryComponentDed, "ColSalaryComponentDed");
            this.ColSalaryComponentDed.Name = "ColSalaryComponentDed";
            this.ColSalaryComponentDed.ReadOnly = true;
            this.ColSalaryComponentDed.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColSalaryComponentDed.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Expression";
            resources.ApplyResources(this.dataGridViewTextBoxColumn2, "dataGridViewTextBoxColumn2");
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // cmbSalaryComponent
            // 
            resources.ApplyResources(this.cmbSalaryComponent, "cmbSalaryComponent");
            this.cmbSalaryComponent.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalaryComponent.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalaryComponent.DropDownHeight = 300;
            this.cmbSalaryComponent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbSalaryComponent, resources.GetString("cmbSalaryComponent.Error"));
            this.cmbSalaryComponent.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbSalaryComponent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbSalaryComponent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbSalaryComponent, ((int)(resources.GetObject("cmbSalaryComponent.IconPadding"))));
            this.cmbSalaryComponent.Name = "cmbSalaryComponent";
            // 
            // lblSalaryComponent
            // 
            resources.ApplyResources(this.lblSalaryComponent, "lblSalaryComponent");
            this.errProvider.SetError(this.lblSalaryComponent, resources.GetString("lblSalaryComponent.Error"));
            this.errProvider.SetIconAlignment(this.lblSalaryComponent, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSalaryComponent.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSalaryComponent, ((int)(resources.GetObject("lblSalaryComponent.IconPadding"))));
            this.lblSalaryComponent.Name = "lblSalaryComponent";
            this.lblSalaryComponent.RequiredField = false;
            // 
            // cmbComponentType
            // 
            resources.ApplyResources(this.cmbComponentType, "cmbComponentType");
            this.cmbComponentType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbComponentType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbComponentType.DropDownHeight = 300;
            this.cmbComponentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbComponentType, resources.GetString("cmbComponentType.Error"));
            this.cmbComponentType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbComponentType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbComponentType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbComponentType, ((int)(resources.GetObject("cmbComponentType.IconPadding"))));
            this.cmbComponentType.Name = "cmbComponentType";
            this.cmbComponentType.SelectedIndexChanged += new System.EventHandler(this.CmbComponentType_SelectedIndexChanged);
            // 
            // lblSalaryComponentType
            // 
            resources.ApplyResources(this.lblSalaryComponentType, "lblSalaryComponentType");
            this.errProvider.SetError(this.lblSalaryComponentType, resources.GetString("lblSalaryComponentType.Error"));
            this.errProvider.SetIconAlignment(this.lblSalaryComponentType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSalaryComponentType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSalaryComponentType, ((int)(resources.GetObject("lblSalaryComponentType.IconPadding"))));
            this.lblSalaryComponentType.Name = "lblSalaryComponentType";
            this.lblSalaryComponentType.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.AllowMultiSelect = false;
            this.pnlOptionalBar.Angle = 120F;
            this.pnlOptionalBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.pnlOptionalBar.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Selected = false;
            this.pnlOptionalBar.TextAdjestmentHeight = 0;
            this.pnlOptionalBar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlOptionalBar.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
            // 
            // atPanel3
            // 
            resources.ApplyResources(this.atPanel3, "atPanel3");
            this.atPanel3.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel3.Controls.Add(this.cmbSalaryFrequency);
            this.atPanel3.Controls.Add(this.lblSalaryFrequency);
            this.atPanel3.Controls.Add(this.txtName);
            this.atPanel3.Controls.Add(this.btnAdd);
            this.atPanel3.Controls.Add(this.gvDeductions);
            this.atPanel3.Controls.Add(this.gvEarnings);
            this.atPanel3.Controls.Add(this.btnSeperator2);
            this.atPanel3.Controls.Add(this.lblDeduction);
            this.atPanel3.Controls.Add(this.btnSeperator1);
            this.atPanel3.Controls.Add(this.lblEarning);
            this.atPanel3.Controls.Add(this.btnSeperator0);
            this.atPanel3.Controls.Add(this.txtAnnualCTC);
            this.atPanel3.Controls.Add(this.cmbSalaryComponent);
            this.atPanel3.Controls.Add(this.lblAnnualCTC);
            this.atPanel3.Controls.Add(this.lblSalaryComponent);
            this.atPanel3.Controls.Add(this.dtWithEffectFrom);
            this.atPanel3.Controls.Add(this.cmbComponentType);
            this.atPanel3.Controls.Add(this.lblEmployee);
            this.atPanel3.Controls.Add(this.lblSalaryComponentType);
            this.atPanel3.Controls.Add(this.lblWithEffectFrom);
            this.atPanel3.Controls.Add(this.lblMandatory2);
            this.atPanel3.Controls.Add(this.lblMandatory1);
            this.errProvider.SetError(this.atPanel3, resources.GetString("atPanel3.Error"));
            this.errProvider.SetIconAlignment(this.atPanel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel3, ((int)(resources.GetObject("atPanel3.IconPadding"))));
            this.atPanel3.Name = "atPanel3";
            // 
            // cmbSalaryFrequency
            // 
            resources.ApplyResources(this.cmbSalaryFrequency, "cmbSalaryFrequency");
            this.cmbSalaryFrequency.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalaryFrequency.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalaryFrequency.DropDownHeight = 300;
            this.cmbSalaryFrequency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbSalaryFrequency, resources.GetString("cmbSalaryFrequency.Error"));
            this.cmbSalaryFrequency.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbSalaryFrequency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbSalaryFrequency.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbSalaryFrequency, ((int)(resources.GetObject("cmbSalaryFrequency.IconPadding"))));
            this.cmbSalaryFrequency.Name = "cmbSalaryFrequency";
            // 
            // lblSalaryFrequency
            // 
            resources.ApplyResources(this.lblSalaryFrequency, "lblSalaryFrequency");
            this.errProvider.SetError(this.lblSalaryFrequency, resources.GetString("lblSalaryFrequency.Error"));
            this.errProvider.SetIconAlignment(this.lblSalaryFrequency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSalaryFrequency.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSalaryFrequency, ((int)(resources.GetObject("lblSalaryFrequency.IconPadding"))));
            this.lblSalaryFrequency.Name = "lblSalaryFrequency";
            this.lblSalaryFrequency.RequiredField = false;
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
            // btnAdd
            // 
            resources.ApplyResources(this.btnAdd, "btnAdd");
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnAdd, resources.GetString("btnAdd.Error"));
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnAdd, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnAdd.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnAdd, ((int)(resources.GetObject("btnAdd.IconPadding"))));
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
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
            // lblDeduction
            // 
            resources.ApplyResources(this.lblDeduction, "lblDeduction");
            this.errProvider.SetError(this.lblDeduction, resources.GetString("lblDeduction.Error"));
            this.errProvider.SetIconAlignment(this.lblDeduction, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDeduction.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDeduction, ((int)(resources.GetObject("lblDeduction.IconPadding"))));
            this.lblDeduction.Name = "lblDeduction";
            this.lblDeduction.RequiredField = false;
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
            // lblEarning
            // 
            resources.ApplyResources(this.lblEarning, "lblEarning");
            this.errProvider.SetError(this.lblEarning, resources.GetString("lblEarning.Error"));
            this.errProvider.SetIconAlignment(this.lblEarning, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEarning.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEarning, ((int)(resources.GetObject("lblEarning.IconPadding"))));
            this.lblEarning.Name = "lblEarning";
            this.lblEarning.RequiredField = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator0, resources.GetString("btnSeperator0.Error"));
            this.btnSeperator0.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator0, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator0.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator0, ((int)(resources.GetObject("btnSeperator0.IconPadding"))));
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.errProvider.SetError(this.lblMandatory2, resources.GetString("lblMandatory2.Error"));
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory2, ((int)(resources.GetObject("lblMandatory2.IconPadding"))));
            this.lblMandatory2.Name = "lblMandatory2";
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
            // EmployeeSalaryView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.atPanel3);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "EmployeeSalaryView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.EmployeeSalaryView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.EmployeeSalaryView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.EmployeeSalaryView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.EmployeeSalaryView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.EmployeeSalaryView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.EmployeeSalaryView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.EmployeeSalaryView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.EmployeeSalaryView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.EmployeeSalaryView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.EmployeeSalaryView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.EmployeeSalaryView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.atPanel3, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvEarnings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDeductions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsEarnings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsDeductions)).EndInit();
            this.atPanel3.ResumeLayout(false);
            this.atPanel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblWithEffectFrom;
        private atACCFramework.UserControls.atLabel lblAnnualCTC;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.TextBoxExt txtAnnualCTC;
        public atACCFramework.UserControls.atGridView gvEarnings;
        public atACCFramework.UserControls.atGridView gvDeductions;
        private System.Windows.Forms.BindingSource bsEarnings;
        private System.Windows.Forms.BindingSource bsDeductions;
        private atACCFramework.UserControls.ComboBoxExt cmbComponentType;
        private atACCFramework.UserControls.atLabel lblSalaryComponentType;
        private atACCFramework.UserControls.ComboBoxExt cmbSalaryComponent;
        private atACCFramework.UserControls.atLabel lblSalaryComponent;
        private atACCFramework.UserControls.atDateTimePicker dtWithEffectFrom;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel atPanel3;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblDeduction;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atLabel lblEarning;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory1;
        private atACCFramework.UserControls.atButton btnAdd;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColSalaryComponentEr;
        private System.Windows.Forms.DataGridViewTextBoxColumn Expression;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColSalaryComponentDed;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.ComboBoxExt cmbSalaryFrequency;
        private atACCFramework.UserControls.atLabel lblSalaryFrequency;
    }
}