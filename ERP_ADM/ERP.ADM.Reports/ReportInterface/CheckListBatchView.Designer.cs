namespace atACC.ADM.Reports
{
    partial class CheckListBatchView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CheckListBatchView));
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.rbtAll = new atACCFramework.UserControls.atRadioButton();
            this.rbtBatch = new atACCFramework.UserControls.atRadioButton();
            this.rbtProduct = new atACCFramework.UserControls.atRadioButton();
            this.rbtGroup = new atACCFramework.UserControls.atRadioButton();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.grpBatch = new atACCFramework.UserControls.atGroupBox();
            this.txtBatchName = new atACCFramework.UserControls.TextBoxExt();
            this.lblBatchName = new atACCFramework.UserControls.atLabel();
            this.grpProduct = new atACCFramework.UserControls.atGroupBox();
            this.txtProductName = new atACCFramework.UserControls.TextBoxExt();
            this.lblProductName = new atACCFramework.UserControls.atLabel();
            this.grpGroup = new atACCFramework.UserControls.atGroupBox();
            this.lblName = new atACCFramework.UserControls.atLabel();
            this.cmbGroupName = new atACCFramework.UserControls.ComboBoxExt();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.pnlOptionalBar = new atACCFramework.UserControls.atPanel();
            this.pnlSearchBylist = new atACCFramework.UserControls.atPanel();
            this.btnSeperator4 = new System.Windows.Forms.Button();
            this.btnSeperator0 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.pnlHeader2.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.grpBatch.SuspendLayout();
            this.grpProduct.SuspendLayout();
            this.grpGroup.SuspendLayout();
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
            this.pnlHeader2.Controls.Add(this.lblHeading);
            this.errProvider.SetError(this.pnlHeader2, resources.GetString("pnlHeader2.Error"));
            this.errProvider.SetIconAlignment(this.pnlHeader2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlHeader2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlHeader2, ((int)(resources.GetObject("pnlHeader2.IconPadding"))));
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.errProvider.SetError(this.atLabel4, resources.GetString("atLabel4.Error"));
            this.errProvider.SetIconAlignment(this.atLabel4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel4, ((int)(resources.GetObject("atLabel4.IconPadding"))));
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // rbtAll
            // 
            resources.ApplyResources(this.rbtAll, "rbtAll");
            this.errProvider.SetError(this.rbtAll, resources.GetString("rbtAll.Error"));
            this.errProvider.SetIconAlignment(this.rbtAll, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtAll.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtAll, ((int)(resources.GetObject("rbtAll.IconPadding"))));
            this.rbtAll.Name = "rbtAll";
            this.rbtAll.UseVisualStyleBackColor = true;
            this.rbtAll.CheckedChanged += new System.EventHandler(this.rbtAll_CheckedChanged);
            // 
            // rbtBatch
            // 
            resources.ApplyResources(this.rbtBatch, "rbtBatch");
            this.rbtBatch.Checked = true;
            this.errProvider.SetError(this.rbtBatch, resources.GetString("rbtBatch.Error"));
            this.errProvider.SetIconAlignment(this.rbtBatch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtBatch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtBatch, ((int)(resources.GetObject("rbtBatch.IconPadding"))));
            this.rbtBatch.Name = "rbtBatch";
            this.rbtBatch.TabStop = true;
            this.rbtBatch.UseVisualStyleBackColor = true;
            this.rbtBatch.CheckedChanged += new System.EventHandler(this.rbtBatch_CheckedChanged);
            // 
            // rbtProduct
            // 
            resources.ApplyResources(this.rbtProduct, "rbtProduct");
            this.errProvider.SetError(this.rbtProduct, resources.GetString("rbtProduct.Error"));
            this.errProvider.SetIconAlignment(this.rbtProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtProduct, ((int)(resources.GetObject("rbtProduct.IconPadding"))));
            this.rbtProduct.Name = "rbtProduct";
            this.rbtProduct.UseVisualStyleBackColor = true;
            this.rbtProduct.CheckedChanged += new System.EventHandler(this.rbtProduct_CheckedChanged);
            // 
            // rbtGroup
            // 
            resources.ApplyResources(this.rbtGroup, "rbtGroup");
            this.errProvider.SetError(this.rbtGroup, resources.GetString("rbtGroup.Error"));
            this.errProvider.SetIconAlignment(this.rbtGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("rbtGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.rbtGroup, ((int)(resources.GetObject("rbtGroup.IconPadding"))));
            this.rbtGroup.Name = "rbtGroup";
            this.rbtGroup.UseVisualStyleBackColor = true;
            this.rbtGroup.CheckedChanged += new System.EventHandler(this.rbtGroup_CheckedChanged);
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.grpBatch);
            this.pnlMain.Controls.Add(this.grpProduct);
            this.pnlMain.Controls.Add(this.grpGroup);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // grpBatch
            // 
            resources.ApplyResources(this.grpBatch, "grpBatch");
            this.grpBatch.BackColor = System.Drawing.Color.Transparent;
            this.grpBatch.Controls.Add(this.txtBatchName);
            this.grpBatch.Controls.Add(this.lblBatchName);
            this.errProvider.SetError(this.grpBatch, resources.GetString("grpBatch.Error"));
            this.grpBatch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.errProvider.SetIconAlignment(this.grpBatch, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpBatch.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpBatch, ((int)(resources.GetObject("grpBatch.IconPadding"))));
            this.grpBatch.Name = "grpBatch";
            this.grpBatch.TabStop = false;
            // 
            // txtBatchName
            // 
            resources.ApplyResources(this.txtBatchName, "txtBatchName");
            this.txtBatchName.BackColor = System.Drawing.SystemColors.Window;
            this.txtBatchName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtBatchName, resources.GetString("txtBatchName.Error"));
            this.txtBatchName.Format = null;
            this.errProvider.SetIconAlignment(this.txtBatchName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtBatchName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtBatchName, ((int)(resources.GetObject("txtBatchName.IconPadding"))));
            this.txtBatchName.isAllowNegative = false;
            this.txtBatchName.isAllowSpecialChar = false;
            this.txtBatchName.isNumbersOnly = false;
            this.txtBatchName.isNumeric = false;
            this.txtBatchName.isTouchable = false;
            this.txtBatchName.Name = "txtBatchName";
            this.txtBatchName.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblBatchName
            // 
            resources.ApplyResources(this.lblBatchName, "lblBatchName");
            this.errProvider.SetError(this.lblBatchName, resources.GetString("lblBatchName.Error"));
            this.errProvider.SetIconAlignment(this.lblBatchName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblBatchName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblBatchName, ((int)(resources.GetObject("lblBatchName.IconPadding"))));
            this.lblBatchName.Name = "lblBatchName";
            this.lblBatchName.RequiredField = false;
            // 
            // grpProduct
            // 
            resources.ApplyResources(this.grpProduct, "grpProduct");
            this.grpProduct.BackColor = System.Drawing.Color.Transparent;
            this.grpProduct.Controls.Add(this.txtProductName);
            this.grpProduct.Controls.Add(this.lblProductName);
            this.errProvider.SetError(this.grpProduct, resources.GetString("grpProduct.Error"));
            this.grpProduct.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.errProvider.SetIconAlignment(this.grpProduct, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpProduct.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpProduct, ((int)(resources.GetObject("grpProduct.IconPadding"))));
            this.grpProduct.Name = "grpProduct";
            this.grpProduct.TabStop = false;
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
            // lblProductName
            // 
            resources.ApplyResources(this.lblProductName, "lblProductName");
            this.errProvider.SetError(this.lblProductName, resources.GetString("lblProductName.Error"));
            this.errProvider.SetIconAlignment(this.lblProductName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblProductName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblProductName, ((int)(resources.GetObject("lblProductName.IconPadding"))));
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.RequiredField = false;
            // 
            // grpGroup
            // 
            resources.ApplyResources(this.grpGroup, "grpGroup");
            this.grpGroup.BackColor = System.Drawing.Color.Transparent;
            this.grpGroup.Controls.Add(this.lblName);
            this.grpGroup.Controls.Add(this.cmbGroupName);
            this.errProvider.SetError(this.grpGroup, resources.GetString("grpGroup.Error"));
            this.grpGroup.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.errProvider.SetIconAlignment(this.grpGroup, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("grpGroup.IconAlignment"))));
            this.errProvider.SetIconPadding(this.grpGroup, ((int)(resources.GetObject("grpGroup.IconPadding"))));
            this.grpGroup.Name = "grpGroup";
            this.grpGroup.TabStop = false;
            // 
            // lblName
            // 
            resources.ApplyResources(this.lblName, "lblName");
            this.errProvider.SetError(this.lblName, resources.GetString("lblName.Error"));
            this.errProvider.SetIconAlignment(this.lblName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblName, ((int)(resources.GetObject("lblName.IconPadding"))));
            this.lblName.Name = "lblName";
            this.lblName.RequiredField = false;
            // 
            // cmbGroupName
            // 
            resources.ApplyResources(this.cmbGroupName, "cmbGroupName");
            this.cmbGroupName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbGroupName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbGroupName.DropDownHeight = 300;
            this.cmbGroupName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbGroupName, resources.GetString("cmbGroupName.Error"));
            this.cmbGroupName.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbGroupName, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbGroupName.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbGroupName, ((int)(resources.GetObject("cmbGroupName.IconPadding"))));
            this.cmbGroupName.Name = "cmbGroupName";
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.errProvider.SetError(this.lblHeading, resources.GetString("lblHeading.Error"));
            this.errProvider.SetIconAlignment(this.lblHeading, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblHeading.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblHeading, ((int)(resources.GetObject("lblHeading.IconPadding"))));
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // pnlOptionalBar
            // 
            resources.ApplyResources(this.pnlOptionalBar, "pnlOptionalBar");
            this.pnlOptionalBar.BackColor = System.Drawing.SystemColors.Window;
            this.pnlOptionalBar.Controls.Add(this.pnlSearchBylist);
            this.pnlOptionalBar.Controls.Add(this.btnSeperator0);
            this.errProvider.SetError(this.pnlOptionalBar, resources.GetString("pnlOptionalBar.Error"));
            this.errProvider.SetIconAlignment(this.pnlOptionalBar, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlOptionalBar.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlOptionalBar, ((int)(resources.GetObject("pnlOptionalBar.IconPadding"))));
            this.pnlOptionalBar.Name = "pnlOptionalBar";
            // 
            // pnlSearchBylist
            // 
            resources.ApplyResources(this.pnlSearchBylist, "pnlSearchBylist");
            this.pnlSearchBylist.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSearchBylist.Controls.Add(this.rbtAll);
            this.pnlSearchBylist.Controls.Add(this.atLabel4);
            this.pnlSearchBylist.Controls.Add(this.rbtBatch);
            this.pnlSearchBylist.Controls.Add(this.btnSeperator4);
            this.pnlSearchBylist.Controls.Add(this.rbtProduct);
            this.pnlSearchBylist.Controls.Add(this.rbtGroup);
            this.errProvider.SetError(this.pnlSearchBylist, resources.GetString("pnlSearchBylist.Error"));
            this.errProvider.SetIconAlignment(this.pnlSearchBylist, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSearchBylist.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSearchBylist, ((int)(resources.GetObject("pnlSearchBylist.IconPadding"))));
            this.pnlSearchBylist.Name = "pnlSearchBylist";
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
            // CheckListBatchView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlOptionalBar);
            this.Controls.Add(this.pnlMain);
            this.Name = "CheckListBatchView";
            this.atPreviewClick += new atACCFramework.BaseClasses.PreviewClickEventHandler(this.CheckListBatchView_atPreviewClick);
            this.atDesignClick += new atACCFramework.BaseClasses.DesignClickEventHandler(this.CheckListBatchView_atDesignClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateEventHandler(this.CheckListBatchView_atValidate);
            this.atHyperLinkClick += new Microsoft.Reporting.WinForms.HyperlinkEventHandler(this.CheckListBatchView_atHyperLinkClick);
            this.Load += new System.EventHandler(this.CheckListBatchView_Load);
            this.Controls.SetChildIndex(this.pnlBottom, 0);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            this.Controls.SetChildIndex(this.pnlOptionalBar, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.pnlHeader2.ResumeLayout(false);
            this.pnlHeader2.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.grpBatch.ResumeLayout(false);
            this.grpBatch.PerformLayout();
            this.grpProduct.ResumeLayout(false);
            this.grpProduct.PerformLayout();
            this.grpGroup.ResumeLayout(false);
            this.grpGroup.PerformLayout();
            this.pnlOptionalBar.ResumeLayout(false);
            this.pnlSearchBylist.ResumeLayout(false);
            this.pnlSearchBylist.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atRadioButton rbtProduct;
        private atACCFramework.UserControls.atRadioButton rbtGroup;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atRadioButton rbtAll;
        private atACCFramework.UserControls.atRadioButton rbtBatch;
        private atACCFramework.UserControls.atGroupBox grpBatch;
        private atACCFramework.UserControls.TextBoxExt txtBatchName;
        private atACCFramework.UserControls.atLabel lblBatchName;
        private atACCFramework.UserControls.atGroupBox grpProduct;
        private atACCFramework.UserControls.TextBoxExt txtProductName;
        private atACCFramework.UserControls.atLabel lblProductName;
        private atACCFramework.UserControls.atGroupBox grpGroup;
        private atACCFramework.UserControls.atLabel lblName;
        private atACCFramework.UserControls.ComboBoxExt cmbGroupName;
        private atACCFramework.UserControls.atPanel pnlOptionalBar;
        private atACCFramework.UserControls.atPanel pnlSearchBylist;
        private System.Windows.Forms.Button btnSeperator4;
        private System.Windows.Forms.Button btnSeperator0;
    }
}