namespace RMS.Forms
{
    partial class TableSelectionView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TableSelectionView));
            this.pnlheader = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.pnlLeft = new RMS.Controls.SkyPanel();
            this.pnlNumbers = new RMS.Controls.TouchableFlowLayoutPanel(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.pnlDesign = new RMS.Controls.SkyPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtheight = new RMS.Controls.TextBoxEx();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtwidth = new RMS.Controls.TextBoxEx();
            this.chkdesignmode = new RMS.Controls.CheckBoxTouch();
            this.pnlheader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tabMain.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlDesign.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlheader
            // 
            this.pnlheader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlheader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlheader.Controls.Add(this.pictureBox1);
            this.pnlheader.Controls.Add(this.label1);
            this.pnlheader.Controls.Add(this.chkdesignmode);
            this.pnlheader.Controls.Add(this.btnClose);
            resources.ApplyResources(this.pnlheader, "pnlheader");
            this.pnlheader.Name = "pnlheader";
            // 
            // pictureBox1
            // 
            resources.ApplyResources(this.pictureBox1, "pictureBox1");
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.TabStop = false;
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
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Name = "label1";
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabPage1);
            this.tabMain.Controls.Add(this.tabPage2);
            resources.ApplyResources(this.tabMain, "tabMain");
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            // 
            // tabPage1
            // 
            resources.ApplyResources(this.tabPage1, "tabPage1");
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            resources.ApplyResources(this.tabPage2, "tabPage2");
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // pnlLeft
            // 
            this.pnlLeft.Controls.Add(this.pnlNumbers);
            this.pnlLeft.Controls.Add(this.label3);
            this.pnlLeft.Controls.Add(this.pnlDesign);
            resources.ApplyResources(this.pnlLeft, "pnlLeft");
            this.pnlLeft.Name = "pnlLeft";
            // 
            // pnlNumbers
            // 
            resources.ApplyResources(this.pnlNumbers, "pnlNumbers");
            this.pnlNumbers.Name = "pnlNumbers";
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // pnlDesign
            // 
            this.pnlDesign.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDesign.Controls.Add(this.btnSave);
            this.pnlDesign.Controls.Add(this.txtheight);
            this.pnlDesign.Controls.Add(this.label4);
            this.pnlDesign.Controls.Add(this.label2);
            this.pnlDesign.Controls.Add(this.txtwidth);
            resources.ApplyResources(this.pnlDesign, "pnlDesign");
            this.pnlDesign.Name = "pnlDesign";
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnSave.Name = "btnSave";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtheight
            // 
            resources.ApplyResources(this.txtheight, "txtheight");
            this.txtheight.Format = null;
            this.txtheight.isAllowNegative = false;
            this.txtheight.isNumeric = true;
            this.txtheight.Name = "txtheight";
            this.txtheight.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtheight.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtheight_KeyUp);
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // txtwidth
            // 
            resources.ApplyResources(this.txtwidth, "txtwidth");
            this.txtwidth.Format = null;
            this.txtwidth.isAllowNegative = false;
            this.txtwidth.isNumeric = true;
            this.txtwidth.Name = "txtwidth";
            this.txtwidth.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtwidth.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtwidth_KeyUp);
            // 
            // chkdesignmode
            // 
            resources.ApplyResources(this.chkdesignmode, "chkdesignmode");
            this.chkdesignmode.Name = "chkdesignmode";
            this.chkdesignmode.UseVisualStyleBackColor = true;
            this.chkdesignmode.CheckedChanged += new System.EventHandler(this.chkdesignmode_CheckedChanged);
            // 
            // TableSelectionView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "TableSelectionView";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TableSelectionView_FormClosing);
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tabMain.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.pnlDesign.ResumeLayout(false);
            this.pnlDesign.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlheader;
        public System.Windows.Forms.Button btnClose;
        private Controls.CheckBoxTouch chkdesignmode;
        private System.Windows.Forms.Label label1;
        private Controls.SkyPanel pnlLeft;
        private System.Windows.Forms.Button btnSave;
        private Controls.TextBoxEx txtheight;
        private System.Windows.Forms.Label label2;
        private Controls.TextBoxEx txtwidth;
        private System.Windows.Forms.Label label4;
        private Controls.SkyPanel pnlDesign;
        private Controls.TouchableFlowLayoutPanel pnlNumbers;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
    }
}