namespace atACC.CRM.Reports
{
    partial class frmWarrantyHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmWarrantyHistory));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblSerialNo2 = new atACCFramework.UserControls.atLabel();
            this.lblServiceGroup = new atACCFramework.UserControls.atLabel();
            this.lblSerialNo1 = new atACCFramework.UserControls.atLabel();
            this.cmbServiceGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.txtSerialNo2 = new atACCFramework.UserControls.TextBoxExt();
            this.txtSerialNo1 = new atACCFramework.UserControls.TextBoxExt();
            this.lblService = new atACCFramework.UserControls.atLabel();
            this.lblWarrantyItemNote = new atACCFramework.UserControls.atLabel();
            this.lblProductGroup = new atACCFramework.UserControls.atLabel();
            this.txtWarrantyItemNote = new atACCFramework.UserControls.TextBoxExt();
            this.cmbProductGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.txtService = new atACCFramework.UserControls.TextBoxExt();
            this.lblProduct = new atACCFramework.UserControls.atLabel();
            this.txtProduct = new atACCFramework.UserControls.TextBoxExt();
            this.lblBranch = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.txtParty = new atACCFramework.UserControls.TextBoxExt();
            this.lblParty = new atACCFramework.UserControls.atLabel();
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
            this.pnlMain.Controls.Add(this.lblSerialNo2);
            this.pnlMain.Controls.Add(this.lblServiceGroup);
            this.pnlMain.Controls.Add(this.lblSerialNo1);
            this.pnlMain.Controls.Add(this.cmbServiceGroup);
            this.pnlMain.Controls.Add(this.txtSerialNo2);
            this.pnlMain.Controls.Add(this.txtSerialNo1);
            this.pnlMain.Controls.Add(this.lblService);
            this.pnlMain.Controls.Add(this.lblWarrantyItemNote);
            this.pnlMain.Controls.Add(this.lblProductGroup);
            this.pnlMain.Controls.Add(this.txtWarrantyItemNote);
            this.pnlMain.Controls.Add(this.cmbProductGroup);
            this.pnlMain.Controls.Add(this.txtService);
            this.pnlMain.Controls.Add(this.lblProduct);
            this.pnlMain.Controls.Add(this.txtProduct);
            this.pnlMain.Controls.Add(this.lblBranch);
            this.pnlMain.Controls.Add(this.cmbBranch);
            this.pnlMain.Controls.Add(this.txtParty);
            this.pnlMain.Controls.Add(this.lblParty);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // lblSerialNo2
            // 
            resources.ApplyResources(this.lblSerialNo2, "lblSerialNo2");
            this.errProvider.SetError(this.lblSerialNo2, resources.GetString("lblSerialNo2.Error"));
            this.errProvider.SetIconAlignment(this.lblSerialNo2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSerialNo2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSerialNo2, ((int)(resources.GetObject("lblSerialNo2.IconPadding"))));
            this.lblSerialNo2.Name = "lblSerialNo2";
            this.lblSerialNo2.RequiredField = false;
            // 
            // lblServiceGroup
            // 
            resources.ApplyResources(this.lblServiceGroup, "lblServiceGroup");
            this.errProvider.SetError(this.lblServiceGroup, resources.GetString("lblServiceGroup.Error"));
            this.errProvider.SetIconAlignment(this.lblServiceGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblServiceGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblServiceGroup, ((int)(resources.GetObject("lblServiceGroup.IconPadding"))));
            this.lblServiceGroup.Name = "lblServiceGroup";
            this.lblServiceGroup.RequiredField = false;
            // 
            // lblSerialNo1
            // 
            resources.ApplyResources(this.lblSerialNo1, "lblSerialNo1");
            this.errProvider.SetError(this.lblSerialNo1, resources.GetString("lblSerialNo1.Error"));
            this.errProvider.SetIconAlignment(this.lblSerialNo1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSerialNo1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSerialNo1, ((int)(resources.GetObject("lblSerialNo1.IconPadding"))));
            this.lblSerialNo1.Name = "lblSerialNo1";
            this.lblSerialNo1.RequiredField = false;
            // 
            // cmbServiceGroup
            // 
            resources.ApplyResources(this.cmbServiceGroup, "cmbServiceGroup");
            this.cmbServiceGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbServiceGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbServiceGroup.DropDownHeight = 300;
            this.cmbServiceGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbServiceGroup, resources.GetString("cmbServiceGroup.Error"));
            this.cmbServiceGroup.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbServiceGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbServiceGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbServiceGroup, ((int)(resources.GetObject("cmbServiceGroup.IconPadding"))));
            this.cmbServiceGroup.Name = "cmbServiceGroup";
            // 
            // txtSerialNo2
            // 
            resources.ApplyResources(this.txtSerialNo2, "txtSerialNo2");
            this.txtSerialNo2.BackColor = System.Drawing.SystemColors.Window;
            this.txtSerialNo2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtSerialNo2, resources.GetString("txtSerialNo2.Error"));
            this.txtSerialNo2.Format = null;
            this.errProvider.SetIconAlignment(this.txtSerialNo2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSerialNo2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSerialNo2, ((int)(resources.GetObject("txtSerialNo2.IconPadding"))));
            this.txtSerialNo2.isAllowNegative = false;
            this.txtSerialNo2.isAllowSpecialChar = false;
            this.txtSerialNo2.isNumbersOnly = false;
            this.txtSerialNo2.isNumeric = false;
            this.txtSerialNo2.isTouchable = false;
            this.txtSerialNo2.Name = "txtSerialNo2";
            this.txtSerialNo2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtSerialNo1
            // 
            resources.ApplyResources(this.txtSerialNo1, "txtSerialNo1");
            this.txtSerialNo1.BackColor = System.Drawing.SystemColors.Window;
            this.txtSerialNo1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtSerialNo1, resources.GetString("txtSerialNo1.Error"));
            this.txtSerialNo1.Format = null;
            this.errProvider.SetIconAlignment(this.txtSerialNo1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSerialNo1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSerialNo1, ((int)(resources.GetObject("txtSerialNo1.IconPadding"))));
            this.txtSerialNo1.isAllowNegative = false;
            this.txtSerialNo1.isAllowSpecialChar = false;
            this.txtSerialNo1.isNumbersOnly = false;
            this.txtSerialNo1.isNumeric = false;
            this.txtSerialNo1.isTouchable = false;
            this.txtSerialNo1.Name = "txtSerialNo1";
            this.txtSerialNo1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblService
            // 
            resources.ApplyResources(this.lblService, "lblService");
            this.errProvider.SetError(this.lblService, resources.GetString("lblService.Error"));
            this.errProvider.SetIconAlignment(this.lblService, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblService.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblService, ((int)(resources.GetObject("lblService.IconPadding"))));
            this.lblService.Name = "lblService";
            this.lblService.RequiredField = false;
            // 
            // lblWarrantyItemNote
            // 
            resources.ApplyResources(this.lblWarrantyItemNote, "lblWarrantyItemNote");
            this.errProvider.SetError(this.lblWarrantyItemNote, resources.GetString("lblWarrantyItemNote.Error"));
            this.errProvider.SetIconAlignment(this.lblWarrantyItemNote, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblWarrantyItemNote.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblWarrantyItemNote, ((int)(resources.GetObject("lblWarrantyItemNote.IconPadding"))));
            this.lblWarrantyItemNote.Name = "lblWarrantyItemNote";
            this.lblWarrantyItemNote.RequiredField = false;
            // 
            // lblProductGroup
            // 
            resources.ApplyResources(this.lblProductGroup, "lblProductGroup");
            this.errProvider.SetError(this.lblProductGroup, resources.GetString("lblProductGroup.Error"));
            this.errProvider.SetIconAlignment(this.lblProductGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblProductGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblProductGroup, ((int)(resources.GetObject("lblProductGroup.IconPadding"))));
            this.lblProductGroup.Name = "lblProductGroup";
            this.lblProductGroup.RequiredField = false;
            // 
            // txtWarrantyItemNote
            // 
            resources.ApplyResources(this.txtWarrantyItemNote, "txtWarrantyItemNote");
            this.txtWarrantyItemNote.BackColor = System.Drawing.SystemColors.Window;
            this.txtWarrantyItemNote.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtWarrantyItemNote, resources.GetString("txtWarrantyItemNote.Error"));
            this.txtWarrantyItemNote.Format = null;
            this.errProvider.SetIconAlignment(this.txtWarrantyItemNote, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtWarrantyItemNote.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtWarrantyItemNote, ((int)(resources.GetObject("txtWarrantyItemNote.IconPadding"))));
            this.txtWarrantyItemNote.isAllowNegative = false;
            this.txtWarrantyItemNote.isAllowSpecialChar = false;
            this.txtWarrantyItemNote.isNumbersOnly = false;
            this.txtWarrantyItemNote.isNumeric = false;
            this.txtWarrantyItemNote.isTouchable = false;
            this.txtWarrantyItemNote.Name = "txtWarrantyItemNote";
            this.txtWarrantyItemNote.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbProductGroup
            // 
            resources.ApplyResources(this.cmbProductGroup, "cmbProductGroup");
            this.cmbProductGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProductGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProductGroup.DropDownHeight = 300;
            this.cmbProductGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbProductGroup, resources.GetString("cmbProductGroup.Error"));
            this.cmbProductGroup.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbProductGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbProductGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbProductGroup, ((int)(resources.GetObject("cmbProductGroup.IconPadding"))));
            this.cmbProductGroup.Name = "cmbProductGroup";
            // 
            // txtService
            // 
            resources.ApplyResources(this.txtService, "txtService");
            this.txtService.BackColor = System.Drawing.SystemColors.Window;
            this.txtService.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtService, resources.GetString("txtService.Error"));
            this.txtService.Format = null;
            this.errProvider.SetIconAlignment(this.txtService, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtService.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtService, ((int)(resources.GetObject("txtService.IconPadding"))));
            this.txtService.isAllowNegative = false;
            this.txtService.isAllowSpecialChar = false;
            this.txtService.isNumbersOnly = false;
            this.txtService.isNumeric = false;
            this.txtService.isTouchable = false;
            this.txtService.Name = "txtService";
            this.txtService.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtService.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtService_KeyPress);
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
            // lblParty
            // 
            resources.ApplyResources(this.lblParty, "lblParty");
            this.errProvider.SetError(this.lblParty, resources.GetString("lblParty.Error"));
            this.errProvider.SetIconAlignment(this.lblParty, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblParty.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblParty, ((int)(resources.GetObject("lblParty.IconPadding"))));
            this.lblParty.Name = "lblParty";
            this.lblParty.RequiredField = false;
            // 
            // frmWarrantyHistory
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmWarrantyHistory";
            this.atPreviewClick += new atACC.CRM.UI.PreviewClickEventHandler(this.frmWarrantyHistory_atPreviewClick);
            this.atDesignClick += new atACC.CRM.UI.DesignClickEventHandler(this.frmWarrantyHistory_atDesignClick);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmWarrantyHistory_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmWarrantyHistory_Load);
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
        private atACCFramework.UserControls.atLabel lblServiceGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbServiceGroup;
        private atACCFramework.UserControls.atLabel lblService;
        private atACCFramework.UserControls.atLabel lblProductGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbProductGroup;
        private atACCFramework.UserControls.TextBoxExt txtService;
        private atACCFramework.UserControls.atLabel lblProduct;
        private atACCFramework.UserControls.TextBoxExt txtProduct;
        private atACCFramework.UserControls.atLabel lblBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.TextBoxExt txtParty;
        private atACCFramework.UserControls.atLabel lblParty;
        private atACCFramework.UserControls.atLabel lblSerialNo2;
        private atACCFramework.UserControls.atLabel lblSerialNo1;
        private atACCFramework.UserControls.TextBoxExt txtSerialNo2;
        private atACCFramework.UserControls.TextBoxExt txtSerialNo1;
        private atACCFramework.UserControls.atLabel lblWarrantyItemNote;
        private atACCFramework.UserControls.TextBoxExt txtWarrantyItemNote;
    }
}