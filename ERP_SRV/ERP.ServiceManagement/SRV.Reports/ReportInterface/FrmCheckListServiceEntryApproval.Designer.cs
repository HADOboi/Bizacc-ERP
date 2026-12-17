namespace atACC.ServiceManagement
{
    partial class FrmCheckListServiceEntryApproval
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCheckListServiceEntryApproval));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.txtInvoiceNo = new atACCFramework.UserControls.TextBoxExt();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.radApprovedBy = new atACCFramework.UserControls.atRadioButton();
            this.radInvoiceNo = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.radJobCardNo = new atACCFramework.UserControls.atRadioButton();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.lblApprovedBy = new atACCFramework.UserControls.atLabel();
            this.cmbApprovedBy = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbJobCardNo = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.lblInvoiceNo = new atACCFramework.UserControls.atLabel();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            // 
            // pnlHeader2
            // 
            this.pnlHeader2.Controls.Add(this.lblHead);
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.txtInvoiceNo);
            this.pnlMain.Controls.Add(this.lblApprovedBy);
            this.pnlMain.Controls.Add(this.cmbApprovedBy);
            this.pnlMain.Controls.Add(this.cmbJobCardNo);
            this.pnlMain.Controls.Add(this.atLabel1);
            this.pnlMain.Controls.Add(this.lblInvoiceNo);
            this.pnlMain.Name = "pnlMain";
            // 
            // txtInvoiceNo
            // 
            resources.ApplyResources(this.txtInvoiceNo, "txtInvoiceNo");
            this.txtInvoiceNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtInvoiceNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtInvoiceNo.Format = null;
            this.txtInvoiceNo.isAllowNegative = false;
            this.txtInvoiceNo.isAllowSpecialChar = false;
            this.txtInvoiceNo.isNumbersOnly = false;
            this.txtInvoiceNo.isNumeric = false;
            this.txtInvoiceNo.isTouchable = false;
            this.txtInvoiceNo.Name = "txtInvoiceNo";
            this.txtInvoiceNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtInvoiceNo.TextChanged += new System.EventHandler(this.txtInvoiceNo_TextChanged);
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlSearchBylist
            // 
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.radApprovedBy);
            this.pnlSearchBylist.Controls.Add(this.radInvoiceNo);
            this.pnlSearchBylist.Controls.Add(this.rbtAll);
            this.pnlSearchBylist.Controls.Add(this.radJobCardNo);
            this.pnlSearchBylist.Controls.Add(this.atLabel3);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // radApprovedBy
            // 
            resources.ApplyResources(this.radApprovedBy, "radApprovedBy");
            this.radApprovedBy.Name = "radApprovedBy";
            this.radApprovedBy.UseVisualStyleBackColor = true;
            this.radApprovedBy.CheckedChanged += new System.EventHandler(this.radApprovedBy_CheckedChanged);
            // 
            // radInvoiceNo
            // 
            resources.ApplyResources(this.radInvoiceNo, "radInvoiceNo");
            this.radInvoiceNo.Name = "radInvoiceNo";
            this.radInvoiceNo.UseVisualStyleBackColor = true;
            this.radInvoiceNo.CheckedChanged += new System.EventHandler(this.radInvoiceNo_CheckedChanged);
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // radJobCardNo
            // 
            resources.ApplyResources(this.radJobCardNo, "radJobCardNo");
            this.radJobCardNo.Name = "radJobCardNo";
            this.radJobCardNo.UseVisualStyleBackColor = true;
            this.radJobCardNo.CheckedChanged += new System.EventHandler(this.radJobCardNo_CheckedChanged);
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // btnSeperator4
            // 
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // lblApprovedBy
            // 
            resources.ApplyResources(this.lblApprovedBy, "lblApprovedBy");
            this.lblApprovedBy.Name = "lblApprovedBy";
            this.lblApprovedBy.RequiredField = false;
            // 
            // cmbApprovedBy
            // 
            this.cmbApprovedBy.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbApprovedBy.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbApprovedBy.BackColor = System.Drawing.SystemColors.Window;
            this.cmbApprovedBy.DropDownHeight = 300;
            this.cmbApprovedBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbApprovedBy, "cmbApprovedBy");
            this.cmbApprovedBy.FormattingEnabled = true;
            this.cmbApprovedBy.Name = "cmbApprovedBy";
            // 
            // cmbJobCardNo
            // 
            this.cmbJobCardNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbJobCardNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbJobCardNo.BackColor = System.Drawing.SystemColors.Window;
            this.cmbJobCardNo.DropDownHeight = 300;
            this.cmbJobCardNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cmbJobCardNo, "cmbJobCardNo");
            this.cmbJobCardNo.FormattingEnabled = true;
            this.cmbJobCardNo.Name = "cmbJobCardNo";
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // lblInvoiceNo
            // 
            resources.ApplyResources(this.lblInvoiceNo, "lblInvoiceNo");
            this.lblInvoiceNo.Name = "lblInvoiceNo";
            this.lblInvoiceNo.RequiredField = false;
            // 
            // lblHead
            // 
            resources.ApplyResources(this.lblHead, "lblHead");
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            // 
            // FrmCheckListServiceEntryApproval
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "FrmCheckListServiceEntryApproval";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.FrmCheckListServiceEntryApproval_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.FrmCheckListServiceEntryApproval_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.FrmCheckListServiceEntryApproval_atValidate);
            this.Activated += new System.EventHandler(this.FrmCheckListServiceEntryApproval_Activated);
            this.Load += new System.EventHandler(this.FrmCheckListServiceEntryApproval_Load);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblApprovedBy;
        private atACCFramework.UserControls.ComboBoxExt cmbApprovedBy;
        private atACCFramework.UserControls.ComboBoxExt cmbJobCardNo;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atLabel lblInvoiceNo;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atRadioButton radApprovedBy;
        private atACCFramework.UserControls.atRadioButton radInvoiceNo;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton radJobCardNo;
        private atACCFramework.UserControls.atLabel atLabel3;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.TextBoxExt txtInvoiceNo;
        private atACCFramework.UserControls.atLabel lblHead;

    }
}