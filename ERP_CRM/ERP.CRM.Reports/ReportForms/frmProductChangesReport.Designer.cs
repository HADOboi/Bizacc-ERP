namespace atACC.CRM.Reports
{
    partial class frmProductChangesReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProductChangesReport));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblProduct = new atACCFramework.UserControls.atLabel();
            this.txtProduct = new atACCFramework.UserControls.TextBoxExt();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.txtCustomer = new atACCFramework.UserControls.TextBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblAssignedTo = new atACCFramework.UserControls.atLabel();
            this.lblParty = new atACCFramework.UserControls.atLabel();
            this.cmbAssignedBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblRegisteredBy = new atACCFramework.UserControls.atLabel();
            this.cmbRegisteredBy = new atACCFramework.UserControls.ComboBoxExt();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblStatus = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            this.lblChangeType = new atACCFramework.UserControls.atLabel();
            this.cmbChangeType = new atACCFramework.UserControls.ComboBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.errProvider.SetError(this.pnlBottom, resources.GetString("pnlBottom.Error"));
            this.errProvider.SetIconAlignment(this.pnlBottom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlBottom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlBottom, ((int)(resources.GetObject("pnlBottom.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.lblHeading);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errProvider.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errProvider.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblProduct);
            this.pnlMain.Controls.Add(this.txtProduct);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.txtCustomer);
            this.pnlMain.Controls.Add(this.lblBranch);
            this.pnlMain.Controls.Add(this.cmbBranch);
            this.pnlMain.Controls.Add(this.txtParty);
            this.pnlMain.Controls.Add(this.lblAssignedTo);
            this.pnlMain.Controls.Add(this.lblParty);
            this.pnlMain.Controls.Add(this.cmbAssignedBy);
            this.pnlMain.Controls.Add(this.lblRegisteredBy);
            this.pnlMain.Controls.Add(this.cmbRegisteredBy);
            this.pnlMain.Controls.Add(this.lblVoucherNo);
            this.pnlMain.Controls.Add(this.txtVoucherNumber);
            this.pnlMain.Controls.Add(this.lblStatus);
            this.pnlMain.Controls.Add(this.cmbStatus);
            this.pnlMain.Controls.Add(this.lblChangeType);
            this.pnlMain.Controls.Add(this.cmbChangeType);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // lblProduct
            // 
            resources.ApplyResources(this.lblProduct, "lblProduct");
            this.errProvider.SetError(this.lblProduct, resources.GetString("lblProduct.Error"));
            this.errProvider.SetIconAlignment(this.lblProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblProduct, ((int)(resources.GetObject("lblProduct.IconPadding"))));
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.RequiredField = false;
            // 
            // txtProduct
            // 
            resources.ApplyResources(this.txtProduct, "txtProduct");
            this.txtProduct.BackColor = System.Drawing.SystemColors.Window;
            this.txtProduct.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtProduct, resources.GetString("txtProduct.Error"));
            this.txtProduct.Format = null;
            this.errProvider.SetIconAlignment(this.txtProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtProduct, ((int)(resources.GetObject("txtProduct.IconPadding"))));
            this.txtProduct.isAllowNegative = false;
            this.txtProduct.isAllowSpecialChar = false;
            this.txtProduct.isNumbersOnly = false;
            this.txtProduct.isNumeric = false;
            this.txtProduct.isTouchable = false;
            this.txtProduct.Name = "txtProduct";
            this.txtProduct.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProduct.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProduct_KeyPress);
            // 
            // lblCustomer
            // 
            resources.ApplyResources(this.lblCustomer, "lblCustomer");
            this.errProvider.SetError(this.lblCustomer, resources.GetString("lblCustomer.Error"));
            this.errProvider.SetIconAlignment(this.lblCustomer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCustomer.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCustomer, ((int)(resources.GetObject("lblCustomer.IconPadding"))));
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.RequiredField = false;
            // 
            // txtCustomer
            // 
            resources.ApplyResources(this.txtCustomer, "txtCustomer");
            this.txtCustomer.BackColor = System.Drawing.SystemColors.Window;
            this.txtCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtCustomer, resources.GetString("txtCustomer.Error"));
            this.txtCustomer.Format = null;
            this.errProvider.SetIconAlignment(this.txtCustomer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCustomer.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCustomer, ((int)(resources.GetObject("txtCustomer.IconPadding"))));
            this.txtCustomer.isAllowNegative = false;
            this.txtCustomer.isAllowSpecialChar = false;
            this.txtCustomer.isNumbersOnly = false;
            this.txtCustomer.isNumeric = false;
            this.txtCustomer.isTouchable = false;
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBranch
            // 
            resources.ApplyResources(this.lblBranch, "lblBranch");
            this.errProvider.SetError(this.lblBranch, resources.GetString("lblBranch.Error"));
            this.errProvider.SetIconAlignment(this.lblBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBranch, ((int)(resources.GetObject("lblBranch.IconPadding"))));
            this.lblBranch.Name = "lblBranch";
            this.lblBranch.RequiredField = false;
            // 
            // cmbBranch
            // 
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBranch, resources.GetString("cmbBranch.Error"));
            this.cmbBranch.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBranch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBranch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBranch, ((int)(resources.GetObject("cmbBranch.IconPadding"))));
            this.cmbBranch.Name = "cmbBranch";
            // 
            // txtParty
            // 
            resources.ApplyResources(this.txtParty, "txtParty");
            this.txtParty.BackColor = System.Drawing.SystemColors.Window;
            this.txtParty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtParty, resources.GetString("txtParty.Error"));
            this.txtParty.Format = null;
            this.errProvider.SetIconAlignment(this.txtParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtParty, ((int)(resources.GetObject("txtParty.IconPadding"))));
            this.txtParty.isAllowNegative = false;
            this.txtParty.isAllowSpecialChar = false;
            this.txtParty.isNumbersOnly = false;
            this.txtParty.isNumeric = false;
            this.txtParty.isTouchable = false;
            this.txtParty.Name = "txtParty";
            this.txtParty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtParty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtParty_KeyPress);
            // 
            // lblAssignedTo
            // 
            resources.ApplyResources(this.lblAssignedTo, "lblAssignedTo");
            this.errProvider.SetError(this.lblAssignedTo, resources.GetString("lblAssignedTo.Error"));
            this.errProvider.SetIconAlignment(this.lblAssignedTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAssignedTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAssignedTo, ((int)(resources.GetObject("lblAssignedTo.IconPadding"))));
            this.lblAssignedTo.Name = "lblAssignedTo";
            this.lblAssignedTo.RequiredField = false;
            // 
            // lblParty
            // 
            resources.ApplyResources(this.lblParty, "lblParty");
            this.errProvider.SetError(this.lblParty, resources.GetString("lblParty.Error"));
            this.errProvider.SetIconAlignment(this.lblParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblParty, ((int)(resources.GetObject("lblParty.IconPadding"))));
            this.lblParty.Name = "lblParty";
            this.lblParty.RequiredField = false;
            // 
            // cmbAssignedBy
            // 
            resources.ApplyResources(this.cmbAssignedBy, "cmbAssignedBy");
            this.cmbAssignedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAssignedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAssignedBy.DropDownHeight = 300;
            this.cmbAssignedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAssignedBy, resources.GetString("cmbAssignedBy.Error"));
            this.cmbAssignedBy.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAssignedBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAssignedBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAssignedBy, ((int)(resources.GetObject("cmbAssignedBy.IconPadding"))));
            this.cmbAssignedBy.Name = "cmbAssignedBy";
            // 
            // lblRegisteredBy
            // 
            resources.ApplyResources(this.lblRegisteredBy, "lblRegisteredBy");
            this.errProvider.SetError(this.lblRegisteredBy, resources.GetString("lblRegisteredBy.Error"));
            this.errProvider.SetIconAlignment(this.lblRegisteredBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRegisteredBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRegisteredBy, ((int)(resources.GetObject("lblRegisteredBy.IconPadding"))));
            this.lblRegisteredBy.Name = "lblRegisteredBy";
            this.lblRegisteredBy.RequiredField = false;
            // 
            // cmbRegisteredBy
            // 
            resources.ApplyResources(this.cmbRegisteredBy, "cmbRegisteredBy");
            this.cmbRegisteredBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRegisteredBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRegisteredBy.DropDownHeight = 300;
            this.cmbRegisteredBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbRegisteredBy, resources.GetString("cmbRegisteredBy.Error"));
            this.cmbRegisteredBy.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbRegisteredBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbRegisteredBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbRegisteredBy, ((int)(resources.GetObject("cmbRegisteredBy.IconPadding"))));
            this.cmbRegisteredBy.Name = "cmbRegisteredBy";
            // 
            // lblVoucherNo
            // 
            resources.ApplyResources(this.lblVoucherNo, "lblVoucherNo");
            this.errProvider.SetError(this.lblVoucherNo, resources.GetString("lblVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.lblVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblVoucherNo, ((int)(resources.GetObject("lblVoucherNo.IconPadding"))));
            this.lblVoucherNo.Name = "lblVoucherNo";
            this.lblVoucherNo.RequiredField = false;
            // 
            // txtVoucherNumber
            // 
            resources.ApplyResources(this.txtVoucherNumber, "txtVoucherNumber");
            this.txtVoucherNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtVoucherNumber, resources.GetString("txtVoucherNumber.Error"));
            this.txtVoucherNumber.Format = null;
            this.errProvider.SetIconAlignment(this.txtVoucherNumber, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtVoucherNumber.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtVoucherNumber, ((int)(resources.GetObject("txtVoucherNumber.IconPadding"))));
            this.txtVoucherNumber.isAllowNegative = false;
            this.txtVoucherNumber.isAllowSpecialChar = false;
            this.txtVoucherNumber.isNumbersOnly = false;
            this.txtVoucherNumber.isNumeric = false;
            this.txtVoucherNumber.isTouchable = false;
            this.txtVoucherNumber.Name = "txtVoucherNumber";
            this.txtVoucherNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblStatus
            // 
            resources.ApplyResources(this.lblStatus, "lblStatus");
            this.errProvider.SetError(this.lblStatus, resources.GetString("lblStatus.Error"));
            this.errProvider.SetIconAlignment(this.lblStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblStatus, ((int)(resources.GetObject("lblStatus.IconPadding"))));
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
            this.errProvider.SetError(this.cmbStatus, resources.GetString("cmbStatus.Error"));
            this.cmbStatus.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbStatus, ((int)(resources.GetObject("cmbStatus.IconPadding"))));
            this.cmbStatus.Name = "cmbStatus";
            // 
            // lblChangeType
            // 
            resources.ApplyResources(this.lblChangeType, "lblChangeType");
            this.errProvider.SetError(this.lblChangeType, resources.GetString("lblChangeType.Error"));
            this.errProvider.SetIconAlignment(this.lblChangeType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblChangeType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblChangeType, ((int)(resources.GetObject("lblChangeType.IconPadding"))));
            this.lblChangeType.Name = "lblChangeType";
            this.lblChangeType.RequiredField = false;
            // 
            // cmbChangeType
            // 
            resources.ApplyResources(this.cmbChangeType, "cmbChangeType");
            this.cmbChangeType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbChangeType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbChangeType.DropDownHeight = 300;
            this.cmbChangeType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbChangeType, resources.GetString("cmbChangeType.Error"));
            this.cmbChangeType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbChangeType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbChangeType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbChangeType, ((int)(resources.GetObject("cmbChangeType.IconPadding"))));
            this.cmbChangeType.Name = "cmbChangeType";
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.ucrDatePicker, resources.GetString("ucrDatePicker.Error"));
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 428);
            this.errProvider.SetIconAlignment(this.ucrDatePicker, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucrDatePicker.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ucrDatePicker, ((int)(resources.GetObject("ucrDatePicker.IconPadding"))));
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 9, 30, 10, 13, 33, 430);
            // 
            // frmProductChangesReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmProductChangesReport";
            this.atPreviewClick += new atACC.CRM.UI.PreviewClickEventHandler(this.frmProductChangesReport_atPreviewClick);
            this.atDesignClick += new atACC.CRM.UI.DesignClickEventHandler(this.frmProductChangesReport_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmProductChangesReport_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmProductChangesReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblProduct;
        private atACCFramework.UserControls.TextBoxExt txtProduct;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.TextBoxExt txtCustomer;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private atACCFramework.UserControls.atLabel lblAssignedTo;
        private atACCFramework.UserControls.atLabel lblParty;
        private atACCFramework.UserControls.ComboBoxExt cmbAssignedBy;
        private atACCFramework.UserControls.atLabel lblRegisteredBy;
        private atACCFramework.UserControls.ComboBoxExt cmbRegisteredBy;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNumber;
        private atACCFramework.UserControls.atLabel lblStatus;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
        private atACCFramework.UserControls.atLabel lblChangeType;
        private atACCFramework.UserControls.ComboBoxExt cmbChangeType;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
    }
}