namespace atACC.HTL.Masters
{
    partial class GuestReminderView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GuestReminderView));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.dtReminderDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.radClose = new atACCFramework.UserControls.atRadioButton();
            this.radOpen = new atACCFramework.UserControls.atRadioButton();
            this.dtReminderTime = new atACCFramework.UserControls.atDateTimePicker1();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.txtMessage = new atACCFramework.UserControls.TextBoxExt();
            this.lblGuest = new atACCFramework.UserControls.atLabel();
            this.cmbRoom = new atACCFramework.UserControls.ComboBoxExt();
            this.lblRoom = new atACCFramework.UserControls.atLabel();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.cmbGuest = new atACCFramework.UserControls.ComboBoxExt();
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
            this.pnlMain.Controls.Add(this.dtReminderDate);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.radClose);
            this.pnlMain.Controls.Add(this.radOpen);
            this.pnlMain.Controls.Add(this.dtReminderTime);
            this.pnlMain.Controls.Add(this.atLabel2);
            this.pnlMain.Controls.Add(this.atLabel1);
            this.pnlMain.Controls.Add(this.txtMessage);
            this.pnlMain.Controls.Add(this.lblGuest);
            this.pnlMain.Controls.Add(this.cmbRoom);
            this.pnlMain.Controls.Add(this.lblRoom);
            this.pnlMain.Controls.Add(this.lblMandatory2);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.cmbGuest);
            this.pnlMain.Controls.Add(this.lblMandatory3);
            this.pnlMain.Controls.Add(this.lblMandatory4);
            this.pnlMain.Controls.Add(this.label1);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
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
            // radClose
            // 
            resources.ApplyResources(this.radClose, "radClose");
            this.errProvider.SetError(this.radClose, resources.GetString("radClose.Error"));
            this.errProvider.SetIconAlignment(this.radClose, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radClose.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radClose, ((int)(resources.GetObject("radClose.IconPadding"))));
            this.radClose.Name = "radClose";
            this.radClose.UseVisualStyleBackColor = true;
            // 
            // radOpen
            // 
            resources.ApplyResources(this.radOpen, "radOpen");
            this.radOpen.Checked = true;
            this.errProvider.SetError(this.radOpen, resources.GetString("radOpen.Error"));
            this.errProvider.SetIconAlignment(this.radOpen, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radOpen.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radOpen, ((int)(resources.GetObject("radOpen.IconPadding"))));
            this.radOpen.Name = "radOpen";
            this.radOpen.TabStop = true;
            this.radOpen.UseVisualStyleBackColor = true;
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
            // lblGuest
            // 
            resources.ApplyResources(this.lblGuest, "lblGuest");
            this.errProvider.SetError(this.lblGuest, resources.GetString("lblGuest.Error"));
            this.errProvider.SetIconAlignment(this.lblGuest, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGuest.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblGuest, ((int)(resources.GetObject("lblGuest.IconPadding"))));
            this.lblGuest.Name = "lblGuest";
            this.lblGuest.RequiredField = false;
            // 
            // cmbRoom
            // 
            resources.ApplyResources(this.cmbRoom, "cmbRoom");
            this.cmbRoom.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRoom.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRoom.DropDownHeight = 300;
            this.cmbRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoom.DropDownWidth = 210;
            this.errProvider.SetError(this.cmbRoom, resources.GetString("cmbRoom.Error"));
            this.cmbRoom.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbRoom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbRoom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbRoom, ((int)(resources.GetObject("cmbRoom.IconPadding"))));
            this.cmbRoom.Name = "cmbRoom";
            this.cmbRoom.SelectedValueChanged += new System.EventHandler(this.cmbRoom_SelectedValueChanged);
            // 
            // lblRoom
            // 
            resources.ApplyResources(this.lblRoom, "lblRoom");
            this.errProvider.SetError(this.lblRoom, resources.GetString("lblRoom.Error"));
            this.errProvider.SetIconAlignment(this.lblRoom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRoom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRoom, ((int)(resources.GetObject("lblRoom.IconPadding"))));
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.RequiredField = false;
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
            // cmbGuest
            // 
            resources.ApplyResources(this.cmbGuest, "cmbGuest");
            this.cmbGuest.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbGuest.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbGuest.DropDownHeight = 300;
            this.cmbGuest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGuest.DropDownWidth = 210;
            this.errProvider.SetError(this.cmbGuest, resources.GetString("cmbGuest.Error"));
            this.cmbGuest.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbGuest, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbGuest.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbGuest, ((int)(resources.GetObject("cmbGuest.IconPadding"))));
            this.cmbGuest.Name = "cmbGuest";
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
            // GuestReminderView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "GuestReminderView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.GuestReminderView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.GuestReminderView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.GuestReminderView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.GuestReminderView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.GuestReminderView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.GuestReminderView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.GuestReminderView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.GuestReminderView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.GuestReminderView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.GuestReminderView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.GuestReminderView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblGuest;
        private atACCFramework.UserControls.ComboBoxExt cmbRoom;
        private atACCFramework.UserControls.atLabel lblRoom;
        private System.Windows.Forms.Label lblMandatory2;
        private System.Windows.Forms.Label lblMandatory1;
        private atACCFramework.UserControls.ComboBoxExt cmbGuest;
        private atACCFramework.UserControls.TextBoxExt txtMessage;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Label lblMandatory3;
        private System.Windows.Forms.Label lblMandatory4;
        private atACCFramework.UserControls.atDateTimePicker1 dtReminderTime;
        private atACCFramework.UserControls.atRadioButton radClose;
        private atACCFramework.UserControls.atRadioButton radOpen;
        private atACCFramework.UserControls.atLabel lblStatus;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atDateTimePicker dtReminderDate;
    }
}