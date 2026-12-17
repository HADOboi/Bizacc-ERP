namespace atACC.ServiceManagement
{
    partial class FrmServiceDispatchPayment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmServiceDispatchPayment));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.dgPayment = new atACCFramework.UserControls.atGridView();
            this.colMode = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colInstrumentStatus = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colInstrumentNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colInstrumentDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblPayments = new atACCFramework.UserControls.atNumericLabel();
            this.lblBalance = new atACCFramework.UserControls.atNumericLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.lblBillAmount = new atACCFramework.UserControls.atNumericLabel();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.bindPayment = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgPayment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindPayment)).BeginInit();
            this.SuspendLayout();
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
            // dgPayment
            // 
            resources.ApplyResources(this.dgPayment, "dgPayment");
            this.dgPayment.AllowUserToOrderColumns = true;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgPayment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dgPayment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgPayment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgPayment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgPayment.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMode,
            this.colInstrumentStatus,
            this.colInstrumentNo,
            this.colCardType,
            this.colInstrumentDate,
            this.colAmount});
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgPayment.DefaultCellStyle = dataGridViewCellStyle12;
            this.dgPayment.EnableHeadersVisualStyles = false;
            this.dgPayment.EnterKeyNavigation = false;
            this.dgPayment.LastKey = System.Windows.Forms.Keys.None;
            this.dgPayment.Name = "dgPayment";
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgPayment.RowHeadersDefaultCellStyle = dataGridViewCellStyle13;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgPayment.RowsDefaultCellStyle = dataGridViewCellStyle14;
            this.dgPayment.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.dgPayment.sGridID = null;
            this.dgPayment.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgPayment_CellBeginEdit);
            this.dgPayment.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgPayment_CellEndEdit);
            this.dgPayment.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgPayment_CellEnter);
            this.dgPayment.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgPayment_CellValidating);
            this.dgPayment.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgPayment_DataError);
            this.dgPayment.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgPayment_EditingControlShowing);
            // 
            // colMode
            // 
            this.colMode.DataPropertyName = "FK_MVInstrumentTypeID";
            this.colMode.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colMode, "colMode");
            this.colMode.Name = "colMode";
            // 
            // colInstrumentStatus
            // 
            this.colInstrumentStatus.DataPropertyName = "FK_MasterTypeID";
            this.colInstrumentStatus.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colInstrumentStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colInstrumentStatus, "colInstrumentStatus");
            this.colInstrumentStatus.Name = "colInstrumentStatus";
            this.colInstrumentStatus.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colInstrumentStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colInstrumentNo
            // 
            this.colInstrumentNo.DataPropertyName = "InstrumentNo";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colInstrumentNo.DefaultCellStyle = dataGridViewCellStyle10;
            resources.ApplyResources(this.colInstrumentNo, "colInstrumentNo");
            this.colInstrumentNo.Name = "colInstrumentNo";
            this.colInstrumentNo.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colInstrumentNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCardType
            // 
            this.colCardType.DataPropertyName = "FK_MVCardType";
            this.colCardType.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colCardType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colCardType, "colCardType");
            this.colCardType.Name = "colCardType";
            // 
            // colInstrumentDate
            // 
            this.colInstrumentDate.DataPropertyName = "InstrumentDate";
            resources.ApplyResources(this.colInstrumentDate, "colInstrumentDate");
            this.colInstrumentDate.Name = "colInstrumentDate";
            this.colInstrumentDate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colInstrumentDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colAmount
            // 
            this.colAmount.DataPropertyName = "Payment";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAmount.DefaultCellStyle = dataGridViewCellStyle11;
            resources.ApplyResources(this.colAmount, "colAmount");
            this.colAmount.Name = "colAmount";
            // 
            // lblPayments
            // 
            resources.ApplyResources(this.lblPayments, "lblPayments");
            this.lblPayments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPayments.ForeColor = System.Drawing.Color.Black;
            this.lblPayments.Format = "N2";
            this.lblPayments.Name = "lblPayments";
            this.lblPayments.RequiredField = false;
            this.lblPayments.UseCompatibleTextRendering = true;
            this.lblPayments.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBalance
            // 
            resources.ApplyResources(this.lblBalance, "lblBalance");
            this.lblBalance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBalance.ForeColor = System.Drawing.Color.Black;
            this.lblBalance.Format = "N2";
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.RequiredField = false;
            this.lblBalance.UseCompatibleTextRendering = true;
            this.lblBalance.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // lblBillAmount
            // 
            resources.ApplyResources(this.lblBillAmount, "lblBillAmount");
            this.lblBillAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBillAmount.ForeColor = System.Drawing.Color.Black;
            this.lblBillAmount.Format = "N2";
            this.lblBillAmount.Name = "lblBillAmount";
            this.lblBillAmount.RequiredField = false;
            this.lblBillAmount.UseCompatibleTextRendering = true;
            this.lblBillAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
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
            // FrmServiceDispatchPayment
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblPayments);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.atLabel2);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblBillAmount);
            this.Controls.Add(this.dgPayment);
            this.Controls.Add(this.atLabel3);
            this.Controls.Add(this.btnOK);
            this.Name = "FrmServiceDispatchPayment";
            ((System.ComponentModel.ISupportInitialize)(this.dgPayment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindPayment)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atGridView dgPayment;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.BindingSource bindPayment;
        private atACCFramework.UserControls.atNumericLabel lblBalance;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atNumericLabel lblBillAmount;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atNumericLabel lblPayments;
        private System.Windows.Forms.DataGridViewComboBoxColumn colMode;
        private System.Windows.Forms.DataGridViewComboBoxColumn colInstrumentStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInstrumentNo;
        private System.Windows.Forms.DataGridViewComboBoxColumn colCardType;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn colInstrumentDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
    }
}