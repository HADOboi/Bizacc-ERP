namespace atACC.ADM.Masters
{
    partial class PeriodRangeView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PeriodRangeView));
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.dtStartDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.dtEndDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.lblEndDate = new atACCFramework.UserControls.atLabel();
            this.lblStartDate = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel2.SuspendLayout();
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
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Controls.Add(this.txtName);
            this.panel2.Controls.Add(this.dtStartDate);
            this.panel2.Controls.Add(this.lblMandatory1);
            this.panel2.Controls.Add(this.lblMandatory2);
            this.panel2.Controls.Add(this.lblMandatory3);
            this.panel2.Controls.Add(this.dtEndDate);
            this.panel2.Controls.Add(this.lblName);
            this.panel2.Controls.Add(this.lblEndDate);
            this.panel2.Controls.Add(this.lblStartDate);
            this.errProvider.SetError(this.panel2, resources.GetString("panel2.Error"));
            this.errProvider.SetIconAlignment(this.panel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel2, ((int)(resources.GetObject("panel2.IconPadding"))));
            this.panel2.Name = "panel2";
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
            this.txtName.isNumeric = false;
            this.txtName.isTouchable = false;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            this.dtStartDate.DisbaleDateTimeFormat = true;
            this.errProvider.SetError(this.dtStartDate, resources.GetString("dtStartDate.Error"));
            this.dtStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtStartDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtStartDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtStartDate, ((int)(resources.GetObject("dtStartDate.IconPadding"))));
            this.dtStartDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtStartDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtStartDate.Name = "dtStartDate";
            this.dtStartDate.Value = new System.DateTime(2019, 5, 18, 12, 49, 16, 211);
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
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.errProvider.SetError(this.lblMandatory3, resources.GetString("lblMandatory3.Error"));
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory3, ((int)(resources.GetObject("lblMandatory3.IconPadding"))));
            this.lblMandatory3.Name = "lblMandatory3";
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
            this.dtEndDate.DisbaleDateTimeFormat = true;
            this.errProvider.SetError(this.dtEndDate, resources.GetString("dtEndDate.Error"));
            this.dtEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtEndDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtEndDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtEndDate, ((int)(resources.GetObject("dtEndDate.IconPadding"))));
            this.dtEndDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtEndDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtEndDate.Name = "dtEndDate";
            this.dtEndDate.Value = new System.DateTime(2019, 5, 18, 12, 49, 16, 211);
            this.dtEndDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtEndDate_KeyDown);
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
            // PeriodRangeView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.panel2);
            this.Name = "PeriodRangeView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.PeriodRangeView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.PeriodRangeView_atInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.PeriodRangeView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.PeriodRangeView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.PeriodRangeView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.PeriodRangeView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.PeriodRangeView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.PeriodRangeView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.PeriodRangeView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.PeriodRangeView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.atLabel lblEndDate;
        private atACCFramework.UserControls.atLabel lblStartDate;
        private atACCFramework.UserControls.atDateTimePicker dtEndDate;
        private atACCFramework.UserControls.atDateTimePicker dtStartDate;
        private System.Windows.Forms.Label lblMandatory1;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory3;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
    }
}