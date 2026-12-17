namespace atACC.ServiceManagement
{
    partial class FrmCheckListServiceDepartmentView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCheckListServiceDepartmentView));
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.lbljobCardNo = new atACCFramework.UserControls.atLabel();
            this.cmbJobCard = new atACCFramework.UserControls.ComboBoxExt();
            this.cmbCustomer = new atACCFramework.UserControls.ComboBoxExt();
            this.lblProduct = new atACCFramework.UserControls.atLabel();
            this.lblCustomer = new atACCFramework.UserControls.atLabel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            this.radProduct = new atACCFramework.UserControls.atRadioButton();
            this.radCustomer = new atACCFramework.UserControls.atRadioButton();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.radJobCardNo = new atACCFramework.UserControls.atRadioButton();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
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
            this.pnlMain.Controls.Add(this.txtProductName);
            this.pnlMain.Controls.Add(this.lbljobCardNo);
            this.pnlMain.Controls.Add(this.cmbJobCard);
            this.pnlMain.Controls.Add(this.cmbCustomer);
            this.pnlMain.Controls.Add(this.lblProduct);
            this.pnlMain.Controls.Add(this.lblCustomer);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // txtProductName
            // 
            resources.ApplyResources(this.txtProductName, "txtProductName");
            this.txtProductName.BackColor = System.Drawing.SystemColors.Window;
            this.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtProductName, resources.GetString("txtProductName.Error"));
            this.txtProductName.Format = null;
            this.errProvider.SetIconAlignment(this.txtProductName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtProductName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtProductName, ((int)(resources.GetObject("txtProductName.IconPadding"))));
            this.txtProductName.isAllowNegative = false;
            this.txtProductName.isAllowSpecialChar = false;
            this.txtProductName.isNumbersOnly = false;
            this.txtProductName.isNumeric = false;
            this.txtProductName.isTouchable = false;
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtProductName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtProductName_KeyPress);
            // 
            // lbljobCardNo
            // 
            resources.ApplyResources(this.lbljobCardNo, "lbljobCardNo");
            this.errProvider.SetError(this.lbljobCardNo, resources.GetString("lbljobCardNo.Error"));
            this.errProvider.SetIconAlignment(this.lbljobCardNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lbljobCardNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lbljobCardNo, ((int)(resources.GetObject("lbljobCardNo.IconPadding"))));
            this.lbljobCardNo.Name = "lbljobCardNo";
            this.lbljobCardNo.RequiredField = false;
            // 
            // cmbJobCard
            // 
            resources.ApplyResources(this.cmbJobCard, "cmbJobCard");
            this.cmbJobCard.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbJobCard.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbJobCard.DropDownHeight = 300;
            this.cmbJobCard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbJobCard, resources.GetString("cmbJobCard.Error"));
            this.cmbJobCard.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbJobCard, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbJobCard.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbJobCard, ((int)(resources.GetObject("cmbJobCard.IconPadding"))));
            this.cmbJobCard.Name = "cmbJobCard";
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
            // lblProduct
            // 
            resources.ApplyResources(this.lblProduct, "lblProduct");
            this.errProvider.SetError(this.lblProduct, resources.GetString("lblProduct.Error"));
            this.errProvider.SetIconAlignment(this.lblProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblProduct, ((int)(resources.GetObject("lblProduct.IconPadding"))));
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.RequiredField = false;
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
            // pnlSearchBylist
            // 
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.btnSeperator0);
            this.pnlSearchBylist.Controls.Add(this.radProduct);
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
            // radProduct
            // 
            resources.ApplyResources(this.radProduct, "radProduct");
            this.errProvider.SetError(this.radProduct, resources.GetString("radProduct.Error"));
            this.errProvider.SetIconAlignment(this.radProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("radProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.radProduct, ((int)(resources.GetObject("radProduct.IconPadding"))));
            this.radProduct.Name = "radProduct";
            this.radProduct.UseVisualStyleBackColor = true;
            this.radProduct.CheckedChanged += new System.EventHandler(this.radProduct_CheckedChanged);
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
            // FrmCheckListServiceDepartmentView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSearchBylist);
            this.Name = "FrmCheckListServiceDepartmentView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.FrmCheckListServiceDepartmentView_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.FrmCheckListServiceDepartmentView_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.FrmCheckListServiceDepartmentView_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.FrmCheckListServiceDepartmentView_atHyperLinkClick);
            this.Activated += new System.EventHandler(this.FrmCheckListServiceDepartmentView_Activated);
            this.Load += new System.EventHandler(this.FrmCheckListServiceDepartmentView_Load);
            this.Controls.SetChildIndex(this.pnlSearchBylist, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblProduct;
        private atACCFramework.UserControls.atLabel lblCustomer;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private atACCFramework.UserControls.atRadioButton radProduct;
        private atACCFramework.UserControls.atRadioButton radCustomer;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton radJobCardNo;
        private atACCFramework.UserControls.atLabel atLabel3;
        private System.Windows.Forms.Button btnSeperator4;
        private atACCFramework.UserControls.ComboBoxExt cmbJobCard;
        private atACCFramework.UserControls.ComboBoxExt cmbCustomer;
        private atACCFramework.UserControls.atLabel lbljobCardNo;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atLabel lblHead;
        private System.Windows.Forms.Button btnSeperator0;
    }
}