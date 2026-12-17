namespace atACC.ANI.Transactions
{
    partial class SalesPaymentView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalesPaymentView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlCenter = new atACCFramework.UserControls.atPanel();
            this.lblBalance = new atACCFramework.UserControls.atNumericLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.lblBillAmount = new atACCFramework.UserControls.atNumericLabel();
            this.lblPayments = new atACCFramework.UserControls.atNumericLabel();
            this.lbltot = new atACCFramework.UserControls.atLabel();
            this.dgPayment = new atACCFramework.UserControls.atGridView();
            this.colMode = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colAccount = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colInstrumentNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCardType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colInstrumentDate = new atACCFramework.UserControls.DataGridViewDateTimeColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlBottom = new atACCFramework.UserControls.atPanel();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.bindPayment = new System.Windows.Forms.BindingSource(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPayment)).BeginInit();
            this.pnlBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindPayment)).BeginInit();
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
            // pnlCenter
            // 
            this.pnlCenter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCenter.Controls.Add(this.lblBalance);
            this.pnlCenter.Controls.Add(this.atLabel1);
            this.pnlCenter.Controls.Add(this.atLabel2);
            this.pnlCenter.Controls.Add(this.lblBillAmount);
            this.pnlCenter.Controls.Add(this.lblPayments);
            this.pnlCenter.Controls.Add(this.lbltot);
            this.pnlCenter.Controls.Add(this.dgPayment);
            resources.ApplyResources(this.pnlCenter, "pnlCenter");
            this.pnlCenter.Name = "pnlCenter";
            // 
            // lblBalance
            // 
            this.lblBalance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBalance.Editable = false;
            this.lblBalance.Edited = false;
            resources.ApplyResources(this.lblBalance, "lblBalance");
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
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // lblBillAmount
            // 
            this.lblBillAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBillAmount.Editable = false;
            this.lblBillAmount.Edited = false;
            resources.ApplyResources(this.lblBillAmount, "lblBillAmount");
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
            // lblPayments
            // 
            this.lblPayments.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPayments.Editable = false;
            this.lblPayments.Edited = false;
            resources.ApplyResources(this.lblPayments, "lblPayments");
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
            // lbltot
            // 
            resources.ApplyResources(this.lbltot, "lbltot");
            this.lbltot.Editable = false;
            this.lbltot.Edited = false;
            this.lbltot.Name = "lbltot";
            this.lbltot.RequiredField = false;
            // 
            // dgPayment
            // 
            this.dgPayment.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgPayment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgPayment, "dgPayment");
            this.dgPayment.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgPayment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgPayment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgPayment.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMode,
            this.colAccount,
            this.colInstrumentNo,
            this.colCardType,
            this.colInstrumentDate,
            this.colAmount});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgPayment.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgPayment.EnableHeadersVisualStyles = false;
            this.dgPayment.EnterKeyNavigation = false;
            this.dgPayment.LastKey = System.Windows.Forms.Keys.None;
            this.dgPayment.Name = "dgPayment";
            this.dgPayment.sGridID = null;
            this.dgPayment.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgPayment_CellBeginEdit);
            this.dgPayment.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgPayment_CellEndEdit);
            this.dgPayment.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgPayment_CellEnter);
            this.dgPayment.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgPayment_CellValidating);
            this.dgPayment.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgPayment_EditingControlShowing);
            this.dgPayment.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgPayment_RowsRemoved);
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
            // 
            // colInstrumentNo
            // 
            this.colInstrumentNo.DataPropertyName = "InstrumentNo";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colInstrumentNo.DefaultCellStyle = dataGridViewCellStyle3;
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
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAmount.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.colAmount, "colAmount");
            this.colAmount.Name = "colAmount";
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.pnlBottom.BackColor = System.Drawing.SystemColors.Window;
            this.pnlBottom.Controls.Add(this.btnOK);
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
            // SalesPaymentView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.pnlCenter);
            this.Controls.Add(this.pnlBottom);
            this.MinimizeBox = false;
            this.Name = "SalesPaymentView";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SalesPaymentView_FormClosing);
            this.pnlCenter.ResumeLayout(false);
            this.pnlCenter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPayment)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindPayment)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlCenter;
        private atACCFramework.UserControls.atGridView dgPayment;
        private atACCFramework.UserControls.atPanel pnlBottom;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atNumericLabel lblPayments;
        private atACCFramework.UserControls.atLabel lbltot;
        private System.Windows.Forms.BindingSource bindPayment;
        private atACCFramework.UserControls.atNumericLabel lblBalance;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atNumericLabel lblBillAmount;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewComboBoxColumn colMode;
        private System.Windows.Forms.DataGridViewComboBoxColumn colAccount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInstrumentNo;
        private System.Windows.Forms.DataGridViewComboBoxColumn colCardType;
        private atACCFramework.UserControls.DataGridViewDateTimeColumn colInstrumentDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
    }
}