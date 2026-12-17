namespace atACC.ServiceManagement
{
    partial class ServiceContractView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ServiceContractView));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atGroupBox1 = new atACCFramework.UserControls.atGroupBox();
            this.txtProjectName = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.cmbProjectStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.txtProjectValue = new atACCFramework.UserControls.TextBoxExt();
            this.lblPhone = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.cmbProjectType = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.dtpEndDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblCashOrParty = new atACCFramework.UserControls.atLabel();
            this.cmbParty = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbAMCMonth = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAMCEndDate = new atACCFramework.UserControls.atLabel();
            this.txtComments = new atACCFramework.UserControls.TextBoxExt();
            this.lblComments = new atACCFramework.UserControls.atLabel();
            this.cmbAMCDay = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAMCDate = new atACCFramework.UserControls.atLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblEntryDate = new atACCFramework.UserControls.atLabel();
            this.dtpEntryDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lbContractNo = new atACCFramework.UserControls.atLabel();
            this.txtContractNo = new atACCFramework.UserControls.atUpDown();
            this.btnPayments = new atACCFramework.UserControls.atButton();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.atGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnPayments);
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.SetChildIndex(this.btnPayments, 0);
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.txtContractNo);
            this.pnlHeader2.Controls.Add(this.dtpEntryDate);
            this.pnlHeader2.Controls.Add(this.lblEntryDate);
            this.pnlHeader2.Controls.Add(this.lbContractNo);
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.atGroupBox1);
            this.pnlMain.Name = "pnlMain";
            // 
            // atGroupBox1
            // 
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.txtProjectName);
            this.atGroupBox1.Controls.Add(this.atLabel3);
            this.atGroupBox1.Controls.Add(this.cmbProjectStatus);
            this.atGroupBox1.Controls.Add(this.txtProjectValue);
            this.atGroupBox1.Controls.Add(this.lblPhone);
            this.atGroupBox1.Controls.Add(this.atLabel2);
            this.atGroupBox1.Controls.Add(this.cmbProjectType);
            this.atGroupBox1.Controls.Add(this.atLabel1);
            this.atGroupBox1.Controls.Add(this.dtpEndDate);
            this.atGroupBox1.Controls.Add(this.lblCashOrParty);
            this.atGroupBox1.Controls.Add(this.cmbParty);
            this.atGroupBox1.Controls.Add(this.cmbAMCMonth);
            this.atGroupBox1.Controls.Add(this.lblAMCEndDate);
            this.atGroupBox1.Controls.Add(this.txtComments);
            this.atGroupBox1.Controls.Add(this.lblComments);
            this.atGroupBox1.Controls.Add(this.cmbAMCDay);
            this.atGroupBox1.Controls.Add(this.lblAMCDate);
            this.atGroupBox1.Controls.Add(this.label1);
            resources.ApplyResources(this.atGroupBox1, "atGroupBox1");
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.TabStop = false;
            // 
            // txtProjectName
            // 
            resources.ApplyResources(this.txtProjectName, "txtProjectName");
            this.txtProjectName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProjectName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProjectName.Format = null;
            this.errProvider.SetIconAlignment(this.txtProjectName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtProjectName.IconAlignment"))));
            this.txtProjectName.isAllowNegative = false;
            this.txtProjectName.isAllowSpecialChar = true;
            this.txtProjectName.isNumbersOnly = false;
            this.txtProjectName.isNumeric = false;
            this.txtProjectName.isReverseSign = false;
            this.txtProjectName.isTouchable = false;
            this.txtProjectName.Name = "txtProjectName";
            this.txtProjectName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Editable = false;
            this.atLabel3.Edited = false;
            this.errProvider.SetIconAlignment(this.atLabel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel3.IconAlignment"))));
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // cmbProjectStatus
            // 
            this.cmbProjectStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProjectStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProjectStatus.DropDownHeight = 300;
            resources.ApplyResources(this.cmbProjectStatus, "cmbProjectStatus");
            this.cmbProjectStatus.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbProjectStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbProjectStatus.IconAlignment"))));
            this.cmbProjectStatus.Name = "cmbProjectStatus";
            // 
            // txtProjectValue
            // 
            resources.ApplyResources(this.txtProjectValue, "txtProjectValue");
            this.txtProjectValue.BackColor = System.Drawing.SystemColors.Window;
            this.txtProjectValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProjectValue.Format = null;
            this.errProvider.SetIconAlignment(this.txtProjectValue, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtProjectValue.IconAlignment"))));
            this.txtProjectValue.isAllowNegative = false;
            this.txtProjectValue.isAllowSpecialChar = true;
            this.txtProjectValue.isNumbersOnly = false;
            this.txtProjectValue.isNumeric = true;
            this.txtProjectValue.isReverseSign = false;
            this.txtProjectValue.isTouchable = false;
            this.txtProjectValue.Name = "txtProjectValue";
            this.txtProjectValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPhone
            // 
            resources.ApplyResources(this.lblPhone, "lblPhone");
            this.lblPhone.Editable = false;
            this.lblPhone.Edited = false;
            this.errProvider.SetIconAlignment(this.lblPhone, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPhone.IconAlignment"))));
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.RequiredField = false;
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.errProvider.SetIconAlignment(this.atLabel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel2.IconAlignment"))));
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // cmbProjectType
            // 
            this.cmbProjectType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProjectType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProjectType.DropDownHeight = 300;
            resources.ApplyResources(this.cmbProjectType, "cmbProjectType");
            this.cmbProjectType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbProjectType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbProjectType.IconAlignment"))));
            this.cmbProjectType.Name = "cmbProjectType";
            
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.errProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.BackColor = System.Drawing.Color.Transparent;
            this.dtpEndDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEndDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtpEndDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtpEndDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtpEndDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpEndDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtpEndDate.Checked = true;
            resources.ApplyResources(this.dtpEndDate, "dtpEndDate");
            this.dtpEndDate.DisableCheckingFinancialPeriod = false;
            this.dtpEndDate.DisbaleDateTimeFormat = false;
            this.dtpEndDate.DisbaleShortDateTimeFormat = false;
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtpEndDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtpEndDate.IconAlignment"))));
            this.dtpEndDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpEndDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Value = new System.DateTime(2019, 8, 21, 10, 25, 26, 853);
            // 
            // lblCashOrParty
            // 
            resources.ApplyResources(this.lblCashOrParty, "lblCashOrParty");
            this.lblCashOrParty.Editable = false;
            this.lblCashOrParty.Edited = false;
            this.errProvider.SetIconAlignment(this.lblCashOrParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCashOrParty.IconAlignment"))));
            this.lblCashOrParty.Name = "lblCashOrParty";
            this.lblCashOrParty.RequiredField = false;
            // 
            // cmbParty
            // 
            this.cmbParty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbParty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbParty.DropDownHeight = 300;
            this.cmbParty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbParty, "cmbParty");
            this.cmbParty.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbParty.IconAlignment"))));
            this.cmbParty.Name = "cmbParty";
            this.cmbParty.SelectedIndexChanged += new System.EventHandler(this.cmbParty_SelectedIndexChanged);
            // 
            // cmbAMCMonth
            // 
            this.cmbAMCMonth.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAMCMonth.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAMCMonth.BackColor = System.Drawing.SystemColors.Window;
            this.cmbAMCMonth.DropDownHeight = 300;
            this.cmbAMCMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbAMCMonth, "cmbAMCMonth");
            this.cmbAMCMonth.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAMCMonth, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAMCMonth.IconAlignment"))));
            this.cmbAMCMonth.Name = "cmbAMCMonth";
            // 
            // lblAMCEndDate
            // 
            resources.ApplyResources(this.lblAMCEndDate, "lblAMCEndDate");
            this.lblAMCEndDate.Editable = false;
            this.lblAMCEndDate.Edited = false;
            this.errProvider.SetIconAlignment(this.lblAMCEndDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAMCEndDate.IconAlignment"))));
            this.lblAMCEndDate.Name = "lblAMCEndDate";
            this.lblAMCEndDate.RequiredField = false;
            // 
            // txtComments
            // 
            resources.ApplyResources(this.txtComments, "txtComments");
            this.txtComments.BackColor = System.Drawing.SystemColors.Window;
            this.txtComments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtComments.Format = null;
            this.errProvider.SetIconAlignment(this.txtComments, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtComments.IconAlignment"))));
            this.txtComments.isAllowNegative = false;
            this.txtComments.isAllowSpecialChar = false;
            this.txtComments.isNumbersOnly = false;
            this.txtComments.isNumeric = false;
            this.txtComments.isReverseSign = false;
            this.txtComments.isTouchable = false;
            this.txtComments.Name = "txtComments";
            this.txtComments.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblComments
            // 
            resources.ApplyResources(this.lblComments, "lblComments");
            this.lblComments.Editable = false;
            this.lblComments.Edited = false;
            this.errProvider.SetIconAlignment(this.lblComments, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblComments.IconAlignment"))));
            this.lblComments.Name = "lblComments";
            this.lblComments.RequiredField = false;
            // 
            // cmbAMCDay
            // 
            this.cmbAMCDay.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAMCDay.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAMCDay.DropDownHeight = 300;
            resources.ApplyResources(this.cmbAMCDay, "cmbAMCDay");
            this.cmbAMCDay.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAMCDay, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAMCDay.IconAlignment"))));
            this.cmbAMCDay.Name = "cmbAMCDay";
            // 
            // lblAMCDate
            // 
            resources.ApplyResources(this.lblAMCDate, "lblAMCDate");
            this.lblAMCDate.Editable = false;
            this.lblAMCDate.Edited = false;
            this.errProvider.SetIconAlignment(this.lblAMCDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAMCDate.IconAlignment"))));
            this.lblAMCDate.Name = "lblAMCDate";
            this.lblAMCDate.RequiredField = false;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Crimson;
            this.label1.Name = "label1";
            // 
            // lblEntryDate
            // 
            resources.ApplyResources(this.lblEntryDate, "lblEntryDate");
            this.lblEntryDate.Editable = false;
            this.lblEntryDate.Edited = false;
            this.errProvider.SetIconAlignment(this.lblEntryDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEntryDate.IconAlignment"))));
            this.lblEntryDate.Name = "lblEntryDate";
            this.lblEntryDate.RequiredField = false;
            // 
            // dtpEntryDate
            // 
            this.dtpEntryDate.BackColor = System.Drawing.Color.Transparent;
            this.dtpEntryDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEntryDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtpEntryDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtpEntryDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtpEntryDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpEntryDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtpEntryDate.Checked = true;
            resources.ApplyResources(this.dtpEntryDate, "dtpEntryDate");
            this.dtpEntryDate.DisableCheckingFinancialPeriod = false;
            this.dtpEntryDate.DisbaleDateTimeFormat = false;
            this.dtpEntryDate.DisbaleShortDateTimeFormat = false;
            this.dtpEntryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtpEntryDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtpEntryDate.IconAlignment"))));
            this.dtpEntryDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpEntryDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpEntryDate.Name = "dtpEntryDate";
            this.dtpEntryDate.Value = new System.DateTime(2019, 8, 21, 10, 25, 26, 853);
            // 
            // lbContractNo
            // 
            resources.ApplyResources(this.lbContractNo, "lbContractNo");
            this.lbContractNo.Editable = false;
            this.lbContractNo.Edited = false;
            this.errProvider.SetIconAlignment(this.lbContractNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lbContractNo.IconAlignment"))));
            this.lbContractNo.Name = "lbContractNo";
            this.lbContractNo.RequiredField = false;
            // 
            // txtContractNo
            // 
            resources.ApplyResources(this.txtContractNo, "txtContractNo");
            this.txtContractNo.BackColor = System.Drawing.Color.Transparent;
            this.txtContractNo.DataSource = null;
            this.txtContractNo.Name = "txtContractNo";
            this.txtContractNo.SelectedIndex = -1;
            this.txtContractNo.SelectedItem = null;
            // 
            // btnPayments
            // 
            resources.ApplyResources(this.btnPayments, "btnPayments");
            this.btnPayments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnPayments.FlatAppearance.BorderSize = 0;
            this.btnPayments.ForeColor = System.Drawing.Color.White;
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.TabStop = false;
            this.btnPayments.UseVisualStyleBackColor = false;
            // 
            // ServiceContractView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "ServiceContractView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.FrmAMCRegisterView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.FrmAMCRegisterView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.FrmAMCRegisterView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.FrmAMCRegisterView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.FrmAMCRegisterView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.FrmAMCRegisterView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.FrmAMCRegisterView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.FrmAMCRegisterView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.FrmAMCRegisterView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.AMCRegisterView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.FrmAMCRegisterView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.FrmAMCRegisterView_atBeforeSearch);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.atGroupBox1.ResumeLayout(false);
            this.atGroupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lbContractNo;
        private atACCFramework.UserControls.atLabel lblEntryDate;
        private atACCFramework.UserControls.atDateTimePicker dtpEntryDate;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox atGroupBox1;
        private atACCFramework.UserControls.ComboBoxExt cmbAMCMonth;
        private atACCFramework.UserControls.atLabel lblAMCEndDate;
        private atACCFramework.UserControls.ComboBoxExt cmbAMCDay;
        private atACCFramework.UserControls.atLabel lblAMCDate;
        private atACCFramework.UserControls.TextBoxExt txtComments;
        private atACCFramework.UserControls.atLabel lblComments;
        private atACCFramework.UserControls.atLabel lblCashOrParty;
        private atACCFramework.UserControls.ComboBoxExt cmbParty;
        private atACCFramework.UserControls.atUpDown txtContractNo;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atDateTimePicker dtpEndDate;
        private atACCFramework.UserControls.atButton btnPayments;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.ComboBoxExt cmbProjectType;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.ComboBoxExt cmbProjectStatus;
        private atACCFramework.UserControls.TextBoxExt txtProjectValue;
        private atACCFramework.UserControls.atLabel lblPhone;
        private atACCFramework.UserControls.TextBoxExt txtProjectName;
    }
}