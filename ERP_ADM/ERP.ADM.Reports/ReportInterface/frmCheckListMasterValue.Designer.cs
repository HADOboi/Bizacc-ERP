namespace atACC.ADM.Reports
{
    partial class frmCheckListMasterValue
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckListMasterValue));
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.txtName = new atACCFramework.UserControls.TextBoxExt();
            this.rbtName = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtMasterType = new atACCFramework.UserControls.atRadioButton();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpMasterTypewise = new atACCFramework.UserControls.atGroupBox();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.cmbMasterType = new atACCFramework.UserControls.ComboBoxExt();
            this.grpNamewise = new atACCFramework.UserControls.atGroupBox();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchList = new atACCFramework.UserControls.atPanel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpMasterTypewise.SuspendLayout();
            this.grpNamewise.SuspendLayout();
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
            this.pnlHeader2.Controls.Add(this.lblHeading);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.errProvider.SetError(this.lblName, resources.GetString("lblName.Error"));
            this.errProvider.SetIconAlignment(this.lblName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblName, ((int)(resources.GetObject("lblName.IconPadding"))));
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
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
            // 
            // rbtName
            // 
            resources.ApplyResources(this.rbtName, "rbtName");
            this.rbtName.Checked = true;
            this.errProvider.SetError(this.rbtName, resources.GetString("rbtName.Error"));
            this.errProvider.SetIconAlignment(this.rbtName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtName, ((int)(resources.GetObject("rbtName.IconPadding"))));
            this.rbtName.Name = "rbtName";
            this.rbtName.TabStop = true;
            this.rbtName.UseVisualStyleBackColor = true;
            this.rbtName.CheckedChanged += new System.EventHandler(this.rbtName_CheckedChanged);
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
            // rbtMasterType
            // 
            resources.ApplyResources(this.rbtMasterType, "rbtMasterType");
            this.errProvider.SetError(this.rbtMasterType, resources.GetString("rbtMasterType.Error"));
            this.errProvider.SetIconAlignment(this.rbtMasterType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtMasterType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtMasterType, ((int)(resources.GetObject("rbtMasterType.IconPadding"))));
            this.rbtMasterType.Name = "rbtMasterType";
            this.rbtMasterType.UseVisualStyleBackColor = true;
            this.rbtMasterType.CheckedChanged += new System.EventHandler(this.rbtMasterType_CheckedChanged);
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpMasterTypewise);
            this.pnlMain.Controls.Add(this.grpNamewise);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpMasterTypewise
            // 
            resources.ApplyResources(this.grpMasterTypewise, "grpMasterTypewise");
            this.grpMasterTypewise.BackColor = System.Drawing.Color.Transparent;
            this.grpMasterTypewise.Controls.Add(this.atLabel1);
            this.grpMasterTypewise.Controls.Add(this.cmbMasterType);
            this.errProvider.SetError(this.grpMasterTypewise, resources.GetString("grpMasterTypewise.Error"));
            this.errProvider.SetIconAlignment(this.grpMasterTypewise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpMasterTypewise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpMasterTypewise, ((int)(resources.GetObject("grpMasterTypewise.IconPadding"))));
            this.grpMasterTypewise.Name = "grpMasterTypewise";
            this.grpMasterTypewise.TabStop = false;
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
            // cmbMasterType
            // 
            resources.ApplyResources(this.cmbMasterType, "cmbMasterType");
            this.cmbMasterType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbMasterType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbMasterType.DropDownHeight = 300;
            this.cmbMasterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbMasterType, resources.GetString("cmbMasterType.Error"));
            this.cmbMasterType.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbMasterType, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbMasterType.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbMasterType, ((int)(resources.GetObject("cmbMasterType.IconPadding"))));
            this.cmbMasterType.Name = "cmbMasterType";
            // 
            // grpNamewise
            // 
            resources.ApplyResources(this.grpNamewise, "grpNamewise");
            this.grpNamewise.BackColor = System.Drawing.Color.Transparent;
            this.grpNamewise.Controls.Add(this.txtName);
            this.grpNamewise.Controls.Add(this.lblName);
            this.errProvider.SetError(this.grpNamewise, resources.GetString("grpNamewise.Error"));
            this.errProvider.SetIconAlignment(this.grpNamewise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpNamewise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpNamewise, ((int)(resources.GetObject("grpNamewise.IconPadding"))));
            this.grpNamewise.Name = "grpNamewise";
            this.grpNamewise.TabStop = false;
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
            this.pnlSearchList.Controls.Add(this.rbtMasterType);
            this.pnlSearchList.Controls.Add(this.rbtAll);
            this.pnlSearchList.Controls.Add(this.lblSearchBy);
            this.pnlSearchList.Controls.Add(this.rbtName);
            this.pnlSearchList.Controls.Add(this.btnSeperator4);
            this.errProvider.SetError(this.pnlSearchList, resources.GetString("pnlSearchList.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchList, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchList.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchList, ((int)(resources.GetObject("pnlSearchList.IconPadding"))));
            this.pnlSearchList.Name = "pnlSearchList";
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
            // frmCheckListMasterValue
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmCheckListMasterValue";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmCheckListAnalysisCode_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmCheckListMasterValue_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmCheckListMasterValue_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckListMasterValue_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmCheckListMasterValue_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpMasterTypewise.ResumeLayout(false);
            this.grpMasterTypewise.PerformLayout();
            this.grpNamewise.ResumeLayout(false);
            this.grpNamewise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchList.ResumeLayout(false);
            this.pnlSearchList.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.TextBoxExt txtName;
        private atACCFramework.UserControls.atRadioButton rbtName;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atRadioButton rbtMasterType;
        private atACCFramework.UserControls.atGroupBox grpMasterTypewise;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.ComboBoxExt cmbMasterType;
        private atACCFramework.UserControls.atGroupBox grpNamewise;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchList;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;

    }
}