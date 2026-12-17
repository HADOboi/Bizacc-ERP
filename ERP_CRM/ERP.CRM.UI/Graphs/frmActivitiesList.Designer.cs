namespace atACC.CRM.UI.Graphs
{
    partial class frmActivitiesList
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmActivitiesList));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitle = new atACCFramework.UserControls.atLabel();
            this.dgDetails = new System.Windows.Forms.DataGridView();
            this.lblDownArrowEmployee = new atACCFramework.UserControls.atLabel();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.lblDownArrowPeriods = new atACCFramework.UserControls.atLabel();
            this.lblPeriods = new atACCFramework.UserControls.atLabel();
            this.cmbPeriods = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbEmployee = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.Col_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Mode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Employee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_FromDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ToDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_TimeHour = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ProjectName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Customer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Remarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.RequiredField = false;
            // 
            // dgDetails
            // 
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.AllowUserToAddRows = false;
            this.dgDetails.AllowUserToDeleteRows = false;
            this.dgDetails.AllowUserToResizeColumns = false;
            this.dgDetails.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Open Sans", 9F);
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgDetails.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgDetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_id,
            this.col_VoucherNo,
            this.Col_Type,
            this.Col_Mode,
            this.Col_Employee,
            this.Col_FromDate,
            this.Col_ToDate,
            this.Col_TimeHour,
            this.Col_ProjectName,
            this.Col_Customer,
            this.Col_Remarks});
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.RowHeadersVisible = false;
            this.dgDetails.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellDoubleClick);
            // 
            // lblDownArrowEmployee
            // 
            resources.ApplyResources(this.lblDownArrowEmployee, "lblDownArrowEmployee");
            this.lblDownArrowEmployee.BackColor = System.Drawing.Color.Transparent;
            this.lblDownArrowEmployee.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDownArrowEmployee.Name = "lblDownArrowEmployee";
            this.lblDownArrowEmployee.RequiredField = false;
            this.lblDownArrowEmployee.Click += new System.EventHandler(this.lblDownArrowEmployee_Click);
            // 
            // lblEmployee
            // 
            resources.ApplyResources(this.lblEmployee, "lblEmployee");
            this.lblEmployee.BackColor = System.Drawing.Color.Transparent;
            this.lblEmployee.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.RequiredField = false;
            // 
            // lblDownArrowPeriods
            // 
            resources.ApplyResources(this.lblDownArrowPeriods, "lblDownArrowPeriods");
            this.lblDownArrowPeriods.BackColor = System.Drawing.Color.Transparent;
            this.lblDownArrowPeriods.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDownArrowPeriods.Name = "lblDownArrowPeriods";
            this.lblDownArrowPeriods.RequiredField = false;
            this.lblDownArrowPeriods.Click += new System.EventHandler(this.lblDownArrowPeriods_Click);
            // 
            // lblPeriods
            // 
            resources.ApplyResources(this.lblPeriods, "lblPeriods");
            this.lblPeriods.BackColor = System.Drawing.Color.Transparent;
            this.lblPeriods.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblPeriods.Name = "lblPeriods";
            this.lblPeriods.RequiredField = false;
            // 
            // cmbPeriods
            // 
            resources.ApplyResources(this.cmbPeriods, "cmbPeriods");
            this.cmbPeriods.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPeriods.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPeriods.DropDownHeight = 300;
            this.cmbPeriods.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPeriods.FormattingEnabled = true;
            this.cmbPeriods.Name = "cmbPeriods";
            this.cmbPeriods.SelectedIndexChanged += new System.EventHandler(this.cmbPeriods_SelectedIndexChanged);
            this.cmbPeriods.SelectedValueChanged += new System.EventHandler(this.cmbPeriods_SelectedValueChanged);
            // 
            // cmbEmployee
            // 
            resources.ApplyResources(this.cmbEmployee, "cmbEmployee");
            this.cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployee.DropDownHeight = 300;
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Name = "cmbEmployee";
            this.cmbEmployee.SelectedIndexChanged += new System.EventHandler(this.cmbEmployee_SelectedIndexChanged);
            this.cmbEmployee.SelectedValueChanged += new System.EventHandler(this.cmbEmployee_SelectedValueChanged);
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.Controls.Add(this.dgDetails);
            this.pnlMain.Name = "pnlMain";
            // 
            // Col_id
            // 
            this.Col_id.DataPropertyName = "id";
            resources.ApplyResources(this.Col_id, "Col_id");
            this.Col_id.Name = "Col_id";
            this.Col_id.ReadOnly = true;
            // 
            // col_VoucherNo
            // 
            this.col_VoucherNo.DataPropertyName = "VoucherNo";
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Open Sans", 9F);
            this.col_VoucherNo.DefaultCellStyle = dataGridViewCellStyle8;
            this.col_VoucherNo.FillWeight = 165.1369F;
            resources.ApplyResources(this.col_VoucherNo, "col_VoucherNo");
            this.col_VoucherNo.Name = "col_VoucherNo";
            this.col_VoucherNo.ReadOnly = true;
            // 
            // Col_Type
            // 
            this.Col_Type.DataPropertyName = "Type";
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Open Sans", 9F);
            this.Col_Type.DefaultCellStyle = dataGridViewCellStyle9;
            this.Col_Type.FillWeight = 69.00366F;
            resources.ApplyResources(this.Col_Type, "Col_Type");
            this.Col_Type.Name = "Col_Type";
            this.Col_Type.ReadOnly = true;
            // 
            // Col_Mode
            // 
            this.Col_Mode.DataPropertyName = "Mode";
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Open Sans", 9F);
            this.Col_Mode.DefaultCellStyle = dataGridViewCellStyle10;
            this.Col_Mode.FillWeight = 57.50305F;
            resources.ApplyResources(this.Col_Mode, "Col_Mode");
            this.Col_Mode.Name = "Col_Mode";
            this.Col_Mode.ReadOnly = true;
            // 
            // Col_Employee
            // 
            this.Col_Employee.DataPropertyName = "Employee";
            resources.ApplyResources(this.Col_Employee, "Col_Employee");
            this.Col_Employee.Name = "Col_Employee";
            this.Col_Employee.ReadOnly = true;
            // 
            // Col_FromDate
            // 
            this.Col_FromDate.DataPropertyName = "FromDate";
            resources.ApplyResources(this.Col_FromDate, "Col_FromDate");
            this.Col_FromDate.Name = "Col_FromDate";
            this.Col_FromDate.ReadOnly = true;
            // 
            // Col_ToDate
            // 
            this.Col_ToDate.DataPropertyName = "ToDate";
            resources.ApplyResources(this.Col_ToDate, "Col_ToDate");
            this.Col_ToDate.Name = "Col_ToDate";
            this.Col_ToDate.ReadOnly = true;
            // 
            // Col_TimeHour
            // 
            this.Col_TimeHour.DataPropertyName = "TimeHour";
            resources.ApplyResources(this.Col_TimeHour, "Col_TimeHour");
            this.Col_TimeHour.Name = "Col_TimeHour";
            this.Col_TimeHour.ReadOnly = true;
            // 
            // Col_ProjectName
            // 
            this.Col_ProjectName.DataPropertyName = "ProjectName";
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Open Sans", 9F);
            this.Col_ProjectName.DefaultCellStyle = dataGridViewCellStyle11;
            this.Col_ProjectName.FillWeight = 57.50305F;
            resources.ApplyResources(this.Col_ProjectName, "Col_ProjectName");
            this.Col_ProjectName.Name = "Col_ProjectName";
            this.Col_ProjectName.ReadOnly = true;
            // 
            // Col_Customer
            // 
            this.Col_Customer.DataPropertyName = "Customer";
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Open Sans", 9F);
            this.Col_Customer.DefaultCellStyle = dataGridViewCellStyle12;
            this.Col_Customer.FillWeight = 57.50305F;
            resources.ApplyResources(this.Col_Customer, "Col_Customer");
            this.Col_Customer.Name = "Col_Customer";
            this.Col_Customer.ReadOnly = true;
            // 
            // Col_Remarks
            // 
            this.Col_Remarks.DataPropertyName = "Remarks";
            resources.ApplyResources(this.Col_Remarks, "Col_Remarks");
            this.Col_Remarks.Name = "Col_Remarks";
            this.Col_Remarks.ReadOnly = true;
            // 
            // frmActivitiesList
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.lblDownArrowEmployee);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.lblDownArrowPeriods);
            this.Controls.Add(this.lblPeriods);
            this.Controls.Add(this.cmbPeriods);
            this.Controls.Add(this.cmbEmployee);
            this.Controls.Add(this.lblTitle);
            this.Name = "frmActivitiesList";
            this.Load += new System.EventHandler(this.frmActivitiesList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblTitle;
        private System.Windows.Forms.DataGridView dgDetails;
        private atACCFramework.UserControls.atLabel lblDownArrowEmployee;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.atLabel lblDownArrowPeriods;
        private atACCFramework.UserControls.atLabel lblPeriods;
        private atACCFramework.UserControls.ComboBoxExt cmbPeriods;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployee;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Mode;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Employee;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_FromDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ToDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_TimeHour;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ProjectName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Customer;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Remarks;
    }
}
