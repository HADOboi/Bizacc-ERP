namespace atACC.Payroll
{
    partial class WorkShiftView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WorkShiftView));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.dtEndTime = new atACCFramework.UserControls.atDateTimePicker1();
            this.dtStartTime = new atACCFramework.UserControls.atDateTimePicker1();
            this.lblShiftType = new atACCFramework.UserControls.atLabel();
            this.cmbShiftType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblShortName = new atACCFramework.UserControls.atLabel();
            this.txtShortName = new atACCFramework.UserControls.TextBoxExt();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.lblMandatory5 = new System.Windows.Forms.Label();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlMain.SuspendLayout();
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.dtEndTime);
            this.pnlMain.Controls.Add(this.dtStartTime);
            this.pnlMain.Controls.Add(this.lblShiftType);
            this.pnlMain.Controls.Add(this.cmbShiftType);
            this.pnlMain.Controls.Add(this.lblShortName);
            this.pnlMain.Controls.Add(this.txtShortName);
            this.pnlMain.Controls.Add(this.lblStartDate);
            this.pnlMain.Controls.Add(this.txtName);
            this.pnlMain.Controls.Add(this.lblEndDate);
            this.pnlMain.Controls.Add(this.lblName);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblMandatory4);
            this.pnlMain.Controls.Add(this.lblMandatory5);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // dtEndTime
            // 
            resources.ApplyResources(this.dtEndTime, "dtEndTime");
            this.dtEndTime.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtEndTime, resources.GetString("dtEndTime.Error"));
            this.dtEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.errProvider.SetIconAlignment(this.dtEndTime, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtEndTime.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtEndTime, ((int)(resources.GetObject("dtEndTime.IconPadding"))));
            this.dtEndTime.Name = "dtEndTime";
            this.dtEndTime.ShowUpDown = true;
            this.dtEndTime.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtEndDate_KeyDown);
            // 
            // dtStartTime
            // 
            resources.ApplyResources(this.dtStartTime, "dtStartTime");
            this.dtStartTime.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtStartTime, resources.GetString("dtStartTime.Error"));
            this.dtStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.errProvider.SetIconAlignment(this.dtStartTime, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtStartTime.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtStartTime, ((int)(resources.GetObject("dtStartTime.IconPadding"))));
            this.dtStartTime.Name = "dtStartTime";
            this.dtStartTime.ShowUpDown = true;
            // 
            // lblShiftType
            // 
            resources.ApplyResources(this.lblShiftType, "lblShiftType");
            this.errProvider.SetError(this.lblShiftType, resources.GetString("lblShiftType.Error"));
            this.errProvider.SetIconAlignment(this.lblShiftType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblShiftType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblShiftType, ((int)(resources.GetObject("lblShiftType.IconPadding"))));
            this.lblShiftType.Name = "lblShiftType";
            this.lblShiftType.RequiredField = false;
            // 
            // cmbShiftType
            // 
            resources.ApplyResources(this.cmbShiftType, "cmbShiftType");
            this.cmbShiftType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbShiftType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbShiftType.DropDownHeight = 300;
            this.cmbShiftType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbShiftType, resources.GetString("cmbShiftType.Error"));
            this.cmbShiftType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbShiftType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbShiftType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbShiftType, ((int)(resources.GetObject("cmbShiftType.IconPadding"))));
            this.cmbShiftType.Name = "cmbShiftType";
            // 
            // lblShortName
            // 
            resources.ApplyResources(this.lblShortName, "lblShortName");
            this.errProvider.SetError(this.lblShortName, resources.GetString("lblShortName.Error"));
            this.errProvider.SetIconAlignment(this.lblShortName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblShortName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblShortName, ((int)(resources.GetObject("lblShortName.IconPadding"))));
            this.lblShortName.Name = "lblShortName";
            this.lblShortName.RequiredField = false;
            // 
            // txtShortName
            // 
            resources.ApplyResources(this.txtShortName, "txtShortName");
            this.txtShortName.BackColor = System.Drawing.SystemColors.Window;
            this.txtShortName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtShortName, resources.GetString("txtShortName.Error"));
            this.txtShortName.Format = null;
            this.errProvider.SetIconAlignment(this.txtShortName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtShortName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtShortName, ((int)(resources.GetObject("txtShortName.IconPadding"))));
            this.txtShortName.isAllowNegative = false;
            this.txtShortName.isAllowSpecialChar = false;
            this.txtShortName.isNumbersOnly = false;
            this.txtShortName.isNumeric = false;
            this.txtShortName.isTouchable = false;
            this.txtShortName.Name = "txtShortName";
            this.txtShortName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblStartDate
            // 
            resources.ApplyResources(this.lblStartDate, "lblStartDate");
            this.errProvider.SetError(this.lblStartDate, resources.GetString("lblStartDate.Error"));
            this.errProvider.SetIconAlignment(this.lblStartDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStartDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblStartDate, ((int)(resources.GetObject("lblStartDate.IconPadding"))));
            this.lblStartDate.Name = "lblStartDate";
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
            // lblEndDate
            // 
            resources.ApplyResources(this.lblEndDate, "lblEndDate");
            this.errProvider.SetError(this.lblEndDate, resources.GetString("lblEndDate.Error"));
            this.errProvider.SetIconAlignment(this.lblEndDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEndDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEndDate, ((int)(resources.GetObject("lblEndDate.IconPadding"))));
            this.lblEndDate.Name = "lblEndDate";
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
            // lblMandatory4
            // 
            resources.ApplyResources(this.lblMandatory4, "lblMandatory4");
            this.errProvider.SetError(this.lblMandatory4, resources.GetString("lblMandatory4.Error"));
            this.lblMandatory4.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory4, ((int)(resources.GetObject("lblMandatory4.IconPadding"))));
            this.lblMandatory4.Name = "lblMandatory4";
            // 
            // lblMandatory5
            // 
            resources.ApplyResources(this.lblMandatory5, "lblMandatory5");
            this.errProvider.SetError(this.lblMandatory5, resources.GetString("lblMandatory5.Error"));
            this.lblMandatory5.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory5, ((int)(resources.GetObject("lblMandatory5.IconPadding"))));
            this.lblMandatory5.Name = "lblMandatory5";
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
            // WorkShiftView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "WorkShiftView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.WorkShiftView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.WorkShiftView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.WorkShiftView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.WorkShiftView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.WorkShiftView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.WorkShiftView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.WorkShiftView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.WorkShiftView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.WorkShiftView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.WorkShiftView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.WorkShiftView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private System.Windows.Forms.Label lblMandatory1;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private atACCFramework.UserControls.atLabel lblShortName;
        private atACCFramework.UserControls.TextBoxExt txtShortName;
        private atACCFramework.UserControls.ComboBoxExt cmbShiftType;
        private atACCFramework.UserControls.atLabel lblShiftType;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.Label lblMandatory4;
        private System.Windows.Forms.Label lblMandatory5;
        private System.Windows.Forms.Label lblMandatory3;
        private atACCFramework.UserControls.atDateTimePicker1 dtStartTime;
        private atACCFramework.UserControls.atDateTimePicker1 dtEndTime;
    }
}