namespace atACC.Payroll
{
    partial class SalaryPeriodView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalaryPeriodView));
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            this.pnlCommon = new atACCFramework.UserControls.atPanel();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.lblWorkingDays = new atACCFramework.UserControls.atLabel();
            this.lblEndDate = new atACCFramework.UserControls.atLabel();
            this.lblStartDate = new atACCFramework.UserControls.atLabel();
            this.lblYear = new atACCFramework.UserControls.atLabel();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.txtWorkingDays = new atACCFramework.UserControls.TextBoxExt();
            this.dtEndDate = new atACCFramework.UserControls.atDateTimePicker();
            this.dtStartDate = new atACCFramework.UserControls.atDateTimePicker();
            this.dtYear = new atACCFramework.UserControls.atDateTimePicker1();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlCommon.SuspendLayout();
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
            // pnlCommon
            // 
            resources.ApplyResources(this.pnlCommon, "pnlCommon");
            this.pnlCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon.Controls.Add(this.lblRemarks);
            this.pnlCommon.Controls.Add(this.lblWorkingDays);
            this.pnlCommon.Controls.Add(this.lblEndDate);
            this.pnlCommon.Controls.Add(this.lblStartDate);
            this.pnlCommon.Controls.Add(this.lblYear);
            this.pnlCommon.Controls.Add(this.txtRemarks);
            this.pnlCommon.Controls.Add(this.txtWorkingDays);
            this.pnlCommon.Controls.Add(this.dtEndDate);
            this.pnlCommon.Controls.Add(this.dtStartDate);
            this.pnlCommon.Controls.Add(this.dtYear);
            this.pnlCommon.Controls.Add(this.txtName);
            this.pnlCommon.Controls.Add(this.lblName);
            this.pnlCommon.Controls.Add(this.lblMandatory1);
            this.pnlCommon.Controls.Add(this.lblMandatory2);
            this.pnlCommon.Controls.Add(this.label1);
            this.pnlCommon.Controls.Add(this.label2);
            this.pnlCommon.Controls.Add(this.label3);
            this.errProvider.SetError(this.pnlCommon, resources.GetString("pnlCommon.Error"));
            this.errProvider.SetIconAlignment(this.pnlCommon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlCommon.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlCommon, ((int)(resources.GetObject("pnlCommon.IconPadding"))));
            this.pnlCommon.Name = "pnlCommon";
            // 
            // lblRemarks
            // 
            resources.ApplyResources(this.lblRemarks, "lblRemarks");
            this.errProvider.SetError(this.lblRemarks, resources.GetString("lblRemarks.Error"));
            this.errProvider.SetIconAlignment(this.lblRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRemarks.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRemarks, ((int)(resources.GetObject("lblRemarks.IconPadding"))));
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
            // 
            // lblWorkingDays
            // 
            resources.ApplyResources(this.lblWorkingDays, "lblWorkingDays");
            this.errProvider.SetError(this.lblWorkingDays, resources.GetString("lblWorkingDays.Error"));
            this.errProvider.SetIconAlignment(this.lblWorkingDays, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblWorkingDays.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblWorkingDays, ((int)(resources.GetObject("lblWorkingDays.IconPadding"))));
            this.lblWorkingDays.Name = "lblWorkingDays";
            this.lblWorkingDays.RequiredField = false;
            // 
            // lblEndDate
            // 
            resources.ApplyResources(this.lblEndDate, "lblEndDate");
            this.errProvider.SetError(this.lblEndDate, resources.GetString("lblEndDate.Error"));
            this.errProvider.SetIconAlignment(this.lblEndDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEndDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEndDate, ((int)(resources.GetObject("lblEndDate.IconPadding"))));
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.RequiredField = false;
            // 
            // lblStartDate
            // 
            resources.ApplyResources(this.lblStartDate, "lblStartDate");
            this.errProvider.SetError(this.lblStartDate, resources.GetString("lblStartDate.Error"));
            this.errProvider.SetIconAlignment(this.lblStartDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStartDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblStartDate, ((int)(resources.GetObject("lblStartDate.IconPadding"))));
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.RequiredField = false;
            // 
            // lblYear
            // 
            resources.ApplyResources(this.lblYear, "lblYear");
            this.errProvider.SetError(this.lblYear, resources.GetString("lblYear.Error"));
            this.errProvider.SetIconAlignment(this.lblYear, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblYear.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblYear, ((int)(resources.GetObject("lblYear.IconPadding"))));
            this.lblYear.Name = "lblYear";
            this.lblYear.RequiredField = false;
            // 
            // txtRemarks
            // 
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtRemarks, resources.GetString("txtRemarks.Error"));
            this.txtRemarks.Format = null;
            this.errProvider.SetIconAlignment(this.txtRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtRemarks.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtRemarks, ((int)(resources.GetObject("txtRemarks.IconPadding"))));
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
            this.txtRemarks.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRemarks_KeyDown);
            // 
            // txtWorkingDays
            // 
            resources.ApplyResources(this.txtWorkingDays, "txtWorkingDays");
            this.txtWorkingDays.BackColor = System.Drawing.SystemColors.Window;
            this.txtWorkingDays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtWorkingDays, resources.GetString("txtWorkingDays.Error"));
            this.txtWorkingDays.Format = "";
            this.errProvider.SetIconAlignment(this.txtWorkingDays, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtWorkingDays.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtWorkingDays, ((int)(resources.GetObject("txtWorkingDays.IconPadding"))));
            this.txtWorkingDays.isAllowNegative = false;
            this.txtWorkingDays.isAllowSpecialChar = false;
            this.txtWorkingDays.isNumbersOnly = false;
            this.txtWorkingDays.isNumeric = true;
            this.txtWorkingDays.isTouchable = false;
            this.txtWorkingDays.Name = "txtWorkingDays";
            this.txtWorkingDays.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // dtEndDate
            // 
            resources.ApplyResources(this.dtEndDate, "dtEndDate");
            this.dtEndDate.BackColor = System.Drawing.Color.Transparent;
            this.dtEndDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtEndDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtEndDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtEndDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtEndDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtEndDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtEndDate.Checked = true;
            this.dtEndDate.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtEndDate, resources.GetString("dtEndDate.Error"));
            this.dtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtEndDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtEndDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtEndDate, ((int)(resources.GetObject("dtEndDate.IconPadding"))));
            this.dtEndDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtEndDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtEndDate.Name = "dtEndDate";
            this.dtEndDate.Value = new System.DateTime(2020, 10, 12, 11, 55, 59, 85);
            // 
            // dtStartDate
            // 
            resources.ApplyResources(this.dtStartDate, "dtStartDate");
            this.dtStartDate.BackColor = System.Drawing.Color.Transparent;
            this.dtStartDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtStartDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtStartDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtStartDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtStartDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtStartDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtStartDate.Checked = true;
            this.dtStartDate.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtStartDate, resources.GetString("dtStartDate.Error"));
            this.dtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtStartDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtStartDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtStartDate, ((int)(resources.GetObject("dtStartDate.IconPadding"))));
            this.dtStartDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtStartDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtStartDate.Name = "dtStartDate";
            this.dtStartDate.Value = new System.DateTime(2020, 10, 12, 11, 55, 59, 85);
            // 
            // dtYear
            // 
            resources.ApplyResources(this.dtYear, "dtYear");
            this.dtYear.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtYear, resources.GetString("dtYear.Error"));
            this.dtYear.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.errProvider.SetIconAlignment(this.dtYear, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtYear.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtYear, ((int)(resources.GetObject("dtYear.IconPadding"))));
            this.dtYear.Name = "dtYear";
            this.dtYear.ValueChanged += new System.EventHandler(this.dtYear_ValueChanged);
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
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.errProvider.SetError(this.lblName, resources.GetString("lblName.Error"));
            this.errProvider.SetIconAlignment(this.lblName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblName, ((int)(resources.GetObject("lblName.IconPadding"))));
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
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
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.errProvider.SetError(this.lblMandatory2, resources.GetString("lblMandatory2.Error"));
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory2, ((int)(resources.GetObject("lblMandatory2.IconPadding"))));
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errProvider.SetError(this.label1, resources.GetString("label1.Error"));
            this.label1.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.errProvider.SetError(this.label2, resources.GetString("label2.Error"));
            this.label2.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.label2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label2, ((int)(resources.GetObject("label2.IconPadding"))));
            this.label2.Name = "label2";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.errProvider.SetError(this.label3, resources.GetString("label3.Error"));
            this.label3.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.label3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label3, ((int)(resources.GetObject("label3.IconPadding"))));
            this.label3.Name = "label3";
            // 
            // SalaryPeriodView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCommon);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "SalaryPeriodView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.SalaryPeriodView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.SalaryPeriodView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.SalaryPeriodView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.SalaryPeriodView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.SalaryPeriodView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.SalaryPeriodView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.SalaryPeriodView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.SalaryPeriodView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.SalaryPeriodView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.SalaryPeriodView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.SalaryPeriodView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlCommon, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlCommon.ResumeLayout(false);
            this.pnlCommon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlCommon;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.atLabel lblName;
        private System.Windows.Forms.Label lblMandatory1;
        private atACCFramework.UserControls.atDateTimePicker1 dtYear;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.TextBoxExt txtWorkingDays;
        private atACCFramework.UserControls.atDateTimePicker dtEndDate;
        private atACCFramework.UserControls.atDateTimePicker dtStartDate;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.atLabel lblWorkingDays;
        private atACCFramework.UserControls.atLabel lblEndDate;
        private atACCFramework.UserControls.atLabel lblStartDate;
        private atACCFramework.UserControls.atLabel lblYear;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}