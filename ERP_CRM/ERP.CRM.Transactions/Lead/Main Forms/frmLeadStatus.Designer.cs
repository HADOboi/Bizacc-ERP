namespace atACC.CRM.Transactions
{
    partial class frmLeadStatus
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLeadStatus));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atLeadInfo = new atACC.CRM.Transactions.User_Controls.atLeadInfo();
            this.lblClosedBy = new atACCFramework.UserControls.atLabel();
            this.cmbClosedBy = new atACCFramework.UserControls.ComboBoxExt();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.lblRating = new atACCFramework.UserControls.atLabel();
            this.ratLead = new atACC.CRM.Transactions.User_Controls.atStarRating();
            this.lblMandatory6 = new System.Windows.Forms.Label();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.txtLeadVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblLeadName = new atACCFramework.UserControls.atLabel();
            this.txtLeadName = new atACCFramework.UserControls.TextBoxExt();
            this.lblMandatory1 = new System.Windows.Forms.Label();
            this.lblLeadVoucher = new atACCFramework.UserControls.atLabel();
            this.errProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            // 
            // btnSeperator0
            // 
            this.btnSeperator0.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            // 
            // btnClose
            // 
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            resources.ApplyResources(this.btnClose, "btnClose");
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.atLeadInfo);
            this.pnlMain.Controls.Add(this.lblClosedBy);
            this.pnlMain.Controls.Add(this.cmbClosedBy);
            this.pnlMain.Controls.Add(this.btnCancel);
            this.pnlMain.Controls.Add(this.btnOK);
            this.pnlMain.Controls.Add(this.lblRating);
            this.pnlMain.Controls.Add(this.ratLead);
            this.pnlMain.Controls.Add(this.lblMandatory6);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.txtLeadVoucherNo);
            this.pnlMain.Controls.Add(this.lblLeadName);
            this.pnlMain.Controls.Add(this.txtLeadName);
            this.pnlMain.Controls.Add(this.lblMandatory1);
            this.pnlMain.Controls.Add(this.lblLeadVoucher);
            this.pnlMain.Name = "pnlMain";
            // 
            // atLeadInfo
            // 
            this.atLeadInfo.LeadMode = "..";
            this.atLeadInfo.LeadName = "Lead Name";
            this.atLeadInfo.LeadRating = 0;
            this.atLeadInfo.LeadSource = "..";
            this.atLeadInfo.LeadStatus = "..";
            resources.ApplyResources(this.atLeadInfo, "atLeadInfo");
            this.atLeadInfo.MobileNo = "..";
            this.atLeadInfo.Name = "atLeadInfo";
            // 
            // lblClosedBy
            // 
            resources.ApplyResources(this.lblClosedBy, "lblClosedBy");
            this.lblClosedBy.Name = "lblClosedBy";
            this.lblClosedBy.RequiredField = false;
            // 
            // cmbClosedBy
            // 
            resources.ApplyResources(this.cmbClosedBy, "cmbClosedBy");
            this.cmbClosedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbClosedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbClosedBy.DropDownHeight = 300;
            this.cmbClosedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClosedBy.FormattingEnabled = true;
            this.cmbClosedBy.Name = "cmbClosedBy";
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
            // lblRating
            // 
            resources.ApplyResources(this.lblRating, "lblRating");
            this.lblRating.Name = "lblRating";
            this.lblRating.RequiredField = false;
            // 
            // ratLead
            // 
            resources.ApplyResources(this.ratLead, "ratLead");
            this.ratLead.Name = "ratLead";
            this.ratLead.Rating = 0;
            // 
            // lblMandatory6
            // 
            resources.ApplyResources(this.lblMandatory6, "lblMandatory6");
            this.lblMandatory6.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory6.Name = "lblMandatory6";
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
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
            // 
            // lblCustomer
            // 
            resources.ApplyResources(this.lblCustomer, "lblCustomer");
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.RequiredField = false;
            // 
            // txtCustomer
            // 
            this.txtCustomer.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustomer.Format = null;
            this.txtCustomer.isAllowNegative = false;
            this.txtCustomer.isAllowSpecialChar = false;
            this.txtCustomer.isNumbersOnly = false;
            this.txtCustomer.isNumeric = false;
            this.txtCustomer.isTouchable = false;
            resources.ApplyResources(this.txtCustomer, "txtCustomer");
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.ReadOnly = true;
            this.txtCustomer.TabStop = false;
            this.txtCustomer.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtLeadVoucherNo
            // 
            this.txtLeadVoucherNo.AcceptsReturn = true;
            this.txtLeadVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtLeadVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLeadVoucherNo.Format = null;
            this.txtLeadVoucherNo.isAllowNegative = false;
            this.txtLeadVoucherNo.isAllowSpecialChar = false;
            this.txtLeadVoucherNo.isNumbersOnly = false;
            this.txtLeadVoucherNo.isNumeric = false;
            this.txtLeadVoucherNo.isTouchable = false;
            resources.ApplyResources(this.txtLeadVoucherNo, "txtLeadVoucherNo");
            this.txtLeadVoucherNo.Name = "txtLeadVoucherNo";
            this.txtLeadVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLeadVoucherNo.Enter += new System.EventHandler(this.txtLeadVoucherNo_Enter);
            this.txtLeadVoucherNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLeadVoucherNo_KeyPress);
            this.txtLeadVoucherNo.Leave += new System.EventHandler(this.txtLeadVoucherNo_Leave);
            this.txtLeadVoucherNo.MouseEnter += new System.EventHandler(this.txtLeadVoucherNo_MouseEnter);
            this.txtLeadVoucherNo.MouseLeave += new System.EventHandler(this.txtLeadVoucherNo_MouseLeave);
            // 
            // lblLeadName
            // 
            resources.ApplyResources(this.lblLeadName, "lblLeadName");
            this.lblLeadName.Name = "lblLeadName";
            this.lblLeadName.RequiredField = false;
            // 
            // txtLeadName
            // 
            this.txtLeadName.BackColor = System.Drawing.SystemColors.Window;
            this.txtLeadName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLeadName.Format = null;
            this.txtLeadName.isAllowNegative = false;
            this.txtLeadName.isAllowSpecialChar = false;
            this.txtLeadName.isNumbersOnly = false;
            this.txtLeadName.isNumeric = false;
            this.txtLeadName.isTouchable = false;
            resources.ApplyResources(this.txtLeadName, "txtLeadName");
            this.txtLeadName.Name = "txtLeadName";
            this.txtLeadName.ReadOnly = true;
            this.txtLeadName.TabStop = false;
            this.txtLeadName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblMandatory1
            // 
            resources.ApplyResources(this.lblMandatory1, "lblMandatory1");
            this.lblMandatory1.ForeColor = System.Drawing.Color.Crimson;
            this.lblMandatory1.Name = "lblMandatory1";
            // 
            // lblLeadVoucher
            // 
            resources.ApplyResources(this.lblLeadVoucher, "lblLeadVoucher");
            this.lblLeadVoucher.Name = "lblLeadVoucher";
            this.lblLeadVoucher.RequiredField = false;
            // 
            // errProvider
            // 
            this.errProvider.ContainerControl = this;
            // 
            // frmLeadStatus
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmLeadStatus";
            this.Load += new System.EventHandler(this.frmUpdateLeadStatus_Load);
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atLabel lblRating;
        private User_Controls.atStarRating ratLead;
        private System.Windows.Forms.Label lblMandatory6;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.TextBoxExt txtLeadVoucherNo;
        private atACCFramework.UserControls.atLabel lblLeadName;
        private atACCFramework.UserControls.TextBoxExt txtLeadName;
        private System.Windows.Forms.Label lblMandatory1;
        private atACCFramework.UserControls.atLabel lblLeadVoucher;
        private User_Controls.atLeadInfo atLeadInfo;
        private System.Windows.Forms.ErrorProvider errProvider;
        private atACCFramework.UserControls.atLabel lblClosedBy;
        private atACCFramework.UserControls.ComboBoxExt cmbClosedBy;
    }
}