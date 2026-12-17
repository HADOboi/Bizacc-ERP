namespace RMS.Forms
{
    partial class CardPaymentView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CardPaymentView));
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblhead = new RMS.Controls.SkyLabel();
            this.numpad = new RMS.Controls.NumKeyBoardPOS();
            this.lblBalanceAmount = new atACCFramework.UserControls.atNumericLabel();
            this.lblBalance = new System.Windows.Forms.Label();
            this.lblNetAmount = new atACCFramework.UserControls.atNumericLabel();
            this.label4 = new System.Windows.Forms.Label();
            this.txtcardNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblInstrumentNoCap = new System.Windows.Forms.Label();
            this.txtTendered = new atACCFramework.UserControls.TextBoxExt();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSelectCardType = new atACCFramework.UserControls.atPOSButton();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.btnSelectBank = new atACCFramework.UserControls.atPOSButton();
            this.label2 = new System.Windows.Forms.Label();
            this.txtpaidfromhotel = new atACCFramework.UserControls.TextBoxExt();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.skyPanel1.SuspendLayout();
            this.SuspendLayout();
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
            // lblhead
            // 
            resources.ApplyResources(this.lblhead, "lblhead");
            this.lblhead.Name = "lblhead";
            // 
            // numpad
            // 
            resources.ApplyResources(this.numpad, "numpad");
            this.numpad.BackColor = System.Drawing.Color.Transparent;
            this.numpad.Name = "numpad";
            // 
            // lblBalanceAmount
            // 
            resources.ApplyResources(this.lblBalanceAmount, "lblBalanceAmount");
            this.lblBalanceAmount.BackColor = System.Drawing.Color.White;
            this.lblBalanceAmount.Format = "N2";
            this.lblBalanceAmount.Name = "lblBalanceAmount";
            this.lblBalanceAmount.RequiredField = false;
            this.lblBalanceAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // lblBalance
            // 
            resources.ApplyResources(this.lblBalance, "lblBalance");
            this.lblBalance.ForeColor = System.Drawing.Color.Black;
            this.lblBalance.Name = "lblBalance";
            // 
            // lblNetAmount
            // 
            resources.ApplyResources(this.lblNetAmount, "lblNetAmount");
            this.lblNetAmount.BackColor = System.Drawing.Color.White;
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
            // txtcardNumber
            // 
            resources.ApplyResources(this.txtcardNumber, "txtcardNumber");
            this.txtcardNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtcardNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtcardNumber.Format = null;
            this.txtcardNumber.isAllowNegative = false;
            this.txtcardNumber.isAllowSpecialChar = false;
            this.txtcardNumber.isNumbersOnly = false;
            this.txtcardNumber.isNumeric = false;
            this.txtcardNumber.isTouchable = true;
            this.txtcardNumber.Name = "txtcardNumber";
            this.txtcardNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblInstrumentNoCap
            // 
            resources.ApplyResources(this.lblInstrumentNoCap, "lblInstrumentNoCap");
            this.lblInstrumentNoCap.ForeColor = System.Drawing.Color.Black;
            this.lblInstrumentNoCap.Name = "lblInstrumentNoCap";
            this.lblInstrumentNoCap.Click += new System.EventHandler(this.lblInstrumentNoCap_Click);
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
            this.txtTendered.isTouchable = true;
            this.txtTendered.Name = "txtTendered";
            this.txtTendered.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtTendered.TextChanged += new System.EventHandler(this.txtTendered_TextChanged);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // btnSelectCardType
            // 
            resources.ApplyResources(this.btnSelectCardType, "btnSelectCardType");
            this.btnSelectCardType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnSelectCardType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSelectCardType.FlatAppearance.BorderSize = 0;
            this.btnSelectCardType.ForeColor = System.Drawing.Color.White;
            this.btnSelectCardType.Name = "btnSelectCardType";
            this.btnSelectCardType.UseVisualStyleBackColor = false;
            this.btnSelectCardType.Click += new System.EventHandler(this.btnSelectCardType_Click);
            // 
            // skyPanel1
            // 
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.btnSelectBank);
            this.skyPanel1.Controls.Add(this.label2);
            this.skyPanel1.Controls.Add(this.txtpaidfromhotel);
            this.skyPanel1.Controls.Add(this.lblhead);
            this.skyPanel1.Controls.Add(this.btnCancel);
            this.skyPanel1.Controls.Add(this.btnSeperator2);
            this.skyPanel1.Controls.Add(this.btnOK);
            this.skyPanel1.Controls.Add(this.numpad);
            this.skyPanel1.Controls.Add(this.btnSelectCardType);
            this.skyPanel1.Controls.Add(this.label1);
            this.skyPanel1.Controls.Add(this.lblBalanceAmount);
            this.skyPanel1.Controls.Add(this.txtTendered);
            this.skyPanel1.Controls.Add(this.lblBalance);
            this.skyPanel1.Controls.Add(this.lblInstrumentNoCap);
            this.skyPanel1.Controls.Add(this.lblNetAmount);
            this.skyPanel1.Controls.Add(this.txtcardNumber);
            this.skyPanel1.Controls.Add(this.label4);
            this.skyPanel1.Name = "skyPanel1";
            // 
            // btnSelectBank
            // 
            resources.ApplyResources(this.btnSelectBank, "btnSelectBank");
            this.btnSelectBank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            this.btnSelectBank.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSelectBank.FlatAppearance.BorderSize = 0;
            this.btnSelectBank.ForeColor = System.Drawing.Color.White;
            this.btnSelectBank.Name = "btnSelectBank";
            this.btnSelectBank.UseVisualStyleBackColor = false;
            this.btnSelectBank.Click += new System.EventHandler(this.btnSelectBank_Click);
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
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
            // CardPaymentView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.skyPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CardPaymentView";
            this.skyPanel1.ResumeLayout(false);
            this.skyPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSeperator2;
        private Controls.SkyLabel lblhead;
        private Controls.NumKeyBoardPOS numpad;
        private atACCFramework.UserControls.atNumericLabel lblBalanceAmount;
        private System.Windows.Forms.Label lblBalance;
        private atACCFramework.UserControls.atNumericLabel lblNetAmount;
        private System.Windows.Forms.Label label4;
        private atACCFramework.UserControls.TextBoxExt txtcardNumber;
        private System.Windows.Forms.Label lblInstrumentNoCap;
        private atACCFramework.UserControls.TextBoxExt txtTendered;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atPOSButton btnSelectCardType;
        private System.Windows.Forms.Button btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private Controls.SkyPanel skyPanel1;
        private System.Windows.Forms.Label label2;
        private atACCFramework.UserControls.TextBoxExt txtpaidfromhotel;
        private atACCFramework.UserControls.atPOSButton btnSelectBank;
    }
}