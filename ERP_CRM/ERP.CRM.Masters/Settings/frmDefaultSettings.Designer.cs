namespace atACC.CRM.Masters
{
    partial class frmDefaultSettings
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
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.txtTokenResetAfter = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.lblTokenNumber = new atACCFramework.UserControls.atLabel();
            this.txtTokenNumber = new atACCFramework.UserControls.TextBoxExt();
            this.lblWarrantyPeriod = new atACCFramework.UserControls.atLabel();
            this.cmbWarrantyType = new atACCFramework.UserControls.ComboBoxExt();
            this.txtWarrantyPeriod = new atACCFramework.UserControls.TextBoxExt();
            this.lblCardType = new atACCFramework.UserControls.atLabel();
            this.button1 = new System.Windows.Forms.Button();
            this.lblGeneral = new atACCFramework.UserControls.atLabel();
            this.cmbCreditCardType = new atACCFramework.UserControls.ComboBoxExt();
            this.lblEWallet = new atACCFramework.UserControls.atLabel();
            this.lblOnlineBanking = new atACCFramework.UserControls.atLabel();
            this.lblDD = new atACCFramework.UserControls.atLabel();
            this.lblCheque = new atACCFramework.UserControls.atLabel();
            this.lblCard = new atACCFramework.UserControls.atLabel();
            this.lblCash = new atACCFramework.UserControls.atLabel();
            this.cmbEWallet = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbOnlineBanking = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbCreditCard = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbDD = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbCheque = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbCash = new atACCFramework.UserControls.ComboBoxExt();
            this.btnSeperator5 = new System.Windows.Forms.Button();
            this.lblPayment = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.txtTokenResetAfter);
            this.pnlMain.Controls.Add(this.atLabel1);
            this.pnlMain.Controls.Add(this.lblTokenNumber);
            this.pnlMain.Controls.Add(this.txtTokenNumber);
            this.pnlMain.Controls.Add(this.lblWarrantyPeriod);
            this.pnlMain.Controls.Add(this.cmbWarrantyType);
            this.pnlMain.Controls.Add(this.txtWarrantyPeriod);
            this.pnlMain.Controls.Add(this.lblCardType);
            this.pnlMain.Controls.Add(this.button1);
            this.pnlMain.Controls.Add(this.lblGeneral);
            this.pnlMain.Controls.Add(this.cmbCreditCardType);
            this.pnlMain.Controls.Add(this.lblEWallet);
            this.pnlMain.Controls.Add(this.lblOnlineBanking);
            this.pnlMain.Controls.Add(this.lblDD);
            this.pnlMain.Controls.Add(this.lblCheque);
            this.pnlMain.Controls.Add(this.lblCard);
            this.pnlMain.Controls.Add(this.lblCash);
            this.pnlMain.Controls.Add(this.cmbEWallet);
            this.pnlMain.Controls.Add(this.cmbOnlineBanking);
            this.pnlMain.Controls.Add(this.cmbCreditCard);
            this.pnlMain.Controls.Add(this.cmbDD);
            this.pnlMain.Controls.Add(this.cmbCheque);
            this.pnlMain.Controls.Add(this.cmbCash);
            this.pnlMain.Controls.Add(this.btnSeperator5);
            this.pnlMain.Controls.Add(this.lblPayment);
            this.pnlMain.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMain.Location = new System.Drawing.Point(3, 41);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(494, 384);
            this.pnlMain.TabIndex = 0;
            // 
            // txtTokenResetAfter
            // 
            this.txtTokenResetAfter.BackColor = System.Drawing.SystemColors.Window;
            this.txtTokenResetAfter.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTokenResetAfter.Format = null;
            this.txtTokenResetAfter.isAllowNegative = false;
            this.txtTokenResetAfter.isAllowSpecialChar = false;
            this.txtTokenResetAfter.isNumbersOnly = true;
            this.txtTokenResetAfter.isNumeric = false;
            this.txtTokenResetAfter.isTouchable = false;
            this.txtTokenResetAfter.Location = new System.Drawing.Point(369, 348);
            this.txtTokenResetAfter.Name = "txtTokenResetAfter";
            this.txtTokenResetAfter.Size = new System.Drawing.Size(85, 18);
            this.txtTokenResetAfter.TabIndex = 10;
            this.txtTokenResetAfter.Text = "0";
            this.txtTokenResetAfter.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtTokenResetAfter.WaterMark = null;
            // 
            // atLabel1
            // 
            this.atLabel1.AutoSize = true;
            this.atLabel1.Location = new System.Drawing.Point(244, 348);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            this.atLabel1.Size = new System.Drawing.Size(119, 18);
            this.atLabel1.TabIndex = 206;
            this.atLabel1.Text = "Reset After (Days) :";
            // 
            // lblTokenNumber
            // 
            this.lblTokenNumber.AutoSize = true;
            this.lblTokenNumber.Location = new System.Drawing.Point(44, 344);
            this.lblTokenNumber.Name = "lblTokenNumber";
            this.lblTokenNumber.RequiredField = false;
            this.lblTokenNumber.Size = new System.Drawing.Size(104, 18);
            this.lblTokenNumber.TabIndex = 204;
            this.lblTokenNumber.Text = "Token Number :";
            // 
            // txtTokenNumber
            // 
            this.txtTokenNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtTokenNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTokenNumber.Format = null;
            this.txtTokenNumber.isAllowNegative = false;
            this.txtTokenNumber.isAllowSpecialChar = false;
            this.txtTokenNumber.isNumbersOnly = true;
            this.txtTokenNumber.isNumeric = false;
            this.txtTokenNumber.isTouchable = false;
            this.txtTokenNumber.Location = new System.Drawing.Point(154, 348);
            this.txtTokenNumber.Name = "txtTokenNumber";
            this.txtTokenNumber.Size = new System.Drawing.Size(85, 18);
            this.txtTokenNumber.TabIndex = 9;
            this.txtTokenNumber.Text = "0";
            this.txtTokenNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtTokenNumber.WaterMark = null;
            // 
            // lblWarrantyPeriod
            // 
            this.lblWarrantyPeriod.AutoSize = true;
            this.lblWarrantyPeriod.Location = new System.Drawing.Point(36, 315);
            this.lblWarrantyPeriod.Name = "lblWarrantyPeriod";
            this.lblWarrantyPeriod.RequiredField = false;
            this.lblWarrantyPeriod.Size = new System.Drawing.Size(112, 18);
            this.lblWarrantyPeriod.TabIndex = 202;
            this.lblWarrantyPeriod.Text = "Warranty Period :";
            // 
            // cmbWarrantyType
            // 
            this.cmbWarrantyType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbWarrantyType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbWarrantyType.DropDownHeight = 300;
            this.cmbWarrantyType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWarrantyType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbWarrantyType.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbWarrantyType.FormattingEnabled = true;
            this.cmbWarrantyType.IntegralHeight = false;
            this.cmbWarrantyType.Location = new System.Drawing.Point(284, 313);
            this.cmbWarrantyType.Name = "cmbWarrantyType";
            this.cmbWarrantyType.Size = new System.Drawing.Size(170, 26);
            this.cmbWarrantyType.TabIndex = 8;
            // 
            // txtWarrantyPeriod
            // 
            this.txtWarrantyPeriod.BackColor = System.Drawing.SystemColors.Window;
            this.txtWarrantyPeriod.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtWarrantyPeriod.Format = null;
            this.txtWarrantyPeriod.isAllowNegative = false;
            this.txtWarrantyPeriod.isAllowSpecialChar = false;
            this.txtWarrantyPeriod.isNumbersOnly = true;
            this.txtWarrantyPeriod.isNumeric = false;
            this.txtWarrantyPeriod.isTouchable = false;
            this.txtWarrantyPeriod.Location = new System.Drawing.Point(154, 320);
            this.txtWarrantyPeriod.Name = "txtWarrantyPeriod";
            this.txtWarrantyPeriod.Size = new System.Drawing.Size(124, 18);
            this.txtWarrantyPeriod.TabIndex = 7;
            this.txtWarrantyPeriod.Text = "0";
            this.txtWarrantyPeriod.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtWarrantyPeriod.WaterMark = null;
            // 
            // lblCardType
            // 
            this.lblCardType.AutoSize = true;
            this.lblCardType.Location = new System.Drawing.Point(74, 286);
            this.lblCardType.Name = "lblCardType";
            this.lblCardType.RequiredField = false;
            this.lblCardType.Size = new System.Drawing.Size(74, 18);
            this.lblCardType.TabIndex = 199;
            this.lblCardType.Text = "Card Type :";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DarkGray;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.button1.Location = new System.Drawing.Point(12, 258);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(107, 1);
            this.button1.TabIndex = 198;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // lblGeneral
            // 
            this.lblGeneral.AutoSize = true;
            this.lblGeneral.BackColor = System.Drawing.Color.Transparent;
            this.lblGeneral.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold);
            this.lblGeneral.ForeColor = System.Drawing.Color.Black;
            this.lblGeneral.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblGeneral.Location = new System.Drawing.Point(15, 233);
            this.lblGeneral.Name = "lblGeneral";
            this.lblGeneral.RequiredField = false;
            this.lblGeneral.Size = new System.Drawing.Size(73, 22);
            this.lblGeneral.TabIndex = 197;
            this.lblGeneral.Text = "General";
            // 
            // cmbCreditCardType
            // 
            this.cmbCreditCardType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCreditCardType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCreditCardType.DropDownHeight = 300;
            this.cmbCreditCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCreditCardType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCreditCardType.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbCreditCardType.FormattingEnabled = true;
            this.cmbCreditCardType.IntegralHeight = false;
            this.cmbCreditCardType.Location = new System.Drawing.Point(154, 283);
            this.cmbCreditCardType.Name = "cmbCreditCardType";
            this.cmbCreditCardType.Size = new System.Drawing.Size(300, 26);
            this.cmbCreditCardType.TabIndex = 6;
            // 
            // lblEWallet
            // 
            this.lblEWallet.AutoSize = true;
            this.lblEWallet.Location = new System.Drawing.Point(90, 190);
            this.lblEWallet.Name = "lblEWallet";
            this.lblEWallet.RequiredField = false;
            this.lblEWallet.Size = new System.Drawing.Size(58, 18);
            this.lblEWallet.TabIndex = 195;
            this.lblEWallet.Text = "EWallet :";
            // 
            // lblOnlineBanking
            // 
            this.lblOnlineBanking.AutoSize = true;
            this.lblOnlineBanking.Location = new System.Drawing.Point(44, 160);
            this.lblOnlineBanking.Name = "lblOnlineBanking";
            this.lblOnlineBanking.RequiredField = false;
            this.lblOnlineBanking.Size = new System.Drawing.Size(104, 18);
            this.lblOnlineBanking.TabIndex = 194;
            this.lblOnlineBanking.Text = "Online Banking :";
            // 
            // lblDD
            // 
            this.lblDD.AutoSize = true;
            this.lblDD.Location = new System.Drawing.Point(116, 133);
            this.lblDD.Name = "lblDD";
            this.lblDD.RequiredField = false;
            this.lblDD.Size = new System.Drawing.Size(32, 18);
            this.lblDD.TabIndex = 193;
            this.lblDD.Text = "DD :";
            // 
            // lblCheque
            // 
            this.lblCheque.AutoSize = true;
            this.lblCheque.Location = new System.Drawing.Point(88, 103);
            this.lblCheque.Name = "lblCheque";
            this.lblCheque.RequiredField = false;
            this.lblCheque.Size = new System.Drawing.Size(60, 18);
            this.lblCheque.TabIndex = 192;
            this.lblCheque.Text = "Cheque :";
            // 
            // lblCard
            // 
            this.lblCard.AutoSize = true;
            this.lblCard.Location = new System.Drawing.Point(24, 73);
            this.lblCard.Name = "lblCard";
            this.lblCard.RequiredField = false;
            this.lblCard.Size = new System.Drawing.Size(124, 18);
            this.lblCard.TabIndex = 191;
            this.lblCard.Text = "Credit / Debit Card :";
            // 
            // lblCash
            // 
            this.lblCash.AutoSize = true;
            this.lblCash.Location = new System.Drawing.Point(105, 43);
            this.lblCash.Name = "lblCash";
            this.lblCash.RequiredField = false;
            this.lblCash.Size = new System.Drawing.Size(43, 18);
            this.lblCash.TabIndex = 190;
            this.lblCash.Text = "Cash :";
            // 
            // cmbEWallet
            // 
            this.cmbEWallet.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbEWallet.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbEWallet.DropDownHeight = 300;
            this.cmbEWallet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEWallet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbEWallet.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbEWallet.FormattingEnabled = true;
            this.cmbEWallet.IntegralHeight = false;
            this.cmbEWallet.Location = new System.Drawing.Point(154, 187);
            this.cmbEWallet.Name = "cmbEWallet";
            this.cmbEWallet.Size = new System.Drawing.Size(300, 26);
            this.cmbEWallet.TabIndex = 5;
            // 
            // cmbOnlineBanking
            // 
            this.cmbOnlineBanking.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbOnlineBanking.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbOnlineBanking.DropDownHeight = 300;
            this.cmbOnlineBanking.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOnlineBanking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbOnlineBanking.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbOnlineBanking.FormattingEnabled = true;
            this.cmbOnlineBanking.IntegralHeight = false;
            this.cmbOnlineBanking.Location = new System.Drawing.Point(154, 157);
            this.cmbOnlineBanking.Name = "cmbOnlineBanking";
            this.cmbOnlineBanking.Size = new System.Drawing.Size(300, 26);
            this.cmbOnlineBanking.TabIndex = 4;
            // 
            // cmbCreditCard
            // 
            this.cmbCreditCard.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCreditCard.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCreditCard.DropDownHeight = 300;
            this.cmbCreditCard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCreditCard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCreditCard.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbCreditCard.FormattingEnabled = true;
            this.cmbCreditCard.IntegralHeight = false;
            this.cmbCreditCard.Location = new System.Drawing.Point(154, 70);
            this.cmbCreditCard.Name = "cmbCreditCard";
            this.cmbCreditCard.Size = new System.Drawing.Size(300, 26);
            this.cmbCreditCard.TabIndex = 1;
            // 
            // cmbDD
            // 
            this.cmbDD.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbDD.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbDD.DropDownHeight = 300;
            this.cmbDD.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDD.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbDD.FormattingEnabled = true;
            this.cmbDD.IntegralHeight = false;
            this.cmbDD.Location = new System.Drawing.Point(154, 130);
            this.cmbDD.Name = "cmbDD";
            this.cmbDD.Size = new System.Drawing.Size(300, 26);
            this.cmbDD.TabIndex = 3;
            // 
            // cmbCheque
            // 
            this.cmbCheque.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCheque.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCheque.DropDownHeight = 300;
            this.cmbCheque.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCheque.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCheque.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbCheque.FormattingEnabled = true;
            this.cmbCheque.IntegralHeight = false;
            this.cmbCheque.Location = new System.Drawing.Point(154, 100);
            this.cmbCheque.Name = "cmbCheque";
            this.cmbCheque.Size = new System.Drawing.Size(300, 26);
            this.cmbCheque.TabIndex = 2;
            // 
            // cmbCash
            // 
            this.cmbCash.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCash.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCash.DropDownHeight = 300;
            this.cmbCash.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCash.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbCash.FormattingEnabled = true;
            this.cmbCash.IntegralHeight = false;
            this.cmbCash.Location = new System.Drawing.Point(154, 40);
            this.cmbCash.Name = "cmbCash";
            this.cmbCash.Size = new System.Drawing.Size(300, 26);
            this.cmbCash.TabIndex = 0;
            // 
            // btnSeperator5
            // 
            this.btnSeperator5.BackColor = System.Drawing.Color.DarkGray;
            this.btnSeperator5.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.btnSeperator5.FlatAppearance.BorderSize = 0;
            this.btnSeperator5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeperator5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSeperator5.Location = new System.Drawing.Point(19, 31);
            this.btnSeperator5.Name = "btnSeperator5";
            this.btnSeperator5.Size = new System.Drawing.Size(173, 1);
            this.btnSeperator5.TabIndex = 189;
            this.btnSeperator5.UseVisualStyleBackColor = false;
            // 
            // lblPayment
            // 
            this.lblPayment.AutoSize = true;
            this.lblPayment.BackColor = System.Drawing.Color.Transparent;
            this.lblPayment.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold);
            this.lblPayment.ForeColor = System.Drawing.Color.Black;
            this.lblPayment.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblPayment.Location = new System.Drawing.Point(22, 6);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.RequiredField = false;
            this.lblPayment.Size = new System.Drawing.Size(160, 22);
            this.lblPayment.TabIndex = 188;
            this.lblPayment.Text = "Payment Accounts";
            // 
            // frmDefaultSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 470);
            this.Controls.Add(this.pnlMain);
            this.Name = "frmDefaultSettings";
            this.NewRecord = true;
            this.Text = "Default Settings";
            this.atOkClick += new atACCFramework.BaseClasses.OKClickEventHandler(this.frmDefaultSettings_atOkClick);
            this.atCancelClick += new atACCFramework.BaseClasses.CancelClickEventHandler(this.frmDefaultSettings_atCancelClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateOKClickHandler(this.frmDefaultSettings_atValidate);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.frmDefaultSettings_atInitialise);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblEWallet;
        private atACCFramework.UserControls.atLabel lblOnlineBanking;
        private atACCFramework.UserControls.atLabel lblDD;
        private atACCFramework.UserControls.atLabel lblCheque;
        private atACCFramework.UserControls.atLabel lblCard;
        private atACCFramework.UserControls.atLabel lblCash;
        private atACCFramework.UserControls.ComboBoxExt cmbEWallet;
        private atACCFramework.UserControls.ComboBoxExt cmbOnlineBanking;
        private atACCFramework.UserControls.ComboBoxExt cmbCreditCard;
        private atACCFramework.UserControls.ComboBoxExt cmbDD;
        private atACCFramework.UserControls.ComboBoxExt cmbCheque;
        private atACCFramework.UserControls.ComboBoxExt cmbCash;
        private System.Windows.Forms.Button btnSeperator5;
        private atACCFramework.UserControls.atLabel lblPayment;
        private atACCFramework.UserControls.atLabel lblCardType;
        private System.Windows.Forms.Button button1;
        private atACCFramework.UserControls.atLabel lblGeneral;
        private atACCFramework.UserControls.ComboBoxExt cmbCreditCardType;
        private atACCFramework.UserControls.TextBoxExt txtWarrantyPeriod;
        private atACCFramework.UserControls.TextBoxExt txtTokenNumber;
        private atACCFramework.UserControls.atLabel lblWarrantyPeriod;
        private atACCFramework.UserControls.ComboBoxExt cmbWarrantyType;
        private atACCFramework.UserControls.atLabel lblTokenNumber;
        private atACCFramework.UserControls.TextBoxExt txtTokenResetAfter;
        private atACCFramework.UserControls.atLabel atLabel1;
    }
}