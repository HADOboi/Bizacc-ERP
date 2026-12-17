namespace atACC.Payroll
{
    partial class LeaveOpeningView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LeaveOpeningView));
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.lblYear = new atACCFramework.UserControls.atLabel();
            this.lblLeaveOpening = new atACCFramework.UserControls.atLabel();
            this.lblCompensatoryOff = new atACCFramework.UserControls.atLabel();
            this.txtLeaveOpening = new atACCFramework.UserControls.TextBoxExt();
            this.txtCompensatoryOff = new atACCFramework.UserControls.TextBoxExt();
            this.txtConsumedLeave = new atACCFramework.UserControls.TextBoxExt();
            this.lblConsumedLeave = new atACCFramework.UserControls.atLabel();
            this.txtPreviousYear = new atACCFramework.UserControls.TextBoxExt();
            this.lblPreviousYear = new atACCFramework.UserControls.atLabel();
            this.txtEncash = new atACCFramework.UserControls.TextBoxExt();
            this.lblEncash = new atACCFramework.UserControls.atLabel();
            this.txtBalance = new atACCFramework.UserControls.TextBoxExt();
            this.lblBalance = new atACCFramework.UserControls.atLabel();
            this.pnlCommon = new atACCFramework.UserControls.atPanel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.dtYear = new atACCFramework.UserControls.atDateTimePicker1();
            this.lblCancelledStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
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
            this.panel1.Controls.Add(this.lblCancelledStatus);
            this.errProvider.SetError(this.panel1, resources.GetString("panel1.Error"));
            this.errProvider.SetIconAlignment(this.panel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("panel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.panel1, ((int)(resources.GetObject("panel1.IconPadding"))));
            this.panel1.Controls.SetChildIndex(this.lblCancelledStatus, 0);
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // lblEmployee
            // 
            resources.ApplyResources(this.lblEmployee, "lblEmployee");
            this.errProvider.SetError(this.lblEmployee, resources.GetString("lblEmployee.Error"));
            this.errProvider.SetIconAlignment(this.lblEmployee, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmployee.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmployee, ((int)(resources.GetObject("lblEmployee.IconPadding"))));
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.RequiredField = false;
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
            // lblLeaveOpening
            // 
            resources.ApplyResources(this.lblLeaveOpening, "lblLeaveOpening");
            this.errProvider.SetError(this.lblLeaveOpening, resources.GetString("lblLeaveOpening.Error"));
            this.errProvider.SetIconAlignment(this.lblLeaveOpening, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLeaveOpening.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblLeaveOpening, ((int)(resources.GetObject("lblLeaveOpening.IconPadding"))));
            this.lblLeaveOpening.Name = "lblLeaveOpening";
            this.lblLeaveOpening.RequiredField = false;
            // 
            // lblCompensatoryOff
            // 
            resources.ApplyResources(this.lblCompensatoryOff, "lblCompensatoryOff");
            this.errProvider.SetError(this.lblCompensatoryOff, resources.GetString("lblCompensatoryOff.Error"));
            this.errProvider.SetIconAlignment(this.lblCompensatoryOff, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCompensatoryOff.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCompensatoryOff, ((int)(resources.GetObject("lblCompensatoryOff.IconPadding"))));
            this.lblCompensatoryOff.Name = "lblCompensatoryOff";
            this.lblCompensatoryOff.RequiredField = false;
            // 
            // txtLeaveOpening
            // 
            resources.ApplyResources(this.txtLeaveOpening, "txtLeaveOpening");
            this.txtLeaveOpening.BackColor = System.Drawing.SystemColors.Window;
            this.txtLeaveOpening.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtLeaveOpening, resources.GetString("txtLeaveOpening.Error"));
            this.txtLeaveOpening.Format = null;
            this.errProvider.SetIconAlignment(this.txtLeaveOpening, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtLeaveOpening.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtLeaveOpening, ((int)(resources.GetObject("txtLeaveOpening.IconPadding"))));
            this.txtLeaveOpening.isAllowNegative = false;
            this.txtLeaveOpening.isAllowSpecialChar = true;
            this.txtLeaveOpening.isNumbersOnly = false;
            this.txtLeaveOpening.isNumeric = true;
            this.txtLeaveOpening.isTouchable = false;
            this.txtLeaveOpening.Name = "txtLeaveOpening";
            this.txtLeaveOpening.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLeaveOpening.TextChanged += new System.EventHandler(this.txtLeaveOpening_TextChanged);
            // 
            // txtCompensatoryOff
            // 
            resources.ApplyResources(this.txtCompensatoryOff, "txtCompensatoryOff");
            this.txtCompensatoryOff.BackColor = System.Drawing.SystemColors.Window;
            this.txtCompensatoryOff.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtCompensatoryOff, resources.GetString("txtCompensatoryOff.Error"));
            this.txtCompensatoryOff.Format = null;
            this.errProvider.SetIconAlignment(this.txtCompensatoryOff, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCompensatoryOff.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCompensatoryOff, ((int)(resources.GetObject("txtCompensatoryOff.IconPadding"))));
            this.txtCompensatoryOff.isAllowNegative = false;
            this.txtCompensatoryOff.isAllowSpecialChar = true;
            this.txtCompensatoryOff.isNumbersOnly = false;
            this.txtCompensatoryOff.isNumeric = true;
            this.txtCompensatoryOff.isTouchable = false;
            this.txtCompensatoryOff.Name = "txtCompensatoryOff";
            this.txtCompensatoryOff.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCompensatoryOff.TextChanged += new System.EventHandler(this.txtLeaveOpening_TextChanged);
            // 
            // txtConsumedLeave
            // 
            resources.ApplyResources(this.txtConsumedLeave, "txtConsumedLeave");
            this.txtConsumedLeave.BackColor = System.Drawing.SystemColors.Window;
            this.txtConsumedLeave.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtConsumedLeave, resources.GetString("txtConsumedLeave.Error"));
            this.txtConsumedLeave.Format = null;
            this.errProvider.SetIconAlignment(this.txtConsumedLeave, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtConsumedLeave.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtConsumedLeave, ((int)(resources.GetObject("txtConsumedLeave.IconPadding"))));
            this.txtConsumedLeave.isAllowNegative = false;
            this.txtConsumedLeave.isAllowSpecialChar = true;
            this.txtConsumedLeave.isNumbersOnly = false;
            this.txtConsumedLeave.isNumeric = true;
            this.txtConsumedLeave.isTouchable = false;
            this.txtConsumedLeave.Name = "txtConsumedLeave";
            this.txtConsumedLeave.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtConsumedLeave.TextChanged += new System.EventHandler(this.txtLeaveOpening_TextChanged);
            // 
            // lblConsumedLeave
            // 
            resources.ApplyResources(this.lblConsumedLeave, "lblConsumedLeave");
            this.errProvider.SetError(this.lblConsumedLeave, resources.GetString("lblConsumedLeave.Error"));
            this.errProvider.SetIconAlignment(this.lblConsumedLeave, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblConsumedLeave.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblConsumedLeave, ((int)(resources.GetObject("lblConsumedLeave.IconPadding"))));
            this.lblConsumedLeave.Name = "lblConsumedLeave";
            this.lblConsumedLeave.RequiredField = false;
            // 
            // txtPreviousYear
            // 
            resources.ApplyResources(this.txtPreviousYear, "txtPreviousYear");
            this.txtPreviousYear.BackColor = System.Drawing.SystemColors.Window;
            this.txtPreviousYear.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtPreviousYear, resources.GetString("txtPreviousYear.Error"));
            this.txtPreviousYear.Format = null;
            this.errProvider.SetIconAlignment(this.txtPreviousYear, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtPreviousYear.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtPreviousYear, ((int)(resources.GetObject("txtPreviousYear.IconPadding"))));
            this.txtPreviousYear.isAllowNegative = false;
            this.txtPreviousYear.isAllowSpecialChar = true;
            this.txtPreviousYear.isNumbersOnly = false;
            this.txtPreviousYear.isNumeric = true;
            this.txtPreviousYear.isTouchable = false;
            this.txtPreviousYear.Name = "txtPreviousYear";
            this.txtPreviousYear.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPreviousYear.TextChanged += new System.EventHandler(this.txtLeaveOpening_TextChanged);
            // 
            // lblPreviousYear
            // 
            resources.ApplyResources(this.lblPreviousYear, "lblPreviousYear");
            this.errProvider.SetError(this.lblPreviousYear, resources.GetString("lblPreviousYear.Error"));
            this.errProvider.SetIconAlignment(this.lblPreviousYear, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPreviousYear.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblPreviousYear, ((int)(resources.GetObject("lblPreviousYear.IconPadding"))));
            this.lblPreviousYear.Name = "lblPreviousYear";
            this.lblPreviousYear.RequiredField = false;
            // 
            // txtEncash
            // 
            resources.ApplyResources(this.txtEncash, "txtEncash");
            this.txtEncash.BackColor = System.Drawing.SystemColors.Window;
            this.txtEncash.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtEncash, resources.GetString("txtEncash.Error"));
            this.txtEncash.Format = null;
            this.errProvider.SetIconAlignment(this.txtEncash, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtEncash.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtEncash, ((int)(resources.GetObject("txtEncash.IconPadding"))));
            this.txtEncash.isAllowNegative = false;
            this.txtEncash.isAllowSpecialChar = true;
            this.txtEncash.isNumbersOnly = false;
            this.txtEncash.isNumeric = true;
            this.txtEncash.isTouchable = false;
            this.txtEncash.Name = "txtEncash";
            this.txtEncash.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtEncash.TextChanged += new System.EventHandler(this.txtLeaveOpening_TextChanged);
            this.txtEncash.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtEncash_KeyDown);
            // 
            // lblEncash
            // 
            resources.ApplyResources(this.lblEncash, "lblEncash");
            this.errProvider.SetError(this.lblEncash, resources.GetString("lblEncash.Error"));
            this.errProvider.SetIconAlignment(this.lblEncash, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEncash.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEncash, ((int)(resources.GetObject("lblEncash.IconPadding"))));
            this.lblEncash.Name = "lblEncash";
            this.lblEncash.RequiredField = false;
            // 
            // txtBalance
            // 
            resources.ApplyResources(this.txtBalance, "txtBalance");
            this.txtBalance.BackColor = System.Drawing.SystemColors.Window;
            this.txtBalance.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtBalance, resources.GetString("txtBalance.Error"));
            this.txtBalance.Format = null;
            this.errProvider.SetIconAlignment(this.txtBalance, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtBalance.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtBalance, ((int)(resources.GetObject("txtBalance.IconPadding"))));
            this.txtBalance.isAllowNegative = false;
            this.txtBalance.isAllowSpecialChar = true;
            this.txtBalance.isNumbersOnly = false;
            this.txtBalance.isNumeric = true;
            this.txtBalance.isTouchable = false;
            this.txtBalance.Name = "txtBalance";
            this.txtBalance.ReadOnly = true;
            this.txtBalance.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBalance
            // 
            resources.ApplyResources(this.lblBalance, "lblBalance");
            this.errProvider.SetError(this.lblBalance, resources.GetString("lblBalance.Error"));
            this.errProvider.SetIconAlignment(this.lblBalance, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBalance.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBalance, ((int)(resources.GetObject("lblBalance.IconPadding"))));
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.RequiredField = false;
            // 
            // pnlCommon
            // 
            resources.ApplyResources(this.pnlCommon, "pnlCommon");
            this.pnlCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon.Controls.Add(this.txtName);
            this.pnlCommon.Controls.Add(this.dtYear);
            this.pnlCommon.Controls.Add(this.txtLeaveOpening);
            this.pnlCommon.Controls.Add(this.lblEmployee);
            this.pnlCommon.Controls.Add(this.txtBalance);
            this.pnlCommon.Controls.Add(this.lblYear);
            this.pnlCommon.Controls.Add(this.lblBalance);
            this.pnlCommon.Controls.Add(this.lblLeaveOpening);
            this.pnlCommon.Controls.Add(this.txtEncash);
            this.pnlCommon.Controls.Add(this.lblCompensatoryOff);
            this.pnlCommon.Controls.Add(this.lblEncash);
            this.pnlCommon.Controls.Add(this.txtCompensatoryOff);
            this.pnlCommon.Controls.Add(this.txtPreviousYear);
            this.pnlCommon.Controls.Add(this.lblConsumedLeave);
            this.pnlCommon.Controls.Add(this.lblPreviousYear);
            this.pnlCommon.Controls.Add(this.txtConsumedLeave);
            this.errProvider.SetError(this.pnlCommon, resources.GetString("pnlCommon.Error"));
            this.errProvider.SetIconAlignment(this.pnlCommon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlCommon.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlCommon, ((int)(resources.GetObject("pnlCommon.IconPadding"))));
            this.pnlCommon.Name = "pnlCommon";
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
            this.txtName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtName_KeyPress);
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
            this.dtYear.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpYear_KeyDown);
            // 
            // lblCancelledStatus
            // 
            resources.ApplyResources(this.lblCancelledStatus, "lblCancelledStatus");
            this.lblCancelledStatus.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.lblCancelledStatus, resources.GetString("lblCancelledStatus.Error"));
            this.lblCancelledStatus.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblCancelledStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCancelledStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCancelledStatus, ((int)(resources.GetObject("lblCancelledStatus.IconPadding"))));
            this.lblCancelledStatus.Name = "lblCancelledStatus";
            // 
            // LeaveOpeningView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCommon);
            this.Name = "LeaveOpeningView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.LeaveOpeningView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.LeaveOpeningView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.LeaveOpeningView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.LeaveOpeningView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.LeaveOpeningView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.LeaveOpeningView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.LeaveOpeningView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.LeaveOpeningView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.LeaveOpeningView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.LeaveOpeningView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.LeaveOpeningView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.LeaveOpeningView_atBeforeSearch);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlCommon, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlCommon.ResumeLayout(false);
            this.pnlCommon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.atLabel lblYear;
        private atACCFramework.UserControls.atLabel lblLeaveOpening;
        private atACCFramework.UserControls.atLabel lblCompensatoryOff;
        private atACCFramework.UserControls.TextBoxExt txtLeaveOpening;
        private atACCFramework.UserControls.TextBoxExt txtCompensatoryOff;
        private atACCFramework.UserControls.TextBoxExt txtConsumedLeave;
        private atACCFramework.UserControls.atLabel lblConsumedLeave;
        private atACCFramework.UserControls.TextBoxExt txtPreviousYear;
        private atACCFramework.UserControls.atLabel lblPreviousYear;
        private atACCFramework.UserControls.TextBoxExt txtEncash;
        private atACCFramework.UserControls.atLabel lblEncash;
        private atACCFramework.UserControls.TextBoxExt txtBalance;
        private atACCFramework.UserControls.atLabel lblBalance;
        private atACCFramework.UserControls.atPanel pnlCommon;
        private atACCFramework.UserControls.atDateTimePicker1 dtYear;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private System.Windows.Forms.Label lblCancelledStatus;
    }
}