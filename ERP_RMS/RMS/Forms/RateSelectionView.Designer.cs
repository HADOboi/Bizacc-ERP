namespace RMS.Forms
{
    partial class RateSelectionView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RateSelectionView));
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.skyPanel1 = new RMS.Controls.SkyPanel();
            this.numKeyBoardPOS1 = new RMS.Controls.NumKeyBoardPOS();
            this.pnlModifiers = new RMS.Controls.TouchableFlowLayoutPanel(this.components);
            this.pnlRates = new RMS.Controls.SkyPanel();
            this.lblfreeqtycap = new System.Windows.Forms.Label();
            this.picSubFree = new System.Windows.Forms.PictureBox();
            this.lblAddlRoundOff = new System.Windows.Forms.Label();
            this.picAddFree = new System.Windows.Forms.PictureBox();
            this.picSubQty = new System.Windows.Forms.PictureBox();
            this.picAddQty = new System.Windows.Forms.PictureBox();
            this.txtqty = new atACCFramework.UserControls.TextBoxExt();
            this.txtfreeqty = new atACCFramework.UserControls.TextBoxExt();
            this.skyPanel2 = new RMS.Controls.SkyPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblvatamount = new atACCFramework.UserControls.atNumericLabel();
            this.label5 = new System.Windows.Forms.Label();
            this.lblamount = new atACCFramework.UserControls.atNumericLabel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblnetamount = new atACCFramework.UserControls.atNumericLabel();
            this.txtspldiscount = new atACCFramework.UserControls.TextBoxExt();
            this.lblspldiscountcap = new System.Windows.Forms.Label();
            this.txtinclusiveRate = new atACCFramework.UserControls.TextBoxExt();
            this.label1 = new System.Windows.Forms.Label();
            this.lblgstcap = new System.Windows.Forms.Label();
            this.lbltotalgst = new atACCFramework.UserControls.atNumericLabel();
            this.lbltax2 = new atACCFramework.UserControls.atNumericLabel();
            this.lbltax3 = new atACCFramework.UserControls.atNumericLabel();
            this.txtrate = new atACCFramework.UserControls.TextBoxExt();
            this.lblvatcap = new System.Windows.Forms.Label();
            this.lbltax1 = new atACCFramework.UserControls.atNumericLabel();
            this.lbltax2cap = new System.Windows.Forms.Label();
            this.lbltax3cap = new System.Windows.Forms.Label();
            this.lbltax1cap = new System.Windows.Forms.Label();
            this.pnlUnits = new RMS.Controls.TouchableFlowLayoutPanel(this.components);
            this.pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.skyPanel1.SuspendLayout();
            this.pnlRates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSubFree)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAddFree)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSubQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAddQty)).BeginInit();
            this.skyPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlheader
            // 
            resources.ApplyResources(this.pnlheader, "pnlheader");
            this.pnlheader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlheader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlheader.Controls.Add(this.pictureBox1);
            this.pnlheader.Controls.Add(this.lbluser);
            this.pnlheader.Controls.Add(this.btnClose);
            this.pnlheader.Name = "pnlheader";
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
            // 
            // lbluser
            // 
            resources.ApplyResources(this.lbluser, "lbluser");
            this.lbluser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lbluser.Name = "lbluser";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.Red;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseMove += new System.Windows.Forms.MouseEventHandler(this.btnClose_MouseMove);
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlFooter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Name = "pnlFooter";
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
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // skyPanel1
            // 
            resources.ApplyResources(this.skyPanel1, "skyPanel1");
            this.skyPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel1.Controls.Add(this.numKeyBoardPOS1);
            this.skyPanel1.Controls.Add(this.pnlModifiers);
            this.skyPanel1.Controls.Add(this.pnlRates);
            this.skyPanel1.Controls.Add(this.pnlUnits);
            this.skyPanel1.Name = "skyPanel1";
            // 
            // numKeyBoardPOS1
            // 
            resources.ApplyResources(this.numKeyBoardPOS1, "numKeyBoardPOS1");
            this.numKeyBoardPOS1.BackColor = System.Drawing.Color.Transparent;
            this.numKeyBoardPOS1.Name = "numKeyBoardPOS1";
            // 
            // pnlModifiers
            // 
            resources.ApplyResources(this.pnlModifiers, "pnlModifiers");
            this.pnlModifiers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlModifiers.Name = "pnlModifiers";
            // 
            // pnlRates
            // 
            resources.ApplyResources(this.pnlRates, "pnlRates");
            this.pnlRates.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRates.Controls.Add(this.lblfreeqtycap);
            this.pnlRates.Controls.Add(this.picSubFree);
            this.pnlRates.Controls.Add(this.lblAddlRoundOff);
            this.pnlRates.Controls.Add(this.picAddFree);
            this.pnlRates.Controls.Add(this.picSubQty);
            this.pnlRates.Controls.Add(this.picAddQty);
            this.pnlRates.Controls.Add(this.txtqty);
            this.pnlRates.Controls.Add(this.txtfreeqty);
            this.pnlRates.Controls.Add(this.skyPanel2);
            this.pnlRates.Name = "pnlRates";
            // 
            // lblfreeqtycap
            // 
            resources.ApplyResources(this.lblfreeqtycap, "lblfreeqtycap");
            this.lblfreeqtycap.ForeColor = System.Drawing.Color.Black;
            this.lblfreeqtycap.Name = "lblfreeqtycap";
            // 
            // picSubFree
            // 
            resources.ApplyResources(this.picSubFree, "picSubFree");
            this.picSubFree.Name = "picSubFree";
            this.picSubFree.TabStop = false;
            this.picSubFree.Click += new System.EventHandler(this.picSubFree_Click);
            // 
            // lblAddlRoundOff
            // 
            resources.ApplyResources(this.lblAddlRoundOff, "lblAddlRoundOff");
            this.lblAddlRoundOff.ForeColor = System.Drawing.Color.Black;
            this.lblAddlRoundOff.Name = "lblAddlRoundOff";
            // 
            // picAddFree
            // 
            resources.ApplyResources(this.picAddFree, "picAddFree");
            this.picAddFree.Name = "picAddFree";
            this.picAddFree.TabStop = false;
            this.picAddFree.Click += new System.EventHandler(this.picAddFree_Click);
            // 
            // picSubQty
            // 
            resources.ApplyResources(this.picSubQty, "picSubQty");
            this.picSubQty.Name = "picSubQty";
            this.picSubQty.TabStop = false;
            this.picSubQty.Click += new System.EventHandler(this.picSubQty_Click);
            // 
            // picAddQty
            // 
            resources.ApplyResources(this.picAddQty, "picAddQty");
            this.picAddQty.Name = "picAddQty";
            this.picAddQty.TabStop = false;
            this.picAddQty.Click += new System.EventHandler(this.picAddQty_Click);
            // 
            // txtqty
            // 
            resources.ApplyResources(this.txtqty, "txtqty");
            this.txtqty.BackColor = System.Drawing.SystemColors.Window;
            this.txtqty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtqty.Format = null;
            this.txtqty.isAllowNegative = true;
            this.txtqty.isAllowSpecialChar = false;
            this.txtqty.isNumbersOnly = false;
            this.txtqty.isNumeric = true;
            this.txtqty.isTouchable = false;
            this.txtqty.Name = "txtqty";
            this.txtqty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtqty.TextChanged += new System.EventHandler(this.txtqty_TextChanged);
            this.txtqty.Validating += new System.ComponentModel.CancelEventHandler(this.txtqty_Validating);
            // 
            // txtfreeqty
            // 
            resources.ApplyResources(this.txtfreeqty, "txtfreeqty");
            this.txtfreeqty.BackColor = System.Drawing.SystemColors.Window;
            this.txtfreeqty.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtfreeqty.Format = null;
            this.txtfreeqty.isAllowNegative = true;
            this.txtfreeqty.isAllowSpecialChar = false;
            this.txtfreeqty.isNumbersOnly = false;
            this.txtfreeqty.isNumeric = true;
            this.txtfreeqty.isTouchable = false;
            this.txtfreeqty.Name = "txtfreeqty";
            this.txtfreeqty.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtfreeqty.TextChanged += new System.EventHandler(this.txtfreeqty_TextChanged);
            this.txtfreeqty.Validating += new System.ComponentModel.CancelEventHandler(this.txtfreeqty_Validating);
            // 
            // skyPanel2
            // 
            resources.ApplyResources(this.skyPanel2, "skyPanel2");
            this.skyPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.skyPanel2.Controls.Add(this.label3);
            this.skyPanel2.Controls.Add(this.lblvatamount);
            this.skyPanel2.Controls.Add(this.label5);
            this.skyPanel2.Controls.Add(this.lblamount);
            this.skyPanel2.Controls.Add(this.label2);
            this.skyPanel2.Controls.Add(this.lblnetamount);
            this.skyPanel2.Controls.Add(this.txtspldiscount);
            this.skyPanel2.Controls.Add(this.lblspldiscountcap);
            this.skyPanel2.Controls.Add(this.txtinclusiveRate);
            this.skyPanel2.Controls.Add(this.label1);
            this.skyPanel2.Controls.Add(this.lblgstcap);
            this.skyPanel2.Controls.Add(this.lbltotalgst);
            this.skyPanel2.Controls.Add(this.lbltax2);
            this.skyPanel2.Controls.Add(this.lbltax3);
            this.skyPanel2.Controls.Add(this.txtrate);
            this.skyPanel2.Controls.Add(this.lblvatcap);
            this.skyPanel2.Controls.Add(this.lbltax1);
            this.skyPanel2.Controls.Add(this.lbltax2cap);
            this.skyPanel2.Controls.Add(this.lbltax3cap);
            this.skyPanel2.Controls.Add(this.lbltax1cap);
            this.skyPanel2.Name = "skyPanel2";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // lblvatamount
            // 
            resources.ApplyResources(this.lblvatamount, "lblvatamount");
            this.lblvatamount.BackColor = System.Drawing.Color.White;
            this.lblvatamount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblvatamount.Format = "N2";
            this.lblvatamount.Name = "lblvatamount";
            this.lblvatamount.RequiredField = false;
            this.lblvatamount.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Name = "label5";
            // 
            // lblamount
            // 
            resources.ApplyResources(this.lblamount, "lblamount");
            this.lblamount.BackColor = System.Drawing.Color.White;
            this.lblamount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblamount.Format = "N2";
            this.lblamount.Name = "lblamount";
            this.lblamount.RequiredField = false;
            this.lblamount.Value = new decimal(new int[] {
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
            // lblnetamount
            // 
            resources.ApplyResources(this.lblnetamount, "lblnetamount");
            this.lblnetamount.BackColor = System.Drawing.Color.White;
            this.lblnetamount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblnetamount.Format = "N2";
            this.lblnetamount.Name = "lblnetamount";
            this.lblnetamount.RequiredField = false;
            this.lblnetamount.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // txtspldiscount
            // 
            resources.ApplyResources(this.txtspldiscount, "txtspldiscount");
            this.txtspldiscount.BackColor = System.Drawing.SystemColors.Window;
            this.txtspldiscount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtspldiscount.Format = null;
            this.txtspldiscount.isAllowNegative = true;
            this.txtspldiscount.isAllowSpecialChar = false;
            this.txtspldiscount.isNumbersOnly = false;
            this.txtspldiscount.isNumeric = true;
            this.txtspldiscount.isTouchable = false;
            this.txtspldiscount.Name = "txtspldiscount";
            this.txtspldiscount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtspldiscount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtspldiscount_KeyDown);
            this.txtspldiscount.Validated += new System.EventHandler(this.txtspldiscount_Validated);
            // 
            // lblspldiscountcap
            // 
            resources.ApplyResources(this.lblspldiscountcap, "lblspldiscountcap");
            this.lblspldiscountcap.ForeColor = System.Drawing.Color.Black;
            this.lblspldiscountcap.Name = "lblspldiscountcap";
            // 
            // txtinclusiveRate
            // 
            resources.ApplyResources(this.txtinclusiveRate, "txtinclusiveRate");
            this.txtinclusiveRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtinclusiveRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtinclusiveRate.Format = null;
            this.txtinclusiveRate.isAllowNegative = true;
            this.txtinclusiveRate.isAllowSpecialChar = false;
            this.txtinclusiveRate.isNumbersOnly = false;
            this.txtinclusiveRate.isNumeric = true;
            this.txtinclusiveRate.isTouchable = false;
            this.txtinclusiveRate.Name = "txtinclusiveRate";
            this.txtinclusiveRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtinclusiveRate.Validating += new System.ComponentModel.CancelEventHandler(this.txtinclusiveRate_Validating);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // lblgstcap
            // 
            resources.ApplyResources(this.lblgstcap, "lblgstcap");
            this.lblgstcap.ForeColor = System.Drawing.Color.Black;
            this.lblgstcap.Name = "lblgstcap";
            // 
            // lbltotalgst
            // 
            resources.ApplyResources(this.lbltotalgst, "lbltotalgst");
            this.lbltotalgst.BackColor = System.Drawing.Color.White;
            this.lbltotalgst.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotalgst.Format = "N2";
            this.lbltotalgst.Name = "lbltotalgst";
            this.lbltotalgst.RequiredField = false;
            this.lbltotalgst.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // lbltax2
            // 
            resources.ApplyResources(this.lbltax2, "lbltax2");
            this.lbltax2.BackColor = System.Drawing.Color.White;
            this.lbltax2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltax2.Format = "N2";
            this.lbltax2.Name = "lbltax2";
            this.lbltax2.RequiredField = false;
            this.lbltax2.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // lbltax3
            // 
            resources.ApplyResources(this.lbltax3, "lbltax3");
            this.lbltax3.BackColor = System.Drawing.Color.White;
            this.lbltax3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltax3.Format = "N2";
            this.lbltax3.Name = "lbltax3";
            this.lbltax3.RequiredField = false;
            this.lbltax3.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // txtrate
            // 
            resources.ApplyResources(this.txtrate, "txtrate");
            this.txtrate.BackColor = System.Drawing.SystemColors.Window;
            this.txtrate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtrate.Format = null;
            this.txtrate.isAllowNegative = true;
            this.txtrate.isAllowSpecialChar = false;
            this.txtrate.isNumbersOnly = false;
            this.txtrate.isNumeric = true;
            this.txtrate.isTouchable = false;
            this.txtrate.Name = "txtrate";
            this.txtrate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtrate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtrate_KeyDown);
            this.txtrate.Validating += new System.ComponentModel.CancelEventHandler(this.txtrate_Validating);
            // 
            // lblvatcap
            // 
            resources.ApplyResources(this.lblvatcap, "lblvatcap");
            this.lblvatcap.ForeColor = System.Drawing.Color.Black;
            this.lblvatcap.Name = "lblvatcap";
            // 
            // lbltax1
            // 
            resources.ApplyResources(this.lbltax1, "lbltax1");
            this.lbltax1.BackColor = System.Drawing.Color.White;
            this.lbltax1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltax1.Format = "N2";
            this.lbltax1.Name = "lbltax1";
            this.lbltax1.RequiredField = false;
            this.lbltax1.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // lbltax2cap
            // 
            resources.ApplyResources(this.lbltax2cap, "lbltax2cap");
            this.lbltax2cap.ForeColor = System.Drawing.Color.Black;
            this.lbltax2cap.Name = "lbltax2cap";
            // 
            // lbltax3cap
            // 
            resources.ApplyResources(this.lbltax3cap, "lbltax3cap");
            this.lbltax3cap.ForeColor = System.Drawing.Color.Black;
            this.lbltax3cap.Name = "lbltax3cap";
            // 
            // lbltax1cap
            // 
            resources.ApplyResources(this.lbltax1cap, "lbltax1cap");
            this.lbltax1cap.ForeColor = System.Drawing.Color.Black;
            this.lbltax1cap.Name = "lbltax1cap";
            // 
            // pnlUnits
            // 
            resources.ApplyResources(this.pnlUnits, "pnlUnits");
            this.pnlUnits.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUnits.Name = "pnlUnits";
            // 
            // RateSelectionView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.skyPanel1);
            this.Controls.Add(this.pnlheader);
            this.Controls.Add(this.pnlFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RateSelectionView";
            this.Load += new System.EventHandler(this.RateSelectionView_Load);
            this.Shown += new System.EventHandler(this.RateSelectionView_Shown);
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.skyPanel1.ResumeLayout(false);
            this.pnlRates.ResumeLayout(false);
            this.pnlRates.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSubFree)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAddFree)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSubQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAddQty)).EndInit();
            this.skyPanel2.ResumeLayout(false);
            this.skyPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private Controls.NumKeyBoardPOS numKeyBoardPOS1;
        private Controls.TouchableFlowLayoutPanel pnlUnits;
        private Controls.SkyPanel pnlRates;
        private System.Windows.Forms.Label label3;
        private atACCFramework.UserControls.TextBoxExt txtrate;
        private System.Windows.Forms.Label label2;
        private atACCFramework.UserControls.TextBoxExt txtfreeqty;
        private System.Windows.Forms.Label lblfreeqtycap;
        private atACCFramework.UserControls.TextBoxExt txtqty;
        private System.Windows.Forms.Label lblAddlRoundOff;
        private atACCFramework.UserControls.TextBoxExt txtspldiscount;
        private System.Windows.Forms.Label lblspldiscountcap;
        private atACCFramework.UserControls.atNumericLabel lblamount;
        private atACCFramework.UserControls.atNumericLabel lblnetamount;
        private System.Windows.Forms.Label label5;
        private atACCFramework.UserControls.atNumericLabel lbltotalgst;
        private System.Windows.Forms.Label lblgstcap;
        private atACCFramework.UserControls.atNumericLabel lblvatamount;
        private System.Windows.Forms.Label lblvatcap;
        private Controls.TouchableFlowLayoutPanel pnlModifiers;
        private Controls.SkyPanel skyPanel1;
        private atACCFramework.UserControls.TextBoxExt txtinclusiveRate;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atNumericLabel lbltax3;
        private System.Windows.Forms.Label lbltax3cap;
        private atACCFramework.UserControls.atNumericLabel lbltax2;
        private System.Windows.Forms.Label lbltax2cap;
        private atACCFramework.UserControls.atNumericLabel lbltax1;
        private System.Windows.Forms.Label lbltax1cap;
        private Controls.SkyPanel skyPanel2;
        private System.Windows.Forms.PictureBox picSubFree;
        private System.Windows.Forms.PictureBox picAddFree;
        private System.Windows.Forms.PictureBox picSubQty;
        private System.Windows.Forms.PictureBox picAddQty;
    }
}