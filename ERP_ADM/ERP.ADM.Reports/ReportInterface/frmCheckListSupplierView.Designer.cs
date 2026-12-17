namespace atACC.ADM.Reports
{
    partial class frmCheckListSupplierView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckListSupplierView));
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.txtCode = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpGroupUnder = new atACCFramework.UserControls.atGroupBox();
            this.cmbParentGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblParentGroup = new atACCFramework.UserControls.atLabel();
            this.grpSupplierwise = new atACCFramework.UserControls.atGroupBox();
            this.radSupplierWise = new atACCFramework.UserControls.atRadioButton();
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
            this.grpSupplierwise.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchList.SuspendLayout();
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
            // txtName
            // 
            resources.ApplyResources(this.txtName, "txtName");
            this.txtName.BackColor = System.Drawing.SystemColors.Window;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Format = null;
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
            // txtCode
            // 
            resources.ApplyResources(this.txtCode, "txtCode");
            this.txtCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCode.Format = null;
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
            // atLabel6
            // 
            resources.ApplyResources(this.atLabel6, "atLabel6");
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // lblHead
            // 
            resources.ApplyResources(this.lblHead, "lblHead");
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpGroupUnder);
            this.pnlMain.Controls.Add(this.grpSupplierwise);
            this.pnlMain.Name = "pnlMain";
            // 
            // grpGroupUnder
            // 
            this.grpGroupUnder.BackColor = System.Drawing.Color.Transparent;
            this.grpGroupUnder.Controls.Add(this.cmbParentGroup);
            this.grpGroupUnder.Controls.Add(this.lblParentGroup);
            resources.ApplyResources(this.grpGroupUnder, "grpGroupUnder");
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
            this.cmbParentGroup.FormattingEnabled = true;
            this.cmbParentGroup.Name = "cmbParentGroup";
            // 
            // lblParentGroup
            // 
            resources.ApplyResources(this.lblParentGroup, "lblParentGroup");
            this.lblParentGroup.Name = "lblParentGroup";
            this.lblParentGroup.RequiredField = false;
            // 
            // grpSupplierwise
            // 
            this.grpSupplierwise.BackColor = System.Drawing.Color.Transparent;
            this.grpSupplierwise.Controls.Add(this.txtName);
            this.grpSupplierwise.Controls.Add(this.txtCode);
            this.grpSupplierwise.Controls.Add(this.atLabel1);
            this.grpSupplierwise.Controls.Add(this.atLabel6);
            resources.ApplyResources(this.grpSupplierwise, "grpSupplierwise");
            this.grpSupplierwise.Name = "grpSupplierwise";
            this.grpSupplierwise.TabStop = false;
            // 
            // radSupplierWise
            // 
            resources.ApplyResources(this.radSupplierWise, "radSupplierWise");
            this.radSupplierWise.Checked = true;
            this.radSupplierWise.Name = "radSupplierWise";
            this.radSupplierWise.TabStop = true;
            this.radSupplierWise.UseVisualStyleBackColor = true;
            this.radSupplierWise.CheckedChanged += new System.EventHandler(this.radSupplierWise_CheckedChanged);
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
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
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchList
            // 
            this.pnlSearchList.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchList.Controls.Add(this.rbtGroupUnder);
            this.pnlSearchList.Controls.Add(this.rbtAll);
            this.pnlSearchList.Controls.Add(this.radSupplierWise);
            this.pnlSearchList.Controls.Add(this.lblSearchBy);
            this.pnlSearchList.Controls.Add(this.btnSeperator4);
            resources.ApplyResources(this.pnlSearchList, "pnlSearchList");
            this.pnlSearchList.Name = "pnlSearchList";
            // 
            // rbtGroupUnder
            // 
            resources.ApplyResources(this.rbtGroupUnder, "rbtGroupUnder");
            this.rbtGroupUnder.Name = "rbtGroupUnder";
            this.rbtGroupUnder.UseVisualStyleBackColor = true;
            this.rbtGroupUnder.CheckedChanged += new System.EventHandler(this.rbtGroupUnder_CheckedChanged);
            // 
            // lblSearchBy
            // 
            resources.ApplyResources(this.lblSearchBy, "lblSearchBy");
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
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
            // frmCheckListSupplierView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmCheckListSupplierView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmCheckListSupplierView_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmCheckListSupplierView_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmCheckListSupplierView_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckListSupplierView_atHyperLinkClick);
            this.Activated += new System.EventHandler(this.frmCheckListSupplierView_Activated);
            this.Load += new System.EventHandler(this.frmCheckListSupplierView_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpGroupUnder.ResumeLayout(false);
            this.grpSupplierwise.ResumeLayout(false);
            this.grpSupplierwise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchList.ResumeLayout(false);
            this.pnlSearchList.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtCode;
        private atACCFramework.UserControls.atLabel atLabel6;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.atLabel lblHead;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atRadioButton radSupplierWise;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchList;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atRadioButton rbtGroupUnder;
        private atACCFramework.UserControls.atGroupBox grpSupplierwise;
        private atACCFramework.UserControls.atGroupBox grpGroupUnder;
        private atACCFramework.UserControls.ComboBoxExt cmbParentGroup;
        private atACCFramework.UserControls.atLabel lblParentGroup;
    }
}