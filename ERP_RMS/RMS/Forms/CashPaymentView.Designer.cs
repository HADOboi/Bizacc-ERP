namespace RMS.Forms
{
    partial class CashPaymentView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CashPaymentView));
            this.panel4 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.txtpaidfromhotel = new atACCFramework.UserControls.TextBoxExt();
            this.txtTendered = new atACCFramework.UserControls.TextBoxExt();
            this.flowCurrency = new atACCFramework.UserControls.atFlowLayoutPanel();
            this.lblChangeAmount = new atACCFramework.UserControls.atNumericLabel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblNetAmount = new atACCFramework.UserControls.atNumericLabel();
            this.label4 = new System.Windows.Forms.Label();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblHeader = new atACCFramework.UserControls.atLabel();
            this.btnClear = new atACCFramework.UserControls.atPOSButton();
            this.numpad = new RMS.Controls.NumKeyBoardPOS();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.panel4.SuspendLayout();
            this.skyPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel4
            // 
            resources.ApplyResources(this.panel4, "panel4");
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.Controls.Add(this.label3);
            this.panel4.Controls.Add(this.txtpaidfromhotel);
            this.panel4.Controls.Add(this.txtTendered);
            this.panel4.Controls.Add(this.flowCurrency);
            this.panel4.Controls.Add(this.lblChangeAmount);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Controls.Add(this.lblNetAmount);
            this.panel4.Controls.Add(this.label4);
            this.panel4.Name = "panel4";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // txtpaidfromhotel
            // 
            resources.ApplyResources(this.txtpaidfromhotel, "txtpaidfromhotel");
            this.txtpaidfromhotel.BackColor = System.Drawing.SystemColors.Window;
            this.txtpaidfromhotel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtpaidfromhotel.Format = null;
            this.txtpaidfromhotel.isAllowNegative = false;
            this.txtpaidfromhotel.isAllowSpecialChar = false;
            this.txtpaidfromhotel.isNumbersOnly = false;
            this.txtpaidfromhotel.isNumeric = true;
            this.txtpaidfromhotel.isTouchable = true;
            this.txtpaidfromhotel.Name = "txtpaidfromhotel";
            this.txtpaidfromhotel.ReadOnly = true;
            this.txtpaidfromhotel.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtTendered
            // 
            resources.ApplyResources(this.txtTendered, "txtTendered");
            this.txtTendered.BackColor = System.Drawing.SystemColors.Window;
            this.txtTendered.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTendered.Format = null;
            this.txtTendered.isAllowNegative = false;
            this.txtTendered.isAllowSpecialChar = false;
            this.txtTendered.isNumbersOnly = false;
            this.txtTendered.isNumeric = true;
            this.txtTendered.isTouchable = false;
            this.txtTendered.Name = "txtTendered";
            this.txtTendered.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtTendered.TextChanged += new System.EventHandler(this.txtTendered_TextChanged);
            // 
            // flowCurrency
            // 
            resources.ApplyResources(this.flowCurrency, "flowCurrency");
            this.flowCurrency.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(254)))), ((int)(((byte)(254)))));
            this.flowCurrency.Name = "flowCurrency";
            // 
            // lblChangeAmount
            // 
            resources.ApplyResources(this.lblChangeAmount, "lblChangeAmount");
            this.lblChangeAmount.BackColor = System.Drawing.Color.White;
            this.lblChangeAmount.Format = "N2";
            this.lblChangeAmount.Name = "lblChangeAmount";
            this.lblChangeAmount.RequiredField = false;
            this.lblChangeAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // lblNetAmount
            // 
            resources.ApplyResources(this.lblNetAmount, "lblNetAmount");
            this.lblNetAmount.BackColor = System.Drawing.Color.Transparent;
            this.lblNetAmount.Format = "N2";
            this.lblNetAmount.Name = "lblNetAmount";
            this.lblNetAmount.RequiredField = false;
            this.lblNetAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // btnSeperator2
            // 
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblHeader
            // 
            resources.ApplyResources(this.lblHeader, "lblHeader");
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.RequiredField = false;
            // 
            // btnClear
            // 
            resources.ApplyResources(this.btnClear, "btnClear");
            this.btnClear.BackColor = System.Drawing.Color.Gainsboro;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClear.Name = "btnClear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // numpad
            // 
            resources.ApplyResources(this.numpad, "numpad");
            this.numpad.BackColor = System.Drawing.Color.Transparent;
            this.numpad.Name = "numpad";
            // 
            // skyPanel1
            // 
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.btnCancel);
            this.skyPanel1.Controls.Add(this.lblHeader);
            this.skyPanel1.Controls.Add(this.btnOK);
            this.skyPanel1.Controls.Add(this.numpad);
            this.skyPanel1.Controls.Add(this.btnClear);
            this.skyPanel1.Controls.Add(this.panel4);
            this.skyPanel1.Controls.Add(this.btnSeperator2);
            this.skyPanel1.Name = "skyPanel1";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.DimGray;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // CashPaymentView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.skyPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CashPaymentView";
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.skyPanel1.ResumeLayout(false);
            this.skyPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel4;
        private atACCFramework.UserControls.TextBoxExt txtTendered;
        private atACCFramework.UserControls.atFlowLayoutPanel flowCurrency;
        private atACCFramework.UserControls.atNumericLabel lblChangeAmount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atNumericLabel lblNetAmount;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atLabel lblHeader;
        private atACCFramework.UserControls.atPOSButton btnClear;
        private Controls.NumKeyBoardPOS numpad;
        private Controls.SkyPanel skyPanel1;
        private System.Windows.Forms.Label label3;
        private atACCFramework.UserControls.TextBoxExt txtpaidfromhotel;
    }
}