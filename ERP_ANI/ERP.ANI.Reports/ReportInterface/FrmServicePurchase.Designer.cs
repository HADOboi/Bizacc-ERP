namespace atACC.ANI.Reports.ReportInterface
{
    partial class FrmServicePurchase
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmServicePurchase));
            this.pnlHead = new atACCFramework.UserControls.atPanel();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.atPanel2 = new atACCFramework.UserControls.atPanel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.atPanel9 = new atACCFramework.UserControls.atPanel();
            this.rbtVoucherNo = new atACCFramework.UserControls.atRadioButton();
            this.rbtServiceWise = new atACCFramework.UserControls.atRadioButton();
            this.pnlSanctionStatus = new atACCFramework.UserControls.atPanel();
            this.rbtNotSanctioned = new atACCFramework.UserControls.atRadioButton();
            this.rbtSanctioned = new atACCFramework.UserControls.atRadioButton();
            this.rbtAllForSanctionedOrNot = new atACCFramework.UserControls.atRadioButton();
            this.atPanel7 = new atACCFramework.UserControls.atPanel();
            this.rbtCash = new atACCFramework.UserControls.atRadioButton();
            this.rbtCredit = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.pnlSearchBy = new atACCFramework.UserControls.atPanel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.pnlFornatslist = new atACCFramework.UserControls.atPanel();
            this.rbtDetail = new atACCFramework.UserControls.atRadioButton();
            this.rbtSummarised = new atACCFramework.UserControls.atRadioButton();
            this.pnlReportFormat = new atACCFramework.UserControls.atPanel();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.GrpAmountwise = new atACCFramework.UserControls.atGroupBox();
            this.lblTo = new atACCFramework.UserControls.atLabel();
            this.lblFrom = new atACCFramework.UserControls.atLabel();
            this.txtAmountTo = new atACCFramework.UserControls.TextBoxExt();
            this.txtAmountFrom = new atACCFramework.UserControls.TextBoxExt();
            this.lblAnalysisType = new atACCFramework.UserControls.atLabel();
            this.CmbAnalysisType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblPurchaseType = new atACCFramework.UserControls.atLabel();
            this.cmbPurchaseType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblPurchaseAccount = new atACCFramework.UserControls.atLabel();
            this.CmbServicePurchaseAccount = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.txtPartysName = new atACCFramework.UserControls.TextBoxExt();
            this.lblPartyName = new atACCFramework.UserControls.atLabel();
            this.GrpSupplierWise = new atACCFramework.UserControls.atGroupBox();
            this.chkSupplierGroup = new atACCFramework.UserControls.CheckBoxTouch();
            this.CmbSupplierGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSupplier = new atACCFramework.UserControls.atLabel();
            this.txtSupplier = new atACCFramework.UserControls.TextBoxExt();
            this.PnlForDetail = new atACCFramework.UserControls.atPanel();
            this.GrpVoucherNoWise = new atACCFramework.UserControls.atGroupBox();
            this.lblVoucherNo = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.grpServiceWise = new atACCFramework.UserControls.atGroupBox();
            this.chkServiceGroup = new atACCFramework.UserControls.CheckBoxTouch();
            this.cmbServiceGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblSeriveName = new atACCFramework.UserControls.atLabel();
            this.txtServiceName = new atACCFramework.UserControls.TextBoxExt();
            this.PnlPeriod = new atACCFramework.UserControls.atPanel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHead.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.atPanel9.SuspendLayout();
            this.pnlSanctionStatus.SuspendLayout();
            this.atPanel7.SuspendLayout();
            this.pnlSearchBy.SuspendLayout();
            this.pnlFornatslist.SuspendLayout();
            this.pnlReportFormat.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.GrpAmountwise.SuspendLayout();
            this.GrpSupplierWise.SuspendLayout();
            this.PnlForDetail.SuspendLayout();
            this.GrpVoucherNoWise.SuspendLayout();
            this.grpServiceWise.SuspendLayout();
            this.PnlPeriod.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // pnlHead
            // 
            resources.ApplyResources(this.pnlHead, "pnlHead");
            this.pnlHead.BackColor = System.Drawing.Color.Transparent;
            this.pnlHead.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHead.Controls.Add(this.lblHeading);
            this.pnlHead.Controls.Add(this.atPanel2);
            this.errProvider.SetError(this.pnlHead, resources.GetString("pnlHead.Error"));
            this.errProvider.SetIconAlignment(this.pnlHead, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHead.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHead, ((int)(resources.GetObject("pnlHead.IconPadding"))));
            this.pnlHead.Name = "pnlHead";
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
            // atPanel2
            // 
            resources.ApplyResources(this.atPanel2, "atPanel2");
            this.atPanel2.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.atPanel2, resources.GetString("atPanel2.Error"));
            this.errProvider.SetIconAlignment(this.atPanel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel2, ((int)(resources.GetObject("atPanel2.IconPadding"))));
            this.atPanel2.Name = "atPanel2";
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.Color.Transparent;
            this.pnlOptionalBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOptionalBar.Controls.Add(this.atPanel9);
            this.pnlOptionalBar.Controls.Add(this.pnlSanctionStatus);
            this.pnlOptionalBar.Controls.Add(this.atPanel7);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBy);
            this.pnlOptionalBar.Controls.Add(this.pnlFornatslist);
            this.pnlOptionalBar.Controls.Add(this.pnlReportFormat);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // atPanel9
            // 
            resources.ApplyResources(this.atPanel9, "atPanel9");
            this.atPanel9.BackColor = System.Drawing.Color.Transparent;
            this.atPanel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.atPanel9.Controls.Add(this.rbtVoucherNo);
            this.atPanel9.Controls.Add(this.rbtServiceWise);
            this.errProvider.SetError(this.atPanel9, resources.GetString("atPanel9.Error"));
            this.errProvider.SetIconAlignment(this.atPanel9, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel9.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel9, ((int)(resources.GetObject("atPanel9.IconPadding"))));
            this.atPanel9.Name = "atPanel9";
            // 
            // rbtVoucherNo
            // 
            resources.ApplyResources(this.rbtVoucherNo, "rbtVoucherNo");
            this.errProvider.SetError(this.rbtVoucherNo, resources.GetString("rbtVoucherNo.Error"));
            this.errProvider.SetIconAlignment(this.rbtVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtVoucherNo, ((int)(resources.GetObject("rbtVoucherNo.IconPadding"))));
            this.rbtVoucherNo.Name = "rbtVoucherNo";
            this.rbtVoucherNo.UseVisualStyleBackColor = true;
            // 
            // rbtServiceWise
            // 
            resources.ApplyResources(this.rbtServiceWise, "rbtServiceWise");
            this.rbtServiceWise.Checked = true;
            this.errProvider.SetError(this.rbtServiceWise, resources.GetString("rbtServiceWise.Error"));
            this.errProvider.SetIconAlignment(this.rbtServiceWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtServiceWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtServiceWise, ((int)(resources.GetObject("rbtServiceWise.IconPadding"))));
            this.rbtServiceWise.Name = "rbtServiceWise";
            this.rbtServiceWise.TabStop = true;
            this.rbtServiceWise.UseVisualStyleBackColor = true;
            // 
            // pnlSanctionStatus
            // 
            resources.ApplyResources(this.pnlSanctionStatus, "pnlSanctionStatus");
            this.pnlSanctionStatus.BackColor = System.Drawing.Color.Transparent;
            this.pnlSanctionStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSanctionStatus.Controls.Add(this.rbtNotSanctioned);
            this.pnlSanctionStatus.Controls.Add(this.rbtSanctioned);
            this.pnlSanctionStatus.Controls.Add(this.rbtAllForSanctionedOrNot);
            this.errProvider.SetError(this.pnlSanctionStatus, resources.GetString("pnlSanctionStatus.Error"));
            this.errProvider.SetIconAlignment(this.pnlSanctionStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSanctionStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSanctionStatus, ((int)(resources.GetObject("pnlSanctionStatus.IconPadding"))));
            this.pnlSanctionStatus.Name = "pnlSanctionStatus";
            // 
            // rbtNotSanctioned
            // 
            resources.ApplyResources(this.rbtNotSanctioned, "rbtNotSanctioned");
            this.errProvider.SetError(this.rbtNotSanctioned, resources.GetString("rbtNotSanctioned.Error"));
            this.errProvider.SetIconAlignment(this.rbtNotSanctioned, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtNotSanctioned.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtNotSanctioned, ((int)(resources.GetObject("rbtNotSanctioned.IconPadding"))));
            this.rbtNotSanctioned.Name = "rbtNotSanctioned";
            this.rbtNotSanctioned.UseVisualStyleBackColor = true;
            // 
            // rbtSanctioned
            // 
            resources.ApplyResources(this.rbtSanctioned, "rbtSanctioned");
            this.errProvider.SetError(this.rbtSanctioned, resources.GetString("rbtSanctioned.Error"));
            this.errProvider.SetIconAlignment(this.rbtSanctioned, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtSanctioned.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtSanctioned, ((int)(resources.GetObject("rbtSanctioned.IconPadding"))));
            this.rbtSanctioned.Name = "rbtSanctioned";
            this.rbtSanctioned.UseVisualStyleBackColor = true;
            // 
            // rbtAllForSanctionedOrNot
            // 
            resources.ApplyResources(this.rbtAllForSanctionedOrNot, "rbtAllForSanctionedOrNot");
            this.rbtAllForSanctionedOrNot.Checked = true;
            this.errProvider.SetError(this.rbtAllForSanctionedOrNot, resources.GetString("rbtAllForSanctionedOrNot.Error"));
            this.errProvider.SetIconAlignment(this.rbtAllForSanctionedOrNot, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAllForSanctionedOrNot.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAllForSanctionedOrNot, ((int)(resources.GetObject("rbtAllForSanctionedOrNot.IconPadding"))));
            this.rbtAllForSanctionedOrNot.Name = "rbtAllForSanctionedOrNot";
            this.rbtAllForSanctionedOrNot.TabStop = true;
            this.rbtAllForSanctionedOrNot.UseVisualStyleBackColor = true;
            // 
            // atPanel7
            // 
            resources.ApplyResources(this.atPanel7, "atPanel7");
            this.atPanel7.BackColor = System.Drawing.Color.Transparent;
            this.atPanel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.atPanel7.Controls.Add(this.rbtCash);
            this.atPanel7.Controls.Add(this.rbtCredit);
            this.atPanel7.Controls.Add(this.rbtAll);
            this.errProvider.SetError(this.atPanel7, resources.GetString("atPanel7.Error"));
            this.errProvider.SetIconAlignment(this.atPanel7, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel7.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel7, ((int)(resources.GetObject("atPanel7.IconPadding"))));
            this.atPanel7.Name = "atPanel7";
            // 
            // rbtCash
            // 
            resources.ApplyResources(this.rbtCash, "rbtCash");
            this.errProvider.SetError(this.rbtCash, resources.GetString("rbtCash.Error"));
            this.errProvider.SetIconAlignment(this.rbtCash, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtCash.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtCash, ((int)(resources.GetObject("rbtCash.IconPadding"))));
            this.rbtCash.Name = "rbtCash";
            this.rbtCash.TabStop = true;
            this.rbtCash.UseVisualStyleBackColor = true;
            // 
            // rbtCredit
            // 
            resources.ApplyResources(this.rbtCredit, "rbtCredit");
            this.errProvider.SetError(this.rbtCredit, resources.GetString("rbtCredit.Error"));
            this.errProvider.SetIconAlignment(this.rbtCredit, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtCredit.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtCredit, ((int)(resources.GetObject("rbtCredit.IconPadding"))));
            this.rbtCredit.Name = "rbtCredit";
            this.rbtCredit.TabStop = true;
            this.rbtCredit.UseVisualStyleBackColor = true;
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.errProvider.SetError(this.rbtAll, resources.GetString("rbtAll.Error"));
            this.errProvider.SetIconAlignment(this.rbtAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAll, ((int)(resources.GetObject("rbtAll.IconPadding"))));
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            // 
            // pnlSearchBy
            // 
            resources.ApplyResources(this.pnlSearchBy, "pnlSearchBy");
            this.pnlSearchBy.BackColor = System.Drawing.Color.Transparent;
            this.pnlSearchBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSearchBy.Controls.Add(this.lblSearchBy);
            this.errProvider.SetError(this.pnlSearchBy, resources.GetString("pnlSearchBy.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBy, ((int)(resources.GetObject("pnlSearchBy.IconPadding"))));
            this.pnlSearchBy.Name = "pnlSearchBy";
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.errProvider.SetError(this.lblSearchBy, resources.GetString("lblSearchBy.Error"));
            this.errProvider.SetIconAlignment(this.lblSearchBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSearchBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSearchBy, ((int)(resources.GetObject("lblSearchBy.IconPadding"))));
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            // 
            // pnlFornatslist
            // 
            resources.ApplyResources(this.pnlFornatslist, "pnlFornatslist");
            this.pnlFornatslist.BackColor = System.Drawing.Color.Transparent;
            this.pnlFornatslist.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFornatslist.Controls.Add(this.rbtDetail);
            this.pnlFornatslist.Controls.Add(this.rbtSummarised);
            this.errProvider.SetError(this.pnlFornatslist, resources.GetString("pnlFornatslist.Error"));
            this.errProvider.SetIconAlignment(this.pnlFornatslist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlFornatslist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlFornatslist, ((int)(resources.GetObject("pnlFornatslist.IconPadding"))));
            this.pnlFornatslist.Name = "pnlFornatslist";
            // 
            // rbtDetail
            // 
            resources.ApplyResources(this.rbtDetail, "rbtDetail");
            this.errProvider.SetError(this.rbtDetail, resources.GetString("rbtDetail.Error"));
            this.errProvider.SetIconAlignment(this.rbtDetail, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtDetail.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtDetail, ((int)(resources.GetObject("rbtDetail.IconPadding"))));
            this.rbtDetail.Name = "rbtDetail";
            this.rbtDetail.UseVisualStyleBackColor = true;
            // 
            // rbtSummarised
            // 
            resources.ApplyResources(this.rbtSummarised, "rbtSummarised");
            this.rbtSummarised.Checked = true;
            this.errProvider.SetError(this.rbtSummarised, resources.GetString("rbtSummarised.Error"));
            this.errProvider.SetIconAlignment(this.rbtSummarised, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtSummarised.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtSummarised, ((int)(resources.GetObject("rbtSummarised.IconPadding"))));
            this.rbtSummarised.Name = "rbtSummarised";
            this.rbtSummarised.TabStop = true;
            this.rbtSummarised.UseVisualStyleBackColor = true;
            // 
            // pnlReportFormat
            // 
            resources.ApplyResources(this.pnlReportFormat, "pnlReportFormat");
            this.pnlReportFormat.BackColor = System.Drawing.Color.Transparent;
            this.pnlReportFormat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlReportFormat.Controls.Add(this.lblReportFormat);
            this.errProvider.SetError(this.pnlReportFormat, resources.GetString("pnlReportFormat.Error"));
            this.errProvider.SetIconAlignment(this.pnlReportFormat, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlReportFormat.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlReportFormat, ((int)(resources.GetObject("pnlReportFormat.IconPadding"))));
            this.pnlReportFormat.Name = "pnlReportFormat";
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.errProvider.SetError(this.lblReportFormat, resources.GetString("lblReportFormat.Error"));
            this.errProvider.SetIconAlignment(this.lblReportFormat, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblReportFormat.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblReportFormat, ((int)(resources.GetObject("lblReportFormat.IconPadding"))));
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.Color.Transparent;
            this.pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMain.Controls.Add(this.cmbBranchName);
            this.pnlMain.Controls.Add(this.GrpAmountwise);
            this.pnlMain.Controls.Add(this.lblAnalysisType);
            this.pnlMain.Controls.Add(this.CmbAnalysisType);
            this.pnlMain.Controls.Add(this.lblPurchaseType);
            this.pnlMain.Controls.Add(this.cmbPurchaseType);
            this.pnlMain.Controls.Add(this.lblPurchaseAccount);
            this.pnlMain.Controls.Add(this.CmbServicePurchaseAccount);
            this.pnlMain.Controls.Add(this.lblBranchName);
            this.pnlMain.Controls.Add(this.lblRemarks);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.pnlMain.Controls.Add(this.txtPartysName);
            this.pnlMain.Controls.Add(this.lblPartyName);
            this.pnlMain.Controls.Add(this.GrpSupplierWise);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // cmbBranchName
            // 
            resources.ApplyResources(this.cmbBranchName, "cmbBranchName");
            this.cmbBranchName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranchName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranchName.BackColor = System.Drawing.Color.White;
            this.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBranchName, resources.GetString("cmbBranchName.Error"));
            this.cmbBranchName.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBranchName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBranchName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBranchName, ((int)(resources.GetObject("cmbBranchName.IconPadding"))));
            this.cmbBranchName.Name = "cmbBranchName";
            // 
            // GrpAmountwise
            // 
            resources.ApplyResources(this.GrpAmountwise, "GrpAmountwise");
            this.GrpAmountwise.BackColor = System.Drawing.Color.Transparent;
            this.GrpAmountwise.Controls.Add(this.lblTo);
            this.GrpAmountwise.Controls.Add(this.lblFrom);
            this.GrpAmountwise.Controls.Add(this.txtAmountTo);
            this.GrpAmountwise.Controls.Add(this.txtAmountFrom);
            this.errProvider.SetError(this.GrpAmountwise, resources.GetString("GrpAmountwise.Error"));
            this.errProvider.SetIconAlignment(this.GrpAmountwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("GrpAmountwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.GrpAmountwise, ((int)(resources.GetObject("GrpAmountwise.IconPadding"))));
            this.GrpAmountwise.Name = "GrpAmountwise";
            this.GrpAmountwise.TabStop = false;
            // 
            // lblTo
            // 
            resources.ApplyResources(this.lblTo, "lblTo");
            this.errProvider.SetError(this.lblTo, resources.GetString("lblTo.Error"));
            this.errProvider.SetIconAlignment(this.lblTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblTo, ((int)(resources.GetObject("lblTo.IconPadding"))));
            this.lblTo.Name = "lblTo";
            this.lblTo.RequiredField = false;
            // 
            // lblFrom
            // 
            resources.ApplyResources(this.lblFrom, "lblFrom");
            this.errProvider.SetError(this.lblFrom, resources.GetString("lblFrom.Error"));
            this.errProvider.SetIconAlignment(this.lblFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblFrom, ((int)(resources.GetObject("lblFrom.IconPadding"))));
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.RequiredField = false;
            // 
            // txtAmountTo
            // 
            resources.ApplyResources(this.txtAmountTo, "txtAmountTo");
            this.txtAmountTo.BackColor = System.Drawing.SystemColors.Window;
            this.txtAmountTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.txtAmountTo, resources.GetString("txtAmountTo.Error"));
            this.txtAmountTo.Format = null;
            this.errProvider.SetIconAlignment(this.txtAmountTo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtAmountTo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtAmountTo, ((int)(resources.GetObject("txtAmountTo.IconPadding"))));
            this.txtAmountTo.isAllowNegative = false;
            this.txtAmountTo.isAllowSpecialChar = false;
            this.txtAmountTo.isNumeric = true;
            this.txtAmountTo.isTouchable = false;
            this.txtAmountTo.Name = "txtAmountTo";
            this.txtAmountTo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtAmountFrom
            // 
            resources.ApplyResources(this.txtAmountFrom, "txtAmountFrom");
            this.txtAmountFrom.BackColor = System.Drawing.SystemColors.Window;
            this.txtAmountFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.txtAmountFrom, resources.GetString("txtAmountFrom.Error"));
            this.txtAmountFrom.Format = null;
            this.errProvider.SetIconAlignment(this.txtAmountFrom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtAmountFrom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtAmountFrom, ((int)(resources.GetObject("txtAmountFrom.IconPadding"))));
            this.txtAmountFrom.isAllowNegative = false;
            this.txtAmountFrom.isAllowSpecialChar = false;
            this.txtAmountFrom.isNumeric = true;
            this.txtAmountFrom.isTouchable = false;
            this.txtAmountFrom.Name = "txtAmountFrom";
            this.txtAmountFrom.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblAnalysisType
            // 
            resources.ApplyResources(this.lblAnalysisType, "lblAnalysisType");
            this.errProvider.SetError(this.lblAnalysisType, resources.GetString("lblAnalysisType.Error"));
            this.errProvider.SetIconAlignment(this.lblAnalysisType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAnalysisType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAnalysisType, ((int)(resources.GetObject("lblAnalysisType.IconPadding"))));
            this.lblAnalysisType.Name = "lblAnalysisType";
            this.lblAnalysisType.RequiredField = false;
            // 
            // CmbAnalysisType
            // 
            resources.ApplyResources(this.CmbAnalysisType, "CmbAnalysisType");
            this.CmbAnalysisType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbAnalysisType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbAnalysisType.BackColor = System.Drawing.Color.White;
            this.CmbAnalysisType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.CmbAnalysisType, resources.GetString("CmbAnalysisType.Error"));
            this.CmbAnalysisType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.CmbAnalysisType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("CmbAnalysisType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.CmbAnalysisType, ((int)(resources.GetObject("CmbAnalysisType.IconPadding"))));
            this.CmbAnalysisType.Name = "CmbAnalysisType";
            // 
            // lblPurchaseType
            // 
            resources.ApplyResources(this.lblPurchaseType, "lblPurchaseType");
            this.errProvider.SetError(this.lblPurchaseType, resources.GetString("lblPurchaseType.Error"));
            this.errProvider.SetIconAlignment(this.lblPurchaseType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPurchaseType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblPurchaseType, ((int)(resources.GetObject("lblPurchaseType.IconPadding"))));
            this.lblPurchaseType.Name = "lblPurchaseType";
            this.lblPurchaseType.RequiredField = false;
            // 
            // cmbPurchaseType
            // 
            resources.ApplyResources(this.cmbPurchaseType, "cmbPurchaseType");
            this.cmbPurchaseType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPurchaseType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPurchaseType.BackColor = System.Drawing.Color.White;
            this.cmbPurchaseType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbPurchaseType, resources.GetString("cmbPurchaseType.Error"));
            this.cmbPurchaseType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbPurchaseType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbPurchaseType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbPurchaseType, ((int)(resources.GetObject("cmbPurchaseType.IconPadding"))));
            this.cmbPurchaseType.Name = "cmbPurchaseType";
            // 
            // lblPurchaseAccount
            // 
            resources.ApplyResources(this.lblPurchaseAccount, "lblPurchaseAccount");
            this.errProvider.SetError(this.lblPurchaseAccount, resources.GetString("lblPurchaseAccount.Error"));
            this.errProvider.SetIconAlignment(this.lblPurchaseAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPurchaseAccount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblPurchaseAccount, ((int)(resources.GetObject("lblPurchaseAccount.IconPadding"))));
            this.lblPurchaseAccount.Name = "lblPurchaseAccount";
            this.lblPurchaseAccount.RequiredField = false;
            // 
            // CmbServicePurchaseAccount
            // 
            resources.ApplyResources(this.CmbServicePurchaseAccount, "CmbServicePurchaseAccount");
            this.CmbServicePurchaseAccount.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbServicePurchaseAccount.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbServicePurchaseAccount.BackColor = System.Drawing.Color.White;
            this.CmbServicePurchaseAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.CmbServicePurchaseAccount, resources.GetString("CmbServicePurchaseAccount.Error"));
            this.CmbServicePurchaseAccount.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.CmbServicePurchaseAccount, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("CmbServicePurchaseAccount.IconAlignment"))));
            this.errProvider.SetIconPadding(this.CmbServicePurchaseAccount, ((int)(resources.GetObject("CmbServicePurchaseAccount.IconPadding"))));
            this.CmbServicePurchaseAccount.Name = "CmbServicePurchaseAccount";
            // 
            // lblBranchName
            // 
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.errProvider.SetError(this.lblBranchName, resources.GetString("lblBranchName.Error"));
            this.errProvider.SetIconAlignment(this.lblBranchName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBranchName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBranchName, ((int)(resources.GetObject("lblBranchName.IconPadding"))));
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.RequiredField = false;
            // 
            // lblRemarks
            // 
            resources.ApplyResources(this.lblRemarks, "lblRemarks");
            this.errProvider.SetError(this.lblRemarks, resources.GetString("lblRemarks.Error"));
            this.errProvider.SetIconAlignment(this.lblRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblRemarks.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblRemarks, ((int)(resources.GetObject("lblRemarks.IconPadding"))));
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
            // 
            // txtRemarks
            // 
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.errProvider.SetError(this.txtRemarks, resources.GetString("txtRemarks.Error"));
            this.txtRemarks.Format = null;
            this.errProvider.SetIconAlignment(this.txtRemarks, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtRemarks.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtRemarks, ((int)(resources.GetObject("txtRemarks.IconPadding"))));
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isAllowSpecialChar = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isTouchable = false;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtPartysName
            // 
            resources.ApplyResources(this.txtPartysName, "txtPartysName");
            this.txtPartysName.BackColor = System.Drawing.SystemColors.Window;
            this.errProvider.SetError(this.txtPartysName, resources.GetString("txtPartysName.Error"));
            this.txtPartysName.Format = null;
            this.errProvider.SetIconAlignment(this.txtPartysName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtPartysName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtPartysName, ((int)(resources.GetObject("txtPartysName.IconPadding"))));
            this.txtPartysName.isAllowNegative = false;
            this.txtPartysName.isAllowSpecialChar = false;
            this.txtPartysName.isNumeric = false;
            this.txtPartysName.isTouchable = false;
            this.txtPartysName.Name = "txtPartysName";
            this.txtPartysName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblPartyName
            // 
            resources.ApplyResources(this.lblPartyName, "lblPartyName");
            this.errProvider.SetError(this.lblPartyName, resources.GetString("lblPartyName.Error"));
            this.errProvider.SetIconAlignment(this.lblPartyName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPartyName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblPartyName, ((int)(resources.GetObject("lblPartyName.IconPadding"))));
            this.lblPartyName.Name = "lblPartyName";
            this.lblPartyName.RequiredField = false;
            // 
            // GrpSupplierWise
            // 
            resources.ApplyResources(this.GrpSupplierWise, "GrpSupplierWise");
            this.GrpSupplierWise.BackColor = System.Drawing.Color.Transparent;
            this.GrpSupplierWise.Controls.Add(this.chkSupplierGroup);
            this.GrpSupplierWise.Controls.Add(this.CmbSupplierGroup);
            this.GrpSupplierWise.Controls.Add(this.lblSupplier);
            this.GrpSupplierWise.Controls.Add(this.txtSupplier);
            this.errProvider.SetError(this.GrpSupplierWise, resources.GetString("GrpSupplierWise.Error"));
            this.errProvider.SetIconAlignment(this.GrpSupplierWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("GrpSupplierWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.GrpSupplierWise, ((int)(resources.GetObject("GrpSupplierWise.IconPadding"))));
            this.GrpSupplierWise.Name = "GrpSupplierWise";
            this.GrpSupplierWise.TabStop = false;
            // 
            // chkSupplierGroup
            // 
            resources.ApplyResources(this.chkSupplierGroup, "chkSupplierGroup");
            this.errProvider.SetError(this.chkSupplierGroup, resources.GetString("chkSupplierGroup.Error"));
            this.errProvider.SetIconAlignment(this.chkSupplierGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkSupplierGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkSupplierGroup, ((int)(resources.GetObject("chkSupplierGroup.IconPadding"))));
            this.chkSupplierGroup.Name = "chkSupplierGroup";
            this.chkSupplierGroup.UseVisualStyleBackColor = true;
            // 
            // CmbSupplierGroup
            // 
            resources.ApplyResources(this.CmbSupplierGroup, "CmbSupplierGroup");
            this.CmbSupplierGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.CmbSupplierGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.CmbSupplierGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.CmbSupplierGroup, resources.GetString("CmbSupplierGroup.Error"));
            this.CmbSupplierGroup.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.CmbSupplierGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("CmbSupplierGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.CmbSupplierGroup, ((int)(resources.GetObject("CmbSupplierGroup.IconPadding"))));
            this.CmbSupplierGroup.Name = "CmbSupplierGroup";
            // 
            // lblSupplier
            // 
            resources.ApplyResources(this.lblSupplier, "lblSupplier");
            this.errProvider.SetError(this.lblSupplier, resources.GetString("lblSupplier.Error"));
            this.errProvider.SetIconAlignment(this.lblSupplier, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSupplier.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSupplier, ((int)(resources.GetObject("lblSupplier.IconPadding"))));
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.RequiredField = false;
            // 
            // txtSupplier
            // 
            resources.ApplyResources(this.txtSupplier, "txtSupplier");
            this.txtSupplier.BackColor = System.Drawing.SystemColors.Window;
            this.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.txtSupplier, resources.GetString("txtSupplier.Error"));
            this.txtSupplier.Format = null;
            this.errProvider.SetIconAlignment(this.txtSupplier, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSupplier.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSupplier, ((int)(resources.GetObject("txtSupplier.IconPadding"))));
            this.txtSupplier.isAllowNegative = false;
            this.txtSupplier.isAllowSpecialChar = false;
            this.txtSupplier.isNumeric = false;
            this.txtSupplier.isTouchable = false;
            this.txtSupplier.Name = "txtSupplier";
            this.txtSupplier.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // PnlForDetail
            // 
            resources.ApplyResources(this.PnlForDetail, "PnlForDetail");
            this.PnlForDetail.BackColor = System.Drawing.Color.Transparent;
            this.PnlForDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PnlForDetail.Controls.Add(this.GrpVoucherNoWise);
            this.PnlForDetail.Controls.Add(this.grpServiceWise);
            this.errProvider.SetError(this.PnlForDetail, resources.GetString("PnlForDetail.Error"));
            this.errProvider.SetIconAlignment(this.PnlForDetail, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("PnlForDetail.IconAlignment"))));
            this.errProvider.SetIconPadding(this.PnlForDetail, ((int)(resources.GetObject("PnlForDetail.IconPadding"))));
            this.PnlForDetail.Name = "PnlForDetail";
            // 
            // GrpVoucherNoWise
            // 
            resources.ApplyResources(this.GrpVoucherNoWise, "GrpVoucherNoWise");
            this.GrpVoucherNoWise.BackColor = System.Drawing.Color.Transparent;
            this.GrpVoucherNoWise.Controls.Add(this.lblVoucherNo);
            this.GrpVoucherNoWise.Controls.Add(this.txtVoucherNo);
            this.errProvider.SetError(this.GrpVoucherNoWise, resources.GetString("GrpVoucherNoWise.Error"));
            this.errProvider.SetIconAlignment(this.GrpVoucherNoWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("GrpVoucherNoWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.GrpVoucherNoWise, ((int)(resources.GetObject("GrpVoucherNoWise.IconPadding"))));
            this.GrpVoucherNoWise.Name = "GrpVoucherNoWise";
            this.GrpVoucherNoWise.TabStop = false;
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
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.txtVoucherNo, resources.GetString("txtVoucherNo.Error"));
            this.txtVoucherNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtVoucherNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtVoucherNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtVoucherNo, ((int)(resources.GetObject("txtVoucherNo.IconPadding"))));
            this.txtVoucherNo.isAllowNegative = false;
            this.txtVoucherNo.isAllowSpecialChar = false;
            this.txtVoucherNo.isNumeric = false;
            this.txtVoucherNo.isTouchable = false;
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // grpServiceWise
            // 
            resources.ApplyResources(this.grpServiceWise, "grpServiceWise");
            this.grpServiceWise.BackColor = System.Drawing.Color.Transparent;
            this.grpServiceWise.Controls.Add(this.chkServiceGroup);
            this.grpServiceWise.Controls.Add(this.cmbServiceGroup);
            this.grpServiceWise.Controls.Add(this.lblSeriveName);
            this.grpServiceWise.Controls.Add(this.txtServiceName);
            this.errProvider.SetError(this.grpServiceWise, resources.GetString("grpServiceWise.Error"));
            this.errProvider.SetIconAlignment(this.grpServiceWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpServiceWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpServiceWise, ((int)(resources.GetObject("grpServiceWise.IconPadding"))));
            this.grpServiceWise.Name = "grpServiceWise";
            this.grpServiceWise.TabStop = false;
            // 
            // chkServiceGroup
            // 
            resources.ApplyResources(this.chkServiceGroup, "chkServiceGroup");
            this.errProvider.SetError(this.chkServiceGroup, resources.GetString("chkServiceGroup.Error"));
            this.errProvider.SetIconAlignment(this.chkServiceGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkServiceGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkServiceGroup, ((int)(resources.GetObject("chkServiceGroup.IconPadding"))));
            this.chkServiceGroup.Name = "chkServiceGroup";
            this.chkServiceGroup.UseVisualStyleBackColor = true;
            // 
            // cmbServiceGroup
            // 
            resources.ApplyResources(this.cmbServiceGroup, "cmbServiceGroup");
            this.cmbServiceGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbServiceGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbServiceGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbServiceGroup, resources.GetString("cmbServiceGroup.Error"));
            this.cmbServiceGroup.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbServiceGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbServiceGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbServiceGroup, ((int)(resources.GetObject("cmbServiceGroup.IconPadding"))));
            this.cmbServiceGroup.Name = "cmbServiceGroup";
            // 
            // lblSeriveName
            // 
            resources.ApplyResources(this.lblSeriveName, "lblSeriveName");
            this.errProvider.SetError(this.lblSeriveName, resources.GetString("lblSeriveName.Error"));
            this.errProvider.SetIconAlignment(this.lblSeriveName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSeriveName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSeriveName, ((int)(resources.GetObject("lblSeriveName.IconPadding"))));
            this.lblSeriveName.Name = "lblSeriveName";
            this.lblSeriveName.RequiredField = false;
            // 
            // txtServiceName
            // 
            resources.ApplyResources(this.txtServiceName, "txtServiceName");
            this.txtServiceName.BackColor = System.Drawing.SystemColors.Window;
            this.txtServiceName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.txtServiceName, resources.GetString("txtServiceName.Error"));
            this.txtServiceName.Format = null;
            this.errProvider.SetIconAlignment(this.txtServiceName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtServiceName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtServiceName, ((int)(resources.GetObject("txtServiceName.IconPadding"))));
            this.txtServiceName.isAllowNegative = false;
            this.txtServiceName.isAllowSpecialChar = false;
            this.txtServiceName.isNumeric = false;
            this.txtServiceName.isTouchable = false;
            this.txtServiceName.Name = "txtServiceName";
            this.txtServiceName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // PnlPeriod
            // 
            resources.ApplyResources(this.PnlPeriod, "PnlPeriod");
            this.PnlPeriod.BackColor = System.Drawing.Color.Transparent;
            this.PnlPeriod.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PnlPeriod.Controls.Add(this.ucrDatePicker);
            this.errProvider.SetError(this.PnlPeriod, resources.GetString("PnlPeriod.Error"));
            this.errProvider.SetIconAlignment(this.PnlPeriod, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("PnlPeriod.IconAlignment"))));
            this.errProvider.SetIconPadding(this.PnlPeriod, ((int)(resources.GetObject("PnlPeriod.IconPadding"))));
            this.PnlPeriod.Name = "PnlPeriod";
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.errProvider.SetError(this.ucrDatePicker, resources.GetString("ucrDatePicker.Error"));
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 2, 14, 16, 13, 34, 620);
            this.errProvider.SetIconAlignment(this.ucrDatePicker, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucrDatePicker.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ucrDatePicker, ((int)(resources.GetObject("ucrDatePicker.IconPadding"))));
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 2, 14, 16, 13, 34, 604);
            // 
            // FrmServicePurchase
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.PnlPeriod);
            this.Controls.Add(this.PnlForDetail);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlHead);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmServicePurchase";
            this.Controls.SetChildIndex(this.pnlHead, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.PnlForDetail, 0);
            this.Controls.SetChildIndex(this.PnlPeriod, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHead.ResumeLayout(false);
            this.pnlHead.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.atPanel9.ResumeLayout(false);
            this.atPanel9.PerformLayout();
            this.pnlSanctionStatus.ResumeLayout(false);
            this.pnlSanctionStatus.PerformLayout();
            this.atPanel7.ResumeLayout(false);
            this.atPanel7.PerformLayout();
            this.pnlSearchBy.ResumeLayout(false);
            this.pnlSearchBy.PerformLayout();
            this.pnlFornatslist.ResumeLayout(false);
            this.pnlFornatslist.PerformLayout();
            this.pnlReportFormat.ResumeLayout(false);
            this.pnlReportFormat.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.GrpAmountwise.ResumeLayout(false);
            this.GrpAmountwise.PerformLayout();
            this.GrpSupplierWise.ResumeLayout(false);
            this.GrpSupplierWise.PerformLayout();
            this.PnlForDetail.ResumeLayout(false);
            this.GrpVoucherNoWise.ResumeLayout(false);
            this.GrpVoucherNoWise.PerformLayout();
            this.grpServiceWise.ResumeLayout(false);
            this.grpServiceWise.PerformLayout();
            this.PnlPeriod.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlHead;
        private atACCFramework.UserControls.atPanel atPanel2;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlReportFormat;
        private atACCFramework.UserControls.atPanel pnlFornatslist;
        private atACCFramework.UserControls.atPanel pnlSearchBy;
        private atACCFramework.UserControls.atPanel atPanel7;
        private atACCFramework.UserControls.atPanel pnlSanctionStatus;
        private atACCFramework.UserControls.atPanel atPanel9;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atRadioButton rbtDetail;
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private atACCFramework.UserControls.atRadioButton rbtCash;
        private atACCFramework.UserControls.atRadioButton rbtCredit;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtAllForSanctionedOrNot;
        private atACCFramework.UserControls.atRadioButton rbtNotSanctioned;
        private atACCFramework.UserControls.atRadioButton rbtSanctioned;
        private atACCFramework.UserControls.atRadioButton rbtServiceWise;
        private atACCFramework.UserControls.atRadioButton rbtVoucherNo;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atPanel PnlForDetail;
        private atACCFramework.UserControls.atPanel PnlPeriod;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atGroupBox GrpSupplierWise;
        private atACCFramework.UserControls.TextBoxExt txtSupplier;
        private atACCFramework.UserControls.atLabel lblSupplier;
        private atACCFramework.UserControls.ComboBoxExt CmbSupplierGroup;
        private atACCFramework.UserControls.CheckBoxTouch chkSupplierGroup;
        private atACCFramework.UserControls.atLabel lblPartyName;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
        private atACCFramework.UserControls.TextBoxExt txtPartysName;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.atLabel lblPurchaseType;
        private atACCFramework.UserControls.ComboBoxExt cmbPurchaseType;
        private atACCFramework.UserControls.atLabel lblPurchaseAccount;
        private atACCFramework.UserControls.ComboBoxExt CmbServicePurchaseAccount;
        private atACCFramework.UserControls.atLabel lblAnalysisType;
        private atACCFramework.UserControls.ComboBoxExt CmbAnalysisType;
        private atACCFramework.UserControls.atGroupBox GrpAmountwise;
        private atACCFramework.UserControls.atLabel lblTo;
        private atACCFramework.UserControls.atLabel lblFrom;
        private atACCFramework.UserControls.TextBoxExt txtAmountTo;
        private atACCFramework.UserControls.TextBoxExt txtAmountFrom;
        private atACCFramework.UserControls.atGroupBox grpServiceWise;
        private atACCFramework.UserControls.CheckBoxTouch chkServiceGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbServiceGroup;
        private atACCFramework.UserControls.atLabel lblSeriveName;
        private atACCFramework.UserControls.TextBoxExt txtServiceName;
        private atACCFramework.UserControls.atGroupBox GrpVoucherNoWise;
        private atACCFramework.UserControls.atLabel lblVoucherNo;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
    }
}