namespace atACC.ANI.Reports
{
    partial class frmBouncedCheques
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBouncedCheques));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.radReceivedCheques = new atACCFramework.UserControls.atRadioButton();
            this.radAll = new atACCFramework.UserControls.atRadioButton();
            this.radPaidCheques = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpBank = new atACCFramework.UserControls.atGroupBox();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.cmbBranchName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblBankName = new atACCFramework.UserControls.atLabel();
            this.cmbBankName = new atACCFramework.UserControls.ComboBoxExt();
            this.grpPartyandSupplier = new atACCFramework.UserControls.atGroupBox();
            this.chkAll = new atACCFramework.UserControls.atCheckBox();
            this.cmbPartySupplierGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.chkGroup = new atACCFramework.UserControls.atCheckBox();
            this.txtPartyandSupplier = new atACCFramework.UserControls.TextBoxExt();
            this.lblPartySupplier = new atACCFramework.UserControls.atLabel();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlFormatslist = new atACCFramework.UserControls.atPanel();
            this.cmbFormats = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.atPanel6 = new atACCFramework.UserControls.atPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpBank.SuspendLayout();
            this.grpPartyandSupplier.SuspendLayout();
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
            // radReceivedCheques
            // 
            resources.ApplyResources(this.radReceivedCheques, "radReceivedCheques");
            this.errProvider.SetError(this.radReceivedCheques, resources.GetString("radReceivedCheques.Error"));
            this.errProvider.SetIconAlignment(this.radReceivedCheques, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radReceivedCheques.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radReceivedCheques, ((int)(resources.GetObject("radReceivedCheques.IconPadding"))));
            this.radReceivedCheques.Name = "radReceivedCheques";
            this.radReceivedCheques.UseVisualStyleBackColor = true;
            // 
            // radAll
            // 
            resources.ApplyResources(this.radAll, "radAll");
            this.errProvider.SetError(this.radAll, resources.GetString("radAll.Error"));
            this.errProvider.SetIconAlignment(this.radAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radAll, ((int)(resources.GetObject("radAll.IconPadding"))));
            this.radAll.Name = "radAll";
            this.radAll.UseVisualStyleBackColor = true;
            // 
            // radPaidCheques
            // 
            resources.ApplyResources(this.radPaidCheques, "radPaidCheques");
            this.radPaidCheques.Checked = true;
            this.errProvider.SetError(this.radPaidCheques, resources.GetString("radPaidCheques.Error"));
            this.errProvider.SetIconAlignment(this.radPaidCheques, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radPaidCheques.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radPaidCheques, ((int)(resources.GetObject("radPaidCheques.IconPadding"))));
            this.radPaidCheques.Name = "radPaidCheques";
            this.radPaidCheques.TabStop = true;
            this.radPaidCheques.UseVisualStyleBackColor = true;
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
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpBank);
            this.pnlMain.Controls.Add(this.grpPartyandSupplier);
            this.pnlMain.Controls.Add(this.ucrDatePicker);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpBank
            // 
            resources.ApplyResources(this.grpBank, "grpBank");
            this.grpBank.BackColor = System.Drawing.Color.Transparent;
            this.grpBank.Controls.Add(this.lblBranchName);
            this.grpBank.Controls.Add(this.cmbBranchName);
            this.grpBank.Controls.Add(this.lblBankName);
            this.grpBank.Controls.Add(this.cmbBankName);
            this.errProvider.SetError(this.grpBank, resources.GetString("grpBank.Error"));
            this.errProvider.SetIconAlignment(this.grpBank, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpBank.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpBank, ((int)(resources.GetObject("grpBank.IconPadding"))));
            this.grpBank.Name = "grpBank";
            this.grpBank.TabStop = false;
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
            // cmbBranchName
            // 
            resources.ApplyResources(this.cmbBranchName, "cmbBranchName");
            this.cmbBranchName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranchName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranchName.DropDownHeight = 300;
            this.cmbBranchName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBranchName, resources.GetString("cmbBranchName.Error"));
            this.cmbBranchName.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBranchName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBranchName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBranchName, ((int)(resources.GetObject("cmbBranchName.IconPadding"))));
            this.cmbBranchName.Name = "cmbBranchName";
            // 
            // lblBankName
            // 
            resources.ApplyResources(this.lblBankName, "lblBankName");
            this.errProvider.SetError(this.lblBankName, resources.GetString("lblBankName.Error"));
            this.errProvider.SetIconAlignment(this.lblBankName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBankName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBankName, ((int)(resources.GetObject("lblBankName.IconPadding"))));
            this.lblBankName.Name = "lblBankName";
            this.lblBankName.RequiredField = false;
            // 
            // cmbBankName
            // 
            resources.ApplyResources(this.cmbBankName, "cmbBankName");
            this.cmbBankName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBankName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBankName.DropDownHeight = 300;
            this.cmbBankName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBankName, resources.GetString("cmbBankName.Error"));
            this.cmbBankName.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBankName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBankName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBankName, ((int)(resources.GetObject("cmbBankName.IconPadding"))));
            this.cmbBankName.Name = "cmbBankName";
            // 
            // grpPartyandSupplier
            // 
            resources.ApplyResources(this.grpPartyandSupplier, "grpPartyandSupplier");
            this.grpPartyandSupplier.BackColor = System.Drawing.Color.Transparent;
            this.grpPartyandSupplier.Controls.Add(this.chkAll);
            this.grpPartyandSupplier.Controls.Add(this.cmbPartySupplierGroup);
            this.grpPartyandSupplier.Controls.Add(this.chkGroup);
            this.grpPartyandSupplier.Controls.Add(this.txtPartyandSupplier);
            this.grpPartyandSupplier.Controls.Add(this.lblPartySupplier);
            this.errProvider.SetError(this.grpPartyandSupplier, resources.GetString("grpPartyandSupplier.Error"));
            this.errProvider.SetIconAlignment(this.grpPartyandSupplier, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpPartyandSupplier.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpPartyandSupplier, ((int)(resources.GetObject("grpPartyandSupplier.IconPadding"))));
            this.grpPartyandSupplier.Name = "grpPartyandSupplier";
            this.grpPartyandSupplier.TabStop = false;
            // 
            // chkAll
            // 
            resources.ApplyResources(this.chkAll, "chkAll");
            this.errProvider.SetError(this.chkAll, resources.GetString("chkAll.Error"));
            this.errProvider.SetIconAlignment(this.chkAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkAll, ((int)(resources.GetObject("chkAll.IconPadding"))));
            this.chkAll.Name = "chkAll";
            this.chkAll.UseVisualStyleBackColor = true;
            this.chkAll.CheckedChanged += new System.EventHandler(this.chkAll_CheckedChanged);
            // 
            // cmbPartySupplierGroup
            // 
            resources.ApplyResources(this.cmbPartySupplierGroup, "cmbPartySupplierGroup");
            this.cmbPartySupplierGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPartySupplierGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPartySupplierGroup.DropDownHeight = 300;
            this.errProvider.SetError(this.cmbPartySupplierGroup, resources.GetString("cmbPartySupplierGroup.Error"));
            this.cmbPartySupplierGroup.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbPartySupplierGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbPartySupplierGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbPartySupplierGroup, ((int)(resources.GetObject("cmbPartySupplierGroup.IconPadding"))));
            this.cmbPartySupplierGroup.Name = "cmbPartySupplierGroup";
            // 
            // chkGroup
            // 
            resources.ApplyResources(this.chkGroup, "chkGroup");
            this.errProvider.SetError(this.chkGroup, resources.GetString("chkGroup.Error"));
            this.errProvider.SetIconAlignment(this.chkGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkGroup, ((int)(resources.GetObject("chkGroup.IconPadding"))));
            this.chkGroup.Name = "chkGroup";
            this.chkGroup.UseVisualStyleBackColor = true;
            this.chkGroup.CheckedChanged += new System.EventHandler(this.chkGroup_CheckedChanged);
            // 
            // txtPartyandSupplier
            // 
            resources.ApplyResources(this.txtPartyandSupplier, "txtPartyandSupplier");
            this.txtPartyandSupplier.BackColor = System.Drawing.SystemColors.Window;
            this.txtPartyandSupplier.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtPartyandSupplier, resources.GetString("txtPartyandSupplier.Error"));
            this.txtPartyandSupplier.Format = null;
            this.errProvider.SetIconAlignment(this.txtPartyandSupplier, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtPartyandSupplier.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtPartyandSupplier, ((int)(resources.GetObject("txtPartyandSupplier.IconPadding"))));
            this.txtPartyandSupplier.isAllowNegative = false;
            this.txtPartyandSupplier.isAllowSpecialChar = false;
            this.txtPartyandSupplier.isNumbersOnly = false;
            this.txtPartyandSupplier.isNumeric = false;
            this.txtPartyandSupplier.isTouchable = false;
            this.txtPartyandSupplier.Name = "txtPartyandSupplier";
            this.txtPartyandSupplier.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPartyandSupplier.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPartyandSupplier_KeyPress);
            // 
            // lblPartySupplier
            // 
            resources.ApplyResources(this.lblPartySupplier, "lblPartySupplier");
            this.errProvider.SetError(this.lblPartySupplier, resources.GetString("lblPartySupplier.Error"));
            this.errProvider.SetIconAlignment(this.lblPartySupplier, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblPartySupplier.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblPartySupplier, ((int)(resources.GetObject("lblPartySupplier.IconPadding"))));
            this.lblPartySupplier.Name = "lblPartySupplier";
            this.lblPartySupplier.RequiredField = false;
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.ucrDatePicker, resources.GetString("ucrDatePicker.Error"));
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 2, 27, 16, 33, 29, 124);
            this.errProvider.SetIconAlignment(this.ucrDatePicker, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("ucrDatePicker.IconAlignment"))));
            this.errProvider.SetIconPadding(this.ucrDatePicker, ((int)(resources.GetObject("ucrDatePicker.IconPadding"))));
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 2, 27, 16, 33, 29, 124);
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
            this.pnlFormatslist.Controls.Add(this.atLabel3);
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
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.errProvider.SetError(this.atLabel3, resources.GetString("atLabel3.Error"));
            this.errProvider.SetIconAlignment(this.atLabel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel3, ((int)(resources.GetObject("atLabel3.IconPadding"))));
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // atPanel6
            // 
            resources.ApplyResources(this.atPanel6, "atPanel6");
            this.atPanel6.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel6.Controls.Add(this.button1);
            this.atPanel6.Controls.Add(this.radReceivedCheques);
            this.atPanel6.Controls.Add(this.lblSearchBy);
            this.atPanel6.Controls.Add(this.radAll);
            this.atPanel6.Controls.Add(this.radPaidCheques);
            this.atPanel6.Controls.Add(this.btnSeperator1);
            this.errProvider.SetError(this.atPanel6, resources.GetString("atPanel6.Error"));
            this.errProvider.SetIconAlignment(this.atPanel6, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel6.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel6, ((int)(resources.GetObject("atPanel6.IconPadding"))));
            this.atPanel6.Name = "atPanel6";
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
            // btnSeperator1
            // 
            resources.ApplyResources(this.btnSeperator1, "btnSeperator1");
            this.btnSeperator1.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator1, resources.GetString("btnSeperator1.Error"));
            this.btnSeperator1.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator1, ((int)(resources.GetObject("btnSeperator1.IconPadding"))));
            this.btnSeperator1.Name = "btnSeperator1";
            this.btnSeperator1.UseVisualStyleBackColor = false;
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
            // frmBouncedCheques
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmBouncedCheques";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmBouncedCheques_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmBouncedCheques_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmBouncedCheques_atValidate);
            this.Load += new System.EventHandler(this.frmBouncedCheques_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpBank.ResumeLayout(false);
            this.grpPartyandSupplier.ResumeLayout(false);
            this.grpPartyandSupplier.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlFormatslist.ResumeLayout(false);
            this.pnlFormatslist.PerformLayout();
            this.atPanel6.ResumeLayout(false);
            this.atPanel6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atRadioButton radReceivedCheques;
        private atACCFramework.UserControls.atRadioButton radAll;
        private atACCFramework.UserControls.atRadioButton radPaidCheques;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpPartyandSupplier;
        private atACCFramework.UserControls.ComboBoxExt cmbPartySupplierGroup;
        private atACCFramework.UserControls.atCheckBox chkGroup;
        private atACCFramework.UserControls.TextBoxExt txtPartyandSupplier;
        private atACCFramework.UserControls.atLabel lblPartySupplier;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atCheckBox chkAll;
        private atACCFramework.UserControls.atGroupBox grpBank;
        private atACCFramework.UserControls.ComboBoxExt cmbBankName;
        private atACCFramework.UserControls.atLabel lblBankName;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.ComboBoxExt cmbBranchName;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel atPanel6;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlFormatslist;
        private atACCFramework.UserControls.ComboBoxExt cmbFormats;
        private atACCFramework.UserControls.atLabel atLabel3;
        private System.Windows.Forms.Button button1;
    }
}