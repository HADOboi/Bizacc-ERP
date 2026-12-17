namespace atACC.ANI.Transactions.SubForms
{
    partial class PIListView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PIListView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dgVouchers = new atACCFramework.UserControls.atGridView();
            this.col_Vno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PartysName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_GrandTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Remarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.dtFrom = new atACCFramework.UserControls.atDateTimePicker();
            this.lblVoucherDate = new atACCFramework.UserControls.atLabel();
            this.dtTo = new atACCFramework.UserControls.atDateTimePicker();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.btnShow = new atACCFramework.UserControls.atButton();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgVouchers)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dgVouchers);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // dgVouchers
            // 
            this.dgVouchers.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgVouchers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgVouchers, "dgVouchers");
            this.dgVouchers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVouchers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgVouchers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgVouchers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Vno,
            this.col_VDate,
            this.col_PartysName,
            this.col_GrandTotal,
            this.col_Remarks,
            this.col_Select});
            this.dgVouchers.EnableHeadersVisualStyles = false;
            this.dgVouchers.EnterKeyNavigation = false;
            this.dgVouchers.LastKey = System.Windows.Forms.Keys.None;
            this.dgVouchers.Name = "dgVouchers";
            this.dgVouchers.sGridID = null;
            this.dgVouchers.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgVouchers_CellBeginEdit);
            // 
            // col_Vno
            // 
            this.col_Vno.DataPropertyName = "VoucherNo";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.col_Vno.DefaultCellStyle = dataGridViewCellStyle3;
            this.col_Vno.FillWeight = 90F;
            resources.ApplyResources(this.col_Vno, "col_Vno");
            this.col_Vno.Name = "col_Vno";
            this.col_Vno.ReadOnly = true;
            // 
            // col_VDate
            // 
            this.col_VDate.DataPropertyName = "VoucherDate";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_VDate.DefaultCellStyle = dataGridViewCellStyle4;
            this.col_VDate.FillWeight = 101.7711F;
            resources.ApplyResources(this.col_VDate, "col_VDate");
            this.col_VDate.Name = "col_VDate";
            this.col_VDate.ReadOnly = true;
            // 
            // col_PartysName
            // 
            this.col_PartysName.DataPropertyName = "PartysName";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.col_PartysName.DefaultCellStyle = dataGridViewCellStyle5;
            this.col_PartysName.FillWeight = 168.8268F;
            resources.ApplyResources(this.col_PartysName, "col_PartysName");
            this.col_PartysName.Name = "col_PartysName";
            this.col_PartysName.ReadOnly = true;
            // 
            // col_GrandTotal
            // 
            this.col_GrandTotal.DataPropertyName = "GrandTotal";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_GrandTotal.DefaultCellStyle = dataGridViewCellStyle6;
            this.col_GrandTotal.FillWeight = 101.7711F;
            resources.ApplyResources(this.col_GrandTotal, "col_GrandTotal");
            this.col_GrandTotal.Name = "col_GrandTotal";
            this.col_GrandTotal.ReadOnly = true;
            // 
            // col_Remarks
            // 
            this.col_Remarks.DataPropertyName = "Remarks";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.col_Remarks.DefaultCellStyle = dataGridViewCellStyle7;
            this.col_Remarks.FillWeight = 101.7711F;
            resources.ApplyResources(this.col_Remarks, "col_Remarks");
            this.col_Remarks.Name = "col_Remarks";
            this.col_Remarks.ReadOnly = true;
            // 
            // col_Select
            // 
            this.col_Select.DataPropertyName = "Selected";
            this.col_Select.FillWeight = 60.9137F;
            resources.ApplyResources(this.col_Select, "col_Select");
            this.col_Select.Name = "col_Select";
            this.col_Select.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Select.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // dtFrom
            // 
            resources.ApplyResources(this.dtFrom, "dtFrom");
            this.dtFrom.BackColor = System.Drawing.Color.Transparent;
            this.dtFrom.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtFrom.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtFrom.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtFrom.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtFrom.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtFrom.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtFrom.Checked = true;
            this.dtFrom.DisableCheckingFinancialPeriod = false;
            this.dtFrom.DisbaleDateTimeFormat = false;
            this.dtFrom.DisbaleShortDateTimeFormat = false;
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.TabStop = false;
            this.dtFrom.Value = new System.DateTime(2019, 5, 21, 10, 16, 41, 985);
            // 
            // lblVoucherDate
            // 
            resources.ApplyResources(this.lblVoucherDate, "lblVoucherDate");
            this.lblVoucherDate.Editable = false;
            this.lblVoucherDate.Edited = false;
            this.lblVoucherDate.Name = "lblVoucherDate";
            this.lblVoucherDate.RequiredField = false;
            // 
            // dtTo
            // 
            resources.ApplyResources(this.dtTo, "dtTo");
            this.dtTo.BackColor = System.Drawing.Color.Transparent;
            this.dtTo.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtTo.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtTo.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtTo.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtTo.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtTo.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtTo.Checked = true;
            this.dtTo.DisableCheckingFinancialPeriod = false;
            this.dtTo.DisbaleDateTimeFormat = false;
            this.dtTo.DisbaleShortDateTimeFormat = false;
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtTo.Name = "dtTo";
            this.dtTo.TabStop = false;
            this.dtTo.Value = new System.DateTime(2019, 5, 21, 10, 16, 41, 985);
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnShow.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnShow, "btnShow");
            this.btnShow.ForeColor = System.Drawing.Color.White;
            this.btnShow.Name = "btnShow";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // PIListView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblVoucherDate);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dtTo);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.dtFrom);
            this.Controls.Add(this.lblHeading);
            this.Name = "PIListView";
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgVouchers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.Panel panel1;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atGridView dgVouchers;
        private atACCFramework.UserControls.atDateTimePicker dtFrom;
        private atACCFramework.UserControls.atLabel lblVoucherDate;
        private atACCFramework.UserControls.atDateTimePicker dtTo;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atButton btnShow;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Vno;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PartysName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_GrandTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Remarks;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_Select;
    }
}