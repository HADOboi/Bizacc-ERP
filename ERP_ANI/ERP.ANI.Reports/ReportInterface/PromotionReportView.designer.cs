namespace atACC.ANI.Reports
{
    partial class PromotionReportView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PromotionReportView));
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.rbtPromotionWise = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtProductWise = new atACCFramework.UserControls.atRadioButton();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.lblPromotion = new atACCFramework.UserControls.atLabel();
            this.grpProductWise = new atACCFramework.UserControls.atGroupBox();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.grpPromotionwise = new atACCFramework.UserControls.atGroupBox();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.grpBranchwise = new atACCFramework.UserControls.atGroupBox();
            this.lblBranchName = new atACCFramework.UserControls.atLabel();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbPromotion = new atACCFramework.UserControls.ComboBoxExt();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.grpProductWise.SuspendLayout();
            this.grpPromotionwise.SuspendLayout();
            this.grpBranchwise.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.rbtPromotionWise);
            this.pnlOptionalBar.Controls.Add(this.rbtAll);
            this.pnlOptionalBar.Controls.Add(this.rbtProductWise);
            this.pnlOptionalBar.Controls.Add(this.button1);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator2);
            this.pnlOptionalBar.Controls.Add(this.lblReportFormat);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // rbtPromotionWise
            // 
            resources.ApplyResources(this.rbtPromotionWise, "rbtPromotionWise");
            this.rbtPromotionWise.Name = "rbtPromotionWise";
            this.rbtPromotionWise.UseVisualStyleBackColor = true;
            this.rbtPromotionWise.CheckedChanged += new System.EventHandler(this.rbtMobileNumberWise_CheckedChanged);
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // rbtProductWise
            // 
            resources.ApplyResources(this.rbtProductWise, "rbtProductWise");
            this.rbtProductWise.Checked = true;
            this.rbtProductWise.Name = "rbtProductWise";
            this.rbtProductWise.TabStop = true;
            this.rbtProductWise.UseVisualStyleBackColor = true;
            this.rbtProductWise.CheckedChanged += new System.EventHandler(this.rbtPartyWise_CheckedChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.button1, "button1");
            this.button1.Name = "button1";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblReportFormat
            // 
            resources.ApplyResources(this.lblReportFormat, "lblReportFormat");
            this.lblReportFormat.Editable = false;
            this.lblReportFormat.Edited = false;
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // lblPromotion
            // 
            resources.ApplyResources(this.lblPromotion, "lblPromotion");
            this.lblPromotion.Editable = false;
            this.lblPromotion.Edited = false;
            this.lblPromotion.Name = "lblPromotion";
            this.lblPromotion.RequiredField = false;
            // 
            // grpProductWise
            // 
            this.grpProductWise.BackColor = System.Drawing.Color.Transparent;
            this.grpProductWise.Controls.Add(this.txtProductName);
            this.grpProductWise.Controls.Add(this.lblProductName);
            resources.ApplyResources(this.grpProductWise, "grpProductWise");
            this.grpProductWise.Name = "grpProductWise";
            this.grpProductWise.TabStop = false;
            // 
            // txtProductName
            // 
            resources.ApplyResources(this.txtProductName, "txtProductName");
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProductName.Format = null;
            this.txtProductName.isAllowNegative = false;
            this.txtProductName.isAllowSpecialChar = false;
            this.txtProductName.isNumbersOnly = false;
            this.txtProductName.isNumeric = false;
            this.txtProductName.isReverseSign = false;
            this.txtProductName.isTouchable = false;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductName_KeyPress);
            // 
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.lblProductName.Editable = false;
            this.lblProductName.Edited = false;
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // grpPromotionwise
            // 
            this.grpPromotionwise.BackColor = System.Drawing.Color.Transparent;
            this.grpPromotionwise.Controls.Add(this.cmbPromotion);
            this.grpPromotionwise.Controls.Add(this.lblPromotion);
            resources.ApplyResources(this.grpPromotionwise, "grpPromotionwise");
            this.grpPromotionwise.Name = "grpPromotionwise";
            this.grpPromotionwise.TabStop = false;
            // 
            // ucrDatePicker
            // 
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 0);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 997);
            // 
            // grpBranchwise
            // 
            this.grpBranchwise.BackColor = System.Drawing.Color.Transparent;
            this.grpBranchwise.Controls.Add(this.lblBranchName);
            this.grpBranchwise.Controls.Add(this.cmbBranch);
            resources.ApplyResources(this.grpBranchwise, "grpBranchwise");
            this.grpBranchwise.Name = "grpBranchwise";
            this.grpBranchwise.TabStop = false;
            // 
            // lblBranchName
            // 
            resources.ApplyResources(this.lblBranchName, "lblBranchName");
            this.lblBranchName.Editable = false;
            this.lblBranchName.Edited = false;
            this.lblBranchName.Name = "lblBranchName";
            this.lblBranchName.RequiredField = false;
            // 
            // cmbBranch
            // 
            this.cmbBranch.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbBranch.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbBranch.DropDownHeight = 300;
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbBranch, "cmbBranch");
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Name = "cmbBranch";
            // 
            // cmbPromotion
            // 
            resources.ApplyResources(this.cmbPromotion, "cmbPromotion");
            this.cmbPromotion.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPromotion.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPromotion.DropDownHeight = 300;
            this.cmbPromotion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPromotion.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbPromotion, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbPromotion.IconAlignment"))));
            this.cmbPromotion.Name = "cmbPromotion";
            // 
            // PromotionReportView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.grpBranchwise);
            this.Controls.Add(this.ucrDatePicker);
            this.Controls.Add(this.grpPromotionwise);
            this.Controls.Add(this.grpProductWise);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "PromotionReportView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.PromotionReportView_atPreviewClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.PromotionReportView_atValidate);
            this.Load += new System.EventHandler(this.PromotionReportView_Load);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.grpProductWise, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.grpPromotionwise, 0);
            this.Controls.SetChildIndex(this.ucrDatePicker, 0);
            this.Controls.SetChildIndex(this.grpBranchwise, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlOptionalBar.PerformLayout();
            this.grpProductWise.ResumeLayout(false);
            this.grpProductWise.PerformLayout();
            this.grpPromotionwise.ResumeLayout(false);
            this.grpPromotionwise.PerformLayout();
            this.grpBranchwise.ResumeLayout(false);
            this.grpBranchwise.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtProductWise;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel lblPromotion;
        private atACCFramework.UserControls.atGroupBox grpProductWise;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atLabel lblProductName;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atRadioButton rbtPromotionWise;
        private atACCFramework.UserControls.atGroupBox grpPromotionwise;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atGroupBox grpBranchwise;
        private atACCFramework.UserControls.atLabel lblBranchName;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.ComboBoxExt cmbPromotion;
    }
}