namespace atACC.ANI.Reports
{
    partial class frmCheckListBakReceipt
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
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlReportFormats = new atACCFramework.UserControls.atPanel();
            this.rbtDetailed = new atACCFramework.UserControls.atRadioButton();
            this.rbtSummarised = new atACCFramework.UserControls.atRadioButton();
            this.pnlReportFormatHead = new atACCFramework.UserControls.atPanel();
            this.lblReportFormat = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpPeriod = new atACCFramework.UserControls.atGroupBox();
            this.dtTransFrm = new atACCFramework.UserControls.atDateTimePicker();
            this.atLabel9 = new atACCFramework.UserControls.atLabel();
            this.atLabel7 = new atACCFramework.UserControls.atLabel();
            this.dtTransTo = new atACCFramework.UserControls.atDateTimePicker();
            this.grpProductWise = new atACCFramework.UserControls.atGroupBox();
            this.atLabel8 = new atACCFramework.UserControls.atLabel();
            this.atLabel10 = new atACCFramework.UserControls.atLabel();
            this.txtVoucherNumber = new atACCFramework.UserControls.TextBoxExt();
            this.cmbBranch = new atACCFramework.UserControls.ComboBoxExt();
            this.pnlHead = new atACCFramework.UserControls.atPanel();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlReportFormats.SuspendLayout();
            this.pnlReportFormatHead.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpPeriod.SuspendLayout();
            this.grpProductWise.SuspendLayout();
            this.pnlHead.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlOptionalBar
            // 
            this.pnlOptionalBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlOptionalBar.BackColor = System.Drawing.Color.Transparent;
            this.pnlOptionalBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOptionalBar.Controls.Add(this.pnlReportFormats);
            this.pnlOptionalBar.Controls.Add(this.pnlReportFormatHead);
            this.pnlOptionalBar.Location = new System.Drawing.Point(1, 34);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Size = new System.Drawing.Size(131, 158);
            this.pnlOptionalBar.TabIndex = 28;
            // 
            // pnlReportFormats
            // 
            this.pnlReportFormats.BackColor = System.Drawing.Color.Transparent;
            this.pnlReportFormats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlReportFormats.Controls.Add(this.rbtDetailed);
            this.pnlReportFormats.Controls.Add(this.rbtSummarised);
            this.pnlReportFormats.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlReportFormats.Location = new System.Drawing.Point(-1, 26);
            this.pnlReportFormats.Name = "pnlReportFormats";
            this.pnlReportFormats.Size = new System.Drawing.Size(132, 65);
            this.pnlReportFormats.TabIndex = 16;
            // 
            // rbtDetailed
            // 
            this.rbtDetailed.AutoSize = true;
            this.rbtDetailed.Location = new System.Drawing.Point(10, 31);
            this.rbtDetailed.Name = "rbtDetailed";
            this.rbtDetailed.Size = new System.Drawing.Size(71, 19);
            this.rbtDetailed.TabIndex = 23;
            this.rbtDetailed.Text = "Detailed";
            this.rbtDetailed.UseVisualStyleBackColor = true;
            this.rbtDetailed.Visible = false;
            // 
            // rbtSummarised
            // 
            this.rbtSummarised.AutoSize = true;
            this.rbtSummarised.Checked = true;
            this.rbtSummarised.Location = new System.Drawing.Point(10, 6);
            this.rbtSummarised.Name = "rbtSummarised";
            this.rbtSummarised.Size = new System.Drawing.Size(96, 19);
            this.rbtSummarised.TabIndex = 22;
            this.rbtSummarised.TabStop = true;
            this.rbtSummarised.Text = "Summarised";
            this.rbtSummarised.UseVisualStyleBackColor = true;
            // 
            // pnlReportFormatHead
            // 
            this.pnlReportFormatHead.BackColor = System.Drawing.Color.Transparent;
            this.pnlReportFormatHead.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlReportFormatHead.Controls.Add(this.lblReportFormat);
            this.pnlReportFormatHead.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlReportFormatHead.Location = new System.Drawing.Point(-1, -1);
            this.pnlReportFormatHead.Name = "pnlReportFormatHead";
            this.pnlReportFormatHead.Size = new System.Drawing.Size(132, 28);
            this.pnlReportFormatHead.TabIndex = 22;
            // 
            // lblReportFormat
            // 
            this.lblReportFormat.AutoSize = true;
            this.lblReportFormat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblReportFormat.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblReportFormat.Location = new System.Drawing.Point(7, 6);
            this.lblReportFormat.Name = "lblReportFormat";
            this.lblReportFormat.RequiredField = false;
            this.lblReportFormat.Size = new System.Drawing.Size(99, 15);
            this.lblReportFormat.TabIndex = 15;
            this.lblReportFormat.Text = "Report Format";
            // 
            // pnlMain
            // 
            this.pnlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMain.BackColor = System.Drawing.Color.Transparent;
            this.pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMain.Controls.Add(this.grpPeriod);
            this.pnlMain.Controls.Add(this.grpProductWise);
            this.pnlMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMain.Location = new System.Drawing.Point(131, 34);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(458, 158);
            this.pnlMain.TabIndex = 29;
            // 
            // grpPeriod
            // 
            this.grpPeriod.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPeriod.BackColor = System.Drawing.Color.Transparent;
            this.grpPeriod.Controls.Add(this.dtTransFrm);
            this.grpPeriod.Controls.Add(this.atLabel9);
            this.grpPeriod.Controls.Add(this.atLabel7);
            this.grpPeriod.Controls.Add(this.dtTransTo);
            this.grpPeriod.Location = new System.Drawing.Point(7, 91);
            this.grpPeriod.Name = "grpPeriod";
            this.grpPeriod.Size = new System.Drawing.Size(441, 60);
            this.grpPeriod.TabIndex = 21;
            this.grpPeriod.TabStop = false;
            this.grpPeriod.Text = "Period";
            // 
            // dtTransFrm
            // 
            this.dtTransFrm.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTransFrm.Location = new System.Drawing.Point(114, 18);
            this.dtTransFrm.Name = "dtTransFrm";
            this.dtTransFrm.Size = new System.Drawing.Size(137, 21);
            this.dtTransFrm.TabIndex = 4;
            // 
            // atLabel9
            // 
            this.atLabel9.AutoSize = true;
            this.atLabel9.Location = new System.Drawing.Point(72, 23);
            this.atLabel9.Name = "atLabel9";
            this.atLabel9.RequiredField = false;
            this.atLabel9.Size = new System.Drawing.Size(36, 15);
            this.atLabel9.TabIndex = 17;
            this.atLabel9.Text = "From";
            // 
            // atLabel7
            // 
            this.atLabel7.AutoSize = true;
            this.atLabel7.Location = new System.Drawing.Point(257, 23);
            this.atLabel7.Name = "atLabel7";
            this.atLabel7.RequiredField = false;
            this.atLabel7.Size = new System.Drawing.Size(21, 15);
            this.atLabel7.TabIndex = 20;
            this.atLabel7.Text = "To";
            // 
            // dtTransTo
            // 
            this.dtTransTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTransTo.Location = new System.Drawing.Point(284, 18);
            this.dtTransTo.Name = "dtTransTo";
            this.dtTransTo.Size = new System.Drawing.Size(137, 21);
            this.dtTransTo.TabIndex = 5;
            // 
            // grpProductWise
            // 
            this.grpProductWise.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpProductWise.BackColor = System.Drawing.Color.Transparent;
            this.grpProductWise.Controls.Add(this.atLabel8);
            this.grpProductWise.Controls.Add(this.atLabel10);
            this.grpProductWise.Controls.Add(this.txtVoucherNumber);
            this.grpProductWise.Controls.Add(this.cmbBranch);
            this.grpProductWise.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpProductWise.Location = new System.Drawing.Point(7, 2);
            this.grpProductWise.Name = "grpProductWise";
            this.grpProductWise.Size = new System.Drawing.Size(441, 89);
            this.grpProductWise.TabIndex = 0;
            this.grpProductWise.TabStop = false;
            this.grpProductWise.Text = "Search By";
            // 
            // atLabel8
            // 
            this.atLabel8.AutoSize = true;
            this.atLabel8.Location = new System.Drawing.Point(62, 50);
            this.atLabel8.Name = "atLabel8";
            this.atLabel8.RequiredField = false;
            this.atLabel8.Size = new System.Drawing.Size(46, 15);
            this.atLabel8.TabIndex = 21;
            this.atLabel8.Text = "Branch";
            // 
            // atLabel10
            // 
            this.atLabel10.AutoSize = true;
            this.atLabel10.Location = new System.Drawing.Point(8, 29);
            this.atLabel10.Name = "atLabel10";
            this.atLabel10.RequiredField = false;
            this.atLabel10.Size = new System.Drawing.Size(100, 15);
            this.atLabel10.TabIndex = 1;
            this.atLabel10.Text = "Voucher Number";
            // 
            // txtVoucherNumber
            // 
            this.txtVoucherNumber.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVoucherNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVoucherNumber.Format = null;
            this.txtVoucherNumber.isAllowNegative = false;
            this.txtVoucherNumber.isNumeric = false;
            this.txtVoucherNumber.Location = new System.Drawing.Point(114, 27);
            this.txtVoucherNumber.Name = "txtVoucherNumber";
            this.txtVoucherNumber.Size = new System.Drawing.Size(307, 21);
            this.txtVoucherNumber.TabIndex = 2;
            this.txtVoucherNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // cmbBranch
            // 
            this.cmbBranch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBranch.FormattingEnabled = true;
            this.cmbBranch.Location = new System.Drawing.Point(114, 47);
            this.cmbBranch.Name = "cmbBranch";
            this.cmbBranch.Size = new System.Drawing.Size(307, 23);
            this.cmbBranch.TabIndex = 3;
            // 
            // pnlHead
            // 
            this.pnlHead.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHead.BackColor = System.Drawing.Color.Transparent;
            this.pnlHead.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHead.Controls.Add(this.lblHeading);
            this.pnlHead.Location = new System.Drawing.Point(1, 0);
            this.pnlHead.Name = "pnlHead";
            this.pnlHead.Size = new System.Drawing.Size(588, 35);
            this.pnlHead.TabIndex = 27;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblHeading.Location = new System.Drawing.Point(6, 6);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            this.lblHeading.Size = new System.Drawing.Size(206, 20);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "Check List Bank Receipt";
            // 
            // frmCheckListBakReceipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(589, 236);
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHead);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmCheckListBakReceipt";
            this.Text = "CheckListBakReceipt";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmCheckListBakReceipt_atPreviewClick);
            this.atSubReportProcessing += new Microsoft.Reporting.WinForms.SubreportProcessingEventHandler(this.frmCheckListBakReceipt_atSubReportProcessing);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckListBakReceipt_atHyperLinkClick);
            this.Load += new System.EventHandler(this.frmCheckListBakReceipt_Load);
            this.Controls.SetChildIndex(this.pnlHead, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlReportFormats.ResumeLayout(false);
            this.pnlReportFormats.PerformLayout();
            this.pnlReportFormatHead.ResumeLayout(false);
            this.pnlReportFormatHead.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpPeriod.ResumeLayout(false);
            this.grpPeriod.PerformLayout();
            this.grpProductWise.ResumeLayout(false);
            this.grpProductWise.PerformLayout();
            this.pnlHead.ResumeLayout(false);
            this.pnlHead.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlReportFormats;
        private atACCFramework.UserControls.atRadioButton rbtDetailed;
        private atACCFramework.UserControls.atRadioButton rbtSummarised;
        private atACCFramework.UserControls.atPanel pnlReportFormatHead;
        private atACCFramework.UserControls.atLabel lblReportFormat;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atGroupBox grpPeriod;
        private atACCFramework.UserControls.atDateTimePicker dtTransFrm;
        private atACCFramework.UserControls.atLabel atLabel9;
        private atACCFramework.UserControls.atLabel atLabel7;
        private atACCFramework.UserControls.atDateTimePicker dtTransTo;
        private atACCFramework.UserControls.atGroupBox grpProductWise;
        private atACCFramework.UserControls.atLabel atLabel8;
        private atACCFramework.UserControls.atLabel atLabel10;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNumber;
        private atACCFramework.UserControls.ComboBoxExt cmbBranch;
        private atACCFramework.UserControls.atPanel pnlHead;
        private atACCFramework.UserControls.atLabel lblHeading;
    }
}