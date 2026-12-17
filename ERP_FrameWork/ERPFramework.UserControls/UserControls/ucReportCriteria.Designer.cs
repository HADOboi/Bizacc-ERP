namespace atACCFramework.UserControls
{
    partial class ucReportCriteria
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucReportCriteria));
            this.atGroupBox1 = new atACCFramework.UserControls.atGroupBox();
            this.btnAll = new System.Windows.Forms.Button();
            this.btnYear = new System.Windows.Forms.Button();
            this.btnWeek = new System.Windows.Forms.Button();
            this.btnMonth = new System.Windows.Forms.Button();
            this.btnToDay = new System.Windows.Forms.Button();
            this.chkTime = new System.Windows.Forms.CheckBox();
            this.dtFrom = new atACCFramework.UserControls.atDateTimePicker();
            this.btnFY = new System.Windows.Forms.Button();
            this.dtTo = new atACCFramework.UserControls.atDateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.atGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // atGroupBox1
            // 
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.btnAll);
            this.atGroupBox1.Controls.Add(this.btnYear);
            this.atGroupBox1.Controls.Add(this.btnWeek);
            this.atGroupBox1.Controls.Add(this.btnMonth);
            this.atGroupBox1.Controls.Add(this.btnToDay);
            this.atGroupBox1.Controls.Add(this.chkTime);
            this.atGroupBox1.Controls.Add(this.dtFrom);
            this.atGroupBox1.Controls.Add(this.btnFY);
            this.atGroupBox1.Controls.Add(this.dtTo);
            this.atGroupBox1.Controls.Add(this.label2);
            resources.ApplyResources(this.atGroupBox1, "atGroupBox1");
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.TabStop = false;
            // 
            // btnAll
            // 
            this.btnAll.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnAll.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnAll.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnAll, "btnAll");
            this.btnAll.Name = "btnAll";
            this.btnAll.UseVisualStyleBackColor = true;
            this.btnAll.Click += new System.EventHandler(this.btnAll_Click);
            // 
            // btnYear
            // 
            this.btnYear.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnYear.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnYear.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnYear, "btnYear");
            this.btnYear.Name = "btnYear";
            this.btnYear.UseVisualStyleBackColor = true;
            this.btnYear.Click += new System.EventHandler(this.btnYear_Click);
            // 
            // btnWeek
            // 
            this.btnWeek.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnWeek.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnWeek.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnWeek, "btnWeek");
            this.btnWeek.Name = "btnWeek";
            this.btnWeek.UseVisualStyleBackColor = false;
            this.btnWeek.Click += new System.EventHandler(this.btnWeek_Click);
            // 
            // btnMonth
            // 
            this.btnMonth.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnMonth.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnMonth.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnMonth, "btnMonth");
            this.btnMonth.Name = "btnMonth";
            this.btnMonth.UseVisualStyleBackColor = true;
            this.btnMonth.Click += new System.EventHandler(this.btnMonth_Click);
            // 
            // btnToDay
            // 
            this.btnToDay.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnToDay.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnToDay.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnToDay, "btnToDay");
            this.btnToDay.ForeColor = System.Drawing.SystemColors.Highlight;
            this.btnToDay.Name = "btnToDay";
            this.btnToDay.UseVisualStyleBackColor = false;
            this.btnToDay.Click += new System.EventHandler(this.btnToDay_Click);
            // 
            // chkTime
            // 
            resources.ApplyResources(this.chkTime, "chkTime");
            this.chkTime.Name = "chkTime";
            this.chkTime.UseVisualStyleBackColor = true;
            this.chkTime.CheckedChanged += new System.EventHandler(this.chkTime_CheckedChanged);
            // 
            // dtFrom
            // 
            this.dtFrom.BackColor = System.Drawing.Color.Transparent;
            this.dtFrom.CalendarFont = new System.Drawing.Font("Open Sans", 8.25F);
            this.dtFrom.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtFrom.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtFrom.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtFrom.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtFrom.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtFrom.Checked = true;
            resources.ApplyResources(this.dtFrom, "dtFrom");
            this.dtFrom.DisableCheckingFinancialPeriod = false;
            this.dtFrom.DisbaleDateTimeFormat = false;
            this.dtFrom.DisbaleShortDateTimeFormat = false;
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Value = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            // 
            // btnFY
            // 
            this.btnFY.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnFY.FlatAppearance.CheckedBackColor = System.Drawing.Color.Transparent;
            this.btnFY.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.btnFY, "btnFY");
            this.btnFY.Name = "btnFY";
            this.btnFY.UseVisualStyleBackColor = true;
            this.btnFY.Click += new System.EventHandler(this.btnFY_Click);
            // 
            // dtTo
            // 
            this.dtTo.BackColor = System.Drawing.Color.Transparent;
            this.dtTo.CalendarFont = new System.Drawing.Font("Open Sans", 8.25F);
            this.dtTo.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtTo.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtTo.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtTo.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtTo.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtTo.Checked = true;
            resources.ApplyResources(this.dtTo, "dtTo");
            this.dtTo.DisableCheckingFinancialPeriod = false;
            this.dtTo.DisbaleDateTimeFormat = false;
            this.dtTo.DisbaleShortDateTimeFormat = false;
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtTo.Name = "dtTo";
            this.dtTo.Value = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // ucReportCriteria
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.atGroupBox1);
            this.Name = "ucReportCriteria";
            this.atGroupBox1.ResumeLayout(false);
            this.atGroupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atDateTimePicker dtFrom;
        private atDateTimePicker  dtTo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnToDay;
        private System.Windows.Forms.Button btnWeek;
        private System.Windows.Forms.Button btnMonth;
        private System.Windows.Forms.Button btnYear;
        private System.Windows.Forms.Button btnFY;
        private System.Windows.Forms.CheckBox chkTime;
		private atGroupBox atGroupBox1;
        private System.Windows.Forms.Button btnAll;
    }
}
