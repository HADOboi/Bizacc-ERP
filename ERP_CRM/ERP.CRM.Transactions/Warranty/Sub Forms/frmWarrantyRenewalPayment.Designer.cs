namespace atACC.CRM.Transactions
{
    partial class frmWarrantyRenewalPayment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmWarrantyRenewalPayment));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlBottom = new atACCFramework.UserControls.atPanel();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.pnlCenter = new atACCFramework.UserControls.atPanel();
            this.dgPayment = new atACCFramework.UserControls.atGridView();
            this.lblPaymentValue = new atACCFramework.UserControls.atNumericLabel();
            this.lblPaymentCap = new atACCFramework.UserControls.atLabel();
            this.bindPayment = new System.Windows.Forms.BindingSource(this.components);
            this.colMode = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colAccount = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colInstrumentStatus = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colInstrumentNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colInstrumentDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlHeader.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPayment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindPayment)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.pnlBottom.BackColor = System.Drawing.SystemColors.Window;
            this.pnlBottom.Controls.Add(this.btnOK);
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
            // pnlCenter
            // 
            resources.ApplyResources(this.pnlCenter, "pnlCenter");
            this.pnlCenter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCenter.Controls.Add(this.dgPayment);
            this.pnlCenter.Controls.Add(this.lblPaymentValue);
            this.pnlCenter.Controls.Add(this.lblPaymentCap);
            this.pnlCenter.Name = "pnlCenter";
            // 
            // dgPayment
            // 
            resources.ApplyResources(this.dgPayment, "dgPayment");
            this.dgPayment.AllowUserToOrderColumns = true;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgPayment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dgPayment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgPayment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgPayment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgPayment.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMode,
            this.colAccount,
            this.colInstrumentStatus,
            this.colInstrumentNo,
            this.colCardType,
            this.colInstrumentDate,
            this.colAmount});
            this.dgPayment.EnableHeadersVisualStyles = false;
            this.dgPayment.EnterKeyNavigation = false;
            this.dgPayment.LastKey = System.Windows.Forms.Keys.None;
            this.dgPayment.Name = "dgPayment";
            this.dgPayment.sGridID = null;
            this.dgPayment.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgPayment_CellBeginEdit);
            this.dgPayment.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgPayment_CellEndEdit);
            this.dgPayment.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgPayment_CellValidating);
            this.dgPayment.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgPayment_DataError);
            this.dgPayment.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgPayment_EditingControlShowing);
            this.dgPayment.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgPayment_RowsRemoved);
            // 
            // lblPaymentValue
            // 
            resources.ApplyResources(this.lblPaymentValue, "lblPaymentValue");
            this.lblPaymentValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPaymentValue.ForeColor = System.Drawing.Color.Black;
            this.lblPaymentValue.Format = "N2";
            this.lblPaymentValue.Name = "lblPaymentValue";
            this.lblPaymentValue.RequiredField = false;
            this.lblPaymentValue.UseCompatibleTextRendering = true;
            this.lblPaymentValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPaymentCap
            // 
            resources.ApplyResources(this.lblPaymentCap, "lblPaymentCap");
            this.lblPaymentCap.Name = "lblPaymentCap";
            this.lblPaymentCap.RequiredField = false;
            // 
            // colMode
            // 
            this.colMode.DataPropertyName = "FK_MVInstrumentTypeID";
            this.colMode.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colMode, "colMode");
            this.colMode.Name = "colMode";
            // 
            // colAccount
            // 
            this.colAccount.DataPropertyName = "FK_AccountID";
            this.colAccount.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colAccount, "colAccount");
            this.colAccount.Name = "colAccount";
            this.colAccount.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colAccount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // colInstrumentStatus
            // 
            this.colInstrumentStatus.DataPropertyName = "FK_MasterTypeID";
            this.colInstrumentStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.colInstrumentStatus, "colInstrumentStatus");
            this.colInstrumentStatus.Name = "colInstrumentStatus";
            // 
            // colInstrumentNo
            // 
            this.colInstrumentNo.DataPropertyName = "InstrumentNo";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colInstrumentNo.DefaultCellStyle = dataGridViewCellStyle11;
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
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAmount.DefaultCellStyle = dataGridViewCellStyle12;
            resources.ApplyResources(this.colAmount, "colAmount");
            this.colAmount.Name = "colAmount";
            // 
            // frmWarrantyRenewalPayment
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlCenter);
            this.Name = "frmWarrantyRenewalPayment";
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.Controls.SetChildIndex(this.pnlCenter, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlCenter.ResumeLayout(false);
            this.pnlCenter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPayment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindPayment)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlBottom;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atPanel pnlCenter;
        private atACCFramework.UserControls.atGridView dgPayment;
        private atACCFramework.UserControls.atNumericLabel lblPaymentValue;
        private atACCFramework.UserControls.atLabel lblPaymentCap;
        private System.Windows.Forms.BindingSource bindPayment;
        private System.Windows.Forms.DataGridViewComboBoxColumn colMode;
        private System.Windows.Forms.DataGridViewComboBoxColumn colAccount;
        private System.Windows.Forms.DataGridViewComboBoxColumn colInstrumentStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInstrumentNo;
        private System.Windows.Forms.DataGridViewComboBoxColumn colCardType;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn colInstrumentDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
    }
}