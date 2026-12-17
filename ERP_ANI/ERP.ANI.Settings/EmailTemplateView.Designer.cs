namespace atACC.ANI.Settings
{
    partial class EmailTemplateView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmailTemplateView));
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.lstBindingFields = new atACCFramework.UserControls.atListBox();
            this.atPanel2 = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.txtPurchaseEmailTemplates = new System.Windows.Forms.TextBox();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.txtSalesEmailTemplate = new System.Windows.Forms.TextBox();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.atPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.atLabel1);
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.btnSeperator0);
            this.pnlMain.Controls.Add(this.lstBindingFields);
            this.pnlMain.Controls.Add(this.atPanel2);
            this.pnlMain.Controls.Add(this.txtPurchaseEmailTemplates);
            this.pnlMain.Controls.Add(this.atLabel3);
            this.pnlMain.Controls.Add(this.txtSalesEmailTemplate);
            this.pnlMain.Controls.Add(this.atLabel2);
            this.pnlMain.Name = "pnlMain";
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // lstBindingFields
            // 
            resources.ApplyResources(this.lstBindingFields, "lstBindingFields");
            this.lstBindingFields.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstBindingFields.FormattingEnabled = true;
            this.lstBindingFields.Items.AddRange(new object[] {
            resources.GetString("lstBindingFields.Items"),
            resources.GetString("lstBindingFields.Items1"),
            resources.GetString("lstBindingFields.Items2"),
            resources.GetString("lstBindingFields.Items3"),
            resources.GetString("lstBindingFields.Items4"),
            resources.GetString("lstBindingFields.Items5"),
            resources.GetString("lstBindingFields.Items6"),
            resources.GetString("lstBindingFields.Items7"),
            resources.GetString("lstBindingFields.Items8")});
            this.lstBindingFields.Name = "lstBindingFields";
            // 
            // atPanel2
            // 
            resources.ApplyResources(this.atPanel2, "atPanel2");
            this.atPanel2.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel2.Controls.Add(this.btnCancel);
            this.atPanel2.Controls.Add(this.btnOK);
            this.atPanel2.Name = "atPanel2";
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
            // txtPurchaseEmailTemplates
            // 
            resources.ApplyResources(this.txtPurchaseEmailTemplates, "txtPurchaseEmailTemplates");
            this.txtPurchaseEmailTemplates.Name = "txtPurchaseEmailTemplates";
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // txtSalesEmailTemplate
            // 
            resources.ApplyResources(this.txtSalesEmailTemplate, "txtSalesEmailTemplate");
            this.txtSalesEmailTemplate.Name = "txtSalesEmailTemplate";
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // EmailTemplateView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "EmailTemplateView";
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.atPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atPanel atPanel2;
        private System.Windows.Forms.TextBox txtPurchaseEmailTemplates;
        private atACCFramework.UserControls.atLabel atLabel3;
        private System.Windows.Forms.TextBox txtSalesEmailTemplate;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atListBox lstBindingFields;
        private System.Windows.Forms.Button btnSeperator0;
    }
}