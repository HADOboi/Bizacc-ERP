namespace atACC.ANI.Transactions
{
    partial class QuickPayView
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QuickPayView));
            this.pnlBottom = new atACCFramework.UserControls.atPanel();
            this.btnOKSave = new atACCFramework.UserControls.atButton();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.txtRoundoff = new atACCFramework.UserControls.TextBoxExt();
            this.txtCash = new atACCFramework.UserControls.TextBoxExt();
            this.txtCard = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.cmbCardType = new atACCFramework.UserControls.ComboBoxExt();
            this.txtCardNo = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.lblBalance = new atACCFramework.UserControls.atNumericLabel();
            this.atLabel6 = new atACCFramework.UserControls.atLabel();
            this.chkCash = new System.Windows.Forms.CheckBox();
            this.chkCard = new System.Windows.Forms.CheckBox();
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.toolTipQP = new System.Windows.Forms.ToolTip(this.components);
            this.chkBank = new System.Windows.Forms.CheckBox();
            this.txtBank = new atACCFramework.UserControls.TextBoxExt();
            this.pnlBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.pnlBottom.BackColor = System.Drawing.SystemColors.Window;
            this.pnlBottom.Controls.Add(this.btnOKSave);
            this.pnlBottom.Controls.Add(this.btnCancel);
            this.pnlBottom.Controls.Add(this.btnOK);
            this.pnlBottom.Name = "pnlBottom";
            // 
            // btnOKSave
            // 
            resources.ApplyResources(this.btnOKSave, "btnOKSave");
            this.btnOKSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOKSave.FlatAppearance.BorderSize = 0;
            this.btnOKSave.ForeColor = System.Drawing.Color.White;
            this.btnOKSave.Name = "btnOKSave";
            this.btnOKSave.UseVisualStyleBackColor = false;
            this.btnOKSave.Click += new System.EventHandler(this.btnOKSave_Click);
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.toolTipQP.SetToolTip(this.btnCancel, resources.GetString("btnCancel.ToolTip"));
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
            this.toolTipQP.SetToolTip(this.btnOK, resources.GetString("btnOK.ToolTip"));
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // txtRoundoff
            // 
            this.txtRoundoff.BackColor = System.Drawing.SystemColors.Window;
            this.txtRoundoff.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtRoundoff, "txtRoundoff");
            this.txtRoundoff.Format = null;
            this.txtRoundoff.isAllowNegative = true;
            this.txtRoundoff.isAllowSpecialChar = false;
            this.txtRoundoff.isNumbersOnly = false;
            this.txtRoundoff.isNumeric = true;
            this.txtRoundoff.isReverseSign = false;
            this.txtRoundoff.isTouchable = false;
            this.txtRoundoff.Name = "txtRoundoff";
            this.txtRoundoff.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtRoundoff.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtRoundoff.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtRoundoff_KeyUp);
            // 
            // txtCash
            // 
            this.txtCash.BackColor = System.Drawing.SystemColors.Window;
            this.txtCash.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtCash, "txtCash");
            this.txtCash.Format = null;
            this.txtCash.isAllowNegative = false;
            this.txtCash.isAllowSpecialChar = false;
            this.txtCash.isNumbersOnly = false;
            this.txtCash.isNumeric = true;
            this.txtCash.isReverseSign = false;
            this.txtCash.isTouchable = false;
            this.txtCash.Name = "txtCash";
            this.txtCash.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCash.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCash.TextChanged += new System.EventHandler(this.txtCash_TextChanged);
            this.txtCash.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCash_KeyPress);
            this.txtCash.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtCash_KeyUp);
            // 
            // txtCard
            // 
            this.txtCard.BackColor = System.Drawing.SystemColors.Window;
            this.txtCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtCard, "txtCard");
            this.txtCard.Format = null;
            this.txtCard.isAllowNegative = false;
            this.txtCard.isAllowSpecialChar = false;
            this.txtCard.isNumbersOnly = false;
            this.txtCard.isNumeric = true;
            this.txtCard.isReverseSign = false;
            this.txtCard.isTouchable = false;
            this.txtCard.Name = "txtCard";
            this.txtCard.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCard.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCard.TextChanged += new System.EventHandler(this.txtCard_TextChanged);
            this.txtCard.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCard_KeyPress);
            this.txtCard.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtCard_KeyUp);
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.atLabel4.Editable = false;
            this.atLabel4.Edited = false;
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // cmbCardType
            // 
            this.cmbCardType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCardType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCardType.DropDownHeight = 300;
            this.cmbCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbCardType, "cmbCardType");
            this.cmbCardType.FormattingEnabled = true;
            this.cmbCardType.Name = "cmbCardType";
            // 
            // txtCardNo
            // 
            this.txtCardNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtCardNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtCardNo, "txtCardNo");
            this.txtCardNo.Format = null;
            this.txtCardNo.isAllowNegative = false;
            this.txtCardNo.isAllowSpecialChar = false;
            this.txtCardNo.isNumbersOnly = true;
            this.txtCardNo.isNumeric = false;
            this.txtCardNo.isReverseSign = false;
            this.txtCardNo.isTouchable = false;
            this.txtCardNo.Name = "txtCardNo";
            this.txtCardNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCardNo.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Editable = false;
            this.atLabel5.Edited = false;
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // lblBalance
            // 
            this.lblBalance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBalance.Editable = false;
            this.lblBalance.Edited = false;
            resources.ApplyResources(this.lblBalance, "lblBalance");
            this.lblBalance.ForeColor = System.Drawing.Color.Black;
            this.lblBalance.Format = "N2";
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.RequiredField = false;
            this.lblBalance.UseCompatibleTextRendering = true;
            this.lblBalance.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel6
            // 
            resources.ApplyResources(this.atLabel6, "atLabel6");
            this.atLabel6.Editable = false;
            this.atLabel6.Edited = false;
            this.atLabel6.Name = "atLabel6";
            this.atLabel6.RequiredField = false;
            // 
            // chkCash
            // 
            resources.ApplyResources(this.chkCash, "chkCash");
            this.chkCash.Name = "chkCash";
            this.toolTipQP.SetToolTip(this.chkCash, resources.GetString("chkCash.ToolTip"));
            this.chkCash.UseVisualStyleBackColor = true;
            this.chkCash.CheckedChanged += new System.EventHandler(this.chkCash_CheckedChanged);
            // 
            // chkCard
            // 
            resources.ApplyResources(this.chkCard, "chkCard");
            this.chkCard.Name = "chkCard";
            this.toolTipQP.SetToolTip(this.chkCard, resources.GetString("chkCard.ToolTip"));
            this.chkCard.UseVisualStyleBackColor = true;
            this.chkCard.CheckedChanged += new System.EventHandler(this.chkCard_CheckedChanged);
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Editable = false;
            this.lblHeading.Edited = false;
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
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
            // chkBank
            // 
            resources.ApplyResources(this.chkBank, "chkBank");
            this.chkBank.Name = "chkBank";
            this.toolTipQP.SetToolTip(this.chkBank, resources.GetString("chkBank.ToolTip"));
            this.chkBank.UseVisualStyleBackColor = true;
            this.chkBank.CheckedChanged += new System.EventHandler(this.chkBank_CheckedChanged);
            // 
            // txtBank
            // 
            this.txtBank.BackColor = System.Drawing.SystemColors.Window;
            this.txtBank.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtBank, "txtBank");
            this.txtBank.Format = null;
            this.txtBank.isAllowNegative = false;
            this.txtBank.isAllowSpecialChar = false;
            this.txtBank.isNumbersOnly = false;
            this.txtBank.isNumeric = true;
            this.txtBank.isReverseSign = false;
            this.txtBank.isTouchable = false;
            this.txtBank.Name = "txtBank";
            this.txtBank.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtBank.Value2 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtBank.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCard_KeyPress);
            this.txtBank.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtBank_KeyUp);
            // 
            // QuickPayView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.chkBank);
            this.Controls.Add(this.txtBank);
            this.Controls.Add(this.btnSeperator2);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.chkCard);
            this.Controls.Add(this.chkCash);
            this.Controls.Add(this.atLabel6);
            this.Controls.Add(this.lblBalance);
            this.Controls.Add(this.atLabel5);
            this.Controls.Add(this.txtCardNo);
            this.Controls.Add(this.cmbCardType);
            this.Controls.Add(this.atLabel4);
            this.Controls.Add(this.txtCard);
            this.Controls.Add(this.txtCash);
            this.Controls.Add(this.txtRoundoff);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.pnlBottom);
            this.KeyPreview = true;
            this.Name = "QuickPayView";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.QuickPayView_KeyDown);
            this.pnlBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlBottom;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtRoundoff;
        private atACCFramework.UserControls.TextBoxExt txtCash;
        private atACCFramework.UserControls.TextBoxExt txtCard;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.ComboBoxExt cmbCardType;
        private atACCFramework.UserControls.TextBoxExt txtCardNo;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.atNumericLabel lblBalance;
        private atACCFramework.UserControls.atLabel atLabel6;
        private System.Windows.Forms.CheckBox chkCash;
        private System.Windows.Forms.CheckBox chkCard;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private System.Windows.Forms.ToolTip toolTipQP;
        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atButton btnOKSave;
        private System.Windows.Forms.CheckBox chkBank;
        private atACCFramework.UserControls.TextBoxExt txtBank;
    }
}