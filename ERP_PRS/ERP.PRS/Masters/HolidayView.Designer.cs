namespace atACC.Payroll
{
    partial class HolidayView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HolidayView));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.chkRepeatWeekly = new atACCFramework.UserControls.atCheckBox();
            this.gpbAssignedTo = new atACCFramework.UserControls.atGroupBox();
            this.trwAssignedTo = new atACCFramework.UserControls.atTreeView();
            this.cmbAssignedTo = new atACCFramework.UserControls.ComboBoxExt();
            this.atAssignedTo = new atACCFramework.UserControls.atLabel();
            this.dtStartDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.dtEndDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblEndDate = new atACCFramework.UserControls.atLabel();
            this.lblStartDate = new atACCFramework.UserControls.atLabel();
            this.cmbHolidayType = new atACCFramework.UserControls.ComboBoxExt();
            this.txtHolidayName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblHolidayType = new atACCFramework.UserControls.atLabel();
            this.lblHolidayName = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.gpbAssignedTo.SuspendLayout();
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.chkRepeatWeekly);
            this.pnlMain.Controls.Add(this.gpbAssignedTo);
            this.pnlMain.Controls.Add(this.cmbAssignedTo);
            this.pnlMain.Controls.Add(this.atAssignedTo);
            this.pnlMain.Controls.Add(this.dtStartDate);
            this.pnlMain.Controls.Add(this.lblMandatory2);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Controls.Add(this.dtEndDate);
            this.pnlMain.Controls.Add(this.lblEndDate);
            this.pnlMain.Controls.Add(this.lblStartDate);
            this.pnlMain.Controls.Add(this.cmbHolidayType);
            this.pnlMain.Controls.Add(this.txtHolidayName);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblHolidayType);
            this.pnlMain.Controls.Add(this.lblHolidayName);
            this.pnlMain.Name = "pnlMain";
            // 
            // chkRepeatWeekly
            // 
            resources.ApplyResources(this.chkRepeatWeekly, "chkRepeatWeekly");
            this.chkRepeatWeekly.Name = "chkRepeatWeekly";
            this.chkRepeatWeekly.UseVisualStyleBackColor = true;
            // 
            // gpbAssignedTo
            // 
            resources.ApplyResources(this.gpbAssignedTo, "gpbAssignedTo");
            this.gpbAssignedTo.BackColor = System.Drawing.Color.Transparent;
            this.gpbAssignedTo.Controls.Add(this.trwAssignedTo);
            this.gpbAssignedTo.Name = "gpbAssignedTo";
            this.gpbAssignedTo.TabStop = false;
            // 
            // trwAssignedTo
            // 
            resources.ApplyResources(this.trwAssignedTo, "trwAssignedTo");
            this.trwAssignedTo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.trwAssignedTo.CheckBoxes = true;
            this.trwAssignedTo.Name = "trwAssignedTo";
            this.trwAssignedTo.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.TrwAssignedTo_AfterCheck);
            // 
            // cmbAssignedTo
            // 
            this.cmbAssignedTo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAssignedTo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAssignedTo.DropDownHeight = 300;
            this.cmbAssignedTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbAssignedTo, "cmbAssignedTo");
            this.cmbAssignedTo.FormattingEnabled = true;
            this.cmbAssignedTo.Name = "cmbAssignedTo";
            this.cmbAssignedTo.SelectedIndexChanged += new System.EventHandler(this.CmbAssignedTo_SelectedIndexChanged);
            this.cmbAssignedTo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbAssignedTo_KeyDown);
            // 
            // atAssignedTo
            // 
            resources.ApplyResources(this.atAssignedTo, "atAssignedTo");
            this.atAssignedTo.Name = "atAssignedTo";
            this.atAssignedTo.RequiredField = false;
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
            this.dtStartDate.DisbaleDateTimeFormat = true;
            this.dtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtStartDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtStartDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtStartDate.Name = "dtStartDate";
            this.dtStartDate.Value = new System.DateTime(2019, 5, 18, 12, 49, 16, 211);
            this.dtStartDate.ValueChanged += new System.EventHandler(this.dtStartDate_ValueChanged);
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
            this.dtEndDate.DisbaleDateTimeFormat = true;
            this.dtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtEndDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtEndDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtEndDate.Name = "dtEndDate";
            this.dtEndDate.Value = new System.DateTime(2019, 5, 18, 12, 49, 16, 211);
            this.dtEndDate.ValueChanged += new System.EventHandler(this.dtEndDate_ValueChanged);
            // 
            // lblEndDate
            // 
            resources.ApplyResources(this.lblEndDate, "lblEndDate");
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.RequiredField = false;
            // 
            // lblStartDate
            // 
            resources.ApplyResources(this.lblStartDate, "lblStartDate");
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.RequiredField = false;
            // 
            // cmbHolidayType
            // 
            this.cmbHolidayType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbHolidayType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbHolidayType.DropDownHeight = 300;
            this.cmbHolidayType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbHolidayType, "cmbHolidayType");
            this.cmbHolidayType.FormattingEnabled = true;
            this.cmbHolidayType.Name = "cmbHolidayType";
            this.cmbHolidayType.SelectedIndexChanged += new System.EventHandler(this.cmbHolidayType_SelectedIndexChanged);
            // 
            // txtHolidayName
            // 
            this.txtHolidayName.BackColor = System.Drawing.SystemColors.Window;
            this.txtHolidayName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtHolidayName, "txtHolidayName");
            this.txtHolidayName.Format = null;
            this.txtHolidayName.isAllowNegative = false;
            this.txtHolidayName.isAllowSpecialChar = false;
            this.txtHolidayName.isNumbersOnly = false;
            this.txtHolidayName.isNumeric = false;
            this.txtHolidayName.isTouchable = false;
            this.txtHolidayName.Name = "txtHolidayName";
            this.txtHolidayName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblHolidayType
            // 
            resources.ApplyResources(this.lblHolidayType, "lblHolidayType");
            this.lblHolidayType.Name = "lblHolidayType";
            this.lblHolidayType.RequiredField = false;
            // 
            // lblHolidayName
            // 
            resources.ApplyResources(this.lblHolidayName, "lblHolidayName");
            this.lblHolidayName.Name = "lblHolidayName";
            this.lblHolidayName.RequiredField = false;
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
            // HolidayView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "HolidayView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.HolidayView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.HolidayView_atInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.HolidayView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.HolidayView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.HolidayView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.HolidayView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.HolidayView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.HolidayView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.HolidayView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.HolidayView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.gpbAssignedTo.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.ComboBoxExt cmbAssignedTo;
        private atACCFramework.UserControls.atLabel atAssignedTo;
        private atACCFramework.UserControls.atDateTimePicker dtStartDate;
        private atACCFramework.UserControls.atDateTimePicker dtEndDate;
        private atACCFramework.UserControls.atLabel lblEndDate;
        private atACCFramework.UserControls.atLabel lblStartDate;
        private atACCFramework.UserControls.ComboBoxExt cmbHolidayType;
        private atACCFramework.UserControls.TextBoxExt txtHolidayName;
        private atACCFramework.UserControls.atLabel lblHolidayType;
        private atACCFramework.UserControls.atLabel lblHolidayName;
        private atACCFramework.UserControls.atGroupBox gpbAssignedTo;
        public atACCFramework.UserControls.atTreeView trwAssignedTo;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory1;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private atACCFramework.UserControls.atCheckBox chkRepeatWeekly;
    }
}