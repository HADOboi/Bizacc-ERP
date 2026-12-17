
namespace RMS.Forms
{
    partial class AdditionalChargeView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdditionalChargeView));
            this.lblhead = new RMS.Controls.SkyLabel();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.btnGetPercentage = new System.Windows.Forms.Button();
            this.numKeyBoardPOS1 = new atACCFramework.UserControls.NumKeyBoardPOS();
            this.lblamount = new System.Windows.Forms.Label();
            this.lblperc = new System.Windows.Forms.Label();
            this.txtAmount = new atACCFramework.UserControls.TextBoxExt();
            this.lblAddnlDiscountPercCap = new System.Windows.Forms.Label();
            this.txtperc = new atACCFramework.UserControls.TextBoxExt();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCloseAdnlDisc = new System.Windows.Forms.Button();
            this.skyPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblhead
            // 
            resources.ApplyResources(this.lblhead, "lblhead");
            this.lblhead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.lblhead.ForeColor = System.Drawing.Color.White;
            this.lblhead.Name = "lblhead";
            // 
            // skyPanel1
            // 
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.btnGetPercentage);
            this.skyPanel1.Controls.Add(this.numKeyBoardPOS1);
            this.skyPanel1.Controls.Add(this.lblamount);
            this.skyPanel1.Controls.Add(this.lblperc);
            this.skyPanel1.Controls.Add(this.txtAmount);
            this.skyPanel1.Controls.Add(this.lblAddnlDiscountPercCap);
            this.skyPanel1.Controls.Add(this.txtperc);
            this.skyPanel1.Name = "skyPanel1";
            // 
            // btnGetPercentage
            // 
            resources.ApplyResources(this.btnGetPercentage, "btnGetPercentage");
            this.btnGetPercentage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnGetPercentage.FlatAppearance.BorderSize = 0;
            this.btnGetPercentage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnGetPercentage.Name = "btnGetPercentage";
            this.btnGetPercentage.UseVisualStyleBackColor = false;
            this.btnGetPercentage.Click += new System.EventHandler(this.btnGetPercentage_Click);
            // 
            // numKeyBoardPOS1
            // 
            resources.ApplyResources(this.numKeyBoardPOS1, "numKeyBoardPOS1");
            this.numKeyBoardPOS1.BackColor = System.Drawing.Color.Transparent;
            this.numKeyBoardPOS1.Name = "numKeyBoardPOS1";
            // 
            // lblamount
            // 
            resources.ApplyResources(this.lblamount, "lblamount");
            this.lblamount.ForeColor = System.Drawing.Color.Black;
            this.lblamount.Name = "lblamount";
            // 
            // lblperc
            // 
            resources.ApplyResources(this.lblperc, "lblperc");
            this.lblperc.ForeColor = System.Drawing.Color.Black;
            this.lblperc.Name = "lblperc";
            // 
            // txtAmount
            // 
            resources.ApplyResources(this.txtAmount, "txtAmount");
            this.txtAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmount.Format = null;
            this.txtAmount.isAllowNegative = false;
            this.txtAmount.isAllowSpecialChar = false;
            this.txtAmount.isNumbersOnly = false;
            this.txtAmount.isNumeric = true;
            this.txtAmount.isTouchable = false;
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAmount.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAmount_KeyUp);
            // 
            // lblAddnlDiscountPercCap
            // 
            resources.ApplyResources(this.lblAddnlDiscountPercCap, "lblAddnlDiscountPercCap");
            this.lblAddnlDiscountPercCap.ForeColor = System.Drawing.Color.Black;
            this.lblAddnlDiscountPercCap.Name = "lblAddnlDiscountPercCap";
            // 
            // txtperc
            // 
            resources.ApplyResources(this.txtperc, "txtperc");
            this.txtperc.BackColor = System.Drawing.SystemColors.Window;
            this.txtperc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtperc.Format = null;
            this.txtperc.isAllowNegative = false;
            this.txtperc.isAllowSpecialChar = false;
            this.txtperc.isNumbersOnly = false;
            this.txtperc.isNumeric = true;
            this.txtperc.isTouchable = false;
            this.txtperc.Name = "txtperc";
            this.txtperc.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtperc.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtperc_KeyUp);
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.panel1.Controls.Add(this.btnOK);
            this.panel1.Name = "panel1";
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCloseAdnlDisc
            // 
            resources.ApplyResources(this.btnCloseAdnlDisc, "btnCloseAdnlDisc");
            this.btnCloseAdnlDisc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.btnCloseAdnlDisc.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnCloseAdnlDisc.FlatAppearance.BorderSize = 0;
            this.btnCloseAdnlDisc.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnCloseAdnlDisc.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnCloseAdnlDisc.ForeColor = System.Drawing.Color.Red;
            this.btnCloseAdnlDisc.Name = "btnCloseAdnlDisc";
            this.btnCloseAdnlDisc.TabStop = false;
            this.btnCloseAdnlDisc.UseVisualStyleBackColor = false;
            this.btnCloseAdnlDisc.Click += new System.EventHandler(this.btnCloseAdnlDisc_Click);
            // 
            // AdditionalChargeView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnCloseAdnlDisc);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.skyPanel1);
            this.Controls.Add(this.lblhead);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AdditionalChargeView";
            this.skyPanel1.ResumeLayout(false);
            this.skyPanel1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.SkyLabel lblhead;
        private Controls.SkyPanel skyPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnOK;
        public System.Windows.Forms.Button btnCloseAdnlDisc;
        private System.Windows.Forms.Label lblamount;
        private System.Windows.Forms.Label lblperc;
        private atACCFramework.UserControls.TextBoxExt txtAmount;
        private System.Windows.Forms.Label lblAddnlDiscountPercCap;
        private atACCFramework.UserControls.TextBoxExt txtperc;
        private atACCFramework.UserControls.NumKeyBoardPOS numKeyBoardPOS1;
        private System.Windows.Forms.Button btnGetPercentage;
    }
}