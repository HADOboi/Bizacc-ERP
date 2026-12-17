namespace atACC.ANI.Transactions
{
    partial class SetSalesRateView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SetSalesRateView));
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.txtSalesRate = new atACCFramework.UserControls.TextBoxNormal();
            this.txtSalesRatePerc = new atACCFramework.UserControls.TextBoxNormal();
            this.lblRateCap = new atACCFramework.UserControls.atLabel();
            this.lblAddDiscCap2 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.txtSalesRate1 = new atACCFramework.UserControls.TextBoxNormal();
            this.txtSalesRatePerc1 = new atACCFramework.UserControls.TextBoxNormal();
            this.lblRateCap1 = new atACCFramework.UserControls.atLabel();
            this.lblPerce1 = new atACCFramework.UserControls.atLabel();
            this.txtSalesRate2 = new atACCFramework.UserControls.TextBoxNormal();
            this.txtSalesRatePerc2 = new atACCFramework.UserControls.TextBoxNormal();
            this.lblRateCap2 = new atACCFramework.UserControls.atLabel();
            this.lblPerce2 = new atACCFramework.UserControls.atLabel();
            this.txtSalesRate3 = new atACCFramework.UserControls.TextBoxNormal();
            this.txtSalesRatePerc3 = new atACCFramework.UserControls.TextBoxNormal();
            this.lblRateCap3 = new atACCFramework.UserControls.atLabel();
            this.lblPerce3 = new atACCFramework.UserControls.atLabel();
            this.txtSalesRate4 = new atACCFramework.UserControls.TextBoxNormal();
            this.txtSalesRatePerc4 = new atACCFramework.UserControls.TextBoxNormal();
            this.lblRateCap4 = new atACCFramework.UserControls.atLabel();
            this.lblPerce4 = new atACCFramework.UserControls.atLabel();
            this.atLabel9 = new atACCFramework.UserControls.atLabel();
            this.lblpurchaseRate = new atACCFramework.UserControls.atNumericLabel();
            this.txtMRP = new atACCFramework.UserControls.TextBoxNormal();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.ForeColor = System.Drawing.Color.White;
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // txtSalesRate
            // 
            this.txtSalesRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtSalesRate, "txtSalesRate");
            this.txtSalesRate.Format = null;
            this.txtSalesRate.isAllowNegative = true;
            this.txtSalesRate.isAllowSpecialChar = false;
            this.txtSalesRate.isNumeric = true;
            this.txtSalesRate.isTouchable = false;
            this.txtSalesRate.Name = "txtSalesRate";
            this.txtSalesRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            this.txtSalesRate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSalesRate_KeyDown);
            this.txtSalesRate.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSalesRate_KeyUp);
            // 
            // txtSalesRatePerc
            // 
            this.txtSalesRatePerc.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRatePerc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtSalesRatePerc, "txtSalesRatePerc");
            this.txtSalesRatePerc.Format = null;
            this.txtSalesRatePerc.isAllowNegative = true;
            this.txtSalesRatePerc.isAllowSpecialChar = false;
            this.txtSalesRatePerc.isNumeric = true;
            this.txtSalesRatePerc.isTouchable = false;
            this.txtSalesRatePerc.Name = "txtSalesRatePerc";
            this.txtSalesRatePerc.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSalesRatePerc.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSalesRatePerc_KeyUp);
            // 
            // lblRateCap
            // 
            resources.ApplyResources(this.lblRateCap, "lblRateCap");
            this.lblRateCap.Editable = false;
            this.lblRateCap.Edited = false;
            this.lblRateCap.Name = "lblRateCap";
            this.lblRateCap.RequiredField = false;
            // 
            // lblAddDiscCap2
            // 
            resources.ApplyResources(this.lblAddDiscCap2, "lblAddDiscCap2");
            this.lblAddDiscCap2.Editable = false;
            this.lblAddDiscCap2.Edited = false;
            this.lblAddDiscCap2.Name = "lblAddDiscCap2";
            this.lblAddDiscCap2.RequiredField = false;
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // txtSalesRate1
            // 
            this.txtSalesRate1.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRate1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtSalesRate1, "txtSalesRate1");
            this.txtSalesRate1.Format = null;
            this.txtSalesRate1.isAllowNegative = true;
            this.txtSalesRate1.isAllowSpecialChar = false;
            this.txtSalesRate1.isNumeric = true;
            this.txtSalesRate1.isTouchable = false;
            this.txtSalesRate1.Name = "txtSalesRate1";
            this.txtSalesRate1.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            this.txtSalesRate1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSalesRate1_KeyUp);
            // 
            // txtSalesRatePerc1
            // 
            this.txtSalesRatePerc1.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRatePerc1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtSalesRatePerc1, "txtSalesRatePerc1");
            this.txtSalesRatePerc1.Format = null;
            this.txtSalesRatePerc1.isAllowNegative = true;
            this.txtSalesRatePerc1.isAllowSpecialChar = false;
            this.txtSalesRatePerc1.isNumeric = true;
            this.txtSalesRatePerc1.isTouchable = false;
            this.txtSalesRatePerc1.Name = "txtSalesRatePerc1";
            this.txtSalesRatePerc1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSalesRatePerc1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSalesRatePerc1_KeyUp);
            // 
            // lblRateCap1
            // 
            resources.ApplyResources(this.lblRateCap1, "lblRateCap1");
            this.lblRateCap1.Editable = false;
            this.lblRateCap1.Edited = false;
            this.lblRateCap1.Name = "lblRateCap1";
            this.lblRateCap1.RequiredField = false;
            // 
            // lblPerce1
            // 
            resources.ApplyResources(this.lblPerce1, "lblPerce1");
            this.lblPerce1.Editable = false;
            this.lblPerce1.Edited = false;
            this.lblPerce1.Name = "lblPerce1";
            this.lblPerce1.RequiredField = false;
            // 
            // txtSalesRate2
            // 
            this.txtSalesRate2.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRate2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtSalesRate2, "txtSalesRate2");
            this.txtSalesRate2.Format = null;
            this.txtSalesRate2.isAllowNegative = true;
            this.txtSalesRate2.isAllowSpecialChar = false;
            this.txtSalesRate2.isNumeric = true;
            this.txtSalesRate2.isTouchable = false;
            this.txtSalesRate2.Name = "txtSalesRate2";
            this.txtSalesRate2.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            this.txtSalesRate2.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSalesRate2_KeyUp);
            // 
            // txtSalesRatePerc2
            // 
            this.txtSalesRatePerc2.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRatePerc2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtSalesRatePerc2, "txtSalesRatePerc2");
            this.txtSalesRatePerc2.Format = null;
            this.txtSalesRatePerc2.isAllowNegative = true;
            this.txtSalesRatePerc2.isAllowSpecialChar = false;
            this.txtSalesRatePerc2.isNumeric = true;
            this.txtSalesRatePerc2.isTouchable = false;
            this.txtSalesRatePerc2.Name = "txtSalesRatePerc2";
            this.txtSalesRatePerc2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSalesRatePerc2.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSalesRatePerc2_KeyUp);
            // 
            // lblRateCap2
            // 
            resources.ApplyResources(this.lblRateCap2, "lblRateCap2");
            this.lblRateCap2.Editable = false;
            this.lblRateCap2.Edited = false;
            this.lblRateCap2.Name = "lblRateCap2";
            this.lblRateCap2.RequiredField = false;
            // 
            // lblPerce2
            // 
            resources.ApplyResources(this.lblPerce2, "lblPerce2");
            this.lblPerce2.Editable = false;
            this.lblPerce2.Edited = false;
            this.lblPerce2.Name = "lblPerce2";
            this.lblPerce2.RequiredField = false;
            // 
            // txtSalesRate3
            // 
            this.txtSalesRate3.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRate3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtSalesRate3, "txtSalesRate3");
            this.txtSalesRate3.Format = null;
            this.txtSalesRate3.isAllowNegative = true;
            this.txtSalesRate3.isAllowSpecialChar = false;
            this.txtSalesRate3.isNumeric = true;
            this.txtSalesRate3.isTouchable = false;
            this.txtSalesRate3.Name = "txtSalesRate3";
            this.txtSalesRate3.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            this.txtSalesRate3.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSalesRate3_KeyUp);
            // 
            // txtSalesRatePerc3
            // 
            this.txtSalesRatePerc3.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRatePerc3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtSalesRatePerc3, "txtSalesRatePerc3");
            this.txtSalesRatePerc3.Format = null;
            this.txtSalesRatePerc3.isAllowNegative = true;
            this.txtSalesRatePerc3.isAllowSpecialChar = false;
            this.txtSalesRatePerc3.isNumeric = true;
            this.txtSalesRatePerc3.isTouchable = false;
            this.txtSalesRatePerc3.Name = "txtSalesRatePerc3";
            this.txtSalesRatePerc3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSalesRatePerc3.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSalesRatePerc3_KeyUp);
            // 
            // lblRateCap3
            // 
            resources.ApplyResources(this.lblRateCap3, "lblRateCap3");
            this.lblRateCap3.Editable = false;
            this.lblRateCap3.Edited = false;
            this.lblRateCap3.Name = "lblRateCap3";
            this.lblRateCap3.RequiredField = false;
            // 
            // lblPerce3
            // 
            resources.ApplyResources(this.lblPerce3, "lblPerce3");
            this.lblPerce3.Editable = false;
            this.lblPerce3.Edited = false;
            this.lblPerce3.Name = "lblPerce3";
            this.lblPerce3.RequiredField = false;
            // 
            // txtSalesRate4
            // 
            this.txtSalesRate4.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRate4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtSalesRate4, "txtSalesRate4");
            this.txtSalesRate4.Format = null;
            this.txtSalesRate4.isAllowNegative = true;
            this.txtSalesRate4.isAllowSpecialChar = false;
            this.txtSalesRate4.isNumeric = true;
            this.txtSalesRate4.isTouchable = false;
            this.txtSalesRate4.Name = "txtSalesRate4";
            this.txtSalesRate4.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            this.txtSalesRate4.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSalesRate4_KeyDown);
            this.txtSalesRate4.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSalesRate4_KeyUp);
            // 
            // txtSalesRatePerc4
            // 
            this.txtSalesRatePerc4.BackColor = System.Drawing.SystemColors.Window;
            this.txtSalesRatePerc4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtSalesRatePerc4, "txtSalesRatePerc4");
            this.txtSalesRatePerc4.Format = null;
            this.txtSalesRatePerc4.isAllowNegative = true;
            this.txtSalesRatePerc4.isAllowSpecialChar = false;
            this.txtSalesRatePerc4.isNumeric = true;
            this.txtSalesRatePerc4.isTouchable = false;
            this.txtSalesRatePerc4.Name = "txtSalesRatePerc4";
            this.txtSalesRatePerc4.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSalesRatePerc4.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSalesRatePerc4_KeyUp);
            // 
            // lblRateCap4
            // 
            resources.ApplyResources(this.lblRateCap4, "lblRateCap4");
            this.lblRateCap4.Editable = false;
            this.lblRateCap4.Edited = false;
            this.lblRateCap4.Name = "lblRateCap4";
            this.lblRateCap4.RequiredField = false;
            // 
            // lblPerce4
            // 
            resources.ApplyResources(this.lblPerce4, "lblPerce4");
            this.lblPerce4.Editable = false;
            this.lblPerce4.Edited = false;
            this.lblPerce4.Name = "lblPerce4";
            this.lblPerce4.RequiredField = false;
            // 
            // atLabel9
            // 
            resources.ApplyResources(this.atLabel9, "atLabel9");
            this.atLabel9.Editable = false;
            this.atLabel9.Edited = false;
            this.atLabel9.Name = "atLabel9";
            this.atLabel9.RequiredField = false;
            // 
            // lblpurchaseRate
            // 
            this.lblpurchaseRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblpurchaseRate.Editable = false;
            this.lblpurchaseRate.Edited = false;
            this.lblpurchaseRate.Format = null;
            resources.ApplyResources(this.lblpurchaseRate, "lblpurchaseRate");
            this.lblpurchaseRate.Name = "lblpurchaseRate";
            this.lblpurchaseRate.RequiredField = false;
            this.lblpurchaseRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtMRP
            // 
            this.txtMRP.BackColor = System.Drawing.SystemColors.Window;
            this.txtMRP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.txtMRP, "txtMRP");
            this.txtMRP.Format = null;
            this.txtMRP.isAllowNegative = true;
            this.txtMRP.isAllowSpecialChar = false;
            this.txtMRP.isNumeric = true;
            this.txtMRP.isTouchable = false;
            this.txtMRP.Name = "txtMRP";
            this.txtMRP.TabStop = false;
            this.txtMRP.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // SetSalesRateView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.txtMRP);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.lblpurchaseRate);
            this.Controls.Add(this.atLabel9);
            this.Controls.Add(this.txtSalesRate4);
            this.Controls.Add(this.txtSalesRatePerc4);
            this.Controls.Add(this.lblRateCap4);
            this.Controls.Add(this.lblPerce4);
            this.Controls.Add(this.txtSalesRate3);
            this.Controls.Add(this.txtSalesRatePerc3);
            this.Controls.Add(this.lblRateCap3);
            this.Controls.Add(this.lblPerce3);
            this.Controls.Add(this.txtSalesRate2);
            this.Controls.Add(this.txtSalesRatePerc2);
            this.Controls.Add(this.lblRateCap2);
            this.Controls.Add(this.lblPerce2);
            this.Controls.Add(this.txtSalesRate1);
            this.Controls.Add(this.txtSalesRatePerc1);
            this.Controls.Add(this.lblRateCap1);
            this.Controls.Add(this.lblPerce1);
            this.Controls.Add(this.btnSeperator2);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.txtSalesRate);
            this.Controls.Add(this.txtSalesRatePerc);
            this.Controls.Add(this.lblRateCap);
            this.Controls.Add(this.lblAddDiscCap2);
            this.Controls.Add(this.btnClose);
            this.Name = "SetSalesRateView";
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.TextBoxNormal txtSalesRate;
        private atACCFramework.UserControls.TextBoxNormal txtSalesRatePerc;
        private atACCFramework.UserControls.atLabel lblRateCap;
        private atACCFramework.UserControls.atLabel lblAddDiscCap2;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.TextBoxNormal txtSalesRate1;
        private atACCFramework.UserControls.TextBoxNormal txtSalesRatePerc1;
        private atACCFramework.UserControls.atLabel lblRateCap1;
        private atACCFramework.UserControls.atLabel lblPerce1;
        private atACCFramework.UserControls.TextBoxNormal txtSalesRate2;
        private atACCFramework.UserControls.TextBoxNormal txtSalesRatePerc2;
        private atACCFramework.UserControls.atLabel lblRateCap2;
        private atACCFramework.UserControls.atLabel lblPerce2;
        private atACCFramework.UserControls.TextBoxNormal txtSalesRate3;
        private atACCFramework.UserControls.TextBoxNormal txtSalesRatePerc3;
        private atACCFramework.UserControls.atLabel lblRateCap3;
        private atACCFramework.UserControls.atLabel lblPerce3;
        private atACCFramework.UserControls.TextBoxNormal txtSalesRate4;
        private atACCFramework.UserControls.TextBoxNormal txtSalesRatePerc4;
        private atACCFramework.UserControls.atLabel lblRateCap4;
        private atACCFramework.UserControls.atLabel lblPerce4;
        private atACCFramework.UserControls.atLabel atLabel9;
        private atACCFramework.UserControls.atNumericLabel lblpurchaseRate;
        private atACCFramework.UserControls.TextBoxNormal txtMRP;
        private atACCFramework.UserControls.atLabel atLabel1;
    }
}