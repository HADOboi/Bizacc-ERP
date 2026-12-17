namespace atACC.ANI.Masters
{
    partial class BudgetView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BudgetView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlBudget = new atACCFramework.UserControls.atPanel();
            this.txtBudgetName = new atACCFramework.UserControls.TextBoxExt();
            this.lblEndDate = new atACCFramework.UserControls.atLabel();
            this.dtFromDate = new atACCFramework.UserControls.atDateTimePicker();
            this.dtTodate = new atACCFramework.UserControls.atDateTimePicker();
            this.lblBudgetName = new atACCFramework.UserControls.atLabel();
            this.lblStartDate = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.txtTotal = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.dgBudget = new atACCFramework.UserControls.atGridView();
            this.colSlno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTypeofAccount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeadLedName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFixed = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.cmdAllocate = new atACCFramework.UserControls.atButton();
            this.txtAmountAssigned = new atACCFramework.UserControls.TextBoxExt();
            this.cmbAccountGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblAccountGroup = new atACCFramework.UserControls.atLabel();
            this.lblAmountAssigned = new atACCFramework.UserControls.atLabel();
            this.bindBudget = new System.Windows.Forms.BindingSource(this.components);
            this.pnlOptionalBar = new atACCFramework.UserControls.atGradientPanel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlBudget.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgBudget)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindBudget)).BeginInit();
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
            // pnlBudget
            // 
            resources.ApplyResources(this.pnlBudget, "pnlBudget");
            this.pnlBudget.BackColor = System.Drawing.SystemColors.Window;
            this.pnlBudget.Controls.Add(this.txtBudgetName);
            this.pnlBudget.Controls.Add(this.lblEndDate);
            this.pnlBudget.Controls.Add(this.dtFromDate);
            this.pnlBudget.Controls.Add(this.dtTodate);
            this.pnlBudget.Controls.Add(this.lblBudgetName);
            this.pnlBudget.Controls.Add(this.lblStartDate);
            this.pnlBudget.Name = "pnlBudget";
            // 
            // txtBudgetName
            // 
            resources.ApplyResources(this.txtBudgetName, "txtBudgetName");
            this.txtBudgetName.BackColor = System.Drawing.SystemColors.Window;
            this.txtBudgetName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBudgetName.Format = null;
            this.txtBudgetName.isAllowNegative = false;
            this.txtBudgetName.isAllowSpecialChar = false;
            this.txtBudgetName.isNumbersOnly = false;
            this.txtBudgetName.isNumeric = false;
            this.txtBudgetName.isTouchable = false;
            this.txtBudgetName.Name = "txtBudgetName";
            this.txtBudgetName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblEndDate
            // 
            resources.ApplyResources(this.lblEndDate, "lblEndDate");
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.RequiredField = false;
            // 
            // dtFromDate
            // 
            this.dtFromDate.BackColor = System.Drawing.Color.Transparent;
            this.dtFromDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtFromDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtFromDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtFromDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtFromDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtFromDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtFromDate.Checked = true;
            resources.ApplyResources(this.dtFromDate, "dtFromDate");
            this.dtFromDate.DisbaleDateTimeFormat = false;
            this.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFromDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtFromDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtFromDate.Name = "dtFromDate";
            this.dtFromDate.Value = new System.DateTime(2019, 6, 9, 18, 0, 4, 436);
            // 
            // dtTodate
            // 
            resources.ApplyResources(this.dtTodate, "dtTodate");
            this.dtTodate.BackColor = System.Drawing.Color.Transparent;
            this.dtTodate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtTodate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtTodate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtTodate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtTodate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtTodate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtTodate.Checked = true;
            this.dtTodate.DisbaleDateTimeFormat = false;
            this.dtTodate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTodate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtTodate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtTodate.Name = "dtTodate";
            this.dtTodate.Value = new System.DateTime(2019, 6, 9, 18, 0, 4, 389);
            // 
            // lblBudgetName
            // 
            resources.ApplyResources(this.lblBudgetName, "lblBudgetName");
            this.lblBudgetName.Name = "lblBudgetName";
            this.lblBudgetName.RequiredField = false;
            // 
            // lblStartDate
            // 
            resources.ApplyResources(this.lblStartDate, "lblStartDate");
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.txtTotal);
            this.pnlMain.Controls.Add(this.atLabel6);
            this.pnlMain.Controls.Add(this.dgBudget);
            this.pnlMain.Controls.Add(this.cmdAllocate);
            this.pnlMain.Controls.Add(this.txtAmountAssigned);
            this.pnlMain.Controls.Add(this.cmbAccountGroup);
            this.pnlMain.Controls.Add(this.lblAccountGroup);
            this.pnlMain.Controls.Add(this.lblAmountAssigned);
            this.pnlMain.Name = "pnlMain";
            // 
            // txtTotal
            // 
            resources.ApplyResources(this.txtTotal, "txtTotal");
            this.txtTotal.BackColor = System.Drawing.SystemColors.Window;
            this.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTotal.Format = null;
            this.txtTotal.isAllowNegative = true;
            this.txtTotal.isAllowSpecialChar = false;
            this.txtTotal.isNumbersOnly = false;
            this.txtTotal.isNumeric = true;
            this.txtTotal.isTouchable = false;
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel6
            // 
            resources.ApplyResources(this.atLabel6, "atLabel6");
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            // 
            // dgBudget
            // 
            this.dgBudget.AllowUserToAddRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgBudget.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.dgBudget, "dgBudget");
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgBudget.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgBudget.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgBudget.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSlno,
            this.colTypeofAccount,
            this.colHeadLedName,
            this.colAmount,
            this.colFixed});
            this.dgBudget.EnableHeadersVisualStyles = false;
            this.dgBudget.EnterKeyNavigation = false;
            this.dgBudget.LastKey = System.Windows.Forms.Keys.None;
            this.dgBudget.Name = "dgBudget";
            this.dgBudget.RowHeadersVisible = false;
            this.dgBudget.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgBudget_CellEndEdit);
            this.dgBudget.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgBudget_CellValidating);
            // 
            // colSlno
            // 
            this.colSlno.DataPropertyName = "Slno";
            resources.ApplyResources(this.colSlno, "colSlno");
            this.colSlno.Name = "colSlno";
            this.colSlno.ReadOnly = true;
            // 
            // colTypeofAccount
            // 
            this.colTypeofAccount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTypeofAccount.DataPropertyName = "TypeofAccount";
            this.colTypeofAccount.FillWeight = 43.75F;
            resources.ApplyResources(this.colTypeofAccount, "colTypeofAccount");
            this.colTypeofAccount.Name = "colTypeofAccount";
            this.colTypeofAccount.ReadOnly = true;
            // 
            // colHeadLedName
            // 
            this.colHeadLedName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colHeadLedName.DataPropertyName = "AccountorGroupName";
            this.colHeadLedName.FillWeight = 156.25F;
            resources.ApplyResources(this.colHeadLedName, "colHeadLedName");
            this.colHeadLedName.Name = "colHeadLedName";
            this.colHeadLedName.ReadOnly = true;
            // 
            // colAmount
            // 
            this.colAmount.DataPropertyName = "DcmAmount";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N2";
            dataGridViewCellStyle6.NullValue = null;
            this.colAmount.DefaultCellStyle = dataGridViewCellStyle6;
            resources.ApplyResources(this.colAmount, "colAmount");
            this.colAmount.Name = "colAmount";
            // 
            // colFixed
            // 
            this.colFixed.DataPropertyName = "FixedStatus";
            resources.ApplyResources(this.colFixed, "colFixed");
            this.colFixed.Name = "colFixed";
            // 
            // cmdAllocate
            // 
            this.cmdAllocate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.cmdAllocate.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.cmdAllocate, "cmdAllocate");
            this.cmdAllocate.ForeColor = System.Drawing.Color.White;
            this.cmdAllocate.Name = "cmdAllocate";
            this.cmdAllocate.TabStop = false;
            this.cmdAllocate.UseVisualStyleBackColor = false;
            this.cmdAllocate.Click += new System.EventHandler(this.cmdAllocate_Click);
            // 
            // txtAmountAssigned
            // 
            resources.ApplyResources(this.txtAmountAssigned, "txtAmountAssigned");
            this.txtAmountAssigned.BackColor = System.Drawing.SystemColors.Window;
            this.txtAmountAssigned.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountAssigned.Format = null;
            this.txtAmountAssigned.isAllowNegative = true;
            this.txtAmountAssigned.isAllowSpecialChar = false;
            this.txtAmountAssigned.isNumbersOnly = false;
            this.txtAmountAssigned.isNumeric = true;
            this.txtAmountAssigned.isTouchable = false;
            this.txtAmountAssigned.Name = "txtAmountAssigned";
            this.txtAmountAssigned.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbAccountGroup
            // 
            resources.ApplyResources(this.cmbAccountGroup, "cmbAccountGroup");
            this.cmbAccountGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAccountGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAccountGroup.DropDownHeight = 300;
            this.cmbAccountGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAccountGroup.FormattingEnabled = true;
            this.cmbAccountGroup.Name = "cmbAccountGroup";
            this.cmbAccountGroup.SelectedIndexChanged += new System.EventHandler(this.cmbAccountGroup_SelectedIndexChanged);
            // 
            // lblAccountGroup
            // 
            resources.ApplyResources(this.lblAccountGroup, "lblAccountGroup");
            this.lblAccountGroup.Name = "lblAccountGroup";
            this.lblAccountGroup.RequiredField = false;
            // 
            // lblAmountAssigned
            // 
            resources.ApplyResources(this.lblAmountAssigned, "lblAmountAssigned");
            this.lblAmountAssigned.Name = "lblAmountAssigned";
            this.lblAmountAssigned.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            this.pnlOptionalBar.AllowMultiSelect = false;
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.Angle = 120F;
            this.pnlOptionalBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.pnlOptionalBar.BottomColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(67)))), ((int)(((byte)(108)))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Selected = false;
            this.pnlOptionalBar.TextAdjestmentHeight = 0;
            this.pnlOptionalBar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.pnlOptionalBar.TopColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(227)))), ((int)(((byte)(240)))));
            // 
            // BudgetView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlBudget);
            this.Name = "BudgetView";
            this.atSaveClick += new atACCFramework.BaseClasses.SaveClickEventHandler(this.BudgetView_atSaveClick);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.BudgetView_atInitialise);
            this.atNewClick += new atACCFramework.BaseClasses.NewClickEventHandler(this.BudgetView_atNewClick);
            this.atAfterEditClick += new atACCFramework.BaseClasses.AfterEditClickEventHandler(this.BudgetView_atAfterEditClick);
            this.atDelete += new atACCFramework.BaseClasses.DeleteClickEventHandler(this.BudgetView_atDelete);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.BudgetView_atValidate);
            this.atAfterSearch += new atACCFramework.BaseClasses.AfterSearchEventHandler(this.BudgetView_atAfterSearch);
            this.atBeforeSearch += new atACCFramework.BaseClasses.BeforeSearchEventHandler(this.BudgetView_atBeforeSearch);
            this.Controls.SetChildIndex(this.pnlBudget, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlBudget.ResumeLayout(false);
            this.pnlBudget.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgBudget)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindBudget)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlBudget;
        private atACCFramework.UserControls.atDateTimePicker dtTodate;
        private atACCFramework.UserControls.atLabel lblEndDate;
        private atACCFramework.UserControls.atDateTimePicker dtFromDate;
        private atACCFramework.UserControls.atLabel lblStartDate;
        private atACCFramework.UserControls.atLabel lblBudgetName;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.TextBoxExt txtTotal;
        private atACCFramework.UserControls.atLabel atLabel6;
        private atACCFramework.UserControls.atGridView dgBudget;
        private atACCFramework.UserControls.atButton cmdAllocate;
        private atACCFramework.UserControls.TextBoxExt txtAmountAssigned;
        private atACCFramework.UserControls.atLabel lblAmountAssigned;
        private atACCFramework.UserControls.ComboBoxExt cmbAccountGroup;
        private atACCFramework.UserControls.atLabel lblAccountGroup;
        private System.Windows.Forms.BindingSource bindBudget;
        private atACCFramework.UserControls.TextBoxExt txtBudgetName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSlno;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTypeofAccount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeadLedName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colFixed;
        private atACCFramework.UserControls.atGradientPanel pnlOptionalBar;
    }
}