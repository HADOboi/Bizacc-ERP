namespace atACC.ADM.Reports
{
    partial class frmCheckListCompanyDocuments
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckListCompanyDocuments));
            this.radDocumentTypeWise = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblCompanyDocumentGroup = new atACCFramework.UserControls.atLabel();
            this.cmbDocType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.radExpiryDays = new atACCFramework.UserControls.atRadioButton();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlExpiry = new atACCFramework.UserControls.atPanel();
            this.txtExpiryDays = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.pnlExpiry.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHead);
            // 
            // radDocumentTypeWise
            // 
            resources.ApplyResources(this.radDocumentTypeWise, "radDocumentTypeWise");
            this.radDocumentTypeWise.Checked = true;
            this.radDocumentTypeWise.Name = "radDocumentTypeWise";
            this.radDocumentTypeWise.TabStop = true;
            this.radDocumentTypeWise.UseVisualStyleBackColor = true;
            this.radDocumentTypeWise.CheckedChanged += new System.EventHandler(this.radCompanyDocumentWise_CheckedChanged);
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblCompanyDocumentGroup);
            this.pnlMain.Controls.Add(this.cmbDocType);
            this.pnlMain.Name = "pnlMain";
            // 
            // lblCompanyDocumentGroup
            // 
            this.lblCompanyDocumentGroup.Editable = false;
            this.lblCompanyDocumentGroup.Edited = false;
            resources.ApplyResources(this.lblCompanyDocumentGroup, "lblCompanyDocumentGroup");
            this.lblCompanyDocumentGroup.Name = "lblCompanyDocumentGroup";
            this.lblCompanyDocumentGroup.RequiredField = false;
            // 
            // cmbDocType
            // 
            resources.ApplyResources(this.cmbDocType, "cmbDocType");
            this.cmbDocType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDocType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDocType.DropDownHeight = 300;
            this.cmbDocType.FormattingEnabled = true;
            this.cmbDocType.Name = "cmbDocType";
            // 
            // lblHead
            // 
            resources.ApplyResources(this.lblHead, "lblHead");
            this.lblHead.Editable = false;
            this.lblHead.Edited = false;
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchBylist
            // 
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.radExpiryDays);
            this.pnlSearchBylist.Controls.Add(this.radDocumentTypeWise);
            this.pnlSearchBylist.Controls.Add(this.rbtAll);
            this.pnlSearchBylist.Controls.Add(this.atLabel2);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // radExpiryDays
            // 
            resources.ApplyResources(this.radExpiryDays, "radExpiryDays");
            this.radExpiryDays.Name = "radExpiryDays";
            this.radExpiryDays.UseVisualStyleBackColor = true;
            this.radExpiryDays.CheckedChanged += new System.EventHandler(this.radExpiryDays_CheckedChanged);
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Editable = false;
            this.atLabel2.Edited = false;
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlExpiry
            // 
            resources.ApplyResources(this.pnlExpiry, "pnlExpiry");
            this.pnlExpiry.BackColor = System.Drawing.SystemColors.Window;
            this.pnlExpiry.Controls.Add(this.txtExpiryDays);
            this.pnlExpiry.Controls.Add(this.atLabel6);
            this.pnlExpiry.Name = "pnlExpiry";
            // 
            // txtExpiryDays
            // 
            resources.ApplyResources(this.txtExpiryDays, "txtExpiryDays");
            this.txtExpiryDays.BackColor = System.Drawing.SystemColors.Window;
            this.txtExpiryDays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtExpiryDays.Format = null;
            this.txtExpiryDays.isAllowNegative = false;
            this.txtExpiryDays.isAllowSpecialChar = false;
            this.txtExpiryDays.isNumbersOnly = false;
            this.txtExpiryDays.isNumeric = false;
            this.txtExpiryDays.isReverseSign = false;
            this.txtExpiryDays.isTouchable = false;
            this.txtExpiryDays.Name = "txtExpiryDays";
            this.txtExpiryDays.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtExpiryDays.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel6
            // 
            resources.ApplyResources(this.atLabel6, "atLabel6");
            this.atLabel6.Editable = false;
            this.atLabel6.Edited = false;
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            // 
            // frmCheckListCompanyDocuments
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlExpiry);
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmCheckListCompanyDocuments";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmCheckListCompanyDocument_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmCheckListCompanyDocument_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmCheckListCompanyDocument_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckListCompanyDocument_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmCheckListCompanyDocument_Load);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlExpiry, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.pnlExpiry.ResumeLayout(false);
            this.pnlExpiry.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atRadioButton radDocumentTypeWise;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblHead;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atLabel atLabel2;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel lblCompanyDocumentGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbDocType;
        private atACCFramework.UserControls.atPanel pnlExpiry;
        private atACCFramework.UserControls.atRadioButton radExpiryDays;
        private atACCFramework.UserControls.TextBoxExt txtExpiryDays;
        private atACCFramework.UserControls.atLabel atLabel6;
    }
}