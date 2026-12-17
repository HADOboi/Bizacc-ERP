namespace atACC.ANI.Transactions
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
            this.txtTendered = new atACCFramework.UserControls.TextBoxExt();
            this.label1 = new System.Windows.Forms.Label();
            this.lblInstrumentNoCap = new System.Windows.Forms.Label();
            this.txtInstrumentNo = new atACCFramework.UserControls.TextBoxExt();
            this.btnSelectCardType = new atACCFramework.UserControls.atPOSButton();
            this.lblInstrumentDateCap = new System.Windows.Forms.Label();
            this.chkInstrumentStatus = new atACCFramework.UserControls.CheckBoxTouch();
            this.lblNetAmount = new atACCFramework.UserControls.atNumericLabel();
            this.label4 = new System.Windows.Forms.Label();
            this.numkeypad = new atACCFramework.UserControls.NumKeyBoardPOS();
            this.lblHeader = new atACCFramework.UserControls.atLabel();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.dtInstrumentDate = new atACCFramework.UserControls.atDateTimePicker();
            this.btnClear = new atACCFramework.UserControls.atPOSButton();
            this.lblBalanceAmount = new atACCFramework.UserControls.atNumericLabel();
            this.lblBalance = new System.Windows.Forms.Label();
            this.lblColon1 = new atACCFramework.UserControls.atLabel();
            this.lblColon2 = new atACCFramework.UserControls.atLabel();
            this.btnPaymentTerminal = new atACCFramework.UserControls.atPOSButton();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.btnRequestPayment = new atACCFramework.UserControls.atButton();
            this.btnVerifyPayment = new atACCFramework.UserControls.atButton();
            this.txtissueingBank = new atACCFramework.UserControls.TextBoxExt();
            this.label2 = new System.Windows.Forms.Label();
            this.lblstatus = new System.Windows.Forms.Label();
            this.btnSelectBank = new atACCFramework.UserControls.atPOSButton();
            this.SuspendLayout();
            // 
            // txtTendered
            // 
            this.txtTendered.BackColor = System.Drawing.SystemColors.Window;
            this.txtTendered.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtTendered, "txtTendered");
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
            // lblInstrumentNoCap
            // 
            resources.ApplyResources(this.lblInstrumentNoCap, "lblInstrumentNoCap");
            this.lblInstrumentNoCap.ForeColor = System.Drawing.Color.Black;
            this.lblInstrumentNoCap.Name = "lblInstrumentNoCap";
            // 
            // txtInstrumentNo
            // 
            this.txtInstrumentNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtInstrumentNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtInstrumentNo, "txtInstrumentNo");
            this.txtInstrumentNo.Format = null;
            this.txtInstrumentNo.isAllowNegative = false;
            this.txtInstrumentNo.isAllowSpecialChar = false;
            this.txtInstrumentNo.isNumbersOnly = false;
            this.txtInstrumentNo.isNumeric = false;
            this.txtInstrumentNo.isTouchable = true;
            this.txtInstrumentNo.Name = "txtInstrumentNo";
            this.txtInstrumentNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // btnSelectCardType
            // 
            this.btnSelectCardType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            resources.ApplyResources(this.btnSelectCardType, "btnSelectCardType");
            this.btnSelectCardType.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSelectCardType.FlatAppearance.BorderSize = 0;
            this.btnSelectCardType.ForeColor = System.Drawing.Color.White;
            this.btnSelectCardType.Name = "btnSelectCardType";
            this.btnSelectCardType.UseVisualStyleBackColor = false;
            this.btnSelectCardType.Click += new System.EventHandler(this.btnSelectCardType_Click);
            // 
            // lblInstrumentDateCap
            // 
            resources.ApplyResources(this.lblInstrumentDateCap, "lblInstrumentDateCap");
            this.lblInstrumentDateCap.ForeColor = System.Drawing.Color.Black;
            this.lblInstrumentDateCap.Name = "lblInstrumentDateCap";
            // 
            // chkInstrumentStatus
            // 
            resources.ApplyResources(this.chkInstrumentStatus, "chkInstrumentStatus");
            this.chkInstrumentStatus.Name = "chkInstrumentStatus";
            this.chkInstrumentStatus.UseVisualStyleBackColor = true;
            // 
            // lblNetAmount
            // 
            this.lblNetAmount.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.lblNetAmount, "lblNetAmount");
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
            // numkeypad
            // 
            this.numkeypad.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.numkeypad, "numkeypad");
            this.numkeypad.Name = "numkeypad";
            // 
            // lblHeader
            // 
            resources.ApplyResources(this.lblHeader, "lblHeader");
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.RequiredField = false;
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
            // dtInstrumentDate
            // 
            this.dtInstrumentDate.BackColor = System.Drawing.Color.Transparent;
            this.dtInstrumentDate.CalendarFont = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtInstrumentDate.CalendarForeColor = System.Drawing.SystemColors.ControlText;
            this.dtInstrumentDate.CalendarMonthBackground = System.Drawing.SystemColors.Window;
            this.dtInstrumentDate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtInstrumentDate.CalendarTitleForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dtInstrumentDate.CalendarTrailingForeColor = System.Drawing.SystemColors.GrayText;
            this.dtInstrumentDate.Checked = true;
            resources.ApplyResources(this.dtInstrumentDate, "dtInstrumentDate");
            this.dtInstrumentDate.DisbaleDateTimeFormat = false;
            this.dtInstrumentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtInstrumentDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtInstrumentDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtInstrumentDate.Name = "dtInstrumentDate";
            this.dtInstrumentDate.Value = new System.DateTime(2019, 10, 26, 12, 13, 53, 997);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Gainsboro;
            resources.ApplyResources(this.btnClear, "btnClear");
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClear.Name = "btnClear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblBalanceAmount
            // 
            this.lblBalanceAmount.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.lblBalanceAmount, "lblBalanceAmount");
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
            // lblColon1
            // 
            resources.ApplyResources(this.lblColon1, "lblColon1");
            this.lblColon1.Name = "lblColon1";
            this.lblColon1.RequiredField = false;
            // 
            // lblColon2
            // 
            resources.ApplyResources(this.lblColon2, "lblColon2");
            this.lblColon2.Name = "lblColon2";
            this.lblColon2.RequiredField = false;
            // 
            // btnPaymentTerminal
            // 
            this.btnPaymentTerminal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            resources.ApplyResources(this.btnPaymentTerminal, "btnPaymentTerminal");
            this.btnPaymentTerminal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPaymentTerminal.FlatAppearance.BorderSize = 0;
            this.btnPaymentTerminal.ForeColor = System.Drawing.Color.White;
            this.btnPaymentTerminal.Name = "btnPaymentTerminal";
            this.btnPaymentTerminal.UseVisualStyleBackColor = false;
            this.btnPaymentTerminal.Click += new System.EventHandler(this.btnPaymentTerminal_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.DimGray;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnRequestPayment
            // 
            this.btnRequestPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnRequestPayment.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnRequestPayment, "btnRequestPayment");
            this.btnRequestPayment.ForeColor = System.Drawing.Color.White;
            this.btnRequestPayment.Name = "btnRequestPayment";
            this.btnRequestPayment.UseVisualStyleBackColor = false;
            this.btnRequestPayment.Click += new System.EventHandler(this.btnRequestPayment_Click);
            // 
            // btnVerifyPayment
            // 
            this.btnVerifyPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnVerifyPayment.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnVerifyPayment, "btnVerifyPayment");
            this.btnVerifyPayment.ForeColor = System.Drawing.Color.White;
            this.btnVerifyPayment.Name = "btnVerifyPayment";
            this.btnVerifyPayment.UseVisualStyleBackColor = false;
            this.btnVerifyPayment.Click += new System.EventHandler(this.btnVerify_Click);
            // 
            // txtissueingBank
            // 
            this.txtissueingBank.BackColor = System.Drawing.SystemColors.Window;
            this.txtissueingBank.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtissueingBank, "txtissueingBank");
            this.txtissueingBank.Format = null;
            this.txtissueingBank.isAllowNegative = false;
            this.txtissueingBank.isAllowSpecialChar = false;
            this.txtissueingBank.isNumbersOnly = false;
            this.txtissueingBank.isNumeric = false;
            this.txtissueingBank.isTouchable = true;
            this.txtissueingBank.Name = "txtissueingBank";
            this.txtissueingBank.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // lblstatus
            // 
            resources.ApplyResources(this.lblstatus, "lblstatus");
            this.lblstatus.BackColor = System.Drawing.Color.Transparent;
            this.lblstatus.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblstatus.Name = "lblstatus";
            // 
            // btnSelectBank
            // 
            this.btnSelectBank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(55)))), ((int)(((byte)(81)))));
            resources.ApplyResources(this.btnSelectBank, "btnSelectBank");
            this.btnSelectBank.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSelectBank.FlatAppearance.BorderSize = 0;
            this.btnSelectBank.ForeColor = System.Drawing.Color.White;
            this.btnSelectBank.Name = "btnSelectBank";
            this.btnSelectBank.UseVisualStyleBackColor = false;
            this.btnSelectBank.Click += new System.EventHandler(this.btnSelectBank_Click);
            // 
            // CardPaymentView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(254)))), ((int)(((byte)(254)))));
            this.Controls.Add(this.btnSelectBank);
            this.Controls.Add(this.lblstatus);
            this.Controls.Add(this.txtissueingBank);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnVerifyPayment);
            this.Controls.Add(this.btnRequestPayment);
            this.Controls.Add(this.btnPaymentTerminal);
            this.Controls.Add(this.lblColon2);
            this.Controls.Add(this.lblColon1);
            this.Controls.Add(this.lblBalanceAmount);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dtInstrumentDate);
            this.Controls.Add(this.btnSeperator2);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.numkeypad);
            this.Controls.Add(this.lblNetAmount);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.chkInstrumentStatus);
            this.Controls.Add(this.btnSelectCardType);
            this.Controls.Add(this.txtInstrumentNo);
            this.Controls.Add(this.lblInstrumentNoCap);
            this.Controls.Add(this.txtTendered);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblInstrumentDateCap);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CardPaymentView";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CardPaymentView_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.TextBoxExt txtTendered;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblInstrumentNoCap;
        private atACCFramework.UserControls.TextBoxExt txtInstrumentNo;
        private atACCFramework.UserControls.atPOSButton btnSelectCardType;
        private System.Windows.Forms.Label lblInstrumentDateCap;
        private atACCFramework.UserControls.CheckBoxTouch chkInstrumentStatus;
        private atACCFramework.UserControls.atNumericLabel lblNetAmount;
        private System.Windows.Forms.Label label4;
        private atACCFramework.UserControls.NumKeyBoardPOS numkeypad;
        private atACCFramework.UserControls.atLabel lblHeader;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atDateTimePicker dtInstrumentDate;
        private System.Windows.Forms.Button btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atPOSButton btnClear;
        private atACCFramework.UserControls.atNumericLabel lblBalanceAmount;
        private System.Windows.Forms.Label lblBalance;
        private atACCFramework.UserControls.atLabel lblColon1;
        private atACCFramework.UserControls.atLabel lblColon2;
        private atACCFramework.UserControls.atPOSButton btnPaymentTerminal;
        private atACCFramework.UserControls.atButton btnRequestPayment;
        private atACCFramework.UserControls.atButton btnVerifyPayment;
        private atACCFramework.UserControls.TextBoxExt txtissueingBank;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblstatus;
        private atACCFramework.UserControls.atPOSButton btnSelectBank;
    }
}