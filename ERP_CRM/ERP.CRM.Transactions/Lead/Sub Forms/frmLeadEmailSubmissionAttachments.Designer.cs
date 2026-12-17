namespace atACC.CRM.Transactions
{
    partial class frmLeadEmailSubmissionAttachments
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLeadEmailSubmissionAttachments));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.lblDocument3 = new atACCFramework.UserControls.atLabel();
            this.lblDocument2 = new atACCFramework.UserControls.atLabel();
            this.lblDocument1 = new atACCFramework.UserControls.atLabel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.atDocument3 = new atACCFramework.UserControls.atAttachFrame();
            this.atDocument2 = new atACCFramework.UserControls.atAttachFrame();
            this.atDocument1 = new atACCFramework.UserControls.atAttachFrame();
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
            this.pnlMain.Controls.Add(this.lblDocument3);
            this.pnlMain.Controls.Add(this.lblDocument2);
            this.pnlMain.Controls.Add(this.lblDocument1);
            this.pnlMain.Controls.Add(this.btnCancel);
            this.pnlMain.Controls.Add(this.btnOK);
            this.pnlMain.Controls.Add(this.atDocument3);
            this.pnlMain.Controls.Add(this.atDocument2);
            this.pnlMain.Controls.Add(this.atDocument1);
            this.pnlMain.Name = "pnlMain";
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
            // frmLeadEmailSubmissionAttachments
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "frmLeadEmailSubmissionAttachments";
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
        private atACCFramework.UserControls.atAttachFrame atDocument2;
        private atACCFramework.UserControls.atAttachFrame atDocument1;
        private atACCFramework.UserControls.atAttachFrame atDocument3;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atLabel lblDocument2;
        private atACCFramework.UserControls.atLabel lblDocument1;
        private atACCFramework.UserControls.atLabel lblDocument3;
    }
}