namespace atACC.ADM.Tools
{
    partial class EditLockView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditLockView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new atACCFramework.UserControls.atLabel();
            this.cmbLoginUser = new atACCFramework.UserControls.ComboBoxExt();
            this.atPanel2 = new atACCFramework.UserControls.atPanel();
            this.btnClose = new atACCFramework.UserControls.atButton();
            this.btnApply = new atACCFramework.UserControls.atButton();
            this.dgEditLocks = new atACCFramework.UserControls.atGridView();
            this.colTransactions = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpBox = new atACCFramework.UserControls.atGroupBox();
            this.radUnlock = new atACCFramework.UserControls.atRadioButton();
            this.btnSet = new atACCFramework.UserControls.atButton();
            this.dtDate = new atACCFramework.UserControls.atDateTimePicker();
            this.radLock = new atACCFramework.UserControls.atRadioButton();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.txtDays = new atACCFramework.UserControls.TextBoxExt();
            this.radEntriesbeforedays = new atACCFramework.UserControls.atRadioButton();
            this.radUptoDate = new atACCFramework.UserControls.atRadioButton();
            this.bindEditLocks = new System.Windows.Forms.BindingSource(this.components);
            this.pnlHeading = new System.Windows.Forms.Panel();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.atPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgEditLocks)).BeginInit();
            this.grpBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindEditLocks)).BeginInit();
            this.pnlHeading.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            this.label1.RequiredField = false;
            // 
            // cmbLoginUser
            // 
            resources.ApplyResources(this.cmbLoginUser, "cmbLoginUser");
            this.cmbLoginUser.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLoginUser.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLoginUser.DropDownHeight = 300;
            this.cmbLoginUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoginUser.FormattingEnabled = true;
            this.cmbLoginUser.Name = "cmbLoginUser";
            this.cmbLoginUser.SelectedIndexChanged += new System.EventHandler(this.cmbLoginUser_SelectedIndexChanged);
            // 
            // atPanel2
            // 
            resources.ApplyResources(this.atPanel2, "atPanel2");
            this.atPanel2.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel2.Controls.Add(this.btnClose);
            this.atPanel2.Controls.Add(this.btnApply);
            this.atPanel2.Name = "atPanel2";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnApply
            // 
            resources.ApplyResources(this.btnApply, "btnApply");
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnApply.FlatAppearance.BorderSize = 0;
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.btnApply.Name = "btnApply";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // dgEditLocks
            // 
            resources.ApplyResources(this.dgEditLocks, "dgEditLocks");
            this.dgEditLocks.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgEditLocks.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgEditLocks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgEditLocks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgEditLocks.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTransactions});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgEditLocks.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgEditLocks.EnableHeadersVisualStyles = false;
            this.dgEditLocks.EnterKeyNavigation = false;
            this.dgEditLocks.LastKey = System.Windows.Forms.Keys.None;
            this.dgEditLocks.Name = "dgEditLocks";
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgEditLocks.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgEditLocks.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgEditLocks_CellBeginEdit);
            this.dgEditLocks.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgEditLocks_CellEnter);
            // 
            // colTransactions
            // 
            this.colTransactions.DataPropertyName = "TransactionName";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colTransactions.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.colTransactions, "colTransactions");
            this.colTransactions.Name = "colTransactions";
            this.colTransactions.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // grpBox
            // 
            resources.ApplyResources(this.grpBox, "grpBox");
            this.grpBox.BackColor = System.Drawing.Color.Transparent;
            this.grpBox.Controls.Add(this.radUnlock);
            this.grpBox.Controls.Add(this.btnSet);
            this.grpBox.Controls.Add(this.dtDate);
            this.grpBox.Controls.Add(this.radLock);
            this.grpBox.Controls.Add(this.atLabel1);
            this.grpBox.Controls.Add(this.txtDays);
            this.grpBox.Controls.Add(this.radEntriesbeforedays);
            this.grpBox.Controls.Add(this.radUptoDate);
            this.grpBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grpBox.Name = "grpBox";
            this.grpBox.TabStop = false;
            // 
            // radUnlock
            // 
            resources.ApplyResources(this.radUnlock, "radUnlock");
            this.radUnlock.Checked = true;
            this.radUnlock.Name = "radUnlock";
            this.radUnlock.TabStop = true;
            this.radUnlock.UseVisualStyleBackColor = true;
            // 
            // btnSet
            // 
            resources.ApplyResources(this.btnSet, "btnSet");
            this.btnSet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSet.FlatAppearance.BorderSize = 0;
            this.btnSet.ForeColor = System.Drawing.Color.White;
            this.btnSet.Name = "btnSet";
            this.btnSet.UseVisualStyleBackColor = false;
            this.btnSet.Click += new System.EventHandler(this.btnSet_Click);
            // 
            // dtDate
            // 
            resources.ApplyResources(this.dtDate, "dtDate");
            this.dtDate.BackColor = System.Drawing.Color.Transparent;
            this.dtDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtDate.Checked = true;
            this.dtDate.DisbaleDateTimeFormat = false;
            this.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtDate.Name = "dtDate";
            this.dtDate.Value = new System.DateTime(2019, 8, 16, 9, 40, 50, 768);
            // 
            // radLock
            // 
            resources.ApplyResources(this.radLock, "radLock");
            this.radLock.Name = "radLock";
            this.radLock.UseVisualStyleBackColor = true;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // txtDays
            // 
            resources.ApplyResources(this.txtDays, "txtDays");
            this.txtDays.BackColor = System.Drawing.SystemColors.Window;
            this.txtDays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDays.Format = null;
            this.txtDays.isAllowNegative = false;
            this.txtDays.isAllowSpecialChar = false;
            this.txtDays.isNumeric = false;
            this.txtDays.isTouchable = false;
            this.txtDays.Name = "txtDays";
            this.txtDays.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // radEntriesbeforedays
            // 
            resources.ApplyResources(this.radEntriesbeforedays, "radEntriesbeforedays");
            this.radEntriesbeforedays.Name = "radEntriesbeforedays";
            this.radEntriesbeforedays.UseVisualStyleBackColor = true;
            // 
            // radUptoDate
            // 
            resources.ApplyResources(this.radUptoDate, "radUptoDate");
            this.radUptoDate.Name = "radUptoDate";
            this.radUptoDate.UseVisualStyleBackColor = true;
            // 
            // pnlHeading
            // 
            resources.ApplyResources(this.pnlHeading, "pnlHeading");
            this.pnlHeading.BackColor = System.Drawing.SystemColors.Window;
            this.pnlHeading.Controls.Add(this.lblHeading);
            this.pnlHeading.Name = "pnlHeading";
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Controls.Add(this.cmbLoginUser);
            this.pnlMain.Controls.Add(this.dgEditLocks);
            this.pnlMain.Controls.Add(this.atPanel2);
            this.pnlMain.Controls.Add(this.grpBox);
            this.pnlMain.Name = "pnlMain";
            // 
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.button1.ForeColor = System.Drawing.Color.DarkGray;
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            this.button1.MouseEnter += new System.EventHandler(this.button1_MouseEnter);
            this.button1.MouseLeave += new System.EventHandler(this.button1_MouseLeave);
            // 
            // EditLockView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeading);
            this.Name = "EditLockView";
            this.Load += new System.EventHandler(this.EditLockView_Load);
            this.atPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgEditLocks)).EndInit();
            this.grpBox.ResumeLayout(false);
            this.grpBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindEditLocks)).EndInit();
            this.pnlHeading.ResumeLayout(false);
            this.pnlHeading.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel label1;
        private atACCFramework.UserControls.ComboBoxExt cmbLoginUser;
        private atACCFramework.UserControls.atPanel atPanel2;
        private atACCFramework.UserControls.atButton btnClose;
        private atACCFramework.UserControls.atButton btnApply;
        private atACCFramework.UserControls.atGridView dgEditLocks;
        private atACCFramework.UserControls.atGroupBox grpBox;
        private atACCFramework.UserControls.atDateTimePicker dtDate;
        private atACCFramework.UserControls.atRadioButton radLock;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtDays;
        private atACCFramework.UserControls.atRadioButton radEntriesbeforedays;
        private atACCFramework.UserControls.atRadioButton radUptoDate;
        private System.Windows.Forms.BindingSource bindEditLocks;
        private atACCFramework.UserControls.atButton btnSet;
        private atACCFramework.UserControls.atRadioButton radUnlock;
        private System.Windows.Forms.Panel pnlHeading;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTransactions;
        private System.Windows.Forms.Button button1;
    }
}