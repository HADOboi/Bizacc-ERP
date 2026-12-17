namespace atACC.CRM.Tasks
{
    partial class frmReminder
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReminder));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblCancelStatus = new System.Windows.Forms.Label();
            this.btnAssignedTo = new atACCFramework.UserControls.atButton();
            this.btnCreateRegisteredBy = new atACCFramework.UserControls.atButton();
            this.cmbReportTo = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbRegisteredBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblReportTo = new atACCFramework.UserControls.atLabel();
            this.lblRegisteredBy = new atACCFramework.UserControls.atLabel();
            this.label2 = new System.Windows.Forms.Label();
            this.dtReminderDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.radInactive = new atACCFramework.UserControls.atRadioButton();
            this.radActive = new atACCFramework.UserControls.atRadioButton();
            this.dtReminderTime = new atACCFramework.UserControls.atDateTimePicker1();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.txtMessage = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblMandatory4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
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
            this.pnlMain.Controls.Add(this.lblCancelStatus);
            this.pnlMain.Controls.Add(this.btnAssignedTo);
            this.pnlMain.Controls.Add(this.btnCreateRegisteredBy);
            this.pnlMain.Controls.Add(this.cmbReportTo);
            this.pnlMain.Controls.Add(this.cmbRegisteredBy);
            this.pnlMain.Controls.Add(this.lblReportTo);
            this.pnlMain.Controls.Add(this.lblRegisteredBy);
            this.pnlMain.Controls.Add(this.label2);
            this.pnlMain.Controls.Add(this.dtReminderDate);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.radInactive);
            this.pnlMain.Controls.Add(this.radActive);
            this.pnlMain.Controls.Add(this.dtReminderTime);
            this.pnlMain.Controls.Add(this.atLabel2);
            this.pnlMain.Controls.Add(this.atLabel1);
            this.pnlMain.Controls.Add(this.txtMessage);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Controls.Add(this.lblMandatory4);
            this.pnlMain.Controls.Add(this.label1);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // lblCancelStatus
            // 
            resources.ApplyResources(this.lblCancelStatus, "lblCancelStatus");
            this.lblCancelStatus.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.lblCancelStatus, resources.GetString("lblCancelStatus.Error"));
            this.lblCancelStatus.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblCancelStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCancelStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCancelStatus, ((int)(resources.GetObject("lblCancelStatus.IconPadding"))));
            this.lblCancelStatus.Name = "lblCancelStatus";
            // 
            // btnAssignedTo
            // 
            resources.ApplyResources(this.btnAssignedTo, "btnAssignedTo");
            this.btnAssignedTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnAssignedTo, resources.GetString("btnAssignedTo.Error"));
            this.btnAssignedTo.FlatAppearance.BorderSize = 0;
            this.btnAssignedTo.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnAssignedTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnAssignedTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnAssignedTo, ((int)(resources.GetObject("btnAssignedTo.IconPadding"))));
            this.btnAssignedTo.Name = "btnAssignedTo";
            this.btnAssignedTo.TabStop = false;
            this.btnAssignedTo.Tag = "";
            this.btnAssignedTo.UseVisualStyleBackColor = false;
            this.btnAssignedTo.Click += new System.EventHandler(this.btnAssignedTo_Click);
            // 
            // btnCreateRegisteredBy
            // 
            resources.ApplyResources(this.btnCreateRegisteredBy, "btnCreateRegisteredBy");
            this.btnCreateRegisteredBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnCreateRegisteredBy, resources.GetString("btnCreateRegisteredBy.Error"));
            this.btnCreateRegisteredBy.FlatAppearance.BorderSize = 0;
            this.btnCreateRegisteredBy.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnCreateRegisteredBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnCreateRegisteredBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnCreateRegisteredBy, ((int)(resources.GetObject("btnCreateRegisteredBy.IconPadding"))));
            this.btnCreateRegisteredBy.Name = "btnCreateRegisteredBy";
            this.btnCreateRegisteredBy.TabStop = false;
            this.btnCreateRegisteredBy.Tag = "";
            this.btnCreateRegisteredBy.UseVisualStyleBackColor = false;
            this.btnCreateRegisteredBy.Click += new System.EventHandler(this.btnCreateRegisteredBy_Click);
            // 
            // cmbReportTo
            // 
            resources.ApplyResources(this.cmbReportTo, "cmbReportTo");
            this.cmbReportTo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbReportTo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbReportTo.DropDownHeight = 300;
            this.cmbReportTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbReportTo, resources.GetString("cmbReportTo.Error"));
            this.cmbReportTo.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbReportTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbReportTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbReportTo, ((int)(resources.GetObject("cmbReportTo.IconPadding"))));
            this.cmbReportTo.Name = "cmbReportTo";
            // 
            // cmbRegisteredBy
            // 
            resources.ApplyResources(this.cmbRegisteredBy, "cmbRegisteredBy");
            this.cmbRegisteredBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRegisteredBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRegisteredBy.DropDownHeight = 300;
            this.cmbRegisteredBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbRegisteredBy, resources.GetString("cmbRegisteredBy.Error"));
            this.cmbRegisteredBy.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbRegisteredBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbRegisteredBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbRegisteredBy, ((int)(resources.GetObject("cmbRegisteredBy.IconPadding"))));
            this.cmbRegisteredBy.Name = "cmbRegisteredBy";
            // 
            // lblReportTo
            // 
            resources.ApplyResources(this.lblReportTo, "lblReportTo");
            this.errProvider.SetError(this.lblReportTo, resources.GetString("lblReportTo.Error"));
            this.errProvider.SetIconAlignment(this.lblReportTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblReportTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblReportTo, ((int)(resources.GetObject("lblReportTo.IconPadding"))));
            this.lblReportTo.Name = "lblReportTo";
            this.lblReportTo.RequiredField = false;
            // 
            // lblRegisteredBy
            // 
            resources.ApplyResources(this.lblRegisteredBy, "lblRegisteredBy");
            this.errProvider.SetError(this.lblRegisteredBy, resources.GetString("lblRegisteredBy.Error"));
            this.errProvider.SetIconAlignment(this.lblRegisteredBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRegisteredBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRegisteredBy, ((int)(resources.GetObject("lblRegisteredBy.IconPadding"))));
            this.lblRegisteredBy.Name = "lblRegisteredBy";
            this.lblRegisteredBy.RequiredField = false;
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
            // dtReminderDate
            // 
            resources.ApplyResources(this.dtReminderDate, "dtReminderDate");
            this.dtReminderDate.BackColor = System.Drawing.Color.Transparent;
            this.dtReminderDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtReminderDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtReminderDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtReminderDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtReminderDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtReminderDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtReminderDate.Checked = true;
            this.dtReminderDate.DisableCheckingFinancialPeriod = true;
            this.dtReminderDate.DisbaleDateTimeFormat = true;
            this.dtReminderDate.DisbaleShortDateTimeFormat = true;
            this.errProvider.SetError(this.dtReminderDate, resources.GetString("dtReminderDate.Error"));
            this.dtReminderDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtReminderDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtReminderDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtReminderDate, ((int)(resources.GetObject("dtReminderDate.IconPadding"))));
            this.dtReminderDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtReminderDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtReminderDate.Name = "dtReminderDate";
            this.dtReminderDate.Value = new System.DateTime(2021, 10, 22, 11, 43, 8, 607);
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.errProvider.SetError(this.lblStatus, resources.GetString("lblStatus.Error"));
            this.errProvider.SetIconAlignment(this.lblStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblStatus, ((int)(resources.GetObject("lblStatus.IconPadding"))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // radInactive
            // 
            resources.ApplyResources(this.radInactive, "radInactive");
            this.errProvider.SetError(this.radInactive, resources.GetString("radInactive.Error"));
            this.errProvider.SetIconAlignment(this.radInactive, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radInactive.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radInactive, ((int)(resources.GetObject("radInactive.IconPadding"))));
            this.radInactive.Name = "radInactive";
            this.radInactive.UseVisualStyleBackColor = true;
            this.radInactive.KeyDown += new System.Windows.Forms.KeyEventHandler(this.radClose_KeyDown);
            // 
            // radActive
            // 
            resources.ApplyResources(this.radActive, "radActive");
            this.radActive.Checked = true;
            this.errProvider.SetError(this.radActive, resources.GetString("radActive.Error"));
            this.errProvider.SetIconAlignment(this.radActive, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radActive.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radActive, ((int)(resources.GetObject("radActive.IconPadding"))));
            this.radActive.Name = "radActive";
            this.radActive.TabStop = true;
            this.radActive.UseVisualStyleBackColor = true;
            this.radActive.KeyDown += new System.Windows.Forms.KeyEventHandler(this.radOpen_KeyDown);
            // 
            // dtReminderTime
            // 
            resources.ApplyResources(this.dtReminderTime, "dtReminderTime");
            this.dtReminderTime.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtReminderTime, resources.GetString("dtReminderTime.Error"));
            this.dtReminderTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.errProvider.SetIconAlignment(this.dtReminderTime, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtReminderTime.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtReminderTime, ((int)(resources.GetObject("dtReminderTime.IconPadding"))));
            this.dtReminderTime.Name = "dtReminderTime";
            this.dtReminderTime.ShowUpDown = true;
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.errProvider.SetError(this.atLabel2, resources.GetString("atLabel2.Error"));
            this.errProvider.SetIconAlignment(this.atLabel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel2, ((int)(resources.GetObject("atLabel2.IconPadding"))));
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errProvider.SetError(this.atLabel1, resources.GetString("atLabel1.Error"));
            this.errProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel1, ((int)(resources.GetObject("atLabel1.IconPadding"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // txtMessage
            // 
            resources.ApplyResources(this.txtMessage, "txtMessage");
            this.txtMessage.BackColor = System.Drawing.SystemColors.Window;
            this.txtMessage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtMessage, resources.GetString("txtMessage.Error"));
            this.txtMessage.Format = null;
            this.errProvider.SetIconAlignment(this.txtMessage, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtMessage.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtMessage, ((int)(resources.GetObject("txtMessage.IconPadding"))));
            this.txtMessage.isAllowNegative = false;
            this.txtMessage.isAllowSpecialChar = false;
            this.txtMessage.isNumbersOnly = false;
            this.txtMessage.isNumeric = false;
            this.txtMessage.isTouchable = false;
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtMessage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMessage_KeyDown);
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
            // lblMandatory4
            // 
            resources.ApplyResources(this.lblMandatory4, "lblMandatory4");
            this.errProvider.SetError(this.lblMandatory4, resources.GetString("lblMandatory4.Error"));
            this.lblMandatory4.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblMandatory4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblMandatory4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblMandatory4, ((int)(resources.GetObject("lblMandatory4.IconPadding"))));
            this.lblMandatory4.Name = "lblMandatory4";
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
            // frmReminder
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmReminder";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.frmReminder_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmReminder_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.frmReminder_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.frmReminder_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.frmReminder_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.frmReminder_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.frmReminder_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.frmReminder_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmReminder_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.frmReminder_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.frmReminder_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atDateTimePicker dtReminderDate;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.atRadioButton radInactive;
        private atACCFramework.UserControls.atRadioButton radActive;
        private atACCFramework.UserControls.atDateTimePicker1 dtReminderTime;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtMessage;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory4;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atButton btnAssignedTo;
        private atACCFramework.UserControls.atButton btnCreateRegisteredBy;
        private atACCFramework.UserControls.ComboBoxExt cmbReportTo;
        private atACCFramework.UserControls.ComboBoxExt cmbRegisteredBy;
        private atACCFramework.UserControls.atLabel lblReportTo;
        private atACCFramework.UserControls.atLabel lblRegisteredBy;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblCancelStatus;
    }
}