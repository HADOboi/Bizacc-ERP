namespace atACC.ADM.Reports
{
    partial class SalesTrackingReportView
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
            this.ucrDatePicker = new atACCFramework.UserControls.ucReportCriteria();
            this.chkallcashparty = new atACCFramework.UserControls.atCheckBox();
            this.cmbCashorParty = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.txtjobcardNo = new atACCFramework.UserControls.TextBoxExt();
            this.txtcustomerName = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.chkalldepo = new atACCFramework.UserControls.atCheckBox();
            this.cmbDepo = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.radCredit = new atACCFramework.UserControls.atRadioButton();
            this.radCash = new atACCFramework.UserControls.atRadioButton();
            this.radAll = new atACCFramework.UserControls.atRadioButton();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.lblSearchBy = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlCommon = new atACCFramework.UserControls.atPanel();
            this.grpCommon = new atACCFramework.UserControls.atGroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.pnlCommon.SuspendLayout();
            this.grpCommon.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            this.pnlBottom.Location = new System.Drawing.Point(2, 304);
            this.pnlBottom.Size = new System.Drawing.Size(654, 43);
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHeading);
            this.pnlHeader2.Size = new System.Drawing.Size(358, 32);
            // 
            // ucrDatePicker
            // 
            this.ucrDatePicker.BackColor = System.Drawing.Color.Transparent;
            this.ucrDatePicker.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.ucrDatePicker.FromDate = new System.DateTime(2019, 3, 2, 9, 27, 1, 249);
            this.ucrDatePicker.Location = new System.Drawing.Point(7, 157);
            this.ucrDatePicker.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ucrDatePicker.Name = "ucrDatePicker";
            this.ucrDatePicker.Size = new System.Drawing.Size(479, 97);
            this.ucrDatePicker.TabIndex = 43;
            this.ucrDatePicker.ToDate = new System.DateTime(2019, 3, 2, 9, 27, 1, 249);
            // 
            // chkallcashparty
            // 
            this.chkallcashparty.AutoSize = true;
            this.chkallcashparty.Checked = true;
            this.chkallcashparty.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkallcashparty.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkallcashparty.Location = new System.Drawing.Point(431, 24);
            this.chkallcashparty.Name = "chkallcashparty";
            this.chkallcashparty.Size = new System.Drawing.Size(41, 22);
            this.chkallcashparty.TabIndex = 49;
            this.chkallcashparty.Text = "All";
            this.chkallcashparty.UseVisualStyleBackColor = true;
            this.chkallcashparty.CheckedChanged += new System.EventHandler(this.chkallcashparty_CheckedChanged);
            // 
            // cmbCashorParty
            // 
            this.cmbCashorParty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCashorParty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCashorParty.DropDownHeight = 300;
            this.cmbCashorParty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCashorParty.Enabled = false;
            this.cmbCashorParty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCashorParty.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbCashorParty.FormattingEnabled = true;
            this.cmbCashorParty.IntegralHeight = false;
            this.cmbCashorParty.Location = new System.Drawing.Point(125, 22);
            this.cmbCashorParty.Name = "cmbCashorParty";
            this.cmbCashorParty.Size = new System.Drawing.Size(300, 26);
            this.cmbCashorParty.TabIndex = 48;
            // 
            // atLabel1
            // 
            this.atLabel1.AutoSize = true;
            this.atLabel1.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel1.Location = new System.Drawing.Point(33, 25);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            this.atLabel1.Size = new System.Drawing.Size(86, 18);
            this.atLabel1.TabIndex = 47;
            this.atLabel1.Text = "Cash / Party :";
            // 
            // atLabel2
            // 
            this.atLabel2.AutoSize = true;
            this.atLabel2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel2.Location = new System.Drawing.Point(37, 56);
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            this.atLabel2.Size = new System.Drawing.Size(82, 18);
            this.atLabel2.TabIndex = 50;
            this.atLabel2.Text = "Job Card No:";
            // 
            // txtjobcardNo
            // 
            this.txtjobcardNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtjobcardNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtjobcardNo.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtjobcardNo.Format = null;
            this.txtjobcardNo.isAllowNegative = false;
            this.txtjobcardNo.isAllowSpecialChar = false;
            this.txtjobcardNo.isNumbersOnly = false;
            this.txtjobcardNo.isNumeric = false;
            this.txtjobcardNo.isTouchable = false;
            this.txtjobcardNo.Location = new System.Drawing.Point(125, 56);
            this.txtjobcardNo.Name = "txtjobcardNo";
            this.txtjobcardNo.Size = new System.Drawing.Size(300, 18);
            this.txtjobcardNo.TabIndex = 51;
            this.txtjobcardNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtjobcardNo.WaterMark = null;
            // 
            // txtcustomerName
            // 
            this.txtcustomerName.BackColor = System.Drawing.SystemColors.Window;
            this.txtcustomerName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtcustomerName.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcustomerName.Format = null;
            this.txtcustomerName.isAllowNegative = false;
            this.txtcustomerName.isAllowSpecialChar = false;
            this.txtcustomerName.isNumbersOnly = false;
            this.txtcustomerName.isNumeric = false;
            this.txtcustomerName.isTouchable = false;
            this.txtcustomerName.Location = new System.Drawing.Point(125, 83);
            this.txtcustomerName.Name = "txtcustomerName";
            this.txtcustomerName.Size = new System.Drawing.Size(300, 18);
            this.txtcustomerName.TabIndex = 53;
            this.txtcustomerName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtcustomerName.WaterMark = null;
            // 
            // atLabel3
            // 
            this.atLabel3.AutoSize = true;
            this.atLabel3.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel3.Location = new System.Drawing.Point(7, 83);
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            this.atLabel3.Size = new System.Drawing.Size(112, 18);
            this.atLabel3.TabIndex = 52;
            this.atLabel3.Text = "Customer Name :";
            // 
            // chkalldepo
            // 
            this.chkalldepo.AutoSize = true;
            this.chkalldepo.Checked = true;
            this.chkalldepo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkalldepo.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkalldepo.Location = new System.Drawing.Point(431, 112);
            this.chkalldepo.Name = "chkalldepo";
            this.chkalldepo.Size = new System.Drawing.Size(41, 22);
            this.chkalldepo.TabIndex = 56;
            this.chkalldepo.Text = "All";
            this.chkalldepo.UseVisualStyleBackColor = true;
            this.chkalldepo.CheckedChanged += new System.EventHandler(this.chkalldepo_CheckedChanged);
            // 
            // cmbDepo
            // 
            this.cmbDepo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDepo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDepo.DropDownHeight = 300;
            this.cmbDepo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepo.Enabled = false;
            this.cmbDepo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDepo.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbDepo.FormattingEnabled = true;
            this.cmbDepo.IntegralHeight = false;
            this.cmbDepo.Location = new System.Drawing.Point(125, 110);
            this.cmbDepo.Name = "cmbDepo";
            this.cmbDepo.Size = new System.Drawing.Size(300, 26);
            this.cmbDepo.TabIndex = 55;
            // 
            // atLabel4
            // 
            this.atLabel4.AutoSize = true;
            this.atLabel4.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel4.Location = new System.Drawing.Point(68, 113);
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            this.atLabel4.Size = new System.Drawing.Size(51, 18);
            this.atLabel4.TabIndex = 54;
            this.atLabel4.Text = "Depot :";
            // 
            // radCredit
            // 
            this.radCredit.AutoSize = true;
            this.radCredit.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.radCredit.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radCredit.Location = new System.Drawing.Point(11, 91);
            this.radCredit.Name = "radCredit";
            this.radCredit.Size = new System.Drawing.Size(62, 22);
            this.radCredit.TabIndex = 7;
            this.radCredit.Text = "Credit";
            this.radCredit.UseVisualStyleBackColor = true;
            // 
            // radCash
            // 
            this.radCash.AutoSize = true;
            this.radCash.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.radCash.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radCash.Location = new System.Drawing.Point(11, 63);
            this.radCash.Name = "radCash";
            this.radCash.Size = new System.Drawing.Size(55, 22);
            this.radCash.TabIndex = 6;
            this.radCash.Text = "Cash";
            this.radCash.UseVisualStyleBackColor = true;
            // 
            // radAll
            // 
            this.radAll.AutoSize = true;
            this.radAll.Checked = true;
            this.radAll.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.radAll.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radAll.Location = new System.Drawing.Point(11, 38);
            this.radAll.Name = "radAll";
            this.radAll.Size = new System.Drawing.Size(40, 22);
            this.radAll.TabIndex = 5;
            this.radAll.TabStop = true;
            this.radAll.Text = "All";
            this.radAll.UseVisualStyleBackColor = true;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Open Sans", 15.75F);
            this.lblHeading.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblHeading.Location = new System.Drawing.Point(5, 2);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            this.lblHeading.Size = new System.Drawing.Size(152, 28);
            this.lblHeading.TabIndex = 6;
            this.lblHeading.Text = "Sales Tracking";
            // 
            // pnlOptionalBar
            // 
            this.pnlOptionalBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Font = new System.Drawing.Font("Open Sans", 8.25F);
            this.pnlOptionalBar.Location = new System.Drawing.Point(2, 39);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            this.pnlOptionalBar.Size = new System.Drawing.Size(160, 263);
            this.pnlOptionalBar.TabIndex = 58;
            // 
            // pnlSearchBylist
            // 
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.radCredit);
            this.pnlSearchBylist.Controls.Add(this.lblSearchBy);
            this.pnlSearchBylist.Controls.Add(this.radCash);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            this.pnlSearchBylist.Controls.Add(this.radAll);
            this.pnlSearchBylist.Font = new System.Drawing.Font("Open Sans", 9F);
            this.pnlSearchBylist.Location = new System.Drawing.Point(4, 4);
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            this.pnlSearchBylist.Size = new System.Drawing.Size(153, 133);
            this.pnlSearchBylist.TabIndex = 11;
            // 
            // lblSearchBy
            // 
            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new System.Drawing.Font("Open Sans", 12F);
            this.lblSearchBy.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSearchBy.Location = new System.Drawing.Point(7, 6);
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.RequiredField = false;
            this.lblSearchBy.Size = new System.Drawing.Size(84, 22);
            this.lblSearchBy.TabIndex = 0;
            this.lblSearchBy.Text = "Search By";
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            this.btnSeperator4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeperator4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSeperator4.Location = new System.Drawing.Point(5, 31);
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.Size = new System.Drawing.Size(140, 1);
            this.btnSeperator4.TabIndex = 12;
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // btnSeperator0
            // 
            this.btnSeperator0.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeperator0.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSeperator0.Location = new System.Drawing.Point(158, 6);
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.Size = new System.Drawing.Size(1, 255);
            this.btnSeperator0.TabIndex = 7;
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlCommon
            // 
            this.pnlCommon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon.Controls.Add(this.grpCommon);
            this.pnlCommon.Controls.Add(this.ucrDatePicker);
            this.pnlCommon.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlCommon.Location = new System.Drawing.Point(164, 40);
            this.pnlCommon.Name = "pnlCommon";
            this.pnlCommon.Size = new System.Drawing.Size(492, 262);
            this.pnlCommon.TabIndex = 59;
            // 
            // grpCommon
            // 
            this.grpCommon.BackColor = System.Drawing.Color.Transparent;
            this.grpCommon.Controls.Add(this.cmbDepo);
            this.grpCommon.Controls.Add(this.cmbCashorParty);
            this.grpCommon.Controls.Add(this.txtcustomerName);
            this.grpCommon.Controls.Add(this.atLabel1);
            this.grpCommon.Controls.Add(this.atLabel3);
            this.grpCommon.Controls.Add(this.atLabel2);
            this.grpCommon.Controls.Add(this.atLabel4);
            this.grpCommon.Controls.Add(this.txtjobcardNo);
            this.grpCommon.Controls.Add(this.chkalldepo);
            this.grpCommon.Controls.Add(this.chkallcashparty);
            this.grpCommon.Location = new System.Drawing.Point(6, 2);
            this.grpCommon.Name = "grpCommon";
            this.grpCommon.Size = new System.Drawing.Size(479, 154);
            this.grpCommon.TabIndex = 57;
            this.grpCommon.TabStop = false;
            // 
            // SalesTrackingReportView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(659, 350);
            this.Controls.Add(this.pnlCommon);
            this.Controls.Add(this.pnlOptionalBar);
            this.Name = "SalesTrackingReportView";
            this.Text = "Sales Tracking Report";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.SalesTrackingReportView_atPreviewClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.SalesTrackingReportView_atValidate);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlCommon, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.pnlCommon.ResumeLayout(false);
            this.grpCommon.ResumeLayout(false);
            this.grpCommon.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.ucReportCriteria ucrDatePicker;
        private atACCFramework.UserControls.atCheckBox chkallcashparty;
        private atACCFramework.UserControls.ComboBoxExt cmbCashorParty;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.TextBoxExt txtjobcardNo;
        private atACCFramework.UserControls.TextBoxExt txtcustomerName;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atCheckBox chkalldepo;
        private atACCFramework.UserControls.ComboBoxExt cmbDepo;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atRadioButton radCredit;
        private atACCFramework.UserControls.atRadioButton radCash;
        private atACCFramework.UserControls.atRadioButton radAll;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atLabel lblSearchBy;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atPanel pnlCommon;
        private atACCFramework.UserControls.atGroupBox grpCommon;
    }
}