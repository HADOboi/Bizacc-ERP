namespace atACC.HTL.Transactions.Sub_Forms
{
    partial class frmCheckInAdultDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckInAdultDetails));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblChildValue = new atACCFramework.UserControls.atLabel();
            this.lblChildCap = new atACCFramework.UserControls.atLabel();
            this.lblAdultValue = new atACCFramework.UserControls.atLabel();
            this.lblAdultCap = new atACCFramework.UserControls.atLabel();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.Col_SlNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Address = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_MobileNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Gender = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_ProofType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_ProofNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bindCheckInAdultDetails = new System.Windows.Forms.BindingSource(this.components);
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblCheckOutStatus = new System.Windows.Forms.Label();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindCheckInAdultDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblChildValue);
            this.pnlMain.Controls.Add(this.lblChildCap);
            this.pnlMain.Controls.Add(this.lblAdultValue);
            this.pnlMain.Controls.Add(this.lblAdultCap);
            this.pnlMain.Controls.Add(this.dgDetails);
            this.pnlMain.Name = "pnlMain";
            // 
            // lblChildValue
            // 
            resources.ApplyResources(this.lblChildValue, "lblChildValue");
            this.lblChildValue.Name = "lblChildValue";
            this.lblChildValue.RequiredField = false;
            // 
            // lblChildCap
            // 
            resources.ApplyResources(this.lblChildCap, "lblChildCap");
            this.lblChildCap.Name = "lblChildCap";
            this.lblChildCap.RequiredField = false;
            // 
            // lblAdultValue
            // 
            resources.ApplyResources(this.lblAdultValue, "lblAdultValue");
            this.lblAdultValue.Name = "lblAdultValue";
            this.lblAdultValue.RequiredField = false;
            // 
            // lblAdultCap
            // 
            resources.ApplyResources(this.lblAdultCap, "lblAdultCap");
            this.lblAdultCap.Name = "lblAdultCap";
            this.lblAdultCap.RequiredField = false;
            // 
            // dgDetails
            // 
            resources.ApplyResources(this.dgDetails, "dgDetails");
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_SlNo,
            this.Col_Name,
            this.Col_Address,
            this.Col_MobileNumber,
            this.Col_Gender,
            this.Col_ProofType,
            this.Col_ProofNumber});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.sGridID = null;
            this.dgDetails.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgDetails_RowsAdded);
            this.dgDetails.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgDetails_RowsRemoved);
            // 
            // Col_SlNo
            // 
            this.Col_SlNo.FillWeight = 50F;
            resources.ApplyResources(this.Col_SlNo, "Col_SlNo");
            this.Col_SlNo.Name = "Col_SlNo";
            // 
            // Col_Name
            // 
            this.Col_Name.DataPropertyName = "Name";
            this.Col_Name.FillWeight = 180F;
            resources.ApplyResources(this.Col_Name, "Col_Name");
            this.Col_Name.Name = "Col_Name";
            // 
            // Col_Address
            // 
            this.Col_Address.DataPropertyName = "Address";
            this.Col_Address.FillWeight = 150F;
            resources.ApplyResources(this.Col_Address, "Col_Address");
            this.Col_Address.Name = "Col_Address";
            // 
            // Col_MobileNumber
            // 
            this.Col_MobileNumber.DataPropertyName = "MobileNumber";
            this.Col_MobileNumber.FillWeight = 120F;
            resources.ApplyResources(this.Col_MobileNumber, "Col_MobileNumber");
            this.Col_MobileNumber.Name = "Col_MobileNumber";
            // 
            // Col_Gender
            // 
            this.Col_Gender.DataPropertyName = "FK_Gender";
            this.Col_Gender.FlatStyle = System.Windows.Forms.FlatStyle.System;
            resources.ApplyResources(this.Col_Gender, "Col_Gender");
            this.Col_Gender.Name = "Col_Gender";
            // 
            // Col_ProofType
            // 
            this.Col_ProofType.DataPropertyName = "FK_ProofType";
            this.Col_ProofType.FillWeight = 120F;
            resources.ApplyResources(this.Col_ProofType, "Col_ProofType");
            this.Col_ProofType.Name = "Col_ProofType";
            // 
            // Col_ProofNumber
            // 
            this.Col_ProofNumber.DataPropertyName = "ProofNumber";
            this.Col_ProofNumber.FillWeight = 120F;
            resources.ApplyResources(this.Col_ProofNumber, "Col_ProofNumber");
            this.Col_ProofNumber.Name = "Col_ProofNumber";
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
            // btnSeperator2
            // 
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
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
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // lblCheckOutStatus
            // 
            resources.ApplyResources(this.lblCheckOutStatus, "lblCheckOutStatus");
            this.lblCheckOutStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblCheckOutStatus.ForeColor = System.Drawing.Color.Crimson;
            this.lblCheckOutStatus.Name = "lblCheckOutStatus";
            // 
            // frmCheckInAdultDetails
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblCheckOutStatus);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSeperator2);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmCheckInAdultDetails";
            this.Load += new System.EventHandler(this.frmCheckInAdultDetails_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindCheckInAdultDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGridView dgDetails;
        private atACCFramework.UserControls.atLabel lblChildCap;
        private atACCFramework.UserControls.atLabel lblAdultCap;
        private System.Windows.Forms.BindingSource bindCheckInAdultDetails;
        private atACCFramework.UserControls.atLabel lblChildValue;
        private atACCFramework.UserControls.atLabel lblAdultValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SlNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Address;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_MobileNumber;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_Gender;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_ProofType;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ProofNumber;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblCheckOutStatus;
    }
}