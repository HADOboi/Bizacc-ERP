namespace atACC.ServiceManagement
{
    partial class ServiceEntryApprovalView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ServiceEntryApprovalView));
            this.pnlCommon = new System.Windows.Forms.Panel();
            this.lblCashOrParty = new atACCFramework.UserControls.atLabel();
            this.cmbParty = new atACCFramework.UserControls.ComboBoxExt();
            this.lblMandatory2 = new System.Windows.Forms.Label();
            this.lblJobcardno = new atACCFramework.UserControls.atLabel();
            this.lblMandatory3 = new System.Windows.Forms.Label();
            this.lblDueDate = new atACCFramework.UserControls.atLabel();
            this.cmbJobCardNo = new atACCFramework.UserControls.ComboBoxExt();
            this.txtSerialNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblSerialNo = new atACCFramework.UserControls.atLabel();
            this.lblApprovedBy = new atACCFramework.UserControls.atLabel();
            this.dtpDueDate = new atACCFramework.UserControls.atDateTimePicker();
            this.dtpApprovedDate = new atACCFramework.UserControls.atDateTimePicker();
            this.cmbApprovedBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblApprovedDate = new atACCFramework.UserControls.atLabel();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlCommon.SuspendLayout();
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
            // pnlCommon
            // 
            resources.ApplyResources(this.pnlCommon, "pnlCommon");
            this.pnlCommon.Controls.Add(this.lblCashOrParty);
            this.pnlCommon.Controls.Add(this.cmbParty);
            this.pnlCommon.Controls.Add(this.lblMandatory2);
            this.pnlCommon.Controls.Add(this.lblJobcardno);
            this.pnlCommon.Controls.Add(this.lblMandatory3);
            this.pnlCommon.Controls.Add(this.lblDueDate);
            this.pnlCommon.Controls.Add(this.cmbJobCardNo);
            this.pnlCommon.Controls.Add(this.txtSerialNo);
            this.pnlCommon.Controls.Add(this.lblSerialNo);
            this.pnlCommon.Controls.Add(this.lblApprovedBy);
            this.pnlCommon.Controls.Add(this.dtpDueDate);
            this.pnlCommon.Controls.Add(this.dtpApprovedDate);
            this.pnlCommon.Controls.Add(this.cmbApprovedBy);
            this.pnlCommon.Controls.Add(this.lblApprovedDate);
            this.pnlCommon.Controls.Add(this.lblCustomer);
            this.pnlCommon.Controls.Add(this.txtCustomer);
            this.pnlCommon.Name = "pnlCommon";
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
            // 
            // lblMandatory2
            // 
            resources.ApplyResources(this.lblMandatory2, "lblMandatory2");
            this.lblMandatory2.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory2.Name = "lblMandatory2";
            // 
            // lblJobcardno
            // 
            resources.ApplyResources(this.lblJobcardno, "lblJobcardno");
            this.lblJobcardno.Editable = false;
            this.lblJobcardno.Edited = false;
            this.lblJobcardno.Name = "lblJobcardno";
            this.lblJobcardno.RequiredField = false;
            // 
            // lblMandatory3
            // 
            resources.ApplyResources(this.lblMandatory3, "lblMandatory3");
            this.lblMandatory3.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory3.Name = "lblMandatory3";
            // 
            // lblDueDate
            // 
            resources.ApplyResources(this.lblDueDate, "lblDueDate");
            this.lblDueDate.Editable = false;
            this.lblDueDate.Edited = false;
            this.lblDueDate.Name = "lblDueDate";
            this.lblDueDate.RequiredField = false;
            // 
            // cmbJobCardNo
            // 
            this.cmbJobCardNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbJobCardNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbJobCardNo.BackColor = System.Drawing.SystemColors.Window;
            this.cmbJobCardNo.DropDownHeight = 300;
            this.cmbJobCardNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbJobCardNo, "cmbJobCardNo");
            this.cmbJobCardNo.FormattingEnabled = true;
            this.cmbJobCardNo.Name = "cmbJobCardNo";
            this.cmbJobCardNo.SelectedIndexChanged += new System.EventHandler(this.cmbJobCardNo_SelectedIndexChanged);
            this.cmbJobCardNo.Click += new System.EventHandler(this.cmbJobCardNo_Click);
            // 
            // txtSerialNo
            // 
            this.txtSerialNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtSerialNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtSerialNo, "txtSerialNo");
            this.txtSerialNo.Format = null;
            this.txtSerialNo.isAllowNegative = false;
            this.txtSerialNo.isAllowSpecialChar = false;
            this.txtSerialNo.isNumbersOnly = false;
            this.txtSerialNo.isNumeric = false;
            this.txtSerialNo.isTouchable = false;
            this.txtSerialNo.Name = "txtSerialNo";
            this.txtSerialNo.ReadOnly = true;
            this.txtSerialNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblSerialNo
            // 
            this.lblSerialNo.Editable = false;
            this.lblSerialNo.Edited = false;
            resources.ApplyResources(this.lblSerialNo, "lblSerialNo");
            this.lblSerialNo.Name = "lblSerialNo";
            this.lblSerialNo.RequiredField = false;
            // 
            // lblApprovedBy
            // 
            resources.ApplyResources(this.lblApprovedBy, "lblApprovedBy");
            this.lblApprovedBy.Editable = false;
            this.lblApprovedBy.Edited = false;
            this.lblApprovedBy.Name = "lblApprovedBy";
            this.lblApprovedBy.RequiredField = false;
            // 
            // dtpDueDate
            // 
            this.dtpDueDate.BackColor = System.Drawing.Color.Transparent;
            this.dtpDueDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDueDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtpDueDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtpDueDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtpDueDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpDueDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtpDueDate.Checked = true;
            resources.ApplyResources(this.dtpDueDate, "dtpDueDate");
            this.dtpDueDate.DisableCheckingFinancialPeriod = false;
            this.dtpDueDate.DisbaleDateTimeFormat = false;
            this.dtpDueDate.DisbaleShortDateTimeFormat = false;
            this.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDueDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpDueDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpDueDate.Name = "dtpDueDate";
            this.dtpDueDate.Value = new System.DateTime(2019, 8, 21, 10, 25, 26, 853);
            this.dtpDueDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpDueDate_KeyDown);
            // 
            // dtpApprovedDate
            // 
            this.dtpApprovedDate.BackColor = System.Drawing.Color.Transparent;
            this.dtpApprovedDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpApprovedDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtpApprovedDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtpApprovedDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtpApprovedDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpApprovedDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtpApprovedDate.Checked = true;
            resources.ApplyResources(this.dtpApprovedDate, "dtpApprovedDate");
            this.dtpApprovedDate.DisableCheckingFinancialPeriod = false;
            this.dtpApprovedDate.DisbaleDateTimeFormat = false;
            this.dtpApprovedDate.DisbaleShortDateTimeFormat = false;
            this.dtpApprovedDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpApprovedDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpApprovedDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpApprovedDate.Name = "dtpApprovedDate";
            this.dtpApprovedDate.Value = new System.DateTime(2019, 8, 21, 10, 25, 26, 853);
            // 
            // cmbApprovedBy
            // 
            this.cmbApprovedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbApprovedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbApprovedBy.BackColor = System.Drawing.SystemColors.Window;
            this.cmbApprovedBy.DropDownHeight = 300;
            this.cmbApprovedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbApprovedBy, "cmbApprovedBy");
            this.cmbApprovedBy.FormattingEnabled = true;
            this.cmbApprovedBy.Name = "cmbApprovedBy";
            // 
            // lblApprovedDate
            // 
            resources.ApplyResources(this.lblApprovedDate, "lblApprovedDate");
            this.lblApprovedDate.Editable = false;
            this.lblApprovedDate.Edited = false;
            this.lblApprovedDate.Name = "lblApprovedDate";
            this.lblApprovedDate.RequiredField = false;
            // 
            // lblCustomer
            // 
            resources.ApplyResources(this.lblCustomer, "lblCustomer");
            this.lblCustomer.Editable = false;
            this.lblCustomer.Edited = false;
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.RequiredField = false;
            // 
            // txtCustomer
            // 
            this.txtCustomer.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtCustomer, "txtCustomer");
            this.txtCustomer.Format = null;
            this.txtCustomer.isAllowNegative = false;
            this.txtCustomer.isAllowSpecialChar = false;
            this.txtCustomer.isNumbersOnly = false;
            this.txtCustomer.isNumeric = false;
            this.txtCustomer.isTouchable = false;
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.ReadOnly = true;
            this.txtCustomer.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // ServiceEntryApprovalView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCommon);
            this.Name = "ServiceEntryApprovalView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.FrmServiceEntryApprovalView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.FrmServiceEntryApprovalView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.FrmServiceEntryApprovalView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.FrmServiceEntryApprovalView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.FrmServiceEntryApprovalView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.ServiceEntryApprovalView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.FrmServiceEntryApprovalView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.ServiceEntryApprovalView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.FrmServiceEntryApprovalView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.FrmServiceEntryView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.FrmServiceEntryApprovalView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlCommon, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlCommon.ResumeLayout(false);
            this.pnlCommon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlCommon;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atDateTimePicker dtpDueDate;
        private atACCFramework.UserControls.atDateTimePicker dtpApprovedDate;
        private atACCFramework.UserControls.atLabel lblDueDate;
        private atACCFramework.UserControls.ComboBoxExt cmbApprovedBy;
        private atACCFramework.UserControls.atLabel lblApprovedDate;
        private atACCFramework.UserControls.atLabel lblApprovedBy;
        private atACCFramework.UserControls.TextBoxExt txtSerialNo;
        private atACCFramework.UserControls.atLabel lblSerialNo;
        private atACCFramework.UserControls.ComboBoxExt cmbJobCardNo;
        private System.Windows.Forms.Label lblMandatory3;
        private atACCFramework.UserControls.atLabel lblJobcardno;
        private System.Windows.Forms.Label lblMandatory2;
        private atACCFramework.UserControls.atLabel lblCashOrParty;
        private atACCFramework.UserControls.ComboBoxExt cmbParty;
    }
}