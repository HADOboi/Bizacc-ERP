namespace atACC.CRM.UI.Graphs
{
    partial class frmSupportList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSupportList));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.dgDetails = new System.Windows.Forms.DataGridView();
            this.lblDownArrowEmployee = new atACCFramework.UserControls.atLabel();
            this.lblEmployee = new atACCFramework.UserControls.atLabel();
            this.lblDownArrowStatus = new atACCFramework.UserControls.atLabel();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbEmployee = new atACCFramework.UserControls.ComboBoxExt();
            this.lblTitle = new atACCFramework.UserControls.atLabel();
            this.Col_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_TokenNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Party = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Employee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_TypeOfSupport = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Complaint = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.Controls.Add(this.dgDetails);
            this.pnlMain.Name = "pnlMain";
            // 
            // dgDetails
            // 
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.AllowUserToAddRows = false;
            this.dgDetails.AllowUserToDeleteRows = false;
            this.dgDetails.AllowUserToResizeColumns = false;
            this.dgDetails.AllowUserToResizeRows = false;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Open Sans", 9F);
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgDetails.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgDetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_id,
            this.col_VoucherNo,
            this.Col_TokenNumber,
            this.Col_Party,
            this.Col_Employee,
            this.Col_TypeOfSupport,
            this.Col_Complaint,
            this.Col_Status});
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.RowHeadersVisible = false;
            this.dgDetails.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgDetails_CellMouseDoubleClick);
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
            // lblDownArrowStatus
            // 
            resources.ApplyResources(this.lblDownArrowStatus, "lblDownArrowStatus");
            this.lblDownArrowStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblDownArrowStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDownArrowStatus.Name = "lblDownArrowStatus";
            this.lblDownArrowStatus.RequiredField = false;
            this.lblDownArrowStatus.Click += new System.EventHandler(this.lblDownArrowStatus_Click);
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.RequiredField = false;
            // 
            // cmbStatus
            // 
            resources.ApplyResources(this.cmbStatus, "cmbStatus");
            this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStatus.DropDownHeight = 300;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            this.cmbStatus.SelectedValueChanged += new System.EventHandler(this.cmbStatus_SelectedValueChanged);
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
            // lblTitle
            // 
            resources.ApplyResources(this.lblTitle, "lblTitle");
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.RequiredField = false;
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
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Open Sans", 9F);
            this.col_VoucherNo.DefaultCellStyle = dataGridViewCellStyle7;
            this.col_VoucherNo.FillWeight = 165.1369F;
            resources.ApplyResources(this.col_VoucherNo, "col_VoucherNo");
            this.col_VoucherNo.Name = "col_VoucherNo";
            this.col_VoucherNo.ReadOnly = true;
            // 
            // Col_TokenNumber
            // 
            this.Col_TokenNumber.DataPropertyName = "TokenNumber";
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Open Sans", 9F);
            this.Col_TokenNumber.DefaultCellStyle = dataGridViewCellStyle8;
            this.Col_TokenNumber.FillWeight = 69.00366F;
            resources.ApplyResources(this.Col_TokenNumber, "Col_TokenNumber");
            this.Col_TokenNumber.Name = "Col_TokenNumber";
            this.Col_TokenNumber.ReadOnly = true;
            // 
            // Col_Party
            // 
            this.Col_Party.DataPropertyName = "Party";
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Open Sans", 9F);
            this.Col_Party.DefaultCellStyle = dataGridViewCellStyle9;
            this.Col_Party.FillWeight = 57.50305F;
            resources.ApplyResources(this.Col_Party, "Col_Party");
            this.Col_Party.Name = "Col_Party";
            this.Col_Party.ReadOnly = true;
            // 
            // Col_Employee
            // 
            this.Col_Employee.DataPropertyName = "Employee";
            resources.ApplyResources(this.Col_Employee, "Col_Employee");
            this.Col_Employee.Name = "Col_Employee";
            this.Col_Employee.ReadOnly = true;
            // 
            // Col_TypeOfSupport
            // 
            this.Col_TypeOfSupport.DataPropertyName = "TypeOfSupport";
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Open Sans", 9F);
            this.Col_TypeOfSupport.DefaultCellStyle = dataGridViewCellStyle10;
            this.Col_TypeOfSupport.FillWeight = 57.50305F;
            resources.ApplyResources(this.Col_TypeOfSupport, "Col_TypeOfSupport");
            this.Col_TypeOfSupport.Name = "Col_TypeOfSupport";
            this.Col_TypeOfSupport.ReadOnly = true;
            // 
            // Col_Complaint
            // 
            this.Col_Complaint.DataPropertyName = "Complaint";
            resources.ApplyResources(this.Col_Complaint, "Col_Complaint");
            this.Col_Complaint.Name = "Col_Complaint";
            this.Col_Complaint.ReadOnly = true;
            // 
            // Col_Status
            // 
            this.Col_Status.DataPropertyName = "Status";
            resources.ApplyResources(this.Col_Status, "Col_Status");
            this.Col_Status.Name = "Col_Status";
            this.Col_Status.ReadOnly = true;
            // 
            // frmSupportList
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.lblDownArrowEmployee);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.lblDownArrowStatus);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.cmbEmployee);
            this.Controls.Add(this.lblTitle);
            this.Name = "frmSupportList";
            this.Load += new System.EventHandler(this.frmSupportList_Load);
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.DataGridView dgDetails;
        private atACCFramework.UserControls.atLabel lblDownArrowEmployee;
        private atACCFramework.UserControls.atLabel lblEmployee;
        private atACCFramework.UserControls.atLabel lblDownArrowStatus;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployee;
        private atACCFramework.UserControls.atLabel lblTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_TokenNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Party;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Employee;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_TypeOfSupport;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Complaint;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Status;
    }
}
