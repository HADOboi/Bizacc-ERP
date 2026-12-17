namespace atACC.Payroll
{
    partial class LeaveRequestAttendanceMappingView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LeaveRequestAttendanceMappingView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtFilterHDR = new atACCFramework.UserControls.TextBoxExt();
            this.lblSearchCriteriaHDR = new System.Windows.Forms.Label();
            this.lblSearchHDR = new System.Windows.Forms.Label();
            this.dgVouchers = new atACCFramework.UserControls.atGridView();
            this.bindHdr = new System.Windows.Forms.BindingSource(this.components);
            this.bindDtl = new System.Windows.Forms.BindingSource(this.components);
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlCommon = new atACCFramework.UserControls.atPanel();
            this.col_Employee = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Vno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_LeaveType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_FromDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ToDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Reason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHdr_Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgVouchers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindHdr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtl)).BeginInit();
            this.pnlCommon.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtFilterHDR
            // 
            resources.ApplyResources(this.txtFilterHDR, "txtFilterHDR");
            this.txtFilterHDR.BackColor = System.Drawing.SystemColors.Window;
            this.txtFilterHDR.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterHDR.Format = null;
            this.txtFilterHDR.isAllowNegative = false;
            this.txtFilterHDR.isAllowSpecialChar = false;
            this.txtFilterHDR.isNumbersOnly = false;
            this.txtFilterHDR.isNumeric = false;
            this.txtFilterHDR.isTouchable = false;
            this.txtFilterHDR.Name = "txtFilterHDR";
            this.txtFilterHDR.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtFilterHDR.TextChanged += new System.EventHandler(this.txtFilterHDR_TextChanged);
            // 
            // lblSearchCriteriaHDR
            // 
            resources.ApplyResources(this.lblSearchCriteriaHDR, "lblSearchCriteriaHDR");
            this.lblSearchCriteriaHDR.Name = "lblSearchCriteriaHDR";
            // 
            // lblSearchHDR
            // 
            resources.ApplyResources(this.lblSearchHDR, "lblSearchHDR");
            this.lblSearchHDR.Name = "lblSearchHDR";
            // 
            // dgVouchers
            // 
            resources.ApplyResources(this.dgVouchers, "dgVouchers");
            this.dgVouchers.AllowUserToAddRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgVouchers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgVouchers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVouchers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgVouchers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgVouchers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Employee,
            this.col_Vno,
            this.col_LeaveType,
            this.col_FromDate,
            this.col_ToDate,
            this.col_Reason,
            this.colHdr_Select});
            this.dgVouchers.EnableHeadersVisualStyles = false;
            this.dgVouchers.EnterKeyNavigation = false;
            this.dgVouchers.LastKey = System.Windows.Forms.Keys.None;
            this.dgVouchers.Name = "dgVouchers";
            this.dgVouchers.ReadOnly = true;
            this.dgVouchers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgVouchers.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgVouchers_MouseDoubleClick);
            // 
            // bindHdr
            // 
            this.bindHdr.AllowNew = false;
            // 
            // bindDtl
            // 
            this.bindDtl.AllowNew = false;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // pnlCommon
            // 
            resources.ApplyResources(this.pnlCommon, "pnlCommon");
            this.pnlCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon.Controls.Add(this.txtFilterHDR);
            this.pnlCommon.Controls.Add(this.dgVouchers);
            this.pnlCommon.Controls.Add(this.lblSearchCriteriaHDR);
            this.pnlCommon.Controls.Add(this.lblSearchHDR);
            this.pnlCommon.Name = "pnlCommon";
            // 
            // col_Employee
            // 
            this.col_Employee.DataPropertyName = "FK_EmployeeID";
            this.col_Employee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_Employee, "col_Employee");
            this.col_Employee.Name = "col_Employee";
            this.col_Employee.ReadOnly = true;
            this.col_Employee.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_Employee.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_Vno
            // 
            this.col_Vno.DataPropertyName = "VoucherNo";
            resources.ApplyResources(this.col_Vno, "col_Vno");
            this.col_Vno.Name = "col_Vno";
            this.col_Vno.ReadOnly = true;
            // 
            // col_LeaveType
            // 
            this.col_LeaveType.DataPropertyName = "FK_LeaveTypeID";
            this.col_LeaveType.FillWeight = 101.7711F;
            this.col_LeaveType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_LeaveType, "col_LeaveType");
            this.col_LeaveType.Name = "col_LeaveType";
            this.col_LeaveType.ReadOnly = true;
            this.col_LeaveType.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.col_LeaveType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // col_FromDate
            // 
            this.col_FromDate.DataPropertyName = "FromDate";
            resources.ApplyResources(this.col_FromDate, "col_FromDate");
            this.col_FromDate.Name = "col_FromDate";
            this.col_FromDate.ReadOnly = true;
            // 
            // col_ToDate
            // 
            this.col_ToDate.DataPropertyName = "ToDate";
            this.col_ToDate.FillWeight = 101.7711F;
            resources.ApplyResources(this.col_ToDate, "col_ToDate");
            this.col_ToDate.Name = "col_ToDate";
            this.col_ToDate.ReadOnly = true;
            // 
            // col_Reason
            // 
            this.col_Reason.DataPropertyName = "ReasonForLeave";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col_Reason.DefaultCellStyle = dataGridViewCellStyle6;
            this.col_Reason.FillWeight = 101.7711F;
            resources.ApplyResources(this.col_Reason, "col_Reason");
            this.col_Reason.Name = "col_Reason";
            this.col_Reason.ReadOnly = true;
            // 
            // colHdr_Select
            // 
            this.colHdr_Select.DataPropertyName = "Selected";
            this.colHdr_Select.FillWeight = 60.9137F;
            resources.ApplyResources(this.colHdr_Select, "colHdr_Select");
            this.colHdr_Select.Name = "colHdr_Select";
            this.colHdr_Select.ReadOnly = true;
            this.colHdr_Select.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colHdr_Select.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // LeaveRequestAttendanceMappingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCommon);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Name = "LeaveRequestAttendanceMappingView";
            ((System.ComponentModel.ISupportInitialize)(this.dgVouchers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindHdr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtl)).EndInit();
            this.pnlCommon.ResumeLayout(false);
            this.pnlCommon.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private atACCFramework.UserControls.atGridView dgVouchers;
        private System.Windows.Forms.BindingSource bindHdr;
        private System.Windows.Forms.BindingSource bindDtl;
        private System.Windows.Forms.Label lblSearchCriteriaHDR;
        private System.Windows.Forms.Label lblSearchHDR;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.TextBoxExt txtFilterHDR;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atPanel pnlCommon;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Employee;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Vno;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_LeaveType;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_FromDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ToDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Reason;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colHdr_Select;
    }
}