namespace atACC.ANI.Transactions
{
    partial class DiscountVoucherControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnHistory = new atACCFramework.UserControls.atButton();
            this.txtDiscount = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.txtAvailableDiscount = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.txtMobile = new atACCFramework.UserControls.TextBoxExt();
            this.lblMobileNo = new atACCFramework.UserControls.atLabel();
            this.btnNewCustomer = new atACCFramework.UserControls.atButton();
            this.SuspendLayout();
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnHistory.FlatAppearance.BorderSize = 0;
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnHistory.ForeColor = System.Drawing.Color.White;
            this.btnHistory.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnHistory.Location = new System.Drawing.Point(274, 31);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(23, 23);
            this.btnHistory.TabIndex = 100;
            this.btnHistory.TabStop = false;
            this.btnHistory.Text = "H";
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // txtDiscount
            // 
            this.txtDiscount.BackColor = System.Drawing.SystemColors.Window;
            this.txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDiscount.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.txtDiscount.Format = null;
            this.txtDiscount.isAllowNegative = false;
            this.txtDiscount.isAllowSpecialChar = false;
            this.txtDiscount.isNumbersOnly = false;
            this.txtDiscount.isNumeric = true;
            this.txtDiscount.isTouchable = false;
            this.txtDiscount.Location = new System.Drawing.Point(384, 6);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(134, 18);
            this.txtDiscount.TabIndex = 98;
            this.txtDiscount.Text = "0";
            this.txtDiscount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDiscount.WaterMark = null;
            this.txtDiscount.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtDiscount_KeyUp);
            // 
            // atLabel2
            // 
            this.atLabel2.AutoSize = true;
            this.atLabel2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel2.Location = new System.Drawing.Point(311, 5);
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            this.atLabel2.Size = new System.Drawing.Size(67, 18);
            this.atLabel2.TabIndex = 99;
            this.atLabel2.Text = "Discount :";
            // 
            // txtAvailableDiscount
            // 
            this.txtAvailableDiscount.BackColor = System.Drawing.SystemColors.Window;
            this.txtAvailableDiscount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAvailableDiscount.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.txtAvailableDiscount.Format = null;
            this.txtAvailableDiscount.isAllowNegative = false;
            this.txtAvailableDiscount.isAllowSpecialChar = false;
            this.txtAvailableDiscount.isNumbersOnly = false;
            this.txtAvailableDiscount.isNumeric = true;
            this.txtAvailableDiscount.isTouchable = false;
            this.txtAvailableDiscount.Location = new System.Drawing.Point(132, 33);
            this.txtAvailableDiscount.Name = "txtAvailableDiscount";
            this.txtAvailableDiscount.ReadOnly = true;
            this.txtAvailableDiscount.Size = new System.Drawing.Size(136, 18);
            this.txtAvailableDiscount.TabIndex = 96;
            this.txtAvailableDiscount.Text = "0";
            this.txtAvailableDiscount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAvailableDiscount.WaterMark = null;
            // 
            // atLabel1
            // 
            this.atLabel1.AutoSize = true;
            this.atLabel1.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.atLabel1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.atLabel1.Location = new System.Drawing.Point(3, 31);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            this.atLabel1.Size = new System.Drawing.Size(123, 18);
            this.atLabel1.TabIndex = 97;
            this.atLabel1.Text = "Available Discount :";
            // 
            // txtMobile
            // 
            this.txtMobile.BackColor = System.Drawing.SystemColors.Window;
            this.txtMobile.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMobile.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.txtMobile.Format = null;
            this.txtMobile.isAllowNegative = false;
            this.txtMobile.isAllowSpecialChar = false;
            this.txtMobile.isNumbersOnly = false;
            this.txtMobile.isNumeric = false;
            this.txtMobile.isTouchable = false;
            this.txtMobile.Location = new System.Drawing.Point(132, 4);
            this.txtMobile.Name = "txtMobile";
            this.txtMobile.Size = new System.Drawing.Size(136, 18);
            this.txtMobile.TabIndex = 93;
            this.txtMobile.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtMobile.WaterMark = null;
            this.txtMobile.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMobile_KeyPress);
            // 
            // lblMobileNo
            // 
            this.lblMobileNo.AutoSize = true;
            this.lblMobileNo.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.lblMobileNo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblMobileNo.Location = new System.Drawing.Point(3, 2);
            this.lblMobileNo.Name = "lblMobileNo";
            this.lblMobileNo.RequiredField = false;
            this.lblMobileNo.Size = new System.Drawing.Size(76, 18);
            this.lblMobileNo.TabIndex = 94;
            this.lblMobileNo.Text = "Mobile No :";
            // 
            // btnNewCustomer
            // 
            this.btnNewCustomer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnNewCustomer.FlatAppearance.BorderSize = 0;
            this.btnNewCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewCustomer.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnNewCustomer.ForeColor = System.Drawing.Color.White;
            this.btnNewCustomer.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnNewCustomer.Location = new System.Drawing.Point(274, 1);
            this.btnNewCustomer.Name = "btnNewCustomer";
            this.btnNewCustomer.Size = new System.Drawing.Size(23, 23);
            this.btnNewCustomer.TabIndex = 95;
            this.btnNewCustomer.TabStop = false;
            this.btnNewCustomer.Text = "+";
            this.btnNewCustomer.UseVisualStyleBackColor = false;
            this.btnNewCustomer.Click += new System.EventHandler(this.btnNewCustomer_Click);
            // 
            // DiscountVoucherControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.btnHistory);
            this.Controls.Add(this.txtDiscount);
            this.Controls.Add(this.atLabel2);
            this.Controls.Add(this.txtAvailableDiscount);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.txtMobile);
            this.Controls.Add(this.lblMobileNo);
            this.Controls.Add(this.btnNewCustomer);
            this.Name = "DiscountVoucherControl";
            this.Size = new System.Drawing.Size(531, 73);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atButton btnHistory;
        private atACCFramework.UserControls.TextBoxExt txtDiscount;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.TextBoxExt txtAvailableDiscount;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.TextBoxExt txtMobile;
        private atACCFramework.UserControls.atLabel lblMobileNo;
        private atACCFramework.UserControls.atButton btnNewCustomer;
    }
}
