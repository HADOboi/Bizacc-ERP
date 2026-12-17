namespace atACC.ANI.Reports
{
    partial class frmPendingStockTransferReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPendingStockTransferReport));
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchOptions = new atACCFramework.UserControls.atPanel();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtVoucherNo = new atACCFramework.UserControls.atRadioButton();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.GrpVoucherNumber = new atACCFramework.UserControls.atGroupBox();
            this.txtVoucherNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblVoucherNumber = new atACCFramework.UserControls.atLabel();
            this.GrpOthers = new atACCFramework.UserControls.atGroupBox();
            this.cmbEmployee = new atACCFramework.UserControls.ComboBoxExt();
            this.lblFromDepot = new atACCFramework.UserControls.atLabel();
            this.cmbToDepot = new atACCFramework.UserControls.ComboBoxExt();
            this.lblToDepot = new atACCFramework.UserControls.atLabel();
            this.lblTransferedBy = new atACCFramework.UserControls.atLabel();
            this.cmbFromDepot = new atACCFramework.UserControls.ComboBoxExt();
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchOptions.SuspendLayout();
            this.GrpVoucherNumber.SuspendLayout();
            this.GrpOthers.SuspendLayout();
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
            this.pnlOptionalBar.Controls.Add(this.pnlSearchOptions);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchOptions
            // 
            this.pnlSearchOptions.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchOptions.Controls.Add(this.rbtAll);
            this.pnlSearchOptions.Controls.Add(this.rbtVoucherNo);
            this.pnlSearchOptions.Controls.Add(this.lblSearchBy);
            this.pnlSearchOptions.Controls.Add(this.btnSeperator4);
            resources.ApplyResources(this.pnlSearchOptions, "pnlSearchOptions");
            this.pnlSearchOptions.Name = "pnlSearchOptions";
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            // 
            // rbtVoucherNo
            // 
            resources.ApplyResources(this.rbtVoucherNo, "rbtVoucherNo");
            this.rbtVoucherNo.Name = "rbtVoucherNo";
            this.rbtVoucherNo.UseVisualStyleBackColor = true;
            this.rbtVoucherNo.CheckedChanged += new System.EventHandler(this.rbtVoucherNo_CheckedChanged);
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
            // GrpVoucherNumber
            // 
            resources.ApplyResources(this.GrpVoucherNumber, "GrpVoucherNumber");
            this.GrpVoucherNumber.BackColor = System.Drawing.Color.Transparent;
            this.GrpVoucherNumber.Controls.Add(this.txtVoucherNo);
            this.GrpVoucherNumber.Controls.Add(this.lblVoucherNumber);
            this.GrpVoucherNumber.Name = "GrpVoucherNumber";
            this.GrpVoucherNumber.TabStop = false;
            // 
            // txtVoucherNo
            // 
            resources.ApplyResources(this.txtVoucherNo, "txtVoucherNo");
            this.txtVoucherNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtVoucherNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVoucherNo.Format = null;
            this.txtVoucherNo.isAllowNegative = false;
            this.txtVoucherNo.isAllowSpecialChar = false;
            this.txtVoucherNo.isNumbersOnly = false;
            this.txtVoucherNo.isNumeric = false;
            this.txtVoucherNo.isTouchable = false;
            this.txtVoucherNo.Name = "txtVoucherNo";
            this.txtVoucherNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblVoucherNumber
            // 
            resources.ApplyResources(this.lblVoucherNumber, "lblVoucherNumber");
            this.lblVoucherNumber.Name = "lblVoucherNumber";
            this.lblVoucherNumber.RequiredField = false;
            // 
            // GrpOthers
            // 
            resources.ApplyResources(this.GrpOthers, "GrpOthers");
            this.GrpOthers.BackColor = System.Drawing.Color.Transparent;
            this.GrpOthers.Controls.Add(this.cmbEmployee);
            this.GrpOthers.Controls.Add(this.lblFromDepot);
            this.GrpOthers.Controls.Add(this.cmbToDepot);
            this.GrpOthers.Controls.Add(this.lblToDepot);
            this.GrpOthers.Controls.Add(this.lblTransferedBy);
            this.GrpOthers.Controls.Add(this.cmbFromDepot);
            this.GrpOthers.Name = "GrpOthers";
            this.GrpOthers.TabStop = false;
            // 
            // cmbEmployee
            // 
            this.cmbEmployee.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEmployee.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEmployee.DropDownHeight = 300;
            this.cmbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbEmployee, "cmbEmployee");
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Name = "cmbEmployee";
            // 
            // lblFromDepot
            // 
            resources.ApplyResources(this.lblFromDepot, "lblFromDepot");
            this.lblFromDepot.Name = "lblFromDepot";
            this.lblFromDepot.RequiredField = false;
            // 
            // cmbToDepot
            // 
            resources.ApplyResources(this.cmbToDepot, "cmbToDepot");
            this.cmbToDepot.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbToDepot.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbToDepot.DropDownHeight = 300;
            this.cmbToDepot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbToDepot.FormattingEnabled = true;
            this.cmbToDepot.Name = "cmbToDepot";
            // 
            // lblToDepot
            // 
            resources.ApplyResources(this.lblToDepot, "lblToDepot");
            this.lblToDepot.Name = "lblToDepot";
            this.lblToDepot.RequiredField = false;
            // 
            // lblTransferedBy
            // 
            resources.ApplyResources(this.lblTransferedBy, "lblTransferedBy");
            this.lblTransferedBy.Name = "lblTransferedBy";
            this.lblTransferedBy.RequiredField = false;
            // 
            // cmbFromDepot
            // 
            resources.ApplyResources(this.cmbFromDepot, "cmbFromDepot");
            this.cmbFromDepot.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbFromDepot.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbFromDepot.DropDownHeight = 300;
            this.cmbFromDepot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFromDepot.FormattingEnabled = true;
            this.cmbFromDepot.Name = "cmbFromDepot";
            // 
            // ucrDatePicker
            // 
            resources.ApplyResources(this.ucrDatePicker, "ucrDatePicker");
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.FromDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.ToDate = new System.DateTime(2018, 12, 13, 9, 13, 3, 899);
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // frmPendingStockTransferReport
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ucrDatePicker);
            this.Controls.Add(this.GrpOthers);
            this.Controls.Add(this.GrpVoucherNumber);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "frmPendingStockTransferReport";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmPendingStockTransferReport_atPreviewClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmPendingStockTransferReport_atValidate);
            this.Load += new System.EventHandler(this.frmPendingStockTransferReport_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.GrpVoucherNumber, 0);
            this.Controls.SetChildIndex(this.GrpOthers, 0);
            this.Controls.SetChildIndex(this.ucrDatePicker, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchOptions.ResumeLayout(false);
            this.pnlSearchOptions.PerformLayout();
            this.GrpVoucherNumber.ResumeLayout(false);
            this.GrpVoucherNumber.PerformLayout();
            this.GrpOthers.ResumeLayout(false);
            this.GrpOthers.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchOptions;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtVoucherNo;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atGroupBox GrpVoucherNumber;
        private atACCFramework.UserControls.TextBoxExt txtVoucherNo;
        private atACCFramework.UserControls.atLabel lblVoucherNumber;
        private atACCFramework.UserControls.atGroupBox GrpOthers;
        private atACCFramework.UserControls.atLabel lblTransferedBy;
        private atACCFramework.UserControls.ComboBoxExt cmbFromDepot;
        private atACCFramework.UserControls.atLabel lblFromDepot;
        private atACCFramework.UserControls.ComboBoxExt cmbToDepot;
        private atACCFramework.UserControls.atLabel lblToDepot;
        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.ComboBoxExt cmbEmployee;
    }
}