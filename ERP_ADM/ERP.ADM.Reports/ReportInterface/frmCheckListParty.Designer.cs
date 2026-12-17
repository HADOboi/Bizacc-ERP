namespace atACC.ADM.Reports
{
    partial class frmCheckListParty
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckListParty));
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCode = new atACCFramework.UserControls.TextBoxExt();
            this.label5 = new System.Windows.Forms.Label();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpGroupUnder = new atACCFramework.UserControls.atGroupBox();
            this.cmbParentGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblParentGroup = new atACCFramework.UserControls.atLabel();
            this.grpPartyWise = new atACCFramework.UserControls.atGroupBox();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.rbtPartyWise = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchList = new atACCFramework.UserControls.atPanel();
            this.rbtGroupUnder = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpGroupUnder.SuspendLayout();
            this.grpPartyWise.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchList.SuspendLayout();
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
            this.pnlHeader2.Controls.Add(this.atLabel1);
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
            this.txtName.isNumbersOnly = false;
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
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.errProvider.SetError(this.label1, resources.GetString("label1.Error"));
            this.errProvider.SetIconAlignment(this.label1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label1, ((int)(resources.GetObject("label1.IconPadding"))));
            this.label1.Name = "label1";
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
            this.txtCode.isNumbersOnly = false;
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
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.errProvider.SetError(this.label5, resources.GetString("label5.Error"));
            this.errProvider.SetIconAlignment(this.label5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("label5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.label5, ((int)(resources.GetObject("label5.IconPadding"))));
            this.label5.Name = "label5";
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpGroupUnder);
            this.pnlMain.Controls.Add(this.grpPartyWise);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpGroupUnder
            // 
            resources.ApplyResources(this.grpGroupUnder, "grpGroupUnder");
            this.grpGroupUnder.BackColor = System.Drawing.Color.Transparent;
            this.grpGroupUnder.Controls.Add(this.cmbParentGroup);
            this.grpGroupUnder.Controls.Add(this.lblParentGroup);
            this.errProvider.SetError(this.grpGroupUnder, resources.GetString("grpGroupUnder.Error"));
            this.errProvider.SetIconAlignment(this.grpGroupUnder, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpGroupUnder.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpGroupUnder, ((int)(resources.GetObject("grpGroupUnder.IconPadding"))));
            this.grpGroupUnder.Name = "grpGroupUnder";
            this.grpGroupUnder.TabStop = false;
            // 
            // cmbParentGroup
            // 
            resources.ApplyResources(this.cmbParentGroup, "cmbParentGroup");
            this.cmbParentGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbParentGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbParentGroup.DropDownHeight = 300;
            this.cmbParentGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbParentGroup, resources.GetString("cmbParentGroup.Error"));
            this.cmbParentGroup.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbParentGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbParentGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbParentGroup, ((int)(resources.GetObject("cmbParentGroup.IconPadding"))));
            this.cmbParentGroup.Name = "cmbParentGroup";
            // 
            // lblParentGroup
            // 
            resources.ApplyResources(this.lblParentGroup, "lblParentGroup");
            this.errProvider.SetError(this.lblParentGroup, resources.GetString("lblParentGroup.Error"));
            this.errProvider.SetIconAlignment(this.lblParentGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblParentGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblParentGroup, ((int)(resources.GetObject("lblParentGroup.IconPadding"))));
            this.lblParentGroup.Name = "lblParentGroup";
            this.lblParentGroup.RequiredField = false;
            // 
            // grpPartyWise
            // 
            resources.ApplyResources(this.grpPartyWise, "grpPartyWise");
            this.grpPartyWise.BackColor = System.Drawing.Color.Transparent;
            this.grpPartyWise.Controls.Add(this.txtName);
            this.grpPartyWise.Controls.Add(this.txtCode);
            this.grpPartyWise.Controls.Add(this.label5);
            this.grpPartyWise.Controls.Add(this.label1);
            this.errProvider.SetError(this.grpPartyWise, resources.GetString("grpPartyWise.Error"));
            this.errProvider.SetIconAlignment(this.grpPartyWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpPartyWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpPartyWise, ((int)(resources.GetObject("grpPartyWise.IconPadding"))));
            this.grpPartyWise.Name = "grpPartyWise";
            this.grpPartyWise.TabStop = false;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errProvider.SetError(this.atLabel1, resources.GetString("atLabel1.Error"));
            this.errProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel1, ((int)(resources.GetObject("atLabel1.IconPadding"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // rbtPartyWise
            // 
            resources.ApplyResources(this.rbtPartyWise, "rbtPartyWise");
            this.rbtPartyWise.Checked = true;
            this.errProvider.SetError(this.rbtPartyWise, resources.GetString("rbtPartyWise.Error"));
            this.errProvider.SetIconAlignment(this.rbtPartyWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtPartyWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtPartyWise, ((int)(resources.GetObject("rbtPartyWise.IconPadding"))));
            this.rbtPartyWise.Name = "rbtPartyWise";
            this.rbtPartyWise.TabStop = true;
            this.rbtPartyWise.UseVisualStyleBackColor = true;
            this.rbtPartyWise.CheckedChanged += new System.EventHandler(this.rbtPartyWise_CheckedChanged);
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
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchList);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchList
            // 
            resources.ApplyResources(this.pnlSearchList, "pnlSearchList");
            this.pnlSearchList.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchList.Controls.Add(this.rbtGroupUnder);
            this.pnlSearchList.Controls.Add(this.rbtPartyWise);
            this.pnlSearchList.Controls.Add(this.rbtAll);
            this.pnlSearchList.Controls.Add(this.lblSearchBy);
            this.pnlSearchList.Controls.Add(this.btnSeperator4);
            this.errProvider.SetError(this.pnlSearchList, resources.GetString("pnlSearchList.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchList, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchList.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchList, ((int)(resources.GetObject("pnlSearchList.IconPadding"))));
            this.pnlSearchList.Name = "pnlSearchList";
            // 
            // rbtGroupUnder
            // 
            resources.ApplyResources(this.rbtGroupUnder, "rbtGroupUnder");
            this.errProvider.SetError(this.rbtGroupUnder, resources.GetString("rbtGroupUnder.Error"));
            this.errProvider.SetIconAlignment(this.rbtGroupUnder, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtGroupUnder.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtGroupUnder, ((int)(resources.GetObject("rbtGroupUnder.IconPadding"))));
            this.rbtGroupUnder.Name = "rbtGroupUnder";
            this.rbtGroupUnder.UseVisualStyleBackColor = true;
            this.rbtGroupUnder.CheckedChanged += new System.EventHandler(this.rbtGroupUnder_CheckedChanged);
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
            // frmCheckListParty
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmCheckListParty";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmCheckListParty_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmCheckListParty_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmCheckListParty_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckListParty_atHyperLinkClick);
            this.Activated += new System.EventHandler(this.frmCheckListParty_Activated);
            this.Load += new System.EventHandler(this.frmCheckListParty_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpGroupUnder.ResumeLayout(false);
            this.grpPartyWise.ResumeLayout(false);
            this.grpPartyWise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchList.ResumeLayout(false);
            this.pnlSearchList.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.TextBoxExt txtName;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.TextBoxExt txtCode;
        private System.Windows.Forms.Label label5;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atRadioButton rbtPartyWise;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchList;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atRadioButton rbtGroupUnder;
        private atACCFramework.UserControls.atGroupBox grpGroupUnder;
        private atACCFramework.UserControls.ComboBoxExt cmbParentGroup;
        private atACCFramework.UserControls.atLabel lblParentGroup;
        private atACCFramework.UserControls.atGroupBox grpPartyWise;
    }
}