namespace atACC.CRM.Transactions
{
    partial class frmDealMiscellaneous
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDealMiscellaneous));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblRemarks = new atACCFramework.UserControls.atLabel();
            this.txtRemarks = new atACCFramework.UserControls.TextBoxExt();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.lblDocument3 = new atACCFramework.UserControls.atLabel();
            this.lblDocument2 = new atACCFramework.UserControls.atLabel();
            this.lblDocument1 = new atACCFramework.UserControls.atLabel();
            this.atDocument3 = new atACCFramework.UserControls.atAttachFrame();
            this.atDocument2 = new atACCFramework.UserControls.atAttachFrame();
            this.atDocument1 = new atACCFramework.UserControls.atAttachFrame();
            this.lblNote5 = new atACCFramework.UserControls.atLabel();
            this.lblNote4 = new atACCFramework.UserControls.atLabel();
            this.lblNote3 = new atACCFramework.UserControls.atLabel();
            this.lblNote2 = new atACCFramework.UserControls.atLabel();
            this.txtNote5 = new atACCFramework.UserControls.TextBoxExt();
            this.txtNote4 = new atACCFramework.UserControls.TextBoxExt();
            this.txtNote3 = new atACCFramework.UserControls.TextBoxExt();
            this.txtNote2 = new atACCFramework.UserControls.TextBoxExt();
            this.txtNote1 = new atACCFramework.UserControls.TextBoxExt();
            this.lblNote1 = new atACCFramework.UserControls.atLabel();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.lblRemarks);
            this.pnlMain.Controls.Add(this.txtRemarks);
            this.pnlMain.Controls.Add(this.btnCancel);
            this.pnlMain.Controls.Add(this.btnOK);
            this.pnlMain.Controls.Add(this.lblDocument3);
            this.pnlMain.Controls.Add(this.lblDocument2);
            this.pnlMain.Controls.Add(this.lblDocument1);
            this.pnlMain.Controls.Add(this.atDocument3);
            this.pnlMain.Controls.Add(this.atDocument2);
            this.pnlMain.Controls.Add(this.atDocument1);
            this.pnlMain.Controls.Add(this.lblNote5);
            this.pnlMain.Controls.Add(this.lblNote4);
            this.pnlMain.Controls.Add(this.lblNote3);
            this.pnlMain.Controls.Add(this.lblNote2);
            this.pnlMain.Controls.Add(this.txtNote5);
            this.pnlMain.Controls.Add(this.txtNote4);
            this.pnlMain.Controls.Add(this.txtNote3);
            this.pnlMain.Controls.Add(this.txtNote2);
            this.pnlMain.Controls.Add(this.txtNote1);
            this.pnlMain.Controls.Add(this.lblNote1);
            this.pnlMain.Name = "pnlMain";
            // 
            // lblRemarks
            // 
            resources.ApplyResources(this.lblRemarks, "lblRemarks");
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.RequiredField = false;
            // 
            // txtRemarks
            // 
            resources.ApplyResources(this.txtRemarks, "txtRemarks");
            this.txtRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtRemarks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRemarks.Format = null;
            this.txtRemarks.isAllowNegative = false;
            this.txtRemarks.isAllowSpecialChar = false;
            this.txtRemarks.isNumbersOnly = false;
            this.txtRemarks.isNumeric = false;
            this.txtRemarks.isTouchable = false;
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // lblDocument3
            // 
            resources.ApplyResources(this.lblDocument3, "lblDocument3");
            this.lblDocument3.Name = "lblDocument3";
            this.lblDocument3.RequiredField = false;
            // 
            // lblDocument2
            // 
            resources.ApplyResources(this.lblDocument2, "lblDocument2");
            this.lblDocument2.Name = "lblDocument2";
            this.lblDocument2.RequiredField = false;
            // 
            // lblDocument1
            // 
            resources.ApplyResources(this.lblDocument1, "lblDocument1");
            this.lblDocument1.Name = "lblDocument1";
            this.lblDocument1.RequiredField = false;
            // 
            // atDocument3
            // 
            resources.ApplyResources(this.atDocument3, "atDocument3");
            this.atDocument3.AllowDrop = true;
            this.atDocument3.BackColor = System.Drawing.Color.Transparent;
            this.atDocument3.CurrentImage = null;
            this.atDocument3.ImageData = null;
            this.atDocument3.Name = "atDocument3";
            // 
            // atDocument2
            // 
            resources.ApplyResources(this.atDocument2, "atDocument2");
            this.atDocument2.AllowDrop = true;
            this.atDocument2.BackColor = System.Drawing.Color.Transparent;
            this.atDocument2.CurrentImage = null;
            this.atDocument2.ImageData = null;
            this.atDocument2.Name = "atDocument2";
            // 
            // atDocument1
            // 
            resources.ApplyResources(this.atDocument1, "atDocument1");
            this.atDocument1.AllowDrop = true;
            this.atDocument1.BackColor = System.Drawing.Color.Transparent;
            this.atDocument1.CurrentImage = null;
            this.atDocument1.ImageData = null;
            this.atDocument1.Name = "atDocument1";
            // 
            // lblNote5
            // 
            resources.ApplyResources(this.lblNote5, "lblNote5");
            this.lblNote5.Name = "lblNote5";
            this.lblNote5.RequiredField = false;
            // 
            // lblNote4
            // 
            resources.ApplyResources(this.lblNote4, "lblNote4");
            this.lblNote4.Name = "lblNote4";
            this.lblNote4.RequiredField = false;
            // 
            // lblNote3
            // 
            resources.ApplyResources(this.lblNote3, "lblNote3");
            this.lblNote3.Name = "lblNote3";
            this.lblNote3.RequiredField = false;
            // 
            // lblNote2
            // 
            resources.ApplyResources(this.lblNote2, "lblNote2");
            this.lblNote2.Name = "lblNote2";
            this.lblNote2.RequiredField = false;
            // 
            // txtNote5
            // 
            resources.ApplyResources(this.txtNote5, "txtNote5");
            this.txtNote5.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote5.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNote5.Format = null;
            this.txtNote5.isAllowNegative = false;
            this.txtNote5.isAllowSpecialChar = false;
            this.txtNote5.isNumbersOnly = false;
            this.txtNote5.isNumeric = false;
            this.txtNote5.isTouchable = false;
            this.txtNote5.Name = "txtNote5";
            this.txtNote5.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtNote4
            // 
            resources.ApplyResources(this.txtNote4, "txtNote4");
            this.txtNote4.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote4.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNote4.Format = null;
            this.txtNote4.isAllowNegative = false;
            this.txtNote4.isAllowSpecialChar = false;
            this.txtNote4.isNumbersOnly = false;
            this.txtNote4.isNumeric = false;
            this.txtNote4.isTouchable = false;
            this.txtNote4.Name = "txtNote4";
            this.txtNote4.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtNote3
            // 
            resources.ApplyResources(this.txtNote3, "txtNote3");
            this.txtNote3.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNote3.Format = null;
            this.txtNote3.isAllowNegative = false;
            this.txtNote3.isAllowSpecialChar = false;
            this.txtNote3.isNumbersOnly = false;
            this.txtNote3.isNumeric = false;
            this.txtNote3.isTouchable = false;
            this.txtNote3.Name = "txtNote3";
            this.txtNote3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtNote2
            // 
            resources.ApplyResources(this.txtNote2, "txtNote2");
            this.txtNote2.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNote2.Format = null;
            this.txtNote2.isAllowNegative = false;
            this.txtNote2.isAllowSpecialChar = false;
            this.txtNote2.isNumbersOnly = false;
            this.txtNote2.isNumeric = false;
            this.txtNote2.isTouchable = false;
            this.txtNote2.Name = "txtNote2";
            this.txtNote2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtNote1
            // 
            resources.ApplyResources(this.txtNote1, "txtNote1");
            this.txtNote1.BackColor = System.Drawing.SystemColors.Window;
            this.txtNote1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNote1.Format = null;
            this.txtNote1.isAllowNegative = false;
            this.txtNote1.isAllowSpecialChar = false;
            this.txtNote1.isNumbersOnly = false;
            this.txtNote1.isNumeric = false;
            this.txtNote1.isTouchable = false;
            this.txtNote1.Name = "txtNote1";
            this.txtNote1.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblNote1
            // 
            resources.ApplyResources(this.lblNote1, "lblNote1");
            this.lblNote1.Name = "lblNote1";
            this.lblNote1.RequiredField = false;
            // 
            // frmDealMiscellaneous
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmDealMiscellaneous";
            this.Controls.SetChildIndex(this.pnlHeader, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atLabel lblDocument3;
        private atACCFramework.UserControls.atLabel lblDocument2;
        private atACCFramework.UserControls.atLabel lblDocument1;
        private atACCFramework.UserControls.atAttachFrame atDocument3;
        private atACCFramework.UserControls.atAttachFrame atDocument2;
        private atACCFramework.UserControls.atAttachFrame atDocument1;
        private atACCFramework.UserControls.atLabel lblNote5;
        private atACCFramework.UserControls.atLabel lblNote4;
        private atACCFramework.UserControls.atLabel lblNote3;
        private atACCFramework.UserControls.atLabel lblNote2;
        private atACCFramework.UserControls.TextBoxExt txtNote5;
        private atACCFramework.UserControls.TextBoxExt txtNote4;
        private atACCFramework.UserControls.TextBoxExt txtNote3;
        private atACCFramework.UserControls.TextBoxExt txtNote2;
        private atACCFramework.UserControls.TextBoxExt txtNote1;
        private atACCFramework.UserControls.atLabel lblNote1;
        private atACCFramework.UserControls.atLabel lblRemarks;
        private atACCFramework.UserControls.TextBoxExt txtRemarks;
    }
}