namespace atACC.Payroll
{
    partial class CategorySalaryView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CategorySalaryView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dtWithEffectFrom = new atACCFramework.UserControls.atDateTimePicker();
            this.txtAnnualCTC = new atACCFramework.UserControls.TextBoxExt();
            this.cmbCategory = new atACCFramework.UserControls.ComboBoxExt();
            this.lblWithEffectFrom = new atACCFramework.UserControls.atLabel();
            this.lblAnnualCTC = new atACCFramework.UserControls.atLabel();
            this.lblCategory = new atACCFramework.UserControls.atLabel();
            this.gvEarnings = new atACCFramework.UserControls.atGridView();
            this.gvDeductions = new atACCFramework.UserControls.atGridView();
            this.bsEarnings = new System.Windows.Forms.BindingSource(this.components);
            this.bsDeductions = new System.Windows.Forms.BindingSource(this.components);
            this.cmbSalaryComponent = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSalaryComponent = new atACCFramework.UserControls.atLabel();
            this.cmbComponentType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSalaryComponentType = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.btnAdd = new atACCFramework.UserControls.atButton();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblDeduction = new atACCFramework.UserControls.atLabel();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.lblEarning = new atACCFramework.UserControls.atLabel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            this.ColSalaryComponentEr = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Expression = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColSalaryComponentDed = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvEarnings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDeductions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsEarnings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsDeductions)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // dtWithEffectFrom
            // 
            this.dtWithEffectFrom.BackColor = System.Drawing.Color.Transparent;
            this.dtWithEffectFrom.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtWithEffectFrom.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtWithEffectFrom.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtWithEffectFrom.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtWithEffectFrom.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtWithEffectFrom.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtWithEffectFrom.Checked = true;
            resources.ApplyResources(this.dtWithEffectFrom, "dtWithEffectFrom");
            this.dtWithEffectFrom.DisbaleDateTimeFormat = false;
            this.dtWithEffectFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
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
            this.txtAnnualCTC.Format = null;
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
            // cmbCategory
            // 
            this.cmbCategory.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCategory.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCategory.DropDownHeight = 300;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbCategory, "cmbCategory");
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Name = "cmbCategory";
            // 
            // lblWithEffectFrom
            // 
            resources.ApplyResources(this.lblWithEffectFrom, "lblWithEffectFrom");
            this.lblWithEffectFrom.Name = "lblWithEffectFrom";
            this.lblWithEffectFrom.RequiredField = false;
            // 
            // lblAnnualCTC
            // 
            resources.ApplyResources(this.lblAnnualCTC, "lblAnnualCTC");
            this.lblAnnualCTC.Name = "lblAnnualCTC";
            this.lblAnnualCTC.RequiredField = false;
            // 
            // lblCategory
            // 
            resources.ApplyResources(this.lblCategory, "lblCategory");
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.RequiredField = false;
            // 
            // gvEarnings
            // 
            this.gvEarnings.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.gvEarnings.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.gvEarnings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvEarnings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.gvEarnings, "gvEarnings");
            this.gvEarnings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gvEarnings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColSalaryComponentEr,
            this.Expression});
            this.gvEarnings.EnableHeadersVisualStyles = false;
            this.gvEarnings.EnterKeyNavigation = false;
            this.gvEarnings.LastKey = System.Windows.Forms.Keys.None;
            this.gvEarnings.Name = "gvEarnings";
            // 
            // gvDeductions
            // 
            this.gvDeductions.AllowUserToOrderColumns = true;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.gvDeductions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.gvDeductions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvDeductions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.gvDeductions, "gvDeductions");
            this.gvDeductions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gvDeductions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColSalaryComponentDed,
            this.dataGridViewTextBoxColumn2});
            this.gvDeductions.EnableHeadersVisualStyles = false;
            this.gvDeductions.EnterKeyNavigation = false;
            this.gvDeductions.LastKey = System.Windows.Forms.Keys.None;
            this.gvDeductions.Name = "gvDeductions";
            // 
            // cmbSalaryComponent
            // 
            this.cmbSalaryComponent.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSalaryComponent.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSalaryComponent.DropDownHeight = 300;
            this.cmbSalaryComponent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbSalaryComponent, "cmbSalaryComponent");
            this.cmbSalaryComponent.FormattingEnabled = true;
            this.cmbSalaryComponent.Name = "cmbSalaryComponent";
            // 
            // lblSalaryComponent
            // 
            resources.ApplyResources(this.lblSalaryComponent, "lblSalaryComponent");
            this.lblSalaryComponent.Name = "lblSalaryComponent";
            this.lblSalaryComponent.RequiredField = false;
            // 
            // cmbComponentType
            // 
            this.cmbComponentType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbComponentType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbComponentType.DropDownHeight = 300;
            this.cmbComponentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbComponentType, "cmbComponentType");
            this.cmbComponentType.FormattingEnabled = true;
            this.cmbComponentType.Name = "cmbComponentType";
            this.cmbComponentType.SelectedIndexChanged += new System.EventHandler(this.CmbComponentType_SelectedIndexChanged);
            // 
            // lblSalaryComponentType
            // 
            resources.ApplyResources(this.lblSalaryComponentType, "lblSalaryComponentType");
            this.lblSalaryComponentType.Name = "lblSalaryComponentType";
            this.lblSalaryComponentType.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.btnAdd);
            this.pnlMain.Controls.Add(this.gvDeductions);
            this.pnlMain.Controls.Add(this.btnSeperator2);
            this.pnlMain.Controls.Add(this.lblDeduction);
            this.pnlMain.Controls.Add(this.btnSeperator1);
            this.pnlMain.Controls.Add(this.lblEarning);
            this.pnlMain.Controls.Add(this.gvEarnings);
            this.pnlMain.Controls.Add(this.btnSeperator0);
            this.pnlMain.Controls.Add(this.lblWithEffectFrom);
            this.pnlMain.Controls.Add(this.cmbSalaryComponent);
            this.pnlMain.Controls.Add(this.lblSalaryComponent);
            this.pnlMain.Controls.Add(this.txtAnnualCTC);
            this.pnlMain.Controls.Add(this.dtWithEffectFrom);
            this.pnlMain.Controls.Add(this.cmbComponentType);
            this.pnlMain.Controls.Add(this.lblSalaryComponentType);
            this.pnlMain.Controls.Add(this.cmbCategory);
            this.pnlMain.Controls.Add(this.lblAnnualCTC);
            this.pnlMain.Controls.Add(this.lblCategory);
            this.pnlMain.Controls.Add(this.lblMandatory2);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Name = "pnlMain";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnAdd.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnAdd, "btnAdd");
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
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
            // lblDeduction
            // 
            resources.ApplyResources(this.lblDeduction, "lblDeduction");
            this.lblDeduction.Name = "lblDeduction";
            this.lblDeduction.RequiredField = false;
            // 
            // btnSeperator1
            // 
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
            // 
            // lblEarning
            // 
            resources.ApplyResources(this.lblEarning, "lblEarning");
            this.lblEarning.Name = "lblEarning";
            this.lblEarning.RequiredField = false;
            // 
            // btnSeperator0
            // 
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // pnlOptionalBar
            // 
            this.pnlOptionalBar.AllowMultiSelect = false;
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.Angle = 120F;
            this.pnlOptionalBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.pnlOptionalBar.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Selected = false;
            this.pnlOptionalBar.TextAdjestmentHeight = 0;
            this.pnlOptionalBar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlOptionalBar.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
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
            // CategorySalaryView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "CategorySalaryView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.CategorySalaryView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.CategorySalaryView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.CategorySalaryView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.CategorySalaryView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.CategorySalaryView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.CategorySalaryView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.CategorySalaryView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.CategorySalaryView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.CategorySalaryView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.CategorySalaryView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.CategorySalaryView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvEarnings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDeductions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsEarnings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsDeductions)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblWithEffectFrom;
        private atACCFramework.UserControls.atLabel lblAnnualCTC;
        private atACCFramework.UserControls.atLabel lblCategory;
        private atACCFramework.UserControls.ComboBoxExt cmbCategory;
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
        private atACCFramework.UserControls.atPanel pnlMain;
        private System.Windows.Forms.Button btnSeperator1;
        private atACCFramework.UserControls.atLabel lblEarning;
        private System.Windows.Forms.Button btnSeperator0;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblDeduction;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private atACCFramework.UserControls.atButton btnAdd;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColSalaryComponentEr;
        private System.Windows.Forms.DataGridViewTextBoxColumn Expression;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColSalaryComponentDed;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
    }
}