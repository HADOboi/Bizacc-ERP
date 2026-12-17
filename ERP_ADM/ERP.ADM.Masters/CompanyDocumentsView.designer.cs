namespace atACC.ADM.Masters
{
    partial class CompanyDocumentsView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CompanyDocumentsView));
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            this.afDocAttach = new atACCFramework.UserControls.atAttachFrame();
            this.pnlBackground = new atACCFramework.UserControls.atPanel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.txtDocNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblDocumentName = new atACCFramework.UserControls.atLabel();
            this.lblCompanyDocumentGroup = new atACCFramework.UserControls.atLabel();
            this.lblDocumentNo = new atACCFramework.UserControls.atLabel();
            this.cmbDocType = new atACCFramework.UserControls.ComboBoxExt();
            this.dtDocExpiryDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblDocDescription = new atACCFramework.UserControls.atLabel();
            this.dtDocIssueDate = new atACCFramework.UserControls.atDateTimePicker();
            this.txtDocName = new atACCFramework.UserControls.TextBoxExt();
            this.lblDocExpiryDate = new atACCFramework.UserControls.atLabel();
            this.txtDocDescription = new atACCFramework.UserControls.TextBoxExt();
            this.lblDocIssueDate = new atACCFramework.UserControls.atLabel();
            this.tabCompanyDocumentView = new atACCFramework.UserControls.atTabControl();
            this.tabDetails = new System.Windows.Forms.TabPage();
            this.lblDocRemarks = new atACCFramework.UserControls.atLabel();
            this.txtDocRemarks = new atACCFramework.UserControls.TextBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlBackground.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.tabCompanyDocumentView.SuspendLayout();
            this.tabDetails.SuspendLayout();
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
            // pnlOptionalBar
            // 
            this.pnlOptionalBar.AllowMultiSelect = false;
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.Angle = 120F;
            this.pnlOptionalBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.pnlOptionalBar.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.pnlOptionalBar.Controls.Add(this.afDocAttach);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Selected = false;
            this.pnlOptionalBar.TextAdjestmentHeight = 0;
            this.pnlOptionalBar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlOptionalBar.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
            // 
            // afDocAttach
            // 
            this.afDocAttach.AllowDrop = true;
            this.afDocAttach.BackColor = System.Drawing.Color.Transparent;
            this.afDocAttach.CurrentImage = null;
            resources.ApplyResources(this.afDocAttach, "afDocAttach");
            this.afDocAttach.ImageData = null;
            this.afDocAttach.Name = "afDocAttach";
            // 
            // pnlBackground
            // 
            resources.ApplyResources(this.pnlBackground, "pnlBackground");
            this.pnlBackground.BackColor = System.Drawing.SystemColors.Window;
            this.pnlBackground.Controls.Add(this.pnlMain);
            this.pnlBackground.Controls.Add(this.tabCompanyDocumentView);
            this.pnlBackground.Name = "pnlBackground";
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.txtDocNo);
            this.pnlMain.Controls.Add(this.lblDocumentName);
            this.pnlMain.Controls.Add(this.lblCompanyDocumentGroup);
            this.pnlMain.Controls.Add(this.lblDocumentNo);
            this.pnlMain.Controls.Add(this.cmbDocType);
            this.pnlMain.Controls.Add(this.dtDocExpiryDate);
            this.pnlMain.Controls.Add(this.lblDocDescription);
            this.pnlMain.Controls.Add(this.dtDocIssueDate);
            this.pnlMain.Controls.Add(this.txtDocName);
            this.pnlMain.Controls.Add(this.lblDocExpiryDate);
            this.pnlMain.Controls.Add(this.txtDocDescription);
            this.pnlMain.Controls.Add(this.lblDocIssueDate);
            this.pnlMain.Name = "pnlMain";
            // 
            // txtDocNo
            // 
            resources.ApplyResources(this.txtDocNo, "txtDocNo");
            this.txtDocNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtDocNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDocNo.Format = null;
            this.txtDocNo.isAllowNegative = false;
            this.txtDocNo.isAllowSpecialChar = false;
            this.txtDocNo.isNumbersOnly = false;
            this.txtDocNo.isNumeric = false;
            this.txtDocNo.isReverseSign = false;
            this.txtDocNo.isTouchable = false;
            this.txtDocNo.Name = "txtDocNo";
            this.txtDocNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDocNo.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblDocumentName
            // 
            resources.ApplyResources(this.lblDocumentName, "lblDocumentName");
            this.lblDocumentName.Editable = false;
            this.lblDocumentName.Edited = false;
            this.lblDocumentName.Name = "lblDocumentName";
            this.lblDocumentName.RequiredField = false;
            // 
            // lblCompanyDocumentGroup
            // 
            this.lblCompanyDocumentGroup.Editable = false;
            this.lblCompanyDocumentGroup.Edited = false;
            resources.ApplyResources(this.lblCompanyDocumentGroup, "lblCompanyDocumentGroup");
            this.lblCompanyDocumentGroup.Name = "lblCompanyDocumentGroup";
            this.lblCompanyDocumentGroup.RequiredField = false;
            // 
            // lblDocumentNo
            // 
            resources.ApplyResources(this.lblDocumentNo, "lblDocumentNo");
            this.lblDocumentNo.Editable = false;
            this.lblDocumentNo.Edited = false;
            this.lblDocumentNo.Name = "lblDocumentNo";
            this.lblDocumentNo.RequiredField = false;
            // 
            // cmbDocType
            // 
            resources.ApplyResources(this.cmbDocType, "cmbDocType");
            this.cmbDocType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDocType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDocType.DropDownHeight = 300;
            this.cmbDocType.FormattingEnabled = true;
            this.cmbDocType.Name = "cmbDocType";
            // 
            // dtDocExpiryDate
            // 
            resources.ApplyResources(this.dtDocExpiryDate, "dtDocExpiryDate");
            this.dtDocExpiryDate.BackColor = System.Drawing.Color.Transparent;
            this.dtDocExpiryDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtDocExpiryDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtDocExpiryDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtDocExpiryDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtDocExpiryDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtDocExpiryDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtDocExpiryDate.Checked = true;
            this.dtDocExpiryDate.DisableCheckingFinancialPeriod = true;
            this.dtDocExpiryDate.DisbaleDateTimeFormat = true;
            this.dtDocExpiryDate.DisbaleShortDateTimeFormat = false;
            this.dtDocExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtDocExpiryDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtDocExpiryDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtDocExpiryDate.Name = "dtDocExpiryDate";
            this.dtDocExpiryDate.Value = new System.DateTime(2019, 5, 18, 12, 49, 16, 211);
            // 
            // lblDocDescription
            // 
            resources.ApplyResources(this.lblDocDescription, "lblDocDescription");
            this.lblDocDescription.Editable = false;
            this.lblDocDescription.Edited = false;
            this.lblDocDescription.Name = "lblDocDescription";
            this.lblDocDescription.RequiredField = false;
            // 
            // dtDocIssueDate
            // 
            resources.ApplyResources(this.dtDocIssueDate, "dtDocIssueDate");
            this.dtDocIssueDate.BackColor = System.Drawing.Color.Transparent;
            this.dtDocIssueDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtDocIssueDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtDocIssueDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtDocIssueDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtDocIssueDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtDocIssueDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtDocIssueDate.Checked = true;
            this.dtDocIssueDate.DisableCheckingFinancialPeriod = true;
            this.dtDocIssueDate.DisbaleDateTimeFormat = true;
            this.dtDocIssueDate.DisbaleShortDateTimeFormat = false;
            this.dtDocIssueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtDocIssueDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtDocIssueDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtDocIssueDate.Name = "dtDocIssueDate";
            this.dtDocIssueDate.Value = new System.DateTime(2019, 5, 18, 12, 49, 16, 211);
            // 
            // txtDocName
            // 
            resources.ApplyResources(this.txtDocName, "txtDocName");
            this.txtDocName.BackColor = System.Drawing.SystemColors.Window;
            this.txtDocName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDocName.Format = null;
            this.txtDocName.isAllowNegative = false;
            this.txtDocName.isAllowSpecialChar = false;
            this.txtDocName.isNumbersOnly = false;
            this.txtDocName.isNumeric = false;
            this.txtDocName.isReverseSign = false;
            this.txtDocName.isTouchable = false;
            this.txtDocName.Name = "txtDocName";
            this.txtDocName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDocName.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblDocExpiryDate
            // 
            resources.ApplyResources(this.lblDocExpiryDate, "lblDocExpiryDate");
            this.lblDocExpiryDate.Editable = false;
            this.lblDocExpiryDate.Edited = false;
            this.lblDocExpiryDate.Name = "lblDocExpiryDate";
            this.lblDocExpiryDate.RequiredField = false;
            // 
            // txtDocDescription
            // 
            resources.ApplyResources(this.txtDocDescription, "txtDocDescription");
            this.txtDocDescription.BackColor = System.Drawing.SystemColors.Window;
            this.txtDocDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDocDescription.Format = null;
            this.txtDocDescription.isAllowNegative = false;
            this.txtDocDescription.isAllowSpecialChar = false;
            this.txtDocDescription.isNumbersOnly = false;
            this.txtDocDescription.isNumeric = false;
            this.txtDocDescription.isReverseSign = false;
            this.txtDocDescription.isTouchable = false;
            this.txtDocDescription.Name = "txtDocDescription";
            this.txtDocDescription.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDocDescription.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblDocIssueDate
            // 
            resources.ApplyResources(this.lblDocIssueDate, "lblDocIssueDate");
            this.lblDocIssueDate.Editable = false;
            this.lblDocIssueDate.Edited = false;
            this.lblDocIssueDate.Name = "lblDocIssueDate";
            this.lblDocIssueDate.RequiredField = false;
            // 
            // tabCompanyDocumentView
            // 
            resources.ApplyResources(this.tabCompanyDocumentView, "tabCompanyDocumentView");
            this.tabCompanyDocumentView.Controls.Add(this.tabDetails);
            this.tabCompanyDocumentView.Name = "tabCompanyDocumentView";
            this.tabCompanyDocumentView.SelectedIndex = 0;
            // 
            // tabDetails
            // 
            this.tabDetails.BackColor = System.Drawing.SystemColors.Window;
            this.tabDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabDetails.Controls.Add(this.lblDocRemarks);
            this.tabDetails.Controls.Add(this.txtDocRemarks);
            resources.ApplyResources(this.tabDetails, "tabDetails");
            this.tabDetails.Name = "tabDetails";
            // 
            // lblDocRemarks
            // 
            resources.ApplyResources(this.lblDocRemarks, "lblDocRemarks");
            this.lblDocRemarks.Editable = false;
            this.lblDocRemarks.Edited = false;
            this.lblDocRemarks.Name = "lblDocRemarks";
            this.lblDocRemarks.RequiredField = false;
            // 
            // txtDocRemarks
            // 
            resources.ApplyResources(this.txtDocRemarks, "txtDocRemarks");
            this.txtDocRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtDocRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDocRemarks.Format = null;
            this.txtDocRemarks.isAllowNegative = false;
            this.txtDocRemarks.isAllowSpecialChar = false;
            this.txtDocRemarks.isNumbersOnly = false;
            this.txtDocRemarks.isNumeric = false;
            this.txtDocRemarks.isReverseSign = false;
            this.txtDocRemarks.isTouchable = false;
            this.txtDocRemarks.Name = "txtDocRemarks";
            this.txtDocRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDocRemarks.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDocRemarks.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDocRemarks_KeyDown);
            // 
            // CompanyDocumentsView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlBackground);
            this.Name = "CompanyDocumentsView";
            this.NewRecord = true;
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.CompanyDocumentView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.CompanyDocumentView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.CompanyDocumentView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.CompanyDocumentView_atNewClick);
            this.atEditClick += new atACCFramework.BaseClasses.EditClickEventHandler(this.CompanyDocumentView_atEditClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.CompanyDocumentView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.CompanyDocumentView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.CompanyDocumentView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.CompanyDocumentView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.CompanyDocumentView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.CompanyDocumentView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.CompanyDocumentView_atBeforeSearch);
            this.Controls.SetChildIndex(this.pnlBackground, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlBackground.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.tabCompanyDocumentView.ResumeLayout(false);
            this.tabDetails.ResumeLayout(false);
            this.tabDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private atACCFramework.UserControls.atTabControl tabCompanyDocumentView;
        private System.Windows.Forms.TabPage tabDetails;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblCompanyDocumentGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbDocType;
        private atACCFramework.UserControls.atPanel pnlBackground;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
        private atACCFramework.UserControls.TextBoxExt txtDocNo;
        private atACCFramework.UserControls.atLabel lblDocumentName;
        private atACCFramework.UserControls.atLabel lblDocumentNo;
        private atACCFramework.UserControls.atDateTimePicker dtDocExpiryDate;
        private atACCFramework.UserControls.atLabel lblDocDescription;
        private atACCFramework.UserControls.atDateTimePicker dtDocIssueDate;
        private atACCFramework.UserControls.TextBoxExt txtDocName;
        private atACCFramework.UserControls.atLabel lblDocExpiryDate;
        private atACCFramework.UserControls.TextBoxExt txtDocDescription;
        private atACCFramework.UserControls.atLabel lblDocIssueDate;
        private atACCFramework.UserControls.atLabel lblDocRemarks;
        private atACCFramework.UserControls.TextBoxExt txtDocRemarks;
        private atACCFramework.UserControls.atAttachFrame afDocAttach;
    }
}