namespace atACC.ANI.Reports
{
    partial class frmAccountBalance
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAccountBalance));
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.grpAccGrp = new atACCFramework.UserControls.atGroupBox();
            this.cmbAccGrp = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.radGrp = new atACCFramework.UserControls.atRadioButton();
            this.radAll = new atACCFramework.UserControls.atRadioButton();
            this.radLed = new atACCFramework.UserControls.atRadioButton();
            this.grpled = new atACCFramework.UserControls.atGroupBox();
            this.cmbLedgerName = new atACCFramework.UserControls.ComboBoxExt();
            this.chkPDC = new atACCFramework.UserControls.atCheckBox();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.atPanel3 = new atACCFramework.UserControls.atPanel();
            this.grpBranchwise = new atACCFramework.UserControls.atGroupBox();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.cmbFormats = new atACCFramework.UserControls.ComboBoxExt();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.button1 = new System.Windows.Forms.Button();
            this.atPanel6 = new atACCFramework.UserControls.atPanel();
            this.button2 = new System.Windows.Forms.Button();
            this.btnSeperator5 = new System.Windows.Forms.Button();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.grpAccGrp.SuspendLayout();
            this.grpled.SuspendLayout();
            this.atPanel3.SuspendLayout();
            this.grpBranchwise.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlFormatslist.SuspendLayout();
            this.atPanel6.SuspendLayout();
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
            this.pnlHeader2.Controls.Add(this.atLabel5);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.errProvider.SetError(this.atLabel5, resources.GetString("atLabel5.Error"));
            this.errProvider.SetIconAlignment(this.atLabel5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel5, ((int)(resources.GetObject("atLabel5.IconPadding"))));
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // grpAccGrp
            // 
            resources.ApplyResources(this.grpAccGrp, "grpAccGrp");
            this.grpAccGrp.BackColor = System.Drawing.Color.Transparent;
            this.grpAccGrp.Controls.Add(this.cmbAccGrp);
            this.grpAccGrp.Controls.Add(this.atLabel3);
            this.errProvider.SetError(this.grpAccGrp, resources.GetString("grpAccGrp.Error"));
            this.errProvider.SetIconAlignment(this.grpAccGrp, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpAccGrp.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpAccGrp, ((int)(resources.GetObject("grpAccGrp.IconPadding"))));
            this.grpAccGrp.Name = "grpAccGrp";
            this.grpAccGrp.TabStop = false;
            // 
            // cmbAccGrp
            // 
            resources.ApplyResources(this.cmbAccGrp, "cmbAccGrp");
            this.cmbAccGrp.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAccGrp.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAccGrp.DropDownHeight = 300;
            this.errProvider.SetError(this.cmbAccGrp, resources.GetString("cmbAccGrp.Error"));
            this.cmbAccGrp.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAccGrp, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAccGrp.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAccGrp, ((int)(resources.GetObject("cmbAccGrp.IconPadding"))));
            this.cmbAccGrp.Name = "cmbAccGrp";
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.errProvider.SetError(this.atLabel3, resources.GetString("atLabel3.Error"));
            this.errProvider.SetIconAlignment(this.atLabel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel3, ((int)(resources.GetObject("atLabel3.IconPadding"))));
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // radGrp
            // 
            resources.ApplyResources(this.radGrp, "radGrp");
            this.errProvider.SetError(this.radGrp, resources.GetString("radGrp.Error"));
            this.errProvider.SetIconAlignment(this.radGrp, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radGrp.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radGrp, ((int)(resources.GetObject("radGrp.IconPadding"))));
            this.radGrp.Name = "radGrp";
            this.radGrp.UseVisualStyleBackColor = true;
            this.radGrp.CheckedChanged += new System.EventHandler(this.radGrp_CheckedChanged);
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.errProvider.SetError(this.radAll, resources.GetString("radAll.Error"));
            this.errProvider.SetIconAlignment(this.radAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radAll, ((int)(resources.GetObject("radAll.IconPadding"))));
            this.radAll.Name = "radAll";
            this.radAll.UseVisualStyleBackColor = true;
            this.radAll.CheckedChanged += new System.EventHandler(this.radAll_CheckedChanged);
            // 
            // radLed
            // 
            resources.ApplyResources(this.radLed, "radLed");
            this.radLed.Checked = true;
            this.errProvider.SetError(this.radLed, resources.GetString("radLed.Error"));
            this.errProvider.SetIconAlignment(this.radLed, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radLed.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radLed, ((int)(resources.GetObject("radLed.IconPadding"))));
            this.radLed.Name = "radLed";
            this.radLed.TabStop = true;
            this.radLed.UseVisualStyleBackColor = true;
            this.radLed.CheckedChanged += new System.EventHandler(this.radLed_CheckedChanged);
            // 
            // grpled
            // 
            resources.ApplyResources(this.grpled, "grpled");
            this.grpled.BackColor = System.Drawing.Color.Transparent;
            this.grpled.Controls.Add(this.cmbLedgerName);
            this.grpled.Controls.Add(this.chkPDC);
            this.grpled.Controls.Add(this.atLabel2);
            this.errProvider.SetError(this.grpled, resources.GetString("grpled.Error"));
            this.errProvider.SetIconAlignment(this.grpled, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpled.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpled, ((int)(resources.GetObject("grpled.IconPadding"))));
            this.grpled.Name = "grpled";
            this.grpled.TabStop = false;
            // 
            // cmbLedgerName
            // 
            resources.ApplyResources(this.cmbLedgerName, "cmbLedgerName");
            this.cmbLedgerName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbLedgerName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbLedgerName.DropDownHeight = 300;
            this.errProvider.SetError(this.cmbLedgerName, resources.GetString("cmbLedgerName.Error"));
            this.cmbLedgerName.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbLedgerName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbLedgerName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbLedgerName, ((int)(resources.GetObject("cmbLedgerName.IconPadding"))));
            this.cmbLedgerName.Name = "cmbLedgerName";
            // 
            // chkPDC
            // 
            resources.ApplyResources(this.chkPDC, "chkPDC");
            this.errProvider.SetError(this.chkPDC, resources.GetString("chkPDC.Error"));
            this.errProvider.SetIconAlignment(this.chkPDC, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkPDC.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkPDC, ((int)(resources.GetObject("chkPDC.IconPadding"))));
            this.chkPDC.Name = "chkPDC";
            this.chkPDC.UseVisualStyleBackColor = true;
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.errProvider.SetError(this.atLabel2, resources.GetString("atLabel2.Error"));
            this.errProvider.SetIconAlignment(this.atLabel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel2, ((int)(resources.GetObject("atLabel2.IconPadding"))));
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.ucrDatePicker, resources.GetString("ucrDatePicker.Error"));
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            this.errProvider.SetIconAlignment(this.ucrDatePicker, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucrDatePicker.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ucrDatePicker, ((int)(resources.GetObject("ucrDatePicker.IconPadding"))));
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            // 
            // atPanel3
            // 
            resources.ApplyResources(this.atPanel3, "atPanel3");
            this.atPanel3.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel3.Controls.Add(this.grpBranchwise);
            this.atPanel3.Controls.Add(this.ucrDatePicker);
            this.atPanel3.Controls.Add(this.grpled);
            this.atPanel3.Controls.Add(this.grpAccGrp);
            this.errProvider.SetError(this.atPanel3, resources.GetString("atPanel3.Error"));
            this.errProvider.SetIconAlignment(this.atPanel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel3, ((int)(resources.GetObject("atPanel3.IconPadding"))));
            this.atPanel3.Name = "atPanel3";
            // 
            // grpBranchwise
            // 
            resources.ApplyResources(this.grpBranchwise, "grpBranchwise");
            this.grpBranchwise.BackColor = System.Drawing.Color.Transparent;
            this.grpBranchwise.Controls.Add(this.lblBranchName);
            this.grpBranchwise.Controls.Add(this.cmbBranch);
            this.errProvider.SetError(this.grpBranchwise, resources.GetString("grpBranchwise.Error"));
            this.errProvider.SetIconAlignment(this.grpBranchwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpBranchwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpBranchwise, ((int)(resources.GetObject("grpBranchwise.IconPadding"))));
            this.grpBranchwise.Name = "grpBranchwise";
            this.grpBranchwise.TabStop = false;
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
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlFormatslist);
            this.pnlOptionalBar.Controls.Add(this.atPanel6);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlFormatslist
            // 
            resources.ApplyResources(this.pnlFormatslist, "pnlFormatslist");
            this.pnlFormatslist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFormatslist.Controls.Add(this.cmbFormats);
            this.pnlFormatslist.Controls.Add(this.lblReportFormat);
            this.pnlFormatslist.Controls.Add(this.button1);
            this.errProvider.SetError(this.pnlFormatslist, resources.GetString("pnlFormatslist.Error"));
            this.errProvider.SetIconAlignment(this.pnlFormatslist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlFormatslist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlFormatslist, ((int)(resources.GetObject("pnlFormatslist.IconPadding"))));
            this.pnlFormatslist.Name = "pnlFormatslist";
            // 
            // cmbFormats
            // 
            resources.ApplyResources(this.cmbFormats, "cmbFormats");
            this.cmbFormats.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFormats.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFormats.DropDownHeight = 300;
            this.cmbFormats.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbFormats, resources.GetString("cmbFormats.Error"));
            this.cmbFormats.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbFormats, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbFormats.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbFormats, ((int)(resources.GetObject("cmbFormats.IconPadding"))));
            this.cmbFormats.Name = "cmbFormats";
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
            // button1
            // 
            resources.ApplyResources(this.button1, "button1");
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.button1, resources.GetString("button1.Error"));
            this.button1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.button1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("button1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.button1, ((int)(resources.GetObject("button1.IconPadding"))));
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // atPanel6
            // 
            resources.ApplyResources(this.atPanel6, "atPanel6");
            this.atPanel6.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel6.Controls.Add(this.button2);
            this.atPanel6.Controls.Add(this.radGrp);
            this.atPanel6.Controls.Add(this.radAll);
            this.atPanel6.Controls.Add(this.btnSeperator5);
            this.atPanel6.Controls.Add(this.radLed);
            this.atPanel6.Controls.Add(this.atLabel6);
            this.errProvider.SetError(this.atPanel6, resources.GetString("atPanel6.Error"));
            this.errProvider.SetIconAlignment(this.atPanel6, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel6.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel6, ((int)(resources.GetObject("atPanel6.IconPadding"))));
            this.atPanel6.Name = "atPanel6";
            // 
            // button2
            // 
            resources.ApplyResources(this.button2, "button2");
            this.button2.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.button2, resources.GetString("button2.Error"));
            this.button2.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.button2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("button2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.button2, ((int)(resources.GetObject("button2.IconPadding"))));
            this.button2.Name = "button2";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // btnSeperator5
            // 
            resources.ApplyResources(this.btnSeperator5, "btnSeperator5");
            this.btnSeperator5.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator5, resources.GetString("btnSeperator5.Error"));
            this.btnSeperator5.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator5, ((int)(resources.GetObject("btnSeperator5.IconPadding"))));
            this.btnSeperator5.Name = "btnSeperator5";
            this.btnSeperator5.UseVisualStyleBackColor = false;
            // 
            // atLabel6
            // 
            resources.ApplyResources(this.atLabel6, "atLabel6");
            this.errProvider.SetError(this.atLabel6, resources.GetString("atLabel6.Error"));
            this.errProvider.SetIconAlignment(this.atLabel6, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel6.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel6, ((int)(resources.GetObject("atLabel6.IconPadding"))));
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator0, resources.GetString("btnSeperator0.Error"));
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator0, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator0.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator0, ((int)(resources.GetObject("btnSeperator0.IconPadding"))));
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // frmAccountBalance
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.atPanel3);
            this.Name = "frmAccountBalance";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmAccountBalance_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmAccountBalance_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmAccountBalance_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmAccountBalance_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmAccountBalance_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.atPanel3, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.grpAccGrp.ResumeLayout(false);
            this.grpled.ResumeLayout(false);
            this.atPanel3.ResumeLayout(false);
            this.grpBranchwise.ResumeLayout(false);
            this.grpBranchwise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.atPanel6.ResumeLayout(false);
            this.atPanel6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.atGroupBox grpAccGrp;
        private atACCFramework.UserControls.ComboBoxExt cmbAccGrp;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atRadioButton radGrp;
        private atACCFramework.UserControls.atRadioButton radAll;
        private atACCFramework.UserControls.atRadioButton radLed;
        private atACCFramework.UserControls.atGroupBox grpled;
        private atACCFramework.UserControls.atCheckBox chkPDC;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atPanel atPanel3;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel atPanel6;
        private System.Windows.Forms.Button btnSeperator5;
        private atACCFramework.UserControls.atLabel atLabel6;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atGroupBox grpBranchwise;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbLedgerName;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.ComboBoxExt cmbFormats;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}