namespace atACC.ADM.Reports
{
    partial class frmCheckListService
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCheckListService));
            this.rbtServiceWise = new atACCFramework.UserControls.atRadioButton();
            this.rbtGroupWise = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.GrpServiceWise = new atACCFramework.UserControls.atGroupBox();
            this.txtServiceName = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.GrpGroupWise = new atACCFramework.UserControls.atGroupBox();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.cmbServiceGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchList = new atACCFramework.UserControls.atPanel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.GrpServiceWise.SuspendLayout();
            this.GrpGroupWise.SuspendLayout();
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
            this.rbtServiceWise.CheckedChanged += new System.EventHandler(this.rbtServiceWise_CheckedChanged);
            // 
            // rbtGroupWise
            // 
            resources.ApplyResources(this.rbtGroupWise, "rbtGroupWise");
            this.errProvider.SetError(this.rbtGroupWise, resources.GetString("rbtGroupWise.Error"));
            this.errProvider.SetIconAlignment(this.rbtGroupWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtGroupWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtGroupWise, ((int)(resources.GetObject("rbtGroupWise.IconPadding"))));
            this.rbtGroupWise.Name = "rbtGroupWise";
            this.rbtGroupWise.UseVisualStyleBackColor = true;
            this.rbtGroupWise.CheckedChanged += new System.EventHandler(this.rbtGroupWise_CheckedChanged);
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
            this.pnlMain.Controls.Add(this.GrpServiceWise);
            this.pnlMain.Controls.Add(this.GrpGroupWise);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // GrpServiceWise
            // 
            resources.ApplyResources(this.GrpServiceWise, "GrpServiceWise");
            this.GrpServiceWise.BackColor = System.Drawing.Color.Transparent;
            this.GrpServiceWise.Controls.Add(this.txtServiceName);
            this.GrpServiceWise.Controls.Add(this.atLabel2);
            this.errProvider.SetError(this.GrpServiceWise, resources.GetString("GrpServiceWise.Error"));
            this.GrpServiceWise.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.errProvider.SetIconAlignment(this.GrpServiceWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("GrpServiceWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.GrpServiceWise, ((int)(resources.GetObject("GrpServiceWise.IconPadding"))));
            this.GrpServiceWise.Name = "GrpServiceWise";
            this.GrpServiceWise.TabStop = false;
            // 
            // txtServiceName
            // 
            resources.ApplyResources(this.txtServiceName, "txtServiceName");
            this.txtServiceName.BackColor = System.Drawing.SystemColors.Window;
            this.txtServiceName.BorderStyle = System.Windows.Forms.BorderStyle.None;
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
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.errProvider.SetError(this.atLabel2, resources.GetString("atLabel2.Error"));
            this.errProvider.SetIconAlignment(this.atLabel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel2, ((int)(resources.GetObject("atLabel2.IconPadding"))));
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // GrpGroupWise
            // 
            resources.ApplyResources(this.GrpGroupWise, "GrpGroupWise");
            this.GrpGroupWise.BackColor = System.Drawing.Color.Transparent;
            this.GrpGroupWise.Controls.Add(this.atLabel3);
            this.GrpGroupWise.Controls.Add(this.cmbServiceGroup);
            this.errProvider.SetError(this.GrpGroupWise, resources.GetString("GrpGroupWise.Error"));
            this.GrpGroupWise.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.errProvider.SetIconAlignment(this.GrpGroupWise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("GrpGroupWise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.GrpGroupWise, ((int)(resources.GetObject("GrpGroupWise.IconPadding"))));
            this.GrpGroupWise.Name = "GrpGroupWise";
            this.GrpGroupWise.TabStop = false;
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
            this.pnlSearchList.Controls.Add(this.rbtGroupWise);
            this.pnlSearchList.Controls.Add(this.rbtAll);
            this.pnlSearchList.Controls.Add(this.rbtServiceWise);
            this.pnlSearchList.Controls.Add(this.lblSearchBy);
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
            // frmCheckListService
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmCheckListService";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmCheckListService_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmCheckListService_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmCheckListService_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckListService_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmCheckListService_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.GrpServiceWise.ResumeLayout(false);
            this.GrpServiceWise.PerformLayout();
            this.GrpGroupWise.ResumeLayout(false);
            this.GrpGroupWise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchList.ResumeLayout(false);
            this.pnlSearchList.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atRadioButton rbtServiceWise;
        private atACCFramework.UserControls.atRadioButton rbtGroupWise;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox GrpServiceWise;
        private atACCFramework.UserControls.TextBoxExt txtServiceName;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atGroupBox GrpGroupWise;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.ComboBoxExt cmbServiceGroup;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchList;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
    }
}