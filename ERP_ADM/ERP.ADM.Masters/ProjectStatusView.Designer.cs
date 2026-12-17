namespace atACC.ADM.Masters
{
    partial class ProjectStatusView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProjectStatusView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnClose = new System.Windows.Forms.Button();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.btnDelete = new atACCFramework.UserControls.atButton();
            this.btnNew = new atACCFramework.UserControls.atButton();
            this.btnSave = new atACCFramework.UserControls.atButton();
            this.pnlProjectStatus = new atACCFramework.UserControls.atPanel();
            this.dgvProjectStatus = new atACCFramework.UserControls.atGridView();
            this.col_Remarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblNote4 = new atACCFramework.UserControls.atLabel();
            this.lblNote3 = new atACCFramework.UserControls.atLabel();
            this.lblNote2 = new atACCFramework.UserControls.atLabel();
            this.lblNote1 = new atACCFramework.UserControls.atLabel();
            this.txtNote4 = new atACCFramework.UserControls.TextBoxExt();
            this.txtNote3 = new atACCFramework.UserControls.TextBoxExt();
            this.txtNote2 = new atACCFramework.UserControls.TextBoxExt();
            this.txtNote1 = new atACCFramework.UserControls.TextBoxExt();
            this.lblDescription = new atACCFramework.UserControls.atLabel();
            this.txtDescription = new atACCFramework.UserControls.TextBoxExt();
            this.dtpStatusChangedDate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblStatusChangedDate = new atACCFramework.UserControls.atLabel();
            this.cmbProjectStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblProjectStatus = new atACCFramework.UserControls.atLabel();
            this.cmbProjectList = new atACCFramework.UserControls.ComboBoxExt();
            this.lblProjectList = new atACCFramework.UserControls.atLabel();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.bindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pnlMain.SuspendLayout();
            this.pnlProjectStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProjectStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.errProvider.SetError(this.btnClose, resources.GetString("btnClose.Error"));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.errProvider.SetIconAlignment(this.btnClose, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnClose.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnClose, ((int)(resources.GetObject("btnClose.IconPadding"))));
            this.btnClose.Name = "btnClose";
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.btnDelete);
            this.pnlMain.Controls.Add(this.btnNew);
            this.pnlMain.Controls.Add(this.btnSave);
            this.pnlMain.Controls.Add(this.pnlProjectStatus);
            this.pnlMain.Controls.Add(this.lblNote4);
            this.pnlMain.Controls.Add(this.lblNote3);
            this.pnlMain.Controls.Add(this.lblNote2);
            this.pnlMain.Controls.Add(this.lblNote1);
            this.pnlMain.Controls.Add(this.txtNote4);
            this.pnlMain.Controls.Add(this.txtNote3);
            this.pnlMain.Controls.Add(this.txtNote2);
            this.pnlMain.Controls.Add(this.txtNote1);
            this.pnlMain.Controls.Add(this.lblDescription);
            this.pnlMain.Controls.Add(this.txtDescription);
            this.pnlMain.Controls.Add(this.dtpStatusChangedDate);
            this.pnlMain.Controls.Add(this.lblStatusChangedDate);
            this.pnlMain.Controls.Add(this.cmbProjectStatus);
            this.pnlMain.Controls.Add(this.lblProjectStatus);
            this.pnlMain.Controls.Add(this.cmbProjectList);
            this.pnlMain.Controls.Add(this.lblProjectList);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // btnDelete
            // 
            resources.ApplyResources(this.btnDelete, "btnDelete");
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnDelete, resources.GetString("btnDelete.Error"));
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnDelete, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnDelete.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnDelete, ((int)(resources.GetObject("btnDelete.IconPadding"))));
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnNew
            // 
            resources.ApplyResources(this.btnNew, "btnNew");
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnNew, resources.GetString("btnNew.Error"));
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnNew, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnNew.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnNew, ((int)(resources.GetObject("btnNew.IconPadding"))));
            this.btnNew.Name = "btnNew";
            this.btnNew.UseVisualStyleBackColor = false;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.errProvider.SetError(this.btnSave, resources.GetString("btnSave.Error"));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnSave, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSave.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSave, ((int)(resources.GetObject("btnSave.IconPadding"))));
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // pnlProjectStatus
            // 
            resources.ApplyResources(this.pnlProjectStatus, "pnlProjectStatus");
            this.pnlProjectStatus.BackColor = System.Drawing.SystemColors.Window;
            this.pnlProjectStatus.Controls.Add(this.dgvProjectStatus);
            this.errProvider.SetError(this.pnlProjectStatus, resources.GetString("pnlProjectStatus.Error"));
            this.errProvider.SetIconAlignment(this.pnlProjectStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlProjectStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlProjectStatus, ((int)(resources.GetObject("pnlProjectStatus.IconPadding"))));
            this.pnlProjectStatus.Name = "pnlProjectStatus";
            // 
            // dgvProjectStatus
            // 
            resources.ApplyResources(this.dgvProjectStatus, "dgvProjectStatus");
            this.dgvProjectStatus.AllowUserToAddRows = false;
            this.dgvProjectStatus.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvProjectStatus.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProjectStatus.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvProjectStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvProjectStatus.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Remarks,
            this.col_Date,
            this.col_Status});
            this.dgvProjectStatus.EnableHeadersVisualStyles = false;
            this.dgvProjectStatus.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgvProjectStatus, resources.GetString("dgvProjectStatus.Error"));
            this.errProvider.SetIconAlignment(this.dgvProjectStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgvProjectStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgvProjectStatus, ((int)(resources.GetObject("dgvProjectStatus.IconPadding"))));
            this.dgvProjectStatus.LastKey = System.Windows.Forms.Keys.None;
            this.dgvProjectStatus.Name = "dgvProjectStatus";
            this.dgvProjectStatus.ReadOnly = true;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvProjectStatus.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvProjectStatus.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvProjectStatus.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProjectStatus_CellContentClick);
            // 
            // col_Remarks
            // 
            this.col_Remarks.DataPropertyName = "Remarks";
            resources.ApplyResources(this.col_Remarks, "col_Remarks");
            this.col_Remarks.Name = "col_Remarks";
            this.col_Remarks.ReadOnly = true;
            // 
            // col_Date
            // 
            this.col_Date.DataPropertyName = "date";
            resources.ApplyResources(this.col_Date, "col_Date");
            this.col_Date.Name = "col_Date";
            this.col_Date.ReadOnly = true;
            // 
            // col_Status
            // 
            this.col_Status.DataPropertyName = "status";
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.col_Status.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.col_Status, "col_Status");
            this.col_Status.Name = "col_Status";
            this.col_Status.ReadOnly = true;
            this.col_Status.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // lblNote4
            // 
            resources.ApplyResources(this.lblNote4, "lblNote4");
            this.errProvider.SetError(this.lblNote4, resources.GetString("lblNote4.Error"));
            this.errProvider.SetIconAlignment(this.lblNote4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblNote4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblNote4, ((int)(resources.GetObject("lblNote4.IconPadding"))));
            this.lblNote4.Name = "lblNote4";
            this.lblNote4.RequiredField = false;
            // 
            // lblNote3
            // 
            resources.ApplyResources(this.lblNote3, "lblNote3");
            this.errProvider.SetError(this.lblNote3, resources.GetString("lblNote3.Error"));
            this.errProvider.SetIconAlignment(this.lblNote3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblNote3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblNote3, ((int)(resources.GetObject("lblNote3.IconPadding"))));
            this.lblNote3.Name = "lblNote3";
            this.lblNote3.RequiredField = false;
            // 
            // lblNote2
            // 
            resources.ApplyResources(this.lblNote2, "lblNote2");
            this.errProvider.SetError(this.lblNote2, resources.GetString("lblNote2.Error"));
            this.errProvider.SetIconAlignment(this.lblNote2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblNote2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblNote2, ((int)(resources.GetObject("lblNote2.IconPadding"))));
            this.lblNote2.Name = "lblNote2";
            this.lblNote2.RequiredField = false;
            // 
            // lblNote1
            // 
            resources.ApplyResources(this.lblNote1, "lblNote1");
            this.errProvider.SetError(this.lblNote1, resources.GetString("lblNote1.Error"));
            this.errProvider.SetIconAlignment(this.lblNote1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblNote1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblNote1, ((int)(resources.GetObject("lblNote1.IconPadding"))));
            this.lblNote1.Name = "lblNote1";
            this.lblNote1.RequiredField = false;
            // 
            // txtNote4
            // 
            resources.ApplyResources(this.txtNote4, "txtNote4");
            this.txtNote4.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote4.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtNote4, resources.GetString("txtNote4.Error"));
            this.txtNote4.Format = null;
            this.errProvider.SetIconAlignment(this.txtNote4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtNote4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtNote4, ((int)(resources.GetObject("txtNote4.IconPadding"))));
            this.txtNote4.isAllowNegative = false;
            this.txtNote4.isAllowSpecialChar = false;
            this.txtNote4.isNumbersOnly = false;
            this.txtNote4.isNumeric = false;
            this.txtNote4.isTouchable = false;
            this.txtNote4.Name = "txtNote4";
            this.txtNote4.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtNote4.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtNote4_KeyDown);
            // 
            // txtNote3
            // 
            resources.ApplyResources(this.txtNote3, "txtNote3");
            this.txtNote3.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtNote3, resources.GetString("txtNote3.Error"));
            this.txtNote3.Format = null;
            this.errProvider.SetIconAlignment(this.txtNote3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtNote3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtNote3, ((int)(resources.GetObject("txtNote3.IconPadding"))));
            this.txtNote3.isAllowNegative = false;
            this.txtNote3.isAllowSpecialChar = false;
            this.txtNote3.isNumbersOnly = false;
            this.txtNote3.isNumeric = false;
            this.txtNote3.isTouchable = false;
            this.txtNote3.Name = "txtNote3";
            this.txtNote3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtNote2
            // 
            resources.ApplyResources(this.txtNote2, "txtNote2");
            this.txtNote2.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtNote2, resources.GetString("txtNote2.Error"));
            this.txtNote2.Format = null;
            this.errProvider.SetIconAlignment(this.txtNote2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtNote2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtNote2, ((int)(resources.GetObject("txtNote2.IconPadding"))));
            this.txtNote2.isAllowNegative = false;
            this.txtNote2.isAllowSpecialChar = false;
            this.txtNote2.isNumbersOnly = false;
            this.txtNote2.isNumeric = false;
            this.txtNote2.isTouchable = false;
            this.txtNote2.Name = "txtNote2";
            this.txtNote2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtNote1
            // 
            resources.ApplyResources(this.txtNote1, "txtNote1");
            this.txtNote1.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtNote1, resources.GetString("txtNote1.Error"));
            this.txtNote1.Format = null;
            this.errProvider.SetIconAlignment(this.txtNote1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtNote1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtNote1, ((int)(resources.GetObject("txtNote1.IconPadding"))));
            this.txtNote1.isAllowNegative = false;
            this.txtNote1.isAllowSpecialChar = false;
            this.txtNote1.isNumbersOnly = false;
            this.txtNote1.isNumeric = false;
            this.txtNote1.isTouchable = false;
            this.txtNote1.Name = "txtNote1";
            this.txtNote1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblDescription
            // 
            resources.ApplyResources(this.lblDescription, "lblDescription");
            this.errProvider.SetError(this.lblDescription, resources.GetString("lblDescription.Error"));
            this.errProvider.SetIconAlignment(this.lblDescription, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblDescription.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblDescription, ((int)(resources.GetObject("lblDescription.IconPadding"))));
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.RequiredField = false;
            // 
            // txtDescription
            // 
            resources.ApplyResources(this.txtDescription, "txtDescription");
            this.txtDescription.BackColor = System.Drawing.SystemColors.Window;
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtDescription, resources.GetString("txtDescription.Error"));
            this.txtDescription.Format = null;
            this.errProvider.SetIconAlignment(this.txtDescription, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtDescription.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtDescription, ((int)(resources.GetObject("txtDescription.IconPadding"))));
            this.txtDescription.isAllowNegative = false;
            this.txtDescription.isAllowSpecialChar = false;
            this.txtDescription.isNumbersOnly = false;
            this.txtDescription.isNumeric = false;
            this.txtDescription.isTouchable = false;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // dtpStatusChangedDate
            // 
            resources.ApplyResources(this.dtpStatusChangedDate, "dtpStatusChangedDate");
            this.dtpStatusChangedDate.BackColor = System.Drawing.Color.Transparent;
            this.dtpStatusChangedDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpStatusChangedDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtpStatusChangedDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtpStatusChangedDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtpStatusChangedDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtpStatusChangedDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtpStatusChangedDate.Checked = true;
            this.dtpStatusChangedDate.DisbaleDateTimeFormat = false;
            this.errProvider.SetError(this.dtpStatusChangedDate, resources.GetString("dtpStatusChangedDate.Error"));
            this.dtpStatusChangedDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.errProvider.SetIconAlignment(this.dtpStatusChangedDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dtpStatusChangedDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dtpStatusChangedDate, ((int)(resources.GetObject("dtpStatusChangedDate.IconPadding"))));
            this.dtpStatusChangedDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpStatusChangedDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpStatusChangedDate.Name = "dtpStatusChangedDate";
            this.dtpStatusChangedDate.Value = new System.DateTime(2020, 2, 7, 16, 24, 36, 49);
            // 
            // lblStatusChangedDate
            // 
            resources.ApplyResources(this.lblStatusChangedDate, "lblStatusChangedDate");
            this.errProvider.SetError(this.lblStatusChangedDate, resources.GetString("lblStatusChangedDate.Error"));
            this.errProvider.SetIconAlignment(this.lblStatusChangedDate, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStatusChangedDate.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblStatusChangedDate, ((int)(resources.GetObject("lblStatusChangedDate.IconPadding"))));
            this.lblStatusChangedDate.Name = "lblStatusChangedDate";
            this.lblStatusChangedDate.RequiredField = false;
            // 
            // cmbProjectStatus
            // 
            resources.ApplyResources(this.cmbProjectStatus, "cmbProjectStatus");
            this.cmbProjectStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProjectStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProjectStatus.DropDownHeight = 300;
            this.cmbProjectStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbProjectStatus, resources.GetString("cmbProjectStatus.Error"));
            this.cmbProjectStatus.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbProjectStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbProjectStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbProjectStatus, ((int)(resources.GetObject("cmbProjectStatus.IconPadding"))));
            this.cmbProjectStatus.Items.AddRange(new object[] {
            resources.GetString("cmbProjectStatus.Items"),
            resources.GetString("cmbProjectStatus.Items1"),
            resources.GetString("cmbProjectStatus.Items2"),
            resources.GetString("cmbProjectStatus.Items3")});
            this.cmbProjectStatus.Name = "cmbProjectStatus";
            this.cmbProjectStatus.SelectedIndexChanged += new System.EventHandler(this.cmbProjectStatus_SelectedIndexChanged);
            // 
            // lblProjectStatus
            // 
            resources.ApplyResources(this.lblProjectStatus, "lblProjectStatus");
            this.errProvider.SetError(this.lblProjectStatus, resources.GetString("lblProjectStatus.Error"));
            this.errProvider.SetIconAlignment(this.lblProjectStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblProjectStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblProjectStatus, ((int)(resources.GetObject("lblProjectStatus.IconPadding"))));
            this.lblProjectStatus.Name = "lblProjectStatus";
            this.lblProjectStatus.RequiredField = false;
            // 
            // cmbProjectList
            // 
            resources.ApplyResources(this.cmbProjectList, "cmbProjectList");
            this.cmbProjectList.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProjectList.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProjectList.DropDownHeight = 300;
            this.cmbProjectList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbProjectList, resources.GetString("cmbProjectList.Error"));
            this.cmbProjectList.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbProjectList, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbProjectList.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbProjectList, ((int)(resources.GetObject("cmbProjectList.IconPadding"))));
            this.cmbProjectList.Name = "cmbProjectList";
            this.cmbProjectList.SelectedIndexChanged += new System.EventHandler(this.cmbProjectList_SelectedIndexChanged);
            // 
            // lblProjectList
            // 
            resources.ApplyResources(this.lblProjectList, "lblProjectList");
            this.errProvider.SetError(this.lblProjectList, resources.GetString("lblProjectList.Error"));
            this.errProvider.SetIconAlignment(this.lblProjectList, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblProjectList.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblProjectList, ((int)(resources.GetObject("lblProjectList.IconPadding"))));
            this.lblProjectList.Name = "lblProjectList";
            this.lblProjectList.RequiredField = false;
            // 
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // ProjectStatusView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.atLabel1);
            this.Name = "ProjectStatusView";
            this.Load += new System.EventHandler(this.ProjectStatusView_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlProjectStatus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProjectStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.ComboBoxExt cmbProjectStatus;
        private atACCFramework.UserControls.atLabel lblProjectStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbProjectList;
        private atACCFramework.UserControls.atLabel lblProjectList;
        private atACCFramework.UserControls.atDateTimePicker dtpStatusChangedDate;
        private atACCFramework.UserControls.atLabel lblStatusChangedDate;
        private atACCFramework.UserControls.atLabel lblNote4;
        private atACCFramework.UserControls.atLabel lblNote3;
        private atACCFramework.UserControls.atLabel lblNote2;
        private atACCFramework.UserControls.atLabel lblNote1;
        private atACCFramework.UserControls.TextBoxExt txtNote4;
        private atACCFramework.UserControls.TextBoxExt txtNote3;
        private atACCFramework.UserControls.TextBoxExt txtNote2;
        private atACCFramework.UserControls.TextBoxExt txtNote1;
        private atACCFramework.UserControls.atLabel lblDescription;
        private atACCFramework.UserControls.TextBoxExt txtDescription;
        private atACCFramework.UserControls.atPanel pnlProjectStatus;
        private atACCFramework.UserControls.atButton btnDelete;
        private atACCFramework.UserControls.atButton btnSave;
        private atACCFramework.UserControls.atGridView dgvProjectStatus;
        private System.Windows.Forms.BindingSource bindingSource;
        private atACCFramework.UserControls.atButton btnNew;
        private System.Windows.Forms.ErrorProvider errProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Remarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Status;
    }
}