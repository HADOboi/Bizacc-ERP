namespace atACC.ANI.Transactions
{
    partial class PoleDisplaySettingsView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PoleDisplaySettingsView));
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPortName = new atACCFramework.UserControls.TextBoxExt();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBaudRate = new atACCFramework.UserControls.TextBoxExt();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDataBits = new atACCFramework.UserControls.TextBoxExt();
            this.label4 = new System.Windows.Forms.Label();
            this.txtParity = new atACCFramework.UserControls.TextBoxExt();
            this.label5 = new System.Windows.Forms.Label();
            this.txtStopBits = new atACCFramework.UserControls.TextBoxExt();
            this.label6 = new System.Windows.Forms.Label();
            this.txtReadBufferSize = new atACCFramework.UserControls.TextBoxExt();
            this.label7 = new System.Windows.Forms.Label();
            this.txtWriteBufferSize = new atACCFramework.UserControls.TextBoxExt();
            this.label8 = new System.Windows.Forms.Label();
            this.txtIdleDisplay1 = new atACCFramework.UserControls.TextBoxExt();
            this.label9 = new System.Windows.Forms.Label();
            this.txtIdleDisplay2 = new atACCFramework.UserControls.TextBoxExt();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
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
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // txtPortName
            // 
            this.txtPortName.BackColor = System.Drawing.SystemColors.Window;
            this.txtPortName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtPortName, "txtPortName");
            this.txtPortName.Format = null;
            this.txtPortName.isAllowNegative = false;
            this.txtPortName.isAllowSpecialChar = false;
            this.txtPortName.isNumbersOnly = false;
            this.txtPortName.isNumeric = false;
            this.txtPortName.isTouchable = true;
            this.txtPortName.Name = "txtPortName";
            this.txtPortName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // txtBaudRate
            // 
            this.txtBaudRate.BackColor = System.Drawing.SystemColors.Window;
            this.txtBaudRate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtBaudRate, "txtBaudRate");
            this.txtBaudRate.Format = null;
            this.txtBaudRate.isAllowNegative = false;
            this.txtBaudRate.isAllowSpecialChar = false;
            this.txtBaudRate.isNumbersOnly = false;
            this.txtBaudRate.isNumeric = true;
            this.txtBaudRate.isTouchable = true;
            this.txtBaudRate.Name = "txtBaudRate";
            this.txtBaudRate.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // txtDataBits
            // 
            this.txtDataBits.BackColor = System.Drawing.SystemColors.Window;
            this.txtDataBits.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtDataBits, "txtDataBits");
            this.txtDataBits.Format = null;
            this.txtDataBits.isAllowNegative = false;
            this.txtDataBits.isAllowSpecialChar = false;
            this.txtDataBits.isNumbersOnly = false;
            this.txtDataBits.isNumeric = true;
            this.txtDataBits.isTouchable = false;
            this.txtDataBits.Name = "txtDataBits";
            this.txtDataBits.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // txtParity
            // 
            this.txtParity.BackColor = System.Drawing.SystemColors.Window;
            this.txtParity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtParity, "txtParity");
            this.txtParity.Format = null;
            this.txtParity.isAllowNegative = false;
            this.txtParity.isAllowSpecialChar = false;
            this.txtParity.isNumbersOnly = false;
            this.txtParity.isNumeric = false;
            this.txtParity.isTouchable = true;
            this.txtParity.Name = "txtParity";
            this.txtParity.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // txtStopBits
            // 
            this.txtStopBits.BackColor = System.Drawing.SystemColors.Window;
            this.txtStopBits.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtStopBits, "txtStopBits");
            this.txtStopBits.Format = null;
            this.txtStopBits.isAllowNegative = false;
            this.txtStopBits.isAllowSpecialChar = false;
            this.txtStopBits.isNumbersOnly = false;
            this.txtStopBits.isNumeric = true;
            this.txtStopBits.isTouchable = true;
            this.txtStopBits.Name = "txtStopBits";
            this.txtStopBits.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // txtReadBufferSize
            // 
            this.txtReadBufferSize.BackColor = System.Drawing.SystemColors.Window;
            this.txtReadBufferSize.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtReadBufferSize, "txtReadBufferSize");
            this.txtReadBufferSize.Format = null;
            this.txtReadBufferSize.isAllowNegative = false;
            this.txtReadBufferSize.isAllowSpecialChar = false;
            this.txtReadBufferSize.isNumbersOnly = false;
            this.txtReadBufferSize.isNumeric = true;
            this.txtReadBufferSize.isTouchable = true;
            this.txtReadBufferSize.Name = "txtReadBufferSize";
            this.txtReadBufferSize.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // txtWriteBufferSize
            // 
            this.txtWriteBufferSize.BackColor = System.Drawing.SystemColors.Window;
            this.txtWriteBufferSize.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtWriteBufferSize, "txtWriteBufferSize");
            this.txtWriteBufferSize.Format = null;
            this.txtWriteBufferSize.isAllowNegative = false;
            this.txtWriteBufferSize.isAllowSpecialChar = false;
            this.txtWriteBufferSize.isNumbersOnly = false;
            this.txtWriteBufferSize.isNumeric = true;
            this.txtWriteBufferSize.isTouchable = true;
            this.txtWriteBufferSize.Name = "txtWriteBufferSize";
            this.txtWriteBufferSize.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // txtIdleDisplay1
            // 
            this.txtIdleDisplay1.BackColor = System.Drawing.SystemColors.Window;
            this.txtIdleDisplay1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtIdleDisplay1, "txtIdleDisplay1");
            this.txtIdleDisplay1.Format = null;
            this.txtIdleDisplay1.isAllowNegative = false;
            this.txtIdleDisplay1.isAllowSpecialChar = false;
            this.txtIdleDisplay1.isNumbersOnly = false;
            this.txtIdleDisplay1.isNumeric = false;
            this.txtIdleDisplay1.isTouchable = true;
            this.txtIdleDisplay1.Name = "txtIdleDisplay1";
            this.txtIdleDisplay1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // txtIdleDisplay2
            // 
            this.txtIdleDisplay2.BackColor = System.Drawing.SystemColors.Window;
            this.txtIdleDisplay2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtIdleDisplay2, "txtIdleDisplay2");
            this.txtIdleDisplay2.Format = null;
            this.txtIdleDisplay2.isAllowNegative = false;
            this.txtIdleDisplay2.isAllowSpecialChar = false;
            this.txtIdleDisplay2.isNumbersOnly = false;
            this.txtIdleDisplay2.isNumeric = false;
            this.txtIdleDisplay2.isTouchable = true;
            this.txtIdleDisplay2.Name = "txtIdleDisplay2";
            this.txtIdleDisplay2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // PoleDisplaySettingsView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSeperator2);
            this.Controls.Add(this.atLabel5);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtIdleDisplay2);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtIdleDisplay1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtWriteBufferSize);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtReadBufferSize);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtStopBits);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtParity);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtDataBits);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtBaudRate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPortName);
            this.Controls.Add(this.pnlFooter);
            this.MaximizeBox = false;
            this.Name = "PoleDisplaySettingsView";
            this.Load += new System.EventHandler(this.PoleDisplaySettingsView_Load);
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.TextBoxExt txtPortName;
        private System.Windows.Forms.Label label2;
        private atACCFramework.UserControls.TextBoxExt txtBaudRate;
        private System.Windows.Forms.Label label3;
        private atACCFramework.UserControls.TextBoxExt txtDataBits;
        private System.Windows.Forms.Label label4;
        private atACCFramework.UserControls.TextBoxExt txtParity;
        private System.Windows.Forms.Label label5;
        private atACCFramework.UserControls.TextBoxExt txtStopBits;
        private System.Windows.Forms.Label label6;
        private atACCFramework.UserControls.TextBoxExt txtReadBufferSize;
        private System.Windows.Forms.Label label7;
        private atACCFramework.UserControls.TextBoxExt txtWriteBufferSize;
        private System.Windows.Forms.Label label8;
        private atACCFramework.UserControls.TextBoxExt txtIdleDisplay1;
        private System.Windows.Forms.Label label9;
        private atACCFramework.UserControls.TextBoxExt txtIdleDisplay2;
        private System.Windows.Forms.Button btnSeperator2;
        private System.Windows.Forms.Button btnClose;
    }
}