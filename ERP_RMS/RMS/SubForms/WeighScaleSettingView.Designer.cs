namespace RMS.SubForms
{
    partial class WeighScaleSettingView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WeighScaleSettingView));
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.label1 = new System.Windows.Forms.Label();
            this.txtposchar = new atACCFramework.UserControls.TextBoxExt();
            this.label2 = new System.Windows.Forms.Label();
            this.txtpcodelength = new atACCFramework.UserControls.TextBoxExt();
            this.label3 = new System.Windows.Forms.Label();
            this.txtWholepart = new atACCFramework.UserControls.TextBoxExt();
            this.label4 = new System.Windows.Forms.Label();
            this.txtFractionPart = new atACCFramework.UserControls.TextBoxExt();
            this.label5 = new System.Windows.Forms.Label();
            this.txtRateFractionPart = new atACCFramework.UserControls.TextBoxExt();
            this.label6 = new System.Windows.Forms.Label();
            this.txtRateWholePart = new atACCFramework.UserControls.TextBoxExt();
            this.label7 = new System.Windows.Forms.Label();
            this.txtCheckDigit = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.pnlHeader.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblcaption
            // 
            resources.ApplyResources(this.lblcaption, "lblcaption");
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            // 
            // btnMaximize
            // 
            resources.ApplyResources(this.btnMaximize, "btnMaximize");
            this.btnMaximize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            // 
            // btnMinimize
            // 
            resources.ApplyResources(this.btnMinimize, "btnMinimize");
            this.btnMinimize.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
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
            this.btnCancel.TabStop = false;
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
            this.btnOK.TabStop = false;
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // txtposchar
            // 
            resources.ApplyResources(this.txtposchar, "txtposchar");
            this.txtposchar.BackColor = System.Drawing.SystemColors.Window;
            this.txtposchar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtposchar.Format = null;
            this.txtposchar.isAllowNegative = false;
            this.txtposchar.isAllowSpecialChar = false;
            this.txtposchar.isNumbersOnly = false;
            this.txtposchar.isNumeric = false;
            this.txtposchar.isTouchable = true;
            this.txtposchar.Name = "txtposchar";
            this.txtposchar.Value = new decimal(new int[] {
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
            // txtpcodelength
            // 
            resources.ApplyResources(this.txtpcodelength, "txtpcodelength");
            this.txtpcodelength.BackColor = System.Drawing.SystemColors.Window;
            this.txtpcodelength.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtpcodelength.Format = null;
            this.txtpcodelength.isAllowNegative = false;
            this.txtpcodelength.isAllowSpecialChar = false;
            this.txtpcodelength.isNumbersOnly = false;
            this.txtpcodelength.isNumeric = true;
            this.txtpcodelength.isTouchable = true;
            this.txtpcodelength.Name = "txtpcodelength";
            this.txtpcodelength.Value = new decimal(new int[] {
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
            // txtWholepart
            // 
            resources.ApplyResources(this.txtWholepart, "txtWholepart");
            this.txtWholepart.BackColor = System.Drawing.SystemColors.Window;
            this.txtWholepart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtWholepart.Format = null;
            this.txtWholepart.isAllowNegative = false;
            this.txtWholepart.isAllowSpecialChar = false;
            this.txtWholepart.isNumbersOnly = false;
            this.txtWholepart.isNumeric = true;
            this.txtWholepart.isTouchable = true;
            this.txtWholepart.Name = "txtWholepart";
            this.txtWholepart.Value = new decimal(new int[] {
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
            // txtFractionPart
            // 
            resources.ApplyResources(this.txtFractionPart, "txtFractionPart");
            this.txtFractionPart.BackColor = System.Drawing.SystemColors.Window;
            this.txtFractionPart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFractionPart.Format = null;
            this.txtFractionPart.isAllowNegative = false;
            this.txtFractionPart.isAllowSpecialChar = false;
            this.txtFractionPart.isNumbersOnly = false;
            this.txtFractionPart.isNumeric = true;
            this.txtFractionPart.isTouchable = true;
            this.txtFractionPart.Name = "txtFractionPart";
            this.txtFractionPart.Value = new decimal(new int[] {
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
            // txtRateFractionPart
            // 
            resources.ApplyResources(this.txtRateFractionPart, "txtRateFractionPart");
            this.txtRateFractionPart.BackColor = System.Drawing.SystemColors.Window;
            this.txtRateFractionPart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRateFractionPart.Format = null;
            this.txtRateFractionPart.isAllowNegative = false;
            this.txtRateFractionPart.isAllowSpecialChar = false;
            this.txtRateFractionPart.isNumbersOnly = false;
            this.txtRateFractionPart.isNumeric = true;
            this.txtRateFractionPart.isTouchable = true;
            this.txtRateFractionPart.Name = "txtRateFractionPart";
            this.txtRateFractionPart.Value = new decimal(new int[] {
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
            // txtRateWholePart
            // 
            resources.ApplyResources(this.txtRateWholePart, "txtRateWholePart");
            this.txtRateWholePart.BackColor = System.Drawing.SystemColors.Window;
            this.txtRateWholePart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRateWholePart.Format = null;
            this.txtRateWholePart.isAllowNegative = false;
            this.txtRateWholePart.isAllowSpecialChar = false;
            this.txtRateWholePart.isNumbersOnly = false;
            this.txtRateWholePart.isNumeric = true;
            this.txtRateWholePart.isTouchable = true;
            this.txtRateWholePart.Name = "txtRateWholePart";
            this.txtRateWholePart.Value = new decimal(new int[] {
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
            // txtCheckDigit
            // 
            resources.ApplyResources(this.txtCheckDigit, "txtCheckDigit");
            this.txtCheckDigit.BackColor = System.Drawing.SystemColors.Window;
            this.txtCheckDigit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCheckDigit.Format = null;
            this.txtCheckDigit.isAllowNegative = false;
            this.txtCheckDigit.isAllowSpecialChar = false;
            this.txtCheckDigit.isNumbersOnly = false;
            this.txtCheckDigit.isNumeric = false;
            this.txtCheckDigit.isTouchable = true;
            this.txtCheckDigit.Name = "txtCheckDigit";
            this.txtCheckDigit.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtCheckDigit.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCheckDigit_KeyDown);
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // WeighScaleSettingView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtCheckDigit);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtRateFractionPart);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtRateWholePart);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtFractionPart);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtWholepart);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtpcodelength);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtposchar);
            this.Controls.Add(this.pnlFooter);
            this.Name = "WeighScaleSettingView";
            this.Controls.SetChildIndex(this.pnlFooter, 0);
            this.Controls.SetChildIndex(this.txtposchar, 0);
            this.Controls.SetChildIndex(this.label1, 0);
            this.Controls.SetChildIndex(this.txtpcodelength, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.txtWholepart, 0);
            this.Controls.SetChildIndex(this.label3, 0);
            this.Controls.SetChildIndex(this.txtFractionPart, 0);
            this.Controls.SetChildIndex(this.label4, 0);
            this.Controls.SetChildIndex(this.txtRateWholePart, 0);
            this.Controls.SetChildIndex(this.label6, 0);
            this.Controls.SetChildIndex(this.txtRateFractionPart, 0);
            this.Controls.SetChildIndex(this.label5, 0);
            this.Controls.SetChildIndex(this.txtCheckDigit, 0);
            this.Controls.SetChildIndex(this.label7, 0);
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.TextBoxExt txtposchar;
        private System.Windows.Forms.Label label2;
        private atACCFramework.UserControls.TextBoxExt txtpcodelength;
        private System.Windows.Forms.Label label3;
        private atACCFramework.UserControls.TextBoxExt txtWholepart;
        private System.Windows.Forms.Label label4;
        private atACCFramework.UserControls.TextBoxExt txtFractionPart;
        private System.Windows.Forms.Label label5;
        private atACCFramework.UserControls.TextBoxExt txtRateFractionPart;
        private System.Windows.Forms.Label label6;
        private atACCFramework.UserControls.TextBoxExt txtRateWholePart;
        private System.Windows.Forms.Label label7;
        private atACCFramework.UserControls.TextBoxExt txtCheckDigit;
        private atACCFramework.UserControls.atLabel atLabel5;
    }
}