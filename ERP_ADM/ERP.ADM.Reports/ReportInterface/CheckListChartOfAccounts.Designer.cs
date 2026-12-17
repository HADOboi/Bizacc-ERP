namespace atACC.ADM.Reports

{
    partial class CheckListChartOfAccounts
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CheckListChartOfAccounts));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtGroup = new atACCFramework.UserControls.atRadioButton();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpGroup = new atACCFramework.UserControls.atGroupBox();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.cmbAccountGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpGroup.SuspendLayout();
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
            // rbtGroup
            // 
            resources.ApplyResources(this.rbtGroup, "rbtGroup");
            this.rbtGroup.Checked = true;
            this.errProvider.SetError(this.rbtGroup, resources.GetString("rbtGroup.Error"));
            this.errProvider.SetIconAlignment(this.rbtGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtGroup, ((int)(resources.GetObject("rbtGroup.IconPadding"))));
            this.rbtGroup.Name = "rbtGroup";
            this.rbtGroup.TabStop = true;
            this.rbtGroup.UseVisualStyleBackColor = true;
            this.rbtGroup.CheckedChanged += new System.EventHandler(this.rbtGroup_CheckedChanged);
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpGroup);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpGroup
            // 
            resources.ApplyResources(this.grpGroup, "grpGroup");
            this.grpGroup.BackColor = System.Drawing.Color.Transparent;
            this.grpGroup.Controls.Add(this.lblName);
            this.grpGroup.Controls.Add(this.cmbAccountGroup);
            this.errProvider.SetError(this.grpGroup, resources.GetString("grpGroup.Error"));
            this.grpGroup.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.errProvider.SetIconAlignment(this.grpGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpGroup, ((int)(resources.GetObject("grpGroup.IconPadding"))));
            this.grpGroup.Name = "grpGroup";
            this.grpGroup.TabStop = false;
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
            // cmbAccountGroup
            // 
            resources.ApplyResources(this.cmbAccountGroup, "cmbAccountGroup");
            this.cmbAccountGroup.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbAccountGroup.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbAccountGroup.DropDownHeight = 300;
            this.cmbAccountGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbAccountGroup, resources.GetString("cmbAccountGroup.Error"));
            this.cmbAccountGroup.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbAccountGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbAccountGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbAccountGroup, ((int)(resources.GetObject("cmbAccountGroup.IconPadding"))));
            this.cmbAccountGroup.Name = "cmbAccountGroup";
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
            this.pnlSearchBylist.Controls.Add(this.atLabel1);
            this.pnlSearchBylist.Controls.Add(this.rbtGroup);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            this.errProvider.SetError(this.pnlSearchBylist, resources.GetString("pnlSearchBylist.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBylist, ((int)(resources.GetObject("pnlSearchBylist.IconPadding"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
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
            // CheckListChartOfAccounts
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "CheckListChartOfAccounts";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.CheckListChartOfAccounts_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.CheckListChartOfAccounts_atDesignClick);
            this.Load += new System.EventHandler(this.CheckListChartOfAccounts_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpGroup.ResumeLayout(false);
            this.grpGroup.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtGroup;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpGroup;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.ComboBoxExt cmbAccountGroup;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
    }
}