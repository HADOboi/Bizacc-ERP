namespace atACC.ServiceManagement
{
    partial class FrmCheckListServiceEntry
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCheckListServiceEntry));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.txtJobCardNo = new atACCFramework.UserControls.TextBoxExt();
            this.txtSerialNo = new atACCFramework.UserControls.TextBoxExt();
            this.lblSerialNo = new atACCFramework.UserControls.atLabel();
            this.cmbCustomer = new atACCFramework.UserControls.ComboBoxExt();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.lblJobCard = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.radSerialNo = new atACCFramework.UserControls.atRadioButton();
            this.radCustomer = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.radJobCardNo = new atACCFramework.UserControls.atRadioButton();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlOptionalBar.SuspendLayout();
            this.pnlSearchBylist.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // pnlBottom
            // 
            resources.ApplyResources(this.pnlBottom, "pnlBottom");
            this.errProvider.SetError(this.pnlBottom, resources.GetString("pnlBottom.Error"));
            this.errProvider.SetIconAlignment(this.pnlBottom, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlBottom.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlBottom, ((int)(resources.GetObject("pnlBottom.IconPadding"))));
            // 
            // pnlHeader2
            // 
            resources.ApplyResources(this.pnlHeader2, "pnlHeader2");
            this.pnlHeader2.Controls.Add(this.lblHead);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.txtJobCardNo);
            this.pnlMain.Controls.Add(this.txtSerialNo);
            this.pnlMain.Controls.Add(this.lblSerialNo);
            this.pnlMain.Controls.Add(this.cmbCustomer);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.pnlMain.Controls.Add(this.lblJobCard);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // txtJobCardNo
            // 
            resources.ApplyResources(this.txtJobCardNo, "txtJobCardNo");
            this.txtJobCardNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtJobCardNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtJobCardNo, resources.GetString("txtJobCardNo.Error"));
            this.txtJobCardNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtJobCardNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtJobCardNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtJobCardNo, ((int)(resources.GetObject("txtJobCardNo.IconPadding"))));
            this.txtJobCardNo.isAllowNegative = false;
            this.txtJobCardNo.isAllowSpecialChar = false;
            this.txtJobCardNo.isNumbersOnly = false;
            this.txtJobCardNo.isNumeric = false;
            this.txtJobCardNo.isTouchable = false;
            this.txtJobCardNo.Name = "txtJobCardNo";
            this.txtJobCardNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtJobCardNo.TextChanged += new System.EventHandler(this.txtJobCardNo_TextChanged);
            // 
            // txtSerialNo
            // 
            resources.ApplyResources(this.txtSerialNo, "txtSerialNo");
            this.txtSerialNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtSerialNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtSerialNo, resources.GetString("txtSerialNo.Error"));
            this.txtSerialNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtSerialNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSerialNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSerialNo, ((int)(resources.GetObject("txtSerialNo.IconPadding"))));
            this.txtSerialNo.isAllowNegative = false;
            this.txtSerialNo.isAllowSpecialChar = false;
            this.txtSerialNo.isNumbersOnly = false;
            this.txtSerialNo.isNumeric = false;
            this.txtSerialNo.isTouchable = false;
            this.txtSerialNo.Name = "txtSerialNo";
            this.txtSerialNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSerialNo.TextChanged += new System.EventHandler(this.txtSerialNo_TextChanged);
            // 
            // lblSerialNo
            // 
            resources.ApplyResources(this.lblSerialNo, "lblSerialNo");
            this.errProvider.SetError(this.lblSerialNo, resources.GetString("lblSerialNo.Error"));
            this.errProvider.SetIconAlignment(this.lblSerialNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSerialNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSerialNo, ((int)(resources.GetObject("lblSerialNo.IconPadding"))));
            this.lblSerialNo.Name = "lblSerialNo";
            this.lblSerialNo.RequiredField = false;
            // 
            // cmbCustomer
            // 
            resources.ApplyResources(this.cmbCustomer, "cmbCustomer");
            this.cmbCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCustomer.DropDownHeight = 300;
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbCustomer, resources.GetString("cmbCustomer.Error"));
            this.cmbCustomer.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbCustomer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbCustomer.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbCustomer, ((int)(resources.GetObject("cmbCustomer.IconPadding"))));
            this.cmbCustomer.Name = "cmbCustomer";
            // 
            // lblCustomer
            // 
            resources.ApplyResources(this.lblCustomer, "lblCustomer");
            this.errProvider.SetError(this.lblCustomer, resources.GetString("lblCustomer.Error"));
            this.errProvider.SetIconAlignment(this.lblCustomer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblCustomer.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblCustomer, ((int)(resources.GetObject("lblCustomer.IconPadding"))));
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.RequiredField = false;
            // 
            // lblJobCard
            // 
            resources.ApplyResources(this.lblJobCard, "lblJobCard");
            this.errProvider.SetError(this.lblJobCard, resources.GetString("lblJobCard.Error"));
            this.errProvider.SetIconAlignment(this.lblJobCard, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblJobCard.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblJobCard, ((int)(resources.GetObject("lblJobCard.IconPadding"))));
            this.lblJobCard.Name = "lblJobCard";
            this.lblJobCard.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // btnSeperator0
            // 
            resources.ApplyResources(this.btnSeperator0, "btnSeperator0");
            this.btnSeperator0.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator0, resources.GetString("btnSeperator0.Error"));
            this.btnSeperator0.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator0, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator0.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator0, ((int)(resources.GetObject("btnSeperator0.IconPadding"))));
            this.btnSeperator0.Name = "btnSeperator0";
            this.btnSeperator0.UseVisualStyleBackColor = false;
            // 
            // pnlSearchBylist
            // 
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.radSerialNo);
            this.pnlSearchBylist.Controls.Add(this.radCustomer);
            this.pnlSearchBylist.Controls.Add(this.rbtAll);
            this.pnlSearchBylist.Controls.Add(this.radJobCardNo);
            this.pnlSearchBylist.Controls.Add(this.atLabel3);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            this.errProvider.SetError(this.pnlSearchBylist, resources.GetString("pnlSearchBylist.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBylist, ((int)(resources.GetObject("pnlSearchBylist.IconPadding"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
            // 
            // radSerialNo
            // 
            resources.ApplyResources(this.radSerialNo, "radSerialNo");
            this.errProvider.SetError(this.radSerialNo, resources.GetString("radSerialNo.Error"));
            this.errProvider.SetIconAlignment(this.radSerialNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radSerialNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radSerialNo, ((int)(resources.GetObject("radSerialNo.IconPadding"))));
            this.radSerialNo.Name = "radSerialNo";
            this.radSerialNo.UseVisualStyleBackColor = true;
            this.radSerialNo.CheckedChanged += new System.EventHandler(this.radSerialNo_CheckedChanged);
            // 
            // radCustomer
            // 
            resources.ApplyResources(this.radCustomer, "radCustomer");
            this.errProvider.SetError(this.radCustomer, resources.GetString("radCustomer.Error"));
            this.errProvider.SetIconAlignment(this.radCustomer, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radCustomer.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radCustomer, ((int)(resources.GetObject("radCustomer.IconPadding"))));
            this.radCustomer.Name = "radCustomer";
            this.radCustomer.UseVisualStyleBackColor = true;
            this.radCustomer.CheckedChanged += new System.EventHandler(this.radCustomer_CheckedChanged);
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.rbtAll.Checked = true;
            this.errProvider.SetError(this.rbtAll, resources.GetString("rbtAll.Error"));
            this.errProvider.SetIconAlignment(this.rbtAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAll, ((int)(resources.GetObject("rbtAll.IconPadding"))));
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.TabStop = true;
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // radJobCardNo
            // 
            resources.ApplyResources(this.radJobCardNo, "radJobCardNo");
            this.errProvider.SetError(this.radJobCardNo, resources.GetString("radJobCardNo.Error"));
            this.errProvider.SetIconAlignment(this.radJobCardNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radJobCardNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radJobCardNo, ((int)(resources.GetObject("radJobCardNo.IconPadding"))));
            this.radJobCardNo.Name = "radJobCardNo";
            this.radJobCardNo.UseVisualStyleBackColor = true;
            this.radJobCardNo.CheckedChanged += new System.EventHandler(this.radJobCardNo_CheckedChanged);
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.errProvider.SetError(this.atLabel3, resources.GetString("atLabel3.Error"));
            this.errProvider.SetIconAlignment(this.atLabel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel3, ((int)(resources.GetObject("atLabel3.IconPadding"))));
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // btnSeperator4
            // 
            resources.ApplyResources(this.btnSeperator4, "btnSeperator4");
            this.btnSeperator4.BackColor = System.Drawing.Color.LightGray;
            this.errProvider.SetError(this.btnSeperator4, resources.GetString("btnSeperator4.Error"));
            this.btnSeperator4.FlatAppearance.BorderSize = 0;
            this.errProvider.SetIconAlignment(this.btnSeperator4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnSeperator4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnSeperator4, ((int)(resources.GetObject("btnSeperator4.IconPadding"))));
            this.btnSeperator4.Name = "btnSeperator4";
            this.btnSeperator4.UseVisualStyleBackColor = false;
            // 
            // lblHead
            // 
            resources.ApplyResources(this.lblHead, "lblHead");
            this.errProvider.SetError(this.lblHead, resources.GetString("lblHead.Error"));
            this.errProvider.SetIconAlignment(this.lblHead, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHead.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHead, ((int)(resources.GetObject("lblHead.IconPadding"))));
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            // 
            // FrmCheckListServiceEntry
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "FrmCheckListServiceEntry";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.frmCheckListServiceEntry_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.frmCheckListServiceEntry_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.frmCheckListServiceEntry_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.frmCheckListServiceDepartment_atHyperLinkClick);
            this.Activated += new System.EventHandler(this.frmCheckListServiceEntry_Activated);
            this.Load += new System.EventHandler(this.FrmCheckListServiceEntry_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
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
        private atACCFramework.UserControls.ComboBoxExt cmbCustomer;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.atLabel lblJobCard;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atRadioButton radCustomer;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton radJobCardNo;
        private atACCFramework.UserControls.atLabel atLabel3;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.TextBoxExt txtSerialNo;
        private atACCFramework.UserControls.atLabel lblSerialNo;
        private atACCFramework.UserControls.atRadioButton radSerialNo;
        private atACCFramework.UserControls.TextBoxExt txtJobCardNo;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private System.Windows.Forms.Button btnSeperator0;
        private atACCFramework.UserControls.atLabel lblHead;
    }
}