namespace atACC.ADM.Masters
{
    partial class SlabView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SlabView));
            this.lblCode = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.chkRangeApplicable = new System.Windows.Forms.CheckBox();
            this.lblRangeFrom = new System.Windows.Forms.Label();
            this.lblRangeTo = new System.Windows.Forms.Label();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.lblValuType = new System.Windows.Forms.Label();
            this.lblValue = new System.Windows.Forms.Label();
            this.txtValue = new atACCFramework.UserControls.TextBoxExt();
            this.cmbValueType = new atACCFramework.UserControls.ComboBoxExt();
            this.dtEndDate = new atACCFramework.UserControls.atDateTimePicker();
            this.dtStartDate = new atACCFramework.UserControls.atDateTimePicker();
            this.txtRangeTo = new atACCFramework.UserControls.TextBoxExt();
            this.txtRangeFrom = new atACCFramework.UserControls.TextBoxExt();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.txtCode = new atACCFramework.UserControls.TextBoxExt();
            this.cmbCalculationBase = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCalculationBase = new System.Windows.Forms.Label();
            this.lblSlabType = new System.Windows.Forms.Label();
            this.cmbSlabType = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlSlabView = new atACCFramework.UserControls.atPanel();
            this.pnlFormat = new atACCFramework.UserControls.atPanel();
            this.lblFormula = new atACCFramework.UserControls.atLabel();
            this.lblFormat = new atACCFramework.UserControls.atLabel();
            this.gbIsRangeApplicable = new atACCFramework.UserControls.atGroupBox();
            this.grpInclusive = new atACCFramework.UserControls.atGroupBox();
            this.chkInclusive = new atACCFramework.UserControls.atCheckBox();
            this.grpAddLess = new atACCFramework.UserControls.atGroupBox();
            this.radLess = new atACCFramework.UserControls.atRadioButton();
            this.radAdd = new atACCFramework.UserControls.atRadioButton();
            this.cmbCalculationOn = new atACCFramework.UserControls.ComboBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.lblMandatory5 = new System.Windows.Forms.Label();
            this.lblMandatory6 = new System.Windows.Forms.Label();
            this.lblMandatory7 = new System.Windows.Forms.Label();
            this.lblMandatory8 = new System.Windows.Forms.Label();
            this.lblCalculationOn = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlSlabView.SuspendLayout();
            this.pnlFormat.SuspendLayout();
            this.gbIsRangeApplicable.SuspendLayout();
            this.grpInclusive.SuspendLayout();
            this.grpAddLess.SuspendLayout();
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
            // lblCode
            // 
            resources.ApplyResources(this.lblCode, "lblCode");
            this.lblCode.Name = "lblCode";
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.lblName.Name = "lblName";
            // 
            // chkRangeApplicable
            // 
            resources.ApplyResources(this.chkRangeApplicable, "chkRangeApplicable");
            this.chkRangeApplicable.Name = "chkRangeApplicable";
            this.chkRangeApplicable.UseVisualStyleBackColor = true;
            this.chkRangeApplicable.CheckedChanged += new System.EventHandler(this.chkRangeApplicable_CheckedChanged);
            this.chkRangeApplicable.KeyDown += new System.Windows.Forms.KeyEventHandler(this.chkRangeApplicable_KeyDown);
            // 
            // lblRangeFrom
            // 
            resources.ApplyResources(this.lblRangeFrom, "lblRangeFrom");
            this.lblRangeFrom.Name = "lblRangeFrom";
            // 
            // lblRangeTo
            // 
            resources.ApplyResources(this.lblRangeTo, "lblRangeTo");
            this.lblRangeTo.Name = "lblRangeTo";
            // 
            // lblStartDate
            // 
            resources.ApplyResources(this.lblStartDate, "lblStartDate");
            this.lblStartDate.Name = "lblStartDate";
            // 
            // lblEndDate
            // 
            resources.ApplyResources(this.lblEndDate, "lblEndDate");
            this.lblEndDate.Name = "lblEndDate";
            // 
            // lblValuType
            // 
            resources.ApplyResources(this.lblValuType, "lblValuType");
            this.lblValuType.Name = "lblValuType";
            // 
            // lblValue
            // 
            resources.ApplyResources(this.lblValue, "lblValue");
            this.lblValue.Name = "lblValue";
            // 
            // txtValue
            // 
            resources.ApplyResources(this.txtValue, "txtValue");
            this.txtValue.BackColor = System.Drawing.SystemColors.Window;
            this.txtValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtValue.Format = null;
            this.txtValue.isAllowNegative = false;
            this.txtValue.isAllowSpecialChar = false;
            this.txtValue.isNumbersOnly = false;
            this.txtValue.isNumeric = true;
            this.txtValue.isTouchable = false;
            this.txtValue.Name = "txtValue";
            this.txtValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbValueType
            // 
            resources.ApplyResources(this.cmbValueType, "cmbValueType");
            this.cmbValueType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbValueType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbValueType.DropDownHeight = 300;
            this.cmbValueType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbValueType.FormattingEnabled = true;
            this.cmbValueType.Name = "cmbValueType";
            // 
            // dtEndDate
            // 
            resources.ApplyResources(this.dtEndDate, "dtEndDate");
            this.dtEndDate.BackColor = System.Drawing.Color.Transparent;
            this.dtEndDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtEndDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtEndDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtEndDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtEndDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtEndDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtEndDate.Checked = true;
            this.dtEndDate.DisbaleDateTimeFormat = false;
            this.dtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtEndDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtEndDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtEndDate.Name = "dtEndDate";
            this.dtEndDate.Value = new System.DateTime(2019, 5, 17, 12, 19, 59, 204);
            this.dtEndDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtEndDate_KeyDown);
            // 
            // dtStartDate
            // 
            resources.ApplyResources(this.dtStartDate, "dtStartDate");
            this.dtStartDate.BackColor = System.Drawing.Color.Transparent;
            this.dtStartDate.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtStartDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtStartDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtStartDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtStartDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtStartDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtStartDate.Checked = true;
            this.dtStartDate.DisbaleDateTimeFormat = false;
            this.dtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtStartDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtStartDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtStartDate.Name = "dtStartDate";
            this.dtStartDate.Value = new System.DateTime(2019, 5, 17, 12, 19, 59, 219);
            this.dtStartDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtStartDate_KeyDown);
            // 
            // txtRangeTo
            // 
            resources.ApplyResources(this.txtRangeTo, "txtRangeTo");
            this.txtRangeTo.BackColor = System.Drawing.SystemColors.Window;
            this.txtRangeTo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRangeTo.Format = null;
            this.txtRangeTo.isAllowNegative = false;
            this.txtRangeTo.isAllowSpecialChar = false;
            this.txtRangeTo.isNumbersOnly = false;
            this.txtRangeTo.isNumeric = true;
            this.txtRangeTo.isTouchable = false;
            this.txtRangeTo.Name = "txtRangeTo";
            this.txtRangeTo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtRangeFrom
            // 
            resources.ApplyResources(this.txtRangeFrom, "txtRangeFrom");
            this.txtRangeFrom.BackColor = System.Drawing.SystemColors.Window;
            this.txtRangeFrom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRangeFrom.Format = null;
            this.txtRangeFrom.isAllowNegative = false;
            this.txtRangeFrom.isAllowSpecialChar = false;
            this.txtRangeFrom.isNumbersOnly = false;
            this.txtRangeFrom.isNumeric = true;
            this.txtRangeFrom.isTouchable = false;
            this.txtRangeFrom.Name = "txtRangeFrom";
            this.txtRangeFrom.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Format = null;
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
            // 
            // txtCode
            // 
            resources.ApplyResources(this.txtCode, "txtCode");
            this.txtCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCode.Format = null;
            this.txtCode.isAllowNegative = false;
            this.txtCode.isAllowSpecialChar = false;
            this.txtCode.isNumbersOnly = false;
            this.txtCode.isNumeric = false;
            this.txtCode.isTouchable = false;
            this.txtCode.Name = "txtCode";
            this.txtCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbCalculationBase
            // 
            resources.ApplyResources(this.cmbCalculationBase, "cmbCalculationBase");
            this.cmbCalculationBase.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCalculationBase.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCalculationBase.DropDownHeight = 300;
            this.cmbCalculationBase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCalculationBase.FormattingEnabled = true;
            this.cmbCalculationBase.Name = "cmbCalculationBase";
            this.cmbCalculationBase.SelectedValueChanged += new System.EventHandler(this.cmbCalculationBase_SelectedValueChanged);
            this.cmbCalculationBase.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbCalculationBase_KeyDown);
            // 
            // lblCalculationBase
            // 
            resources.ApplyResources(this.lblCalculationBase, "lblCalculationBase");
            this.lblCalculationBase.Name = "lblCalculationBase";
            // 
            // lblSlabType
            // 
            resources.ApplyResources(this.lblSlabType, "lblSlabType");
            this.lblSlabType.Name = "lblSlabType";
            // 
            // cmbSlabType
            // 
            resources.ApplyResources(this.cmbSlabType, "cmbSlabType");
            this.cmbSlabType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSlabType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSlabType.DropDownHeight = 300;
            this.cmbSlabType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSlabType.FormattingEnabled = true;
            this.cmbSlabType.Name = "cmbSlabType";
            this.cmbSlabType.SelectedIndexChanged += new System.EventHandler(this.cmbSlabType_SelectedIndexChanged);
            this.cmbSlabType.SelectedValueChanged += new System.EventHandler(this.cmbSlabType_SelectedValueChanged);
            // 
            // pnlSlabView
            // 
            resources.ApplyResources(this.pnlSlabView, "pnlSlabView");
            this.pnlSlabView.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSlabView.Controls.Add(this.pnlFormat);
            this.pnlSlabView.Controls.Add(this.gbIsRangeApplicable);
            this.pnlSlabView.Controls.Add(this.grpInclusive);
            this.pnlSlabView.Controls.Add(this.grpAddLess);
            this.pnlSlabView.Controls.Add(this.cmbCalculationOn);
            this.pnlSlabView.Controls.Add(this.cmbSlabType);
            this.pnlSlabView.Controls.Add(this.cmbCalculationBase);
            this.pnlSlabView.Controls.Add(this.txtCode);
            this.pnlSlabView.Controls.Add(this.txtName);
            this.pnlSlabView.Controls.Add(this.txtValue);
            this.pnlSlabView.Controls.Add(this.txtRangeFrom);
            this.pnlSlabView.Controls.Add(this.cmbValueType);
            this.pnlSlabView.Controls.Add(this.txtRangeTo);
            this.pnlSlabView.Controls.Add(this.dtStartDate);
            this.pnlSlabView.Controls.Add(this.lblMandatory1);
            this.pnlSlabView.Controls.Add(this.lblMandatory2);
            this.pnlSlabView.Controls.Add(this.lblMandatory3);
            this.pnlSlabView.Controls.Add(this.lblMandatory4);
            this.pnlSlabView.Controls.Add(this.lblMandatory5);
            this.pnlSlabView.Controls.Add(this.lblMandatory6);
            this.pnlSlabView.Controls.Add(this.lblMandatory7);
            this.pnlSlabView.Controls.Add(this.lblMandatory8);
            this.pnlSlabView.Controls.Add(this.dtEndDate);
            this.pnlSlabView.Controls.Add(this.lblCalculationOn);
            this.pnlSlabView.Controls.Add(this.lblSlabType);
            this.pnlSlabView.Controls.Add(this.lblCode);
            this.pnlSlabView.Controls.Add(this.lblCalculationBase);
            this.pnlSlabView.Controls.Add(this.lblName);
            this.pnlSlabView.Controls.Add(this.lblRangeFrom);
            this.pnlSlabView.Controls.Add(this.lblValue);
            this.pnlSlabView.Controls.Add(this.lblRangeTo);
            this.pnlSlabView.Controls.Add(this.lblValuType);
            this.pnlSlabView.Controls.Add(this.lblStartDate);
            this.pnlSlabView.Controls.Add(this.lblEndDate);
            this.pnlSlabView.Name = "pnlSlabView";
            // 
            // pnlFormat
            // 
            resources.ApplyResources(this.pnlFormat, "pnlFormat");
            this.pnlFormat.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormat.Controls.Add(this.lblFormula);
            this.pnlFormat.Controls.Add(this.lblFormat);
            this.pnlFormat.Name = "pnlFormat";
            // 
            // lblFormula
            // 
            resources.ApplyResources(this.lblFormula, "lblFormula");
            this.lblFormula.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblFormula.Name = "lblFormula";
            this.lblFormula.RequiredField = false;
            // 
            // lblFormat
            // 
            resources.ApplyResources(this.lblFormat, "lblFormat");
            this.lblFormat.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblFormat.Name = "lblFormat";
            this.lblFormat.RequiredField = false;
            // 
            // gbIsRangeApplicable
            // 
            this.gbIsRangeApplicable.BackColor = System.Drawing.Color.Transparent;
            this.gbIsRangeApplicable.Controls.Add(this.chkRangeApplicable);
            resources.ApplyResources(this.gbIsRangeApplicable, "gbIsRangeApplicable");
            this.gbIsRangeApplicable.Name = "gbIsRangeApplicable";
            this.gbIsRangeApplicable.TabStop = false;
            // 
            // grpInclusive
            // 
            this.grpInclusive.BackColor = System.Drawing.Color.Transparent;
            this.grpInclusive.Controls.Add(this.chkInclusive);
            resources.ApplyResources(this.grpInclusive, "grpInclusive");
            this.grpInclusive.Name = "grpInclusive";
            this.grpInclusive.TabStop = false;
            // 
            // chkInclusive
            // 
            resources.ApplyResources(this.chkInclusive, "chkInclusive");
            this.chkInclusive.Name = "chkInclusive";
            this.chkInclusive.UseVisualStyleBackColor = true;
            // 
            // grpAddLess
            // 
            this.grpAddLess.BackColor = System.Drawing.Color.Transparent;
            this.grpAddLess.Controls.Add(this.radLess);
            this.grpAddLess.Controls.Add(this.radAdd);
            resources.ApplyResources(this.grpAddLess, "grpAddLess");
            this.grpAddLess.Name = "grpAddLess";
            this.grpAddLess.TabStop = false;
            // 
            // radLess
            // 
            resources.ApplyResources(this.radLess, "radLess");
            this.radLess.Name = "radLess";
            this.radLess.UseVisualStyleBackColor = true;
            this.radLess.KeyDown += new System.Windows.Forms.KeyEventHandler(this.radLess_KeyDown);
            // 
            // radAdd
            // 
            resources.ApplyResources(this.radAdd, "radAdd");
            this.radAdd.Checked = true;
            this.radAdd.Name = "radAdd";
            this.radAdd.TabStop = true;
            this.radAdd.UseVisualStyleBackColor = true;
            this.radAdd.KeyDown += new System.Windows.Forms.KeyEventHandler(this.radAdd_KeyDown);
            // 
            // cmbCalculationOn
            // 
            resources.ApplyResources(this.cmbCalculationOn, "cmbCalculationOn");
            this.cmbCalculationOn.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCalculationOn.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCalculationOn.DropDownHeight = 300;
            this.cmbCalculationOn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCalculationOn.FormattingEnabled = true;
            this.cmbCalculationOn.Name = "cmbCalculationOn";
            this.cmbCalculationOn.SelectedValueChanged += new System.EventHandler(this.cmbCalculationOn_SelectedValueChanged);
            this.cmbCalculationOn.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbCalculationOn_KeyDown);
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // lblMandatory4
            // 
            resources.ApplyResources(this.lblMandatory4, "lblMandatory4");
            this.lblMandatory4.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory4.Name = "lblMandatory4";
            // 
            // lblMandatory5
            // 
            resources.ApplyResources(this.lblMandatory5, "lblMandatory5");
            this.lblMandatory5.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory5.Name = "lblMandatory5";
            // 
            // lblMandatory6
            // 
            resources.ApplyResources(this.lblMandatory6, "lblMandatory6");
            this.lblMandatory6.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory6.Name = "lblMandatory6";
            // 
            // lblMandatory7
            // 
            resources.ApplyResources(this.lblMandatory7, "lblMandatory7");
            this.lblMandatory7.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory7.Name = "lblMandatory7";
            // 
            // lblMandatory8
            // 
            resources.ApplyResources(this.lblMandatory8, "lblMandatory8");
            this.lblMandatory8.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory8.Name = "lblMandatory8";
            // 
            // lblCalculationOn
            // 
            resources.ApplyResources(this.lblCalculationOn, "lblCalculationOn");
            this.lblCalculationOn.Name = "lblCalculationOn";
            this.lblCalculationOn.RequiredField = false;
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
            // SlabView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlSlabView);
            this.Name = "SlabView";
            this.NewRecord = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.SlabView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.SlabView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.SlabView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.SlabView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.SlabView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.SlabView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.SlabView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.SlabView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.SlabView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.SlabView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.SlabView_atBeforeSearch);
            this.Controls.SetChildIndex(this.pnlSlabView, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlSlabView.ResumeLayout(false);
            this.pnlSlabView.PerformLayout();
            this.pnlFormat.ResumeLayout(false);
            this.pnlFormat.PerformLayout();
            this.gbIsRangeApplicable.ResumeLayout(false);
            this.gbIsRangeApplicable.PerformLayout();
            this.grpInclusive.ResumeLayout(false);
            this.grpInclusive.PerformLayout();
            this.grpAddLess.ResumeLayout(false);
            this.grpAddLess.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.TextBoxExt txtCode;
        private System.Windows.Forms.Label lblCode;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.CheckBox chkRangeApplicable;
        private atACCFramework.UserControls.TextBoxExt txtRangeFrom;
        private System.Windows.Forms.Label lblRangeFrom;
        private atACCFramework.UserControls.TextBoxExt txtRangeTo;
        private System.Windows.Forms.Label lblRangeTo;
        private System.Windows.Forms.Label lblStartDate;
        private atACCFramework.UserControls.atDateTimePicker dtStartDate;
        private atACCFramework.UserControls.atDateTimePicker dtEndDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.Label lblValuType;
        private atACCFramework.UserControls.ComboBoxExt cmbValueType;
        private System.Windows.Forms.Label lblValue;
        private atACCFramework.UserControls.TextBoxExt txtValue;
        private atACCFramework.UserControls.ComboBoxExt cmbCalculationBase;
        private System.Windows.Forms.Label lblCalculationBase;
        private System.Windows.Forms.Label lblSlabType;
        private atACCFramework.UserControls.ComboBoxExt cmbSlabType;
        private atACCFramework.UserControls.atPanel pnlSlabView;
        private atACCFramework.UserControls.atCheckBox chkInclusive;
        private atACCFramework.UserControls.atLabel lblCalculationOn;
        private atACCFramework.UserControls.ComboBoxExt cmbCalculationOn;
        private atACCFramework.UserControls.atPanel pnlFormat;
        private atACCFramework.UserControls.atLabel lblFormat;
        private atACCFramework.UserControls.atLabel lblFormula;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory4;
        private System.Windows.Forms.Label lblMandatory5;
        private System.Windows.Forms.Label lblMandatory6;
        private System.Windows.Forms.Label lblMandatory7;
        private System.Windows.Forms.Label lblMandatory8;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private atACCFramework.UserControls.atGroupBox gbIsRangeApplicable;
        private atACCFramework.UserControls.atGroupBox grpInclusive;
        private atACCFramework.UserControls.atGroupBox grpAddLess;
        private atACCFramework.UserControls.atRadioButton radLess;
        private atACCFramework.UserControls.atRadioButton radAdd;
    }
}