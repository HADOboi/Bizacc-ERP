namespace atACC.HTL.Transactions
{
    partial class GroupCheckInAttach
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GroupCheckInAttach));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblCaption = new atACCFramework.UserControls.atLabel();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.pnlBottom = new atACCFramework.UserControls.atPanel();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.col_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VoucherDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_VoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Guest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ArrivalDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_DepartureDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_NoofDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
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
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // lblCaption
            // 
            resources.ApplyResources(this.lblCaption, "lblCaption");
            this.lblCaption.Name = "lblCaption";
            this.lblCaption.RequiredField = false;
            // 
            // dgDetails
            // 
            this.dgDetails.AllowUserToAddRows = false;
            this.dgDetails.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_ID,
            this.col_VoucherDate,
            this.col_VoucherNo,
            this.col_Guest,
            this.col_ArrivalDate,
            this.col_DepartureDate,
            this.col_NoofDays});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.ReadOnly = true;
            this.dgDetails.RowHeadersVisible = false;
            this.dgDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgDetails.sGridID = null;
            this.dgDetails.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgDetails_MouseDoubleClick);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.SystemColors.Window;
            this.pnlBottom.Controls.Add(this.btnOK);
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.pnlBottom.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pnlBottom.Name = "pnlBottom";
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
            // col_ID
            // 
            this.col_ID.DataPropertyName = "ID";
            resources.ApplyResources(this.col_ID, "col_ID");
            this.col_ID.Name = "col_ID";
            this.col_ID.ReadOnly = true;
            // 
            // col_VoucherDate
            // 
            this.col_VoucherDate.DataPropertyName = "VoucherDate";
            resources.ApplyResources(this.col_VoucherDate, "col_VoucherDate");
            this.col_VoucherDate.Name = "col_VoucherDate";
            this.col_VoucherDate.ReadOnly = true;
            // 
            // col_VoucherNo
            // 
            this.col_VoucherNo.DataPropertyName = "VoucherNo";
            resources.ApplyResources(this.col_VoucherNo, "col_VoucherNo");
            this.col_VoucherNo.Name = "col_VoucherNo";
            this.col_VoucherNo.ReadOnly = true;
            // 
            // col_Guest
            // 
            this.col_Guest.DataPropertyName = "Guest";
            resources.ApplyResources(this.col_Guest, "col_Guest");
            this.col_Guest.Name = "col_Guest";
            this.col_Guest.ReadOnly = true;
            // 
            // col_ArrivalDate
            // 
            this.col_ArrivalDate.DataPropertyName = "ArrivalDate";
            resources.ApplyResources(this.col_ArrivalDate, "col_ArrivalDate");
            this.col_ArrivalDate.Name = "col_ArrivalDate";
            this.col_ArrivalDate.ReadOnly = true;
            // 
            // col_DepartureDate
            // 
            this.col_DepartureDate.DataPropertyName = "DepartureDate";
            resources.ApplyResources(this.col_DepartureDate, "col_DepartureDate");
            this.col_DepartureDate.Name = "col_DepartureDate";
            this.col_DepartureDate.ReadOnly = true;
            // 
            // col_NoofDays
            // 
            this.col_NoofDays.DataPropertyName = "NoofDays";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.col_NoofDays.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.col_NoofDays, "col_NoofDays");
            this.col_NoofDays.Name = "col_NoofDays";
            this.col_NoofDays.ReadOnly = true;
            // 
            // GroupCheckInAttach
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgDetails);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblCaption);
            this.Name = "GroupCheckInAttach";
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel lblCaption;
        private atACCFramework.UserControls.atGridView dgDetails;
        private atACCFramework.UserControls.atPanel pnlBottom;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_VoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Guest;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ArrivalDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_DepartureDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_NoofDays;
    }
}