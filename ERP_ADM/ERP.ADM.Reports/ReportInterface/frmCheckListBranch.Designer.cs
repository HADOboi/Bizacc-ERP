namespace atACC.ADM.Reports
{
    partial class frmCheckListBranch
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckListBranch));
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.txtCode = new atACCFramework.UserControls.TextBoxExt();
            this.cmbBtype = new atACCFramework.UserControls.ComboBoxExt();
            this.label2 = new atACCFramework.UserControls.atLabel();
            this.label1 = new atACCFramework.UserControls.atLabel();
            this.label3 = new atACCFramework.UserControls.atLabel();
            this.GrpBranchWise = new atACCFramework.UserControls.atGroupBox();
            this.GrpTypeWise = new atACCFramework.UserControls.atGroupBox();
            this.radBranchWise = new atACCFramework.UserControls.atRadioButton();
            this.radTypeWise = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.GrpBranchWise.SuspendLayout();
            this.GrpTypeWise.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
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
            this.pnlHeader2.Controls.Add(this.atLabel2);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtName, resources.GetString("txtName.Error"));
            this.txtName.Format = null;
            this.errProvider.SetIconAlignment(this.txtName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtName, ((int)(resources.GetObject("txtName.IconPadding"))));
            this.txtName.isAllowNegative = false;
            this.txtName.isAllowSpecialChar = false;
            this.txtName.isNumeric = false;
            this.txtName.isTouchable = false;
            this.txtName.Name = "txtName";
            this.txtName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // txtCode
            // 
            resources.ApplyResources(this.txtCode, "txtCode");
            this.txtCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtCode, resources.GetString("txtCode.Error"));
            this.txtCode.Format = null;
            this.errProvider.SetIconAlignment(this.txtCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtCode, ((int)(resources.GetObject("txtCode.IconPadding"))));
            this.txtCode.isAllowNegative = false;
            this.txtCode.isAllowSpecialChar = false;
            this.txtCode.isNumeric = false;
            this.txtCode.isTouchable = false;
            this.txtCode.Name = "txtCode";
            this.txtCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCode.TextChanged += new System.EventHandler(this.txtCode_TextChanged);
            // 
            // cmbBtype
            // 
            resources.ApplyResources(this.cmbBtype, "cmbBtype");
            this.cmbBtype.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBtype.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBtype.DropDownHeight = 300;
            this.cmbBtype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBtype, resources.GetString("cmbBtype.Error"));
            this.cmbBtype.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBtype, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBtype.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBtype, ((int)(resources.GetObject("cmbBtype.IconPadding"))));
            this.cmbBtype.Name = "cmbBtype";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.errProvider.SetError(this.label2, resources.GetString("label2.Error"));
            this.errProvider.SetIconAlignment(this.label2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label2, ((int)(resources.GetObject("label2.IconPadding"))));
            this.label2.Name = "label2";
            this.label2.RequiredField = false;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errProvider.SetError(this.label1, resources.GetString("label1.Error"));
            this.errProvider.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
            this.label1.RequiredField = false;
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.errProvider.SetError(this.label3, resources.GetString("label3.Error"));
            this.errProvider.SetIconAlignment(this.label3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label3, ((int)(resources.GetObject("label3.IconPadding"))));
            this.label3.Name = "label3";
            this.label3.RequiredField = false;
            // 
            // GrpBranchWise
            // 
            resources.ApplyResources(this.GrpBranchWise, "GrpBranchWise");
            this.GrpBranchWise.BackColor = System.Drawing.Color.Transparent;
            this.GrpBranchWise.Controls.Add(this.txtName);
            this.GrpBranchWise.Controls.Add(this.txtCode);
            this.GrpBranchWise.Controls.Add(this.label2);
            this.GrpBranchWise.Controls.Add(this.label1);
            this.errProvider.SetError(this.GrpBranchWise, resources.GetString("GrpBranchWise.Error"));
            this.GrpBranchWise.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.errProvider.SetIconAlignment(this.GrpBranchWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("GrpBranchWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.GrpBranchWise, ((int)(resources.GetObject("GrpBranchWise.IconPadding"))));
            this.GrpBranchWise.Name = "GrpBranchWise";
            this.GrpBranchWise.TabStop = false;
            // 
            // GrpTypeWise
            // 
            resources.ApplyResources(this.GrpTypeWise, "GrpTypeWise");
            this.GrpTypeWise.BackColor = System.Drawing.Color.Transparent;
            this.GrpTypeWise.Controls.Add(this.cmbBtype);
            this.GrpTypeWise.Controls.Add(this.label3);
            this.errProvider.SetError(this.GrpTypeWise, resources.GetString("GrpTypeWise.Error"));
            this.GrpTypeWise.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.errProvider.SetIconAlignment(this.GrpTypeWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("GrpTypeWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.GrpTypeWise, ((int)(resources.GetObject("GrpTypeWise.IconPadding"))));
            this.GrpTypeWise.Name = "GrpTypeWise";
            this.GrpTypeWise.TabStop = false;
            // 
            // radBranchWise
            // 
            resources.ApplyResources(this.radBranchWise, "radBranchWise");
            this.radBranchWise.Checked = true;
            this.errProvider.SetError(this.radBranchWise, resources.GetString("radBranchWise.Error"));
            this.errProvider.SetIconAlignment(this.radBranchWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radBranchWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radBranchWise, ((int)(resources.GetObject("radBranchWise.IconPadding"))));
            this.radBranchWise.Name = "radBranchWise";
            this.radBranchWise.TabStop = true;
            this.radBranchWise.UseVisualStyleBackColor = true;
            this.radBranchWise.CheckedChanged += new System.EventHandler(this.radBranchWise_CheckedChanged);
            // 
            // radTypeWise
            // 
            resources.ApplyResources(this.radTypeWise, "radTypeWise");
            this.errProvider.SetError(this.radTypeWise, resources.GetString("radTypeWise.Error"));
            this.errProvider.SetIconAlignment(this.radTypeWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radTypeWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radTypeWise, ((int)(resources.GetObject("radTypeWise.IconPadding"))));
            this.radTypeWise.Name = "radTypeWise";
            this.radTypeWise.UseVisualStyleBackColor = true;
            this.radTypeWise.CheckedChanged += new System.EventHandler(this.radTypeWise_CheckedChanged);
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.errProvider.SetError(this.rbtAll, resources.GetString("rbtAll.Error"));
            this.errProvider.SetIconAlignment(this.rbtAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAll, ((int)(resources.GetObject("rbtAll.IconPadding"))));
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.GrpBranchWise);
            this.pnlMain.Controls.Add(this.GrpTypeWise);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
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
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchBylist
            // 
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.rbtAll);
            this.pnlSearchBylist.Controls.Add(this.radTypeWise);
            this.pnlSearchBylist.Controls.Add(this.radBranchWise);
            this.pnlSearchBylist.Controls.Add(this.atLabel4);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            this.errProvider.SetError(this.pnlSearchBylist, resources.GetString("pnlSearchBylist.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBylist, ((int)(resources.GetObject("pnlSearchBylist.IconPadding"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.errProvider.SetError(this.atLabel4, resources.GetString("atLabel4.Error"));
            this.errProvider.SetIconAlignment(this.atLabel4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel4, ((int)(resources.GetObject("atLabel4.IconPadding"))));
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // btnSeperator4
            // 
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator4, resources.GetString("btnSeperator4.Error"));
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator4, ((int)(resources.GetObject("btnSeperator4.IconPadding"))));
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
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
            // frmCheckListBranch
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmCheckListBranch";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmCheckListBranch_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmCheckListBranch_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmCheckListBranch_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckListBranch_atHyperLinkClick);
            this.Activated += new System.EventHandler(this.frmCheckListBranch_Activated);
            this.Load += new System.EventHandler(this.frmCheckListBranch_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.GrpBranchWise.ResumeLayout(false);
            this.GrpBranchWise.PerformLayout();
            this.GrpTypeWise.ResumeLayout(false);
            this.GrpTypeWise.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.TextBoxExt txtCode;
        private atACCFramework.UserControls.ComboBoxExt cmbBtype;
        private atACCFramework.UserControls.atLabel label2;
        private atACCFramework.UserControls.atLabel label1;
        private atACCFramework.UserControls.atLabel label3;
        private atACCFramework.UserControls.atGroupBox GrpBranchWise;
        private atACCFramework.UserControls.atGroupBox GrpTypeWise;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton radTypeWise;
        private atACCFramework.UserControls.atRadioButton radBranchWise;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atLabel atLabel4;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;

    }
}