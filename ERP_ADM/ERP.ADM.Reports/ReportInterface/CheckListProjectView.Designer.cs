namespace atACC.ADM.Reports
{
    partial class CheckListProjectView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CheckListProjectView));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.grpProjectwise = new atACCFramework.UserControls.atGroupBox();
            this.lblGroupName = new atACCFramework.UserControls.atLabel();
            this.cmbProjects = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.rbtProjectStatus = new atACCFramework.UserControls.atRadioButton();
            this.tbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtProjectwise = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlCommon = new atACCFramework.UserControls.atPanel();
            this.grpStatus = new atACCFramework.UserControls.atGroupBox();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.cmbStatus = new atACCFramework.UserControls.ComboBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.grpProjectwise.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.pnlCommon.SuspendLayout();
            this.grpStatus.SuspendLayout();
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
            // grpProjectwise
            // 
            resources.ApplyResources(this.grpProjectwise, "grpProjectwise");
            this.grpProjectwise.BackColor = System.Drawing.Color.Transparent;
            this.grpProjectwise.Controls.Add(this.lblGroupName);
            this.grpProjectwise.Controls.Add(this.cmbProjects);
            this.errProvider.SetError(this.grpProjectwise, resources.GetString("grpProjectwise.Error"));
            this.errProvider.SetIconAlignment(this.grpProjectwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpProjectwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpProjectwise, ((int)(resources.GetObject("grpProjectwise.IconPadding"))));
            this.grpProjectwise.Name = "grpProjectwise";
            this.grpProjectwise.TabStop = false;
            // 
            // lblGroupName
            // 
            resources.ApplyResources(this.lblGroupName, "lblGroupName");
            this.errProvider.SetError(this.lblGroupName, resources.GetString("lblGroupName.Error"));
            this.errProvider.SetIconAlignment(this.lblGroupName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblGroupName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblGroupName, ((int)(resources.GetObject("lblGroupName.IconPadding"))));
            this.lblGroupName.Name = "lblGroupName";
            this.lblGroupName.RequiredField = false;
            // 
            // cmbProjects
            // 
            resources.ApplyResources(this.cmbProjects, "cmbProjects");
            this.cmbProjects.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProjects.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProjects.DropDownHeight = 300;
            this.cmbProjects.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbProjects, resources.GetString("cmbProjects.Error"));
            this.cmbProjects.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbProjects, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbProjects.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbProjects, ((int)(resources.GetObject("cmbProjects.IconPadding"))));
            this.cmbProjects.Name = "cmbProjects";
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
            this.pnlSearchBylist.Controls.Add(this.rbtProjectStatus);
            this.pnlSearchBylist.Controls.Add(this.tbtAll);
            this.pnlSearchBylist.Controls.Add(this.rbtProjectwise);
            this.pnlSearchBylist.Controls.Add(this.lblSearchBy);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            this.errProvider.SetError(this.pnlSearchBylist, resources.GetString("pnlSearchBylist.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBylist, ((int)(resources.GetObject("pnlSearchBylist.IconPadding"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // rbtProjectStatus
            // 
            resources.ApplyResources(this.rbtProjectStatus, "rbtProjectStatus");
            this.errProvider.SetError(this.rbtProjectStatus, resources.GetString("rbtProjectStatus.Error"));
            this.errProvider.SetIconAlignment(this.rbtProjectStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtProjectStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtProjectStatus, ((int)(resources.GetObject("rbtProjectStatus.IconPadding"))));
            this.rbtProjectStatus.Name = "rbtProjectStatus";
            this.rbtProjectStatus.UseVisualStyleBackColor = true;
            this.rbtProjectStatus.CheckedChanged += new System.EventHandler(this.rbtProjectStatus_CheckedChanged);
            // 
            // tbtAll
            // 
            resources.ApplyResources(this.tbtAll, "tbtAll");
            this.tbtAll.Checked = true;
            this.errProvider.SetError(this.tbtAll, resources.GetString("tbtAll.Error"));
            this.errProvider.SetIconAlignment(this.tbtAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("tbtAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.tbtAll, ((int)(resources.GetObject("tbtAll.IconPadding"))));
            this.tbtAll.Name = "tbtAll";
            this.tbtAll.TabStop = true;
            this.tbtAll.UseVisualStyleBackColor = true;
            this.tbtAll.CheckedChanged += new System.EventHandler(this.tbtAll_CheckedChanged);
            // 
            // rbtProjectwise
            // 
            resources.ApplyResources(this.rbtProjectwise, "rbtProjectwise");
            this.errProvider.SetError(this.rbtProjectwise, resources.GetString("rbtProjectwise.Error"));
            this.errProvider.SetIconAlignment(this.rbtProjectwise, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtProjectwise.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtProjectwise, ((int)(resources.GetObject("rbtProjectwise.IconPadding"))));
            this.rbtProjectwise.Name = "rbtProjectwise";
            this.rbtProjectwise.UseVisualStyleBackColor = true;
            this.rbtProjectwise.CheckedChanged += new System.EventHandler(this.rbtProjectwise_CheckedChanged);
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
            // pnlCommon
            // 
            resources.ApplyResources(this.pnlCommon, "pnlCommon");
            this.pnlCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon.Controls.Add(this.grpStatus);
            this.pnlCommon.Controls.Add(this.grpProjectwise);
            this.errProvider.SetError(this.pnlCommon, resources.GetString("pnlCommon.Error"));
            this.errProvider.SetIconAlignment(this.pnlCommon, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlCommon.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlCommon, ((int)(resources.GetObject("pnlCommon.IconPadding"))));
            this.pnlCommon.Name = "pnlCommon";
            // 
            // grpStatus
            // 
            resources.ApplyResources(this.grpStatus, "grpStatus");
            this.grpStatus.BackColor = System.Drawing.Color.Transparent;
            this.grpStatus.Controls.Add(this.atLabel1);
            this.grpStatus.Controls.Add(this.cmbStatus);
            this.errProvider.SetError(this.grpStatus, resources.GetString("grpStatus.Error"));
            this.errProvider.SetIconAlignment(this.grpStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpStatus, ((int)(resources.GetObject("grpStatus.IconPadding"))));
            this.grpStatus.Name = "grpStatus";
            this.grpStatus.TabStop = false;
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
            // cmbStatus
            // 
            resources.ApplyResources(this.cmbStatus, "cmbStatus");
            this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbStatus.DropDownHeight = 300;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbStatus, resources.GetString("cmbStatus.Error"));
            this.cmbStatus.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbStatus, ((int)(resources.GetObject("cmbStatus.IconPadding"))));
            this.cmbStatus.Name = "cmbStatus";
            // 
            // CheckListProjectView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCommon);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "CheckListProjectView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.CheckListProjectView_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.CheckListProjectView_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.CheckListProjectView_atValidate);
            this.Load += new System.EventHandler(this.CheckListProjectView_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlCommon, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.grpProjectwise.ResumeLayout(false);
            this.grpProjectwise.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.pnlCommon.ResumeLayout(false);
            this.grpStatus.ResumeLayout(false);
            this.grpStatus.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atGroupBox grpProjectwise;
        private atACCFramework.UserControls.atLabel lblGroupName;
        private atACCFramework.UserControls.ComboBoxExt cmbProjects;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atRadioButton rbtProjectStatus;
        private atACCFramework.UserControls.atRadioButton tbtAll;
        private atACCFramework.UserControls.atRadioButton rbtProjectwise;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlCommon;
        private atACCFramework.UserControls.atGroupBox grpStatus;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.ComboBoxExt cmbStatus;
    }
}