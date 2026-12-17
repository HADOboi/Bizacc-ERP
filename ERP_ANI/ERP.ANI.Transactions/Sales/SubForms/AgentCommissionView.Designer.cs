namespace atACC.ANI.Transactions.Sales.SubForms
{
    partial class AgentCommissionView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AgentCommissionView));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.chkPaymentThroughCash = new atACCFramework.UserControls.atCheckBox();
            this.lblAgentName = new atACCFramework.UserControls.atLabel();
            this.lblAgent = new atACCFramework.UserControls.atLabel();
            this.lblCommission = new atACCFramework.UserControls.atLabel();
            this.txtBillValue = new atACCFramework.UserControls.TextBoxExt();
            this.lblBillValue = new atACCFramework.UserControls.atLabel();
            this.lblPercentage = new atACCFramework.UserControls.atLabel();
            this.lblMessage = new atACCFramework.UserControls.atLabel();
            this.txtAmount = new atACCFramework.UserControls.TextBoxExt();
            this.txtPercentage = new atACCFramework.UserControls.TextBoxExt();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.chkPaymentThroughCash);
            this.pnlMain.Controls.Add(this.lblAgentName);
            this.pnlMain.Controls.Add(this.lblAgent);
            this.pnlMain.Controls.Add(this.lblCommission);
            this.pnlMain.Controls.Add(this.txtBillValue);
            this.pnlMain.Controls.Add(this.lblBillValue);
            this.pnlMain.Controls.Add(this.lblPercentage);
            this.pnlMain.Controls.Add(this.lblMessage);
            this.pnlMain.Controls.Add(this.txtAmount);
            this.pnlMain.Controls.Add(this.txtPercentage);
            this.pnlMain.Name = "pnlMain";
            // 
            // chkPaymentThroughCash
            // 
            resources.ApplyResources(this.chkPaymentThroughCash, "chkPaymentThroughCash");
            this.chkPaymentThroughCash.Name = "chkPaymentThroughCash";
            this.chkPaymentThroughCash.UseVisualStyleBackColor = true;
            // 
            // lblAgentName
            // 
            resources.ApplyResources(this.lblAgentName, "lblAgentName");
            this.lblAgentName.Name = "lblAgentName";
            this.lblAgentName.RequiredField = false;
            // 
            // lblAgent
            // 
            resources.ApplyResources(this.lblAgent, "lblAgent");
            this.lblAgent.Name = "lblAgent";
            this.lblAgent.RequiredField = false;
            // 
            // lblCommission
            // 
            resources.ApplyResources(this.lblCommission, "lblCommission");
            this.lblCommission.Name = "lblCommission";
            this.lblCommission.RequiredField = false;
            // 
            // txtBillValue
            // 
            this.txtBillValue.BackColor = System.Drawing.SystemColors.Window;
            this.txtBillValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBillValue.Format = null;
            this.txtBillValue.isAllowNegative = false;
            this.txtBillValue.isAllowSpecialChar = false;
            this.txtBillValue.isNumbersOnly = false;
            this.txtBillValue.isNumeric = true;
            this.txtBillValue.isTouchable = false;
            resources.ApplyResources(this.txtBillValue, "txtBillValue");
            this.txtBillValue.Name = "txtBillValue";
            this.txtBillValue.ReadOnly = true;
            this.txtBillValue.TabStop = false;
            this.txtBillValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBillValue
            // 
            resources.ApplyResources(this.lblBillValue, "lblBillValue");
            this.lblBillValue.Name = "lblBillValue";
            this.lblBillValue.RequiredField = false;
            // 
            // lblPercentage
            // 
            resources.ApplyResources(this.lblPercentage, "lblPercentage");
            this.lblPercentage.Name = "lblPercentage";
            this.lblPercentage.RequiredField = false;
            // 
            // lblMessage
            // 
            resources.ApplyResources(this.lblMessage, "lblMessage");
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.RequiredField = false;
            // 
            // txtAmount
            // 
            this.txtAmount.BackColor = System.Drawing.SystemColors.Window;
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmount.Format = null;
            this.txtAmount.isAllowNegative = false;
            this.txtAmount.isAllowSpecialChar = false;
            this.txtAmount.isNumbersOnly = false;
            this.txtAmount.isNumeric = true;
            this.txtAmount.isTouchable = false;
            resources.ApplyResources(this.txtAmount, "txtAmount");
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtAmount.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtAmount_KeyUp);
            // 
            // txtPercentage
            // 
            this.txtPercentage.BackColor = System.Drawing.SystemColors.Window;
            this.txtPercentage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPercentage.Format = null;
            this.txtPercentage.isAllowNegative = false;
            this.txtPercentage.isAllowSpecialChar = false;
            this.txtPercentage.isNumbersOnly = false;
            this.txtPercentage.isNumeric = true;
            this.txtPercentage.isTouchable = false;
            resources.ApplyResources(this.txtPercentage, "txtPercentage");
            this.txtPercentage.Name = "txtPercentage";
            this.txtPercentage.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPercentage.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtPercentage_KeyUp);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.TabStop = false;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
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
            // AgentCommissionView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.btnClose);
            this.Name = "AgentCommissionView";
            this.Load += new System.EventHandler(this.AgentCommissionView_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblCommission;
        private atACCFramework.UserControls.atLabel lblBillValue;
        private atACCFramework.UserControls.atLabel lblPercentage;
        private atACCFramework.UserControls.atLabel lblMessage;
        private atACCFramework.UserControls.TextBoxExt txtAmount;
        private atACCFramework.UserControls.TextBoxExt txtPercentage;
        private atACCFramework.UserControls.atLabel lblAgentName;
        private atACCFramework.UserControls.atLabel lblAgent;
        private atACCFramework.UserControls.TextBoxExt txtBillValue;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atCheckBox chkPaymentThroughCash;
    }
}