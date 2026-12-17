namespace atACC.ANI.Reports
{
    partial class frmBudgetAnalysis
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBudgetAnalysis));
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.radDetailed = new atACCFramework.UserControls.atRadioButton();
            this.radSummarised = new atACCFramework.UserControls.atRadioButton();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.atGroupBox2 = new atACCFramework.UserControls.atGroupBox();
            this.lblAccountGroup = new atACCFramework.UserControls.atLabel();
            this.cmbAccountGroup = new atACCFramework.UserControls.ComboBoxExt();
            this.atGroupBox1 = new atACCFramework.UserControls.atGroupBox();
            this.cmbBudgetName = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.atPanel6 = new atACCFramework.UserControls.atPanel();
            this.btnSeperator1 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.atGroupBox2.SuspendLayout();
            this.atGroupBox1.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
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
            // radDetailed
            // 
            resources.ApplyResources(this.radDetailed, "radDetailed");
            this.errProvider.SetError(this.radDetailed, resources.GetString("radDetailed.Error"));
            this.errProvider.SetIconAlignment(this.radDetailed, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radDetailed.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radDetailed, ((int)(resources.GetObject("radDetailed.IconPadding"))));
            this.radDetailed.Name = "radDetailed";
            this.radDetailed.UseVisualStyleBackColor = true;
            // 
            // radSummarised
            // 
            resources.ApplyResources(this.radSummarised, "radSummarised");
            this.radSummarised.Checked = true;
            this.errProvider.SetError(this.radSummarised, resources.GetString("radSummarised.Error"));
            this.errProvider.SetIconAlignment(this.radSummarised, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radSummarised.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radSummarised, ((int)(resources.GetObject("radSummarised.IconPadding"))));
            this.radSummarised.Name = "radSummarised";
            this.radSummarised.TabStop = true;
            this.radSummarised.UseVisualStyleBackColor = true;
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.errProvider.SetError(this.lblReportFormat, resources.GetString("lblReportFormat.Error"));
            this.errProvider.SetIconAlignment(this.lblReportFormat, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblReportFormat.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblReportFormat, ((int)(resources.GetObject("lblReportFormat.IconPadding"))));
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.atGroupBox2);
            this.pnlMain.Controls.Add(this.atGroupBox1);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // atGroupBox2
            // 
            resources.ApplyResources(this.atGroupBox2, "atGroupBox2");
            this.atGroupBox2.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox2.Controls.Add(this.lblAccountGroup);
            this.atGroupBox2.Controls.Add(this.cmbAccountGroup);
            this.errProvider.SetError(this.atGroupBox2, resources.GetString("atGroupBox2.Error"));
            this.errProvider.SetIconAlignment(this.atGroupBox2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atGroupBox2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atGroupBox2, ((int)(resources.GetObject("atGroupBox2.IconPadding"))));
            this.atGroupBox2.Name = "atGroupBox2";
            this.atGroupBox2.TabStop = false;
            // 
            // lblAccountGroup
            // 
            resources.ApplyResources(this.lblAccountGroup, "lblAccountGroup");
            this.errProvider.SetError(this.lblAccountGroup, resources.GetString("lblAccountGroup.Error"));
            this.errProvider.SetIconAlignment(this.lblAccountGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblAccountGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblAccountGroup, ((int)(resources.GetObject("lblAccountGroup.IconPadding"))));
            this.lblAccountGroup.Name = "lblAccountGroup";
            this.lblAccountGroup.RequiredField = false;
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
            // atGroupBox1
            // 
            resources.ApplyResources(this.atGroupBox1, "atGroupBox1");
            this.atGroupBox1.BackColor = System.Drawing.Color.Transparent;
            this.atGroupBox1.Controls.Add(this.cmbBudgetName);
            this.atGroupBox1.Controls.Add(this.atLabel1);
            this.errProvider.SetError(this.atGroupBox1, resources.GetString("atGroupBox1.Error"));
            this.errProvider.SetIconAlignment(this.atGroupBox1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atGroupBox1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atGroupBox1, ((int)(resources.GetObject("atGroupBox1.IconPadding"))));
            this.atGroupBox1.Name = "atGroupBox1";
            this.atGroupBox1.TabStop = false;
            // 
            // cmbBudgetName
            // 
            resources.ApplyResources(this.cmbBudgetName, "cmbBudgetName");
            this.cmbBudgetName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBudgetName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBudgetName.DropDownHeight = 300;
            this.cmbBudgetName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbBudgetName, resources.GetString("cmbBudgetName.Error"));
            this.cmbBudgetName.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbBudgetName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbBudgetName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbBudgetName, ((int)(resources.GetObject("cmbBudgetName.IconPadding"))));
            this.cmbBudgetName.Name = "cmbBudgetName";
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
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.atPanel6);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // atPanel6
            // 
            resources.ApplyResources(this.atPanel6, "atPanel6");
            this.atPanel6.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel6.Controls.Add(this.radDetailed);
            this.atPanel6.Controls.Add(this.radSummarised);
            this.atPanel6.Controls.Add(this.lblReportFormat);
            this.atPanel6.Controls.Add(this.btnSeperator1);
            this.errProvider.SetError(this.atPanel6, resources.GetString("atPanel6.Error"));
            this.errProvider.SetIconAlignment(this.atPanel6, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel6.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel6, ((int)(resources.GetObject("atPanel6.IconPadding"))));
            this.atPanel6.Name = "atPanel6";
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
            // frmBudgetAnalysis
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmBudgetAnalysis";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmBudgetAnalysis_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmBudgetAnalysis_atDesignClick);
            this.Load += new System.EventHandler(this.frmBudgetAnalysis_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.atGroupBox2.ResumeLayout(false);
            this.atGroupBox2.PerformLayout();
            this.atGroupBox1.ResumeLayout(false);
            this.atGroupBox1.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.atPanel6.ResumeLayout(false);
            this.atPanel6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atRadioButton radDetailed;
        private atACCFramework.UserControls.atRadioButton radSummarised;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox atGroupBox2;
        private atACCFramework.UserControls.atGroupBox atGroupBox1;
        private atACCFramework.UserControls.ComboBoxExt cmbBudgetName;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atLabel lblAccountGroup;
        private atACCFramework.UserControls.ComboBoxExt cmbAccountGroup;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel atPanel6;
        private System.Windows.Forms.Button btnSeperator1;
        private System.Windows.Forms.Button btnSeperator0;
    }
}