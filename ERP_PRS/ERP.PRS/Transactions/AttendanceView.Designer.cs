namespace atACC.Payroll
{
    partial class AttendanceView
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AttendanceView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlAttendanceHd = new atACCFramework.UserControls.atPanel();
            this.lblLeaveVoucherNo = new System.Windows.Forms.Label();
            this.btnLieveRequest = new atACCFramework.UserControls.atButton();
            this.lblhours = new atACCFramework.UserControls.atLabel();
            this.lblOverTime = new atACCFramework.UserControls.atLabel();
            this.txtOverTime = new atACCFramework.UserControls.TextBoxExt();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.gvEmpAttendance = new atACCFramework.UserControls.atGridView();
            this.ColId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColShift = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ColAttandanceType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ColAttendanceTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dtAttandanceDate = new atACCFramework.UserControls.atDateTimePicker();
            this.cmbLeaveType = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbLeaveMode = new atACCFramework.UserControls.ComboBoxExt();
            this.lblLeaveType = new atACCFramework.UserControls.atLabel();
            this.lblLeaveMode = new atACCFramework.UserControls.atLabel();
            this.lblAttandanceDate = new atACCFramework.UserControls.atLabel();
            this.lblEmp = new atACCFramework.UserControls.atLabel();
            this.bsrcEmpAttendance = new System.Windows.Forms.BindingSource(this.components);
            this.lblCancelledStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlAttendanceHd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpAttendance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsrcEmpAttendance)).BeginInit();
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
            // pnlAttendanceHd
            // 
            resources.ApplyResources(this.pnlAttendanceHd, "pnlAttendanceHd");
            this.pnlAttendanceHd.BackColor = System.Drawing.SystemColors.Window;
            this.pnlAttendanceHd.Controls.Add(this.lblLeaveVoucherNo);
            this.pnlAttendanceHd.Controls.Add(this.btnLieveRequest);
            this.pnlAttendanceHd.Controls.Add(this.lblhours);
            this.pnlAttendanceHd.Controls.Add(this.lblOverTime);
            this.pnlAttendanceHd.Controls.Add(this.txtOverTime);
            this.pnlAttendanceHd.Controls.Add(this.txtName);
            this.pnlAttendanceHd.Controls.Add(this.gvEmpAttendance);
            this.pnlAttendanceHd.Controls.Add(this.dtAttandanceDate);
            this.pnlAttendanceHd.Controls.Add(this.cmbLeaveType);
            this.pnlAttendanceHd.Controls.Add(this.cmbLeaveMode);
            this.pnlAttendanceHd.Controls.Add(this.lblLeaveType);
            this.pnlAttendanceHd.Controls.Add(this.lblLeaveMode);
            this.pnlAttendanceHd.Controls.Add(this.lblAttandanceDate);
            this.pnlAttendanceHd.Controls.Add(this.lblEmp);
            this.errProvider.SetError(this.pnlAttendanceHd, resources.GetString("pnlAttendanceHd.Error"));
            this.errProvider.SetIconAlignment(this.pnlAttendanceHd, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlAttendanceHd.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlAttendanceHd, ((int)(resources.GetObject("pnlAttendanceHd.IconPadding"))));
            this.pnlAttendanceHd.Name = "pnlAttendanceHd";
            // 
            // lblLeaveVoucherNo
            // 
            resources.ApplyResources(this.lblLeaveVoucherNo, "lblLeaveVoucherNo");
            this.lblLeaveVoucherNo.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.lblLeaveVoucherNo, resources.GetString("lblLeaveVoucherNo.Error"));
            this.lblLeaveVoucherNo.ForeColor = System.Drawing.Color.Crimson;
            this.errProvider.SetIconAlignment(this.lblLeaveVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLeaveVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblLeaveVoucherNo, ((int)(resources.GetObject("lblLeaveVoucherNo.IconPadding"))));
            this.lblLeaveVoucherNo.Name = "lblLeaveVoucherNo";
            // 
            // btnLieveRequest
            // 
            resources.ApplyResources(this.btnLieveRequest, "btnLieveRequest");
            this.btnLieveRequest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnLieveRequest, resources.GetString("btnLieveRequest.Error"));
            this.btnLieveRequest.FlatAppearance.BorderSize = 0;
            this.btnLieveRequest.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnLieveRequest, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnLieveRequest.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnLieveRequest, ((int)(resources.GetObject("btnLieveRequest.IconPadding"))));
            this.btnLieveRequest.Name = "btnLieveRequest";
            this.btnLieveRequest.UseVisualStyleBackColor = false;
            this.btnLieveRequest.Click += new System.EventHandler(this.btnLieveRequest_Click);
            // 
            // lblhours
            // 
            resources.ApplyResources(this.lblhours, "lblhours");
            this.errProvider.SetError(this.lblhours, resources.GetString("lblhours.Error"));
            this.errProvider.SetIconAlignment(this.lblhours, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblhours.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblhours, ((int)(resources.GetObject("lblhours.IconPadding"))));
            this.lblhours.Name = "lblhours";
            this.lblhours.RequiredField = false;
            // 
            // lblOverTime
            // 
            resources.ApplyResources(this.lblOverTime, "lblOverTime");
            this.errProvider.SetError(this.lblOverTime, resources.GetString("lblOverTime.Error"));
            this.errProvider.SetIconAlignment(this.lblOverTime, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblOverTime.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblOverTime, ((int)(resources.GetObject("lblOverTime.IconPadding"))));
            this.lblOverTime.Name = "lblOverTime";
            this.lblOverTime.RequiredField = false;
            // 
            // txtOverTime
            // 
            resources.ApplyResources(this.txtOverTime, "txtOverTime");
            this.txtOverTime.BackColor = System.Drawing.SystemColors.Window;
            this.txtOverTime.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtOverTime, resources.GetString("txtOverTime.Error"));
            this.txtOverTime.Format = null;
            this.errProvider.SetIconAlignment(this.txtOverTime, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtOverTime.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtOverTime, ((int)(resources.GetObject("txtOverTime.IconPadding"))));
            this.txtOverTime.isAllowNegative = false;
            this.txtOverTime.isAllowSpecialChar = false;
            this.txtOverTime.isNumbersOnly = false;
            this.txtOverTime.isNumeric = true;
            this.txtOverTime.isTouchable = false;
            this.txtOverTime.Name = "txtOverTime";
            this.txtOverTime.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // gvEmpAttendance
            // 
            resources.ApplyResources(this.gvEmpAttendance, "gvEmpAttendance");
            this.gvEmpAttendance.AllowUserToOrderColumns = true;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.gvEmpAttendance.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.gvEmpAttendance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvEmpAttendance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.gvEmpAttendance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gvEmpAttendance.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColId,
            this.ColShift,
            this.ColAttandanceType,
            this.ColAttendanceTime});
            this.gvEmpAttendance.EnableHeadersVisualStyles = false;
            this.gvEmpAttendance.EnterKeyNavigation = false;
            this.errProvider.SetError(this.gvEmpAttendance, resources.GetString("gvEmpAttendance.Error"));
            this.errProvider.SetIconAlignment(this.gvEmpAttendance, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("gvEmpAttendance.IconAlignment"))));
            this.errProvider.SetIconPadding(this.gvEmpAttendance, ((int)(resources.GetObject("gvEmpAttendance.IconPadding"))));
            this.gvEmpAttendance.LastKey = System.Windows.Forms.Keys.None;
            this.gvEmpAttendance.Name = "gvEmpAttendance";
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.gvEmpAttendance.RowsDefaultCellStyle = dataGridViewCellStyle9;
            this.gvEmpAttendance.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.gvEmpAttendance.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvEmpAttendance_CellClick);
            this.gvEmpAttendance.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvEmpAttendance_CellEnter);
            this.gvEmpAttendance.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvEmpAttendance_CellLeave);
            this.gvEmpAttendance.ColumnWidthChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(this.gvEmpAttendance_ColumnWidthChanged);
            this.gvEmpAttendance.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.gvEmpAttendance_DataError);
            this.gvEmpAttendance.Scroll += new System.Windows.Forms.ScrollEventHandler(this.gvEmpAttendance_Scroll);
            // 
            // ColId
            // 
            this.ColId.DataPropertyName = "Id";
            this.ColId.FillWeight = 13.16101F;
            resources.ApplyResources(this.ColId, "ColId");
            this.ColId.Name = "ColId";
            this.ColId.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ColShift
            // 
            this.ColShift.DataPropertyName = "FK_ShiftID";
            this.ColShift.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.ColShift.FillWeight = 25F;
            this.ColShift.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.ColShift, "ColShift");
            this.ColShift.Name = "ColShift";
            // 
            // ColAttandanceType
            // 
            this.ColAttandanceType.DataPropertyName = "FK_AttendanceTypeID";
            this.ColAttandanceType.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.ColAttandanceType.FillWeight = 40.02251F;
            this.ColAttandanceType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.ColAttandanceType, "ColAttandanceType");
            this.ColAttandanceType.Name = "ColAttandanceType";
            // 
            // ColAttendanceTime
            // 
            this.ColAttendanceTime.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ColAttendanceTime.DataPropertyName = "AttendanceTime";
            this.ColAttendanceTime.FillWeight = 657.868F;
            resources.ApplyResources(this.ColAttendanceTime, "ColAttendanceTime");
            this.ColAttendanceTime.Name = "ColAttendanceTime";
            this.ColAttendanceTime.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // dtAttandanceDate
            // 
            resources.ApplyResources(this.dtAttandanceDate, "dtAttandanceDate");
            this.dtAttandanceDate.BackColor = System.Drawing.Color.Transparent;
            this.dtAttandanceDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtAttandanceDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtAttandanceDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtAttandanceDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtAttandanceDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtAttandanceDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtAttandanceDate.Checked = true;
            this.dtAttandanceDate.DisbaleDateTimeFormat = true;
            this.errProvider.SetError(this.dtAttandanceDate, resources.GetString("dtAttandanceDate.Error"));
            this.dtAttandanceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtAttandanceDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtAttandanceDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtAttandanceDate, ((int)(resources.GetObject("dtAttandanceDate.IconPadding"))));
            this.dtAttandanceDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtAttandanceDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtAttandanceDate.Name = "dtAttandanceDate";
            this.dtAttandanceDate.Value = new System.DateTime(2019, 5, 18, 12, 49, 16, 211);
            // 
            // cmbLeaveType
            // 
            resources.ApplyResources(this.cmbLeaveType, "cmbLeaveType");
            this.cmbLeaveType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLeaveType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLeaveType.DropDownHeight = 300;
            this.cmbLeaveType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbLeaveType, resources.GetString("cmbLeaveType.Error"));
            this.cmbLeaveType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbLeaveType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbLeaveType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbLeaveType, ((int)(resources.GetObject("cmbLeaveType.IconPadding"))));
            this.cmbLeaveType.Name = "cmbLeaveType";
            // 
            // cmbLeaveMode
            // 
            resources.ApplyResources(this.cmbLeaveMode, "cmbLeaveMode");
            this.cmbLeaveMode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLeaveMode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLeaveMode.DropDownHeight = 300;
            this.cmbLeaveMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbLeaveMode, resources.GetString("cmbLeaveMode.Error"));
            this.cmbLeaveMode.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbLeaveMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbLeaveMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbLeaveMode, ((int)(resources.GetObject("cmbLeaveMode.IconPadding"))));
            this.cmbLeaveMode.Name = "cmbLeaveMode";
            this.cmbLeaveMode.SelectedIndexChanged += new System.EventHandler(this.cmbLeaveMode_SelectedIndexChanged);
            // 
            // lblLeaveType
            // 
            resources.ApplyResources(this.lblLeaveType, "lblLeaveType");
            this.errProvider.SetError(this.lblLeaveType, resources.GetString("lblLeaveType.Error"));
            this.errProvider.SetIconAlignment(this.lblLeaveType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLeaveType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblLeaveType, ((int)(resources.GetObject("lblLeaveType.IconPadding"))));
            this.lblLeaveType.Name = "lblLeaveType";
            this.lblLeaveType.RequiredField = false;
            // 
            // lblLeaveMode
            // 
            resources.ApplyResources(this.lblLeaveMode, "lblLeaveMode");
            this.errProvider.SetError(this.lblLeaveMode, resources.GetString("lblLeaveMode.Error"));
            this.errProvider.SetIconAlignment(this.lblLeaveMode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblLeaveMode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblLeaveMode, ((int)(resources.GetObject("lblLeaveMode.IconPadding"))));
            this.lblLeaveMode.Name = "lblLeaveMode";
            this.lblLeaveMode.RequiredField = false;
            // 
            // lblAttandanceDate
            // 
            resources.ApplyResources(this.lblAttandanceDate, "lblAttandanceDate");
            this.errProvider.SetError(this.lblAttandanceDate, resources.GetString("lblAttandanceDate.Error"));
            this.errProvider.SetIconAlignment(this.lblAttandanceDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAttandanceDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAttandanceDate, ((int)(resources.GetObject("lblAttandanceDate.IconPadding"))));
            this.lblAttandanceDate.Name = "lblAttandanceDate";
            this.lblAttandanceDate.RequiredField = false;
            // 
            // lblEmp
            // 
            resources.ApplyResources(this.lblEmp, "lblEmp");
            this.errProvider.SetError(this.lblEmp, resources.GetString("lblEmp.Error"));
            this.errProvider.SetIconAlignment(this.lblEmp, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblEmp.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblEmp, ((int)(resources.GetObject("lblEmp.IconPadding"))));
            this.lblEmp.Name = "lblEmp";
            this.lblEmp.RequiredField = false;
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
            // AttendanceView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlAttendanceHd);
            this.Name = "AttendanceView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.AttendanceView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.AttendanceView_atInitialise);
            this.atAfterInitialise += new atACCFramework.BaseClasses.AfterInitialiseEventHandler(this.AttendanceView_atAfterInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.AttendanceView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.AttendanceView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.AttendanceView_atDelete);
            this.atAfterSave += new atACCFramework.BaseClasses.AfterSaveClickEventHandler(this.AttendanceView_atAfterSave);
            this.atAfterDelete += new atACCFramework.BaseClasses.AfterDeleteEventHandler(this.AttendanceView_atAfterDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.AttendanceView_atValidate);
            this.atPrint += new atACCFramework.BaseClasses.OnPrintEventHandler(this.AttendanceView_atPrint);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.AttendanceView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.AttendanceView_atBeforeSearch);
            this.Controls.SetChildIndex(this.pnlAttendanceHd, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlAttendanceHd.ResumeLayout(false);
            this.pnlAttendanceHd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpAttendance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bsrcEmpAttendance)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlAttendanceHd;
        private atACCFramework.UserControls.atLabel lblLeaveType;
        private atACCFramework.UserControls.atLabel lblLeaveMode;
        private atACCFramework.UserControls.atLabel lblAttandanceDate;
        private atACCFramework.UserControls.atLabel lblEmp;
        private atACCFramework.UserControls.ComboBoxExt cmbLeaveType;
        private atACCFramework.UserControls.ComboBoxExt cmbLeaveMode;
        private atACCFramework.UserControls.atDateTimePicker dtAttandanceDate;
        private System.Windows.Forms.BindingSource bsrcEmpAttendance;
        public atACCFramework.UserControls.atGridView gvEmpAttendance;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private System.Windows.Forms.Label lblCancelledStatus;
        private atACCFramework.UserControls.TextBoxExt txtOverTime;
        private atACCFramework.UserControls.atLabel lblOverTime;
        private atACCFramework.UserControls.atLabel lblhours;
        private atACCFramework.UserControls.atButton btnLieveRequest;
        private System.Windows.Forms.Label lblLeaveVoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColId;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColShift;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColAttandanceType;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColAttendanceTime;
    }
}